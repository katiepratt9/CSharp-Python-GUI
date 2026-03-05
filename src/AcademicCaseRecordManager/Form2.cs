using Newtonsoft.Json;//Install-Package Newtonsoft.Json in Package Manager Console
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows.Forms;

namespace AcademicCaseRecordManager
{
    public partial class Form2 : Form
    {
        List<Dictionary<string, string>> records;
        private string userRole;
        private string username;

        public Form2(string role, string user)
        {
            InitializeComponent();
            userRole = role;
            username = user;
            records = getRecordsFromPython();

        }

        private List<Dictionary<string, string>> getRecordsFromPython()
        {
            var result = new List<Dictionary<string, string>>();
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = "python";
                psi.Arguments = "projectpart1.py list"; //script command 
                psi.UseShellExecute = false;
                psi.RedirectStandardOutput = true;
                psi.CreateNoWindow = true;

                using (Process process = Process.Start(psi))
                {
                    string output = process.StandardOutput.ReadToEnd();
                    process.WaitForExit();
                    result = JsonConvert.DeserializeObject<List<Dictionary<string, string>>>(output); //deserialize JSON output and store in records dictionary
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error calling Python: " + ex.Message);
            }

            return result;
        }

        //add record button 
        private void button1_Click(object sender, EventArgs e)
        {
            if (!userRole.Equals("student"))
            {
                try
                {
                    //read values from TextBoxes
                    string studentName = studentNameTxt.Text.Trim();
                    string studentNumber = studentNumberTxt.Text.Trim();
                    string studentEmail = studentEmailTxt.Text.Trim();
                    string facultyName = facultyNameTxt.Text.Trim();
                    string date = dateTxt.Text.Trim();
                    string courseNameNum = courseNameNumTxt.Text.Trim();
                    string courseName = "";
                    string courseNum = "";
                    if (courseNameNum.Contains("-"))
                    {
                        var seperate = courseNameNum.Split('-');
                        courseName = seperate[0].Trim();
                        courseNum = seperate[1].Trim();
                    }
                    string assignment = assignmentNumTxt.Text.Trim();
                    string department = departmentTxt.Text.Trim();
                    string term = termTxt.Text.Trim();
                    string policy = academicCommentsTxt.Text.Trim();
                    string facultySignature = signatureTxt.Text.Trim();
                    string check1 = getYesNo(checkBoxYes1, checkBoxNo1);
                    string check2 = getYesNo(checkBoxYes2, checkBoxNo2);
                    string check3 = getYesNo(checkBoxYes3, checkBoxNo3);
                    string ifNoComments = ifNoCommentsTxt.Text.Trim();
                    string ifNoComments2 = ifNoComments2Txt.Text.Trim();
                    string comments = ifNoCommentsTxt.Text.Trim();
                    string chair = departmentChair2Txt.Text.Trim();
                    string dean = nameOfDean2Txt.Text.Trim();
                    string facultyComments = fComments.Text.Trim();
                    string studentComments = sComments.Text.Trim();


                    int nextID = records.Count + 1;
                    string recordID = "R" + nextID;

                    //construct the record line
                    string recordLine = $"recordID, {recordID}|Full Student Name, {studentName}|Student Number, {studentNumber}|Student Email, {studentEmail}|Faculty Member Name, {facultyName}|Date(yyyy-mm-dd), {date}|Course Name, {courseName}|Course Number, {courseNum}|Assignment Number or Exam, {assignment}|Department, {department}|Term or Semester, {term}|Description of academic policy, {policy}|Signature of Faculty Member, {facultySignature}|check1, {check1}|check2, {check2}|check3, {check3}|ifNoComments, {ifNoComments}|ifNoComments2, {ifNoComments2}|Comments, {comments}|Name of Department Chair, {chair}|Name of Dean, {dean}|Faculty Member Comments, {facultyComments}|Student Comments, {studentComments}";

                    ProcessStartInfo psi = new ProcessStartInfo();
                    psi.FileName = "python";
                    psi.Arguments = $"projectpart1.py add \"{recordLine}\"";//calls add_record function 
                    psi.UseShellExecute = false;
                    psi.RedirectStandardOutput = true;
                    psi.RedirectStandardError = true;
                    psi.CreateNoWindow = true;

                    using (Process process = Process.Start(psi))
                    {
                        string output = process.StandardOutput.ReadToEnd();
                        string error = process.StandardError.ReadToEnd();
                        process.WaitForExit();

                        if (!string.IsNullOrEmpty(error))
                        {
                            MessageBox.Show("Python error: " + error);
                            return;
                        }

                        MessageBox.Show(output);
                        records = getRecordsFromPython();//re-get the records 
                        loadRecordsToGrid(); //reload DataGridView
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error adding record: " + ex.Message);
                }
            }
        }

        private string getYesNo(CheckBox yesBox, CheckBox noBox)
        {
            if (yesBox.Checked)
                return "yes";
            else if (noBox.Checked)
                return "no";
            else return "";
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dataGridView1.Rows.Count)
                return; // ignore header row clicks

            string recordID = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();//get recordID of selected row

            Dictionary<string, string> selectedRecord = null;//find the correct record in the list 
            foreach (var r in records)
            {
                if (r["recordID"] == recordID)
                {
                    selectedRecord = r;
                    break; 
                }
            }

            if (selectedRecord == null)
            {
                MessageBox.Show("Record not found.");
                return;
            }

            //check if the "View" button was clicked
            if (dataGridView1.Columns[e.ColumnIndex].Name == "view")
            {
                //fill form fields with the row’s values
                //First tab
                studentNameTxt.Text = "\r\n\r\n" + selectedRecord["Full Student Name"].ToString(); ;//"\r\n\r\n" to get it to appear after the label
                studentNumberTxt.Text = "\r\n\r\n" + selectedRecord["Student Number"].ToString();
                studentEmailTxt.Text = "\r\n\r\n" + selectedRecord["Student Email"].ToString();
                facultyNameTxt.Text = "\r\n\r\n" + selectedRecord["Faculty Member Name"].ToString();
                dateTxt.Text = "\r\n\r\n" + selectedRecord["Date(yyyy-mm-dd)"].ToString();
                courseNameNumTxt.Text = "\t\t\r\n\r\n" + selectedRecord["Course Name"].ToString() + " - " + selectedRecord["Course Number"];
                assignmentNumTxt.Text = "\r\n\r\n" + selectedRecord["Assignment Number or Exam"].ToString();
                departmentTxt.Text = "\r\n\r\n" + selectedRecord["Department"].ToString();
                termTxt.Text = "\r\n\r\n" + selectedRecord["Term or Semester"].ToString();
                academicCommentsTxt.Text = "\r\n\r\n\r\n" + selectedRecord["Description of academic policy"].ToString();
                signatureTxt.Text =  "\r\n\r\n" + selectedRecord["Signature of Faculty Member"].ToString();
                nameOfFaculty2Txt.Text = "\r\n\r\n" + selectedRecord["Faculty Member Name"].ToString();
                date2Txt.Text = "\r\n\r\n" + selectedRecord["Date(yyyy-mm-dd)"].ToString();

                //second tab
                studentName2Txt.Text = "\r\n\r\n" + selectedRecord["Full Student Name"].ToString();
                checkBoxYes1.Checked = false;
                checkBoxNo1.Checked = false;
                checkBoxChecked(selectedRecord["check1"], checkBoxYes1, "yes");
                checkBoxChecked(selectedRecord["check1"], checkBoxNo1, "no");
                email2Txt.Text = "\r\n\r\n" + selectedRecord["Student Email"].ToString();
                studentSigTxt.Text = "\r\n\r\n" + selectedRecord["Full Student Name"].ToString();
                date3Txt.Text = "\r\n\r\n" + selectedRecord["Date(yyyy-mm-dd)"].ToString();
                nameOfFaculty3Txt.Text = "\r\n\r\n" + selectedRecord["Faculty Member Name"].ToString();
                nameOfFaculty4Txt.Text = "\r\n\r\n" + selectedRecord["Faculty Member Name"].ToString();
                date4Txt.Text = "\r\n\r\n" + selectedRecord["Date(yyyy-mm-dd)"].ToString();

                //third tab
                checkBoxYes2.Checked = false;
                checkBoxNo2.Checked = false;
                checkBoxChecked(selectedRecord["check2"], checkBoxYes2, "yes");
                checkBoxChecked(selectedRecord["check2"], checkBoxNo2, "no");
                ifNoCommentsTxt.Text = "\r\n\r\n" + selectedRecord["ifNoComments"].ToString();
                departmentChairTxt.Text = "\r\n\r\n" + selectedRecord["Name of Department Chair"].ToString();
                departmentChair2Txt.Text = "\r\n\r\n" + selectedRecord["Name of Department Chair"].ToString();
                checkBoxYes3.Checked = false;
                checkBoxNo3.Checked = false;
                checkBoxChecked(selectedRecord["check3"], checkBoxYes3, "yes");
                checkBoxChecked(selectedRecord["check3"], checkBoxNo3, "no");
                ifNoComments2Txt.Text = "\r\n\r\n" + selectedRecord["ifNoComments2"].ToString();
                nameOfDeanTxt.Text = "\r\n\r\n" + selectedRecord["Name of Dean"].ToString();
                nameOfDean2Txt.Text = "\r\n\r\n" + selectedRecord["Name of Dean"].ToString();

                //fourth and fith tab
                fComments.Text = selectedRecord["Faculty Member Comments"].ToString();
                sComments.Text = selectedRecord["Student Comments"].ToString();

            }

            //check if the "Delete" button was clicked
            if (dataGridView1.Columns[e.ColumnIndex].Name == "delete")
            {
                if (!userRole.Equals("student"))
                {
                    try
                    {
                        ProcessStartInfo psi = new ProcessStartInfo();
                        psi.FileName = "python";
                        psi.Arguments = $"projectpart1.py delete {recordID}";//calls delete_record function in python
                        psi.UseShellExecute = false;
                        psi.RedirectStandardOutput = true;
                        psi.RedirectStandardError = true;
                        psi.CreateNoWindow = true;

                        using (Process process = Process.Start(psi))
                        {
                            string output = process.StandardOutput.ReadToEnd();
                            string error = process.StandardError.ReadToEnd();
                            process.WaitForExit();

                            if (!string.IsNullOrEmpty(error))
                            {
                                MessageBox.Show("Python error: " + error);
                                return;
                            }

                            MessageBox.Show(output);
                        }

                        records = getRecordsFromPython();//re-get the records 
                        loadRecordsToGrid(); //reload DataGridView
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error deleting record: " + ex.Message);
                    }
                }
            }
        }

