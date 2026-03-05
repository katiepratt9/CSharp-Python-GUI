# CSharp-Python-GUI
A Windows Forms desktop application built in C# that uses a Python backend for data management. Developed as a course project for COMP-2210 (Programming Methods) at Thompson Rivers University collaboratively by Katheryn Pratt and Alika Kaur Sandhu.
The application digitizes an academic case record form into a functional GUI. It supports two user roles(Faculty and Student) with different access levels, full CRUD operations on records, and cross-language communication between C# and Python via subprocess and JSON.

# Features
- Student users can only view their own records; Faculty users have access to all records
- Add, view, update, and delete case records through a tabbed Windows Forms interface
- Each tab corresponds to a page of the original paper form
- The C# frontend calls the Python backend as a subprocess, passing commands and receiving JSON-serialized data
- Records are stored and retrieved from a flat-file text database managed by the Python layer

# Tech Stack
- C# - Windows Forms (.NET Framework), Newtonsoft.Json for JSON deserialization
- Python - File I/O, JSON serialization, command-line argument handling
- Inter-process communication - C# spawns Python as a subprocess and reads stdout

# How It Works
1. User logs in via the C# login form, credentials are validated against `users.txt` 
2. On successful login, the role and username are passed to the main form
3. The main form calls `projectpart1.py list` via subprocess and deserializes the JSON response into a list of record dictionaries
4. The DataGridView populates based on role: students see only their records, faculty see all
5. Add/Update/Delete operations call the corresponding Python functions (`add`, `update`, `delete`) via subprocess

# How To Run
1. Clone the repo
2. Open `AcademicCaseRecordManager.sln` in Visual Studio
3. Ensure Python is installed and accessible via `python` in your PATH
4. In Visual Studio, right click the solution in Solution Explorer and select "Restore NuGet Packages" to install Newtonsoft.Json
5. Build and run the solution in Visual Studio

#Note
- All data in records.txt and users.txt is AI-generated placeholder data.