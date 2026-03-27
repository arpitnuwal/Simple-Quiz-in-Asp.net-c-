using System;
using System.Data.SqlClient;
using System.Configuration;

public partial class _Default : System.Web.UI.Page
{
    static int questionIndex = 0;
    static int score = 0;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadQuestion();
        }
    }

    void LoadQuestion()
    {
        string connStr = ConfigurationManager.ConnectionStrings["QuizDB"].ConnectionString;

        using (SqlConnection conn = new SqlConnection(connStr))
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("SELECT * FROM Questions", conn);
            SqlDataReader dr = cmd.ExecuteReader();

            int i = 0;
            while (dr.Read())
            {
                if (i == questionIndex)
                {
                    lblQuestion.InnerText = dr["Question"].ToString();

                    rblOptions.Items.Clear();
                    rblOptions.Items.Add(dr["OptionA"].ToString());
                    rblOptions.Items.Add(dr["OptionB"].ToString());
                    rblOptions.Items.Add(dr["OptionC"].ToString());
                    rblOptions.Items.Add(dr["OptionD"].ToString());

                    ViewState["Correct"] = dr["CorrectAnswer"].ToString();
                    break;
                }
                i++;
            }
        }
    }

    protected void btnNext_Click(object sender, EventArgs e)
    {
        if (rblOptions.SelectedIndex != -1)
        {
            char selected = (char)('A' + rblOptions.SelectedIndex);
            char correct = Convert.ToChar(ViewState["Correct"]);

            if (selected == correct)
            {
                score++;
            }

            questionIndex++;
            lblScore.Text = score.ToString();
            LoadQuestion();
        }
    }
}