        private void checkBoxChecked(String check, CheckBox checkBox, String boxType)
        {
            if (check.Equals("yes") && boxType.Equals("yes"))
            {
                checkBox.Checked = true;
            }
            else if (check.Equals("no") && boxType.Equals("no"))
            {
                checkBox.Checked = true;
            }
        }

        private void Form2_Load_1(object sender, EventArgs e)
        {
            DataGridViewButtonColumn viewBtn = new DataGridViewButtonColumn();
            viewBtn.HeaderText = "View";
            viewBtn.Name = "view";
            viewBtn.Text = "View";
            viewBtn.UseColumnTextForButtonValue = true;
            dataGridView1.Columns.Add(viewBtn);

            DataGridViewButtonColumn deleteBtn = new DataGridViewButtonColumn();
            deleteBtn.HeaderText = "Delete";
            deleteBtn.Name = "delete";
            deleteBtn.Text = "Delete";
            deleteBtn.UseColumnTextForButtonValue = true;
            dataGridView1.Columns.Add(deleteBtn);
            loadRecordsToGrid();
        }

        private void loadRecordsToGrid()
        {
            dataGridView1.Rows.Clear();//clear old rows

            string recordID = "";
            string studentName = "";
            string studentNumber = "";
            string facultyName = "";
            string term = "";

            foreach (var record in records)
            {
                if (record.ContainsKey("recordID"))
                    recordID = record["recordID"];
                if (record.ContainsKey("Full Student Name"))
                    studentName = record["Full Student Name"];
                if (record.ContainsKey("Student Number"))
                    studentNumber = record["Student Number"];
                if (record.ContainsKey("Faculty Member Name"))
                    facultyName = record["Faculty Member Name"];
                if (record.ContainsKey("Term or Semester"))
                    term = record["Term or Semester"];

                if (userRole == "student")
                {
                    if (record.ContainsKey("Full Student Name"))
                    {
                        if (record["Full Student Name"] != username)
                            continue;
                    }
                }

                dataGridView1.Rows.Add(recordID, studentName, studentNumber, facultyName, term);
            }
        }

