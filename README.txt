--- Bowling Project: SSW Final ---

--- Members ---
- Jayden O'Neil
- Abdin Ali
- Tyler Law

--- Project Details ---

Our project, Bowlrara, is a bowling administration app that allows users to perform a number of CRUD operations to manage bowling teams and players enrolled in a bowling tournament. Users may view and edit information such
as the number of teams enrolled in the tournament, the names and information of players, 
and the payment status of individual teams. 

As an non-admin, a user may view the status of all currently paid teams and add new, unpaid teams
to the database.

As an Admin, a user may add, edit and delete paid and unpaid teams, as well as edit the information of individual players, update the payment status of a team and view information summaries for all teams, either
as an aggregate or by league.

- IMPORTANT INFORMATION - 

(Running the program)
	Open the program folder in VS Code. Then, in a terminal window, type: dotnet watch
	
	This will run the program and automatically open a browser window.

(Regenerating the Database)
	1. Open DB Browser.
	2. Select Open Database, then select AppData/bowling.db from the project folder.
	3. Select the Execute SQL tab, then open DatabaseScripts/rebuildProjectDatabase.sql.
	4. Execute the script.

(Login Information)
	There is one admin account located in the database. Use these credentials to log in:
		USERNAME: smonk
		PASSWORD: tempPass

	(We had meant to replace the password at some point, but oh well.)

--- Features ---

- NON-ADMIN -
Users who are not logged in are considered to be non-admins.

Non-admin users have access to a small number of functions in the app.

(Add Unpaid Team) 
	Non-admin users may add a new, unpaid team to the database with four players.

(View Paid Teams)
	Non-admin users may view a list of all paid teams, as well as view information about a team's members.

- ADMIN - 
An admin is a user who is logged into the app.

(View All Teams)
	Admins may view all teams logged to the database, regardless of their payment status.
	Non-admins may only view paid teams.
	Admins may also filter teams by things like division and payment status, giving
	them more granular control.

(Add Team)
	Like non-admin users, admins may add new, unpaid teams of 4 players to the database.

(Edit Team Details)
	Admins may edit various team details, such as a team's name, division and payment status. In addition,
	admins may add or remove players from teams as they see fit. Please note that a team must
	have 4 players in order to be registered for the tournament.

(Edit Player Details)
	Admins may edit information about individual players, such as their names, addresses, email addresses
	and phone numbers. Players may also be added or removed from teams.

(View Team Summaries)
	Admins may view tournament-wide summaries on all teams in the database. This allows them easy access
	to information such as:
		- The number of paid and unpaid teams
		- The total number of players enrolled in the tournament
		- The remaining space available for more teams
		- The total registration fees collected