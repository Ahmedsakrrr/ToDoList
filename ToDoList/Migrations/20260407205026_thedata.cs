using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ToDoList.Migrations
{
    /// <inheritdoc />
    public partial class thedata : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("insert into Exams (Title, Description, DeadLine,[File]) values ('duis', 'Cum sociis natoque penatibus et magnis dis parturient montes, nascetur ridiculus mus. Vivamus vestibulum sagittis sapien.', '1/5/2026', 'TristiqueTortorEu.ppt');insert into Exams (Title, Description, DeadLine,[File]) values ('pellentesque', 'Pellentesque eget nunc. Donec quis orci eget orci vehicula condimentum.', '9/10/2027', 'PretiumNisl.xls');insert into Exams (Title, Description, DeadLine,[File]) values ('est', 'Nulla tellus. In sagittis dui vel nisl.', '4/15/2026', 'NonSodales.jpeg');insert into Exams (Title, Description, DeadLine,[File]) values ('ut odio', 'Phasellus id sapien in sapien iaculis congue.', '10/16/2026', 'UtSuscipit.avi');insert into Exams (Title, Description, DeadLine,[File]) values ('habitasse platea', 'Morbi a ipsum. Integer a nibh.', '12/16/2027', 'UltriciesEuNibh.mp3');insert into Exams (Title, Description, DeadLine,[File]) values ('id ornare', 'In quis justo.', '1/28/2025', 'PedeJusto.mp3');insert into Exams (Title, Description, DeadLine,[File]) values ('velit', 'Etiam faucibus cursus urna. Ut tellus.', '11/17/2026', 'IdLobortisConvallis.ppt');insert into Exams (Title, Description, DeadLine,[File]) values ('aliquam', 'Suspendisse potenti. Nullam porttitor lacus at turpis.', '5/27/2027', 'ImperdietNullam.txt');insert into Exams (Title, Description, DeadLine,[File]) values ('in', 'In hac habitasse platea dictumst. Etiam faucibus cursus urna.', '1/19/2027', 'LaciniaSapienQuis.xls');insert into Exams (Title, Description, DeadLine,[File]) values ('est', 'Aliquam augue quam, sollicitudin vitae, consectetuer eget, rutrum at, lorem. Integer tincidunt ante vel ipsum.', '2/5/2025', 'DuiVel.avi');insert into Exams (Title, Description, DeadLine,[File]) values ('ultrices enim', 'Quisque porta volutpat erat.', '3/5/2027', 'LuctusEt.doc');insert into Exams (Title, Description, DeadLine,[File]) values ('at velit', 'Suspendisse potenti. Cras in purus eu magna vulputate luctus.', '2/10/2026', 'Morbi.avi');insert into Exams (Title, Description, DeadLine,[File]) values ('leo pellentesque', 'Sed accumsan felis.', '6/25/2025', 'DisParturientMontes.tiff');insert into Exams (Title, Description, DeadLine,[File]) values ('at', 'Mauris lacinia sapien quis libero.', '3/9/2025', 'UtDolorMorbi.avi');insert into Exams (Title, Description, DeadLine,[File]) values ('sed', 'Mauris sit amet eros. Suspendisse accumsan tortor quis turpis.', '12/22/2025', 'ProinAtTurpis.xls');insert into Exams (Title, Description, DeadLine,[File]) values ('diam in', 'Vivamus vestibulum sagittis sapien.', '6/26/2025', 'VestibulumSedMagna.avi');insert into Exams (Title, Description, DeadLine,[File]) values ('morbi', 'Etiam faucibus cursus urna.', '11/15/2027', 'PosuereMetus.jpeg');insert into Exams (Title, Description, DeadLine,[File]) values ('ac neque', 'Donec ut dolor. Morbi vel lectus in quam fringilla rhoncus.', '7/1/2026', 'NuncRhoncusDui.xls');insert into Exams (Title, Description, DeadLine,[File]) values ('nulla sed', 'Donec semper sapien a libero. Nam dui.', '11/29/2027', 'ElementumEuInterdum.tiff');insert into Exams (Title, Description, DeadLine,[File]) values ('nulla tempus', 'Donec quis orci eget orci vehicula condimentum.', '11/11/2025', 'Ligula.txt');");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("delete * from Exams ");
        }
    }
}