        //clear forms for add record button
        private void button2_Click(object sender, EventArgs e)
        {
            //first tab
            studentNameTxt.Text = "";
            studentNumberTxt.Text = "";
            studentEmailTxt.Text = "";
            facultyNameTxt.Text = "";
            dateTxt.Text = "";
            courseNameNumTxt.Text = "";
            dateTxt.Text = "";
            assignmentNumTxt.Text = "";
            departmentTxt.Text = "";
            termTxt.Text = "";
            academicCommentsTxt.Text = "";
            signatureTxt.Text = "";
            nameOfFaculty2Txt.Text = "";
            date2Txt.Text = "";

            //second tab
            studentName2Txt.Text = "";
            checkBoxYes1.Checked = false;
            checkBoxNo1.Checked = false;
            email2Txt.Text = "";
            studentSigTxt.Text = "";
            date3Txt.Text = "";
            nameOfFaculty3Txt.Text = "";
            nameOfFaculty4Txt.Text = "";
            date4Txt.Text = "";

            //third tab
            checkBoxYes2.Checked = false;
            checkBoxNo2.Checked = false;
            ifNoCommentsTxt.Text = "";
            departmentChairTxt.Text = "";
            departmentChair2Txt.Text = "";
            checkBoxYes3.Checked = false;
            checkBoxNo3.Checked = false;
            ifNoComments2Txt.Text = "";
            nameOfDeanTxt.Text = "";
            nameOfDean2Txt.Text = "";

            //fourth and fith tab
            fComments.Text = "";
            sComments.Text = "";
        }

        //update record button 
        private void button3_Click(object sender, EventArgs e)
        {
            if (!userRole.Equals("student"))
            {
                try
                {
                    if (dataGridView1.CurrentRow == null)
                    {
                        MessageBox.Show("Please select a record to update.");
                        return;
                    }

                    int rowIndex = dataGridView1.CurrentRow.Index;

                    if (rowIndex < 0 || rowIndex >= records.Count)
                    {
                        MessageBox.Show("Invalid record selected.");
                        return;
                    }

                    var selectedrecord = records[rowIndex];
                    string recordID = selectedrecord["recordID"];

                    //read all values from form 
                    string studentName = studentNameTxt.Text.Trim();
                    string studentNumber = studentNumberTxt.Text.Trim();
                    string studentEmail = studentEmailTxt.Text.Trim();
                    string facultyName = facultyNameTxt.Text.Trim();
                    string date = dateTxt.Text.Trim();
                    string courseNameNum = courseNameNumTxt.Text.Trim();
                    string courseName = "";
                    string courseNum = "";
                    if (courseNameNum.Contains("-"))
                    {
                        var seperate = courseNameNum.Split('-');
                        courseName = seperate[0].Trim();
                        courseNum = seperate[1].Trim();
                    }
                    string assignment = assignmentNumTxt.Text.Trim();
                    string department = departmentTxt.Text.Trim();
                    string term = termTxt.Text.Trim();
                    string policy = academicCommentsTxt.Text.Trim();
                    string facultySignature = signatureTxt.Text.Trim();
                    string check1 = getYesNo(checkBoxYes1, checkBoxNo1);
                    string check2 = getYesNo(checkBoxYes2, checkBoxNo2);
                    string check3 = getYesNo(checkBoxYes3, checkBoxNo3);
                    string ifNoComments = ifNoCommentsTxt.Text.Trim();
                    string ifNoComments2 = ifNoComments2Txt.Text.Trim();
                    string comments = ifNoCommentsTxt.Text.Trim();
                    string chair = departmentChair2Txt.Text.Trim();
                    string dean = nameOfDean2Txt.Text.Trim();
                    string facultyComments = fComments.Text.Trim();
                    string studentComments = sComments.Text.Trim();

                    //updated record line
                    string updatedRecordLine = $"recordID, {recordID}|Full Student Name, {studentName}|Student Number, {studentNumber}|Student Email, {studentEmail}|Faculty Member Name, {facultyName}|Date(yyyy-mm-dd), {date}|Course Name, {courseName}|Course Number, {courseNum}|Assignment Number or Exam, {assignment}|Department, {department}|Term or Semester, {term}|Description of academic policy, {policy}|Signature of Faculty Member, {facultySignature}|check1, {check1}|check2, {check2}|check3, {check3}|ifNoComments, {ifNoComments}|ifNoComments2, {ifNoComments2}|Comments, {comments}|Name of Department Chair, {chair}|Name of Dean, {dean}|Faculty Member Comments, {facultyComments}|Student Comments, {studentComments}";

                    ProcessStartInfo psi = new ProcessStartInfo();
                    psi.FileName = "python";
                    psi.Arguments = $"projectpart1.py update {recordID} \"{updatedRecordLine}\"";//call Python update_record function 
                    psi.UseShellExecute = false;
                    psi.RedirectStandardOutput = true;
                    psi.RedirectStandardError = true;
                    psi.CreateNoWindow = true;

                    using (Process process = Process.Start(psi))
                    {
                        string output = process.StandardOutput.ReadToEnd();
                        string error = process.StandardError.ReadToEnd();
                        process.WaitForExit();

                        if (!string.IsNullOrEmpty(error))
                        {
                            MessageBox.Show("Python error: " + error);
                            return;
                        }
                        MessageBox.Show(output);
                    }
                    records = getRecordsFromPython();//re-get the records 
                    loadRecordsToGrid(); //reload DataGridView
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error updating record: " + ex.Message);
                }
            }
        }
    }
}

