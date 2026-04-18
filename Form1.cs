using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sajonia_IT202WM_Midterm_Assignment1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void computebtn_Click(object sender, EventArgs e)
        {
            //prelim class performance
            double prlmass1Score = double.Parse(prelimassign1score.Text);
            double prlmass1Total = double.Parse(prelimassign1items.Text);
            double prlmass2Score = double.Parse(prelimassign2score.Text);
            double prlmass2Total = double.Parse(prelimassign2items.Text);
            double prlmseat1Score = double.Parse(prelimseatwork1score.Text);
            double prlmseat1Total = double.Parse(prelimseatwork1items.Text);
            double prlmseat2Score = double.Parse(prelimseatwork2score.Text);
            double prlmseat2Total = double.Parse(prelimseatwork2items.Text);
            double prlmrecit1Score = double.Parse(prelimrecitation1score.Text);
            double prlmrecit1Total = double.Parse(prelimrecitation1items.Text);
            double prlmrecit2Score = double.Parse(prelimrecitation2score.Text);
            double prlmrecit2Total = double.Parse(prelimrecitation2items.Text);
            //prelim lab activities
            double prlmlab1Score = double.Parse(prelimlab1score.Text);
            double prlmlab1Total = double.Parse(prelimlab1items.Text);
            double prlmlab2Score = double.Parse(prelimlab2score.Text);
            double prlmlab2Total = double.Parse(prelimlab2items.Text);
            double prlmlab3Score = double.Parse(prelimlab3score.Text);
            double prlmlab3Total = double.Parse(prelimlab3items.Text);
            double prlmlab4Score = double.Parse(prelimlab4score.Text);
            double prlmlab4Total = double.Parse(prelimlab4items.Text);
            //prelim quizzes
            double prlmquiz1Score = double.Parse(prelimquiz1score.Text);
            double prlmquiz1Total = double.Parse(prelimquiz1items.Text);
            double prlmquiz2Score = double.Parse(prelimquiz2score.Text);
            double prlmquiz2Total = double.Parse(prelimquiz2items.Text);
            double prlmquiz3Score = double.Parse(prelimquiz3score.Text);
            double prlmquiz3Total = double.Parse(prelimquiz3items.Text);
            //prelim labexam
            double prlmlabexam1Score = double.Parse(prelimlabexam1score.Text);
            double prlmlabexam1Total = double.Parse(prelimlabexam1items.Text);
            double prlmlabexam2Score = double.Parse(prelimlabexam2score.Text);
            double prlmlabexam2Total = double.Parse(prelimlabexam2items.Text);
            //prelim writtenexam
            double prlmwrittenScore = double.Parse(prelimwrittenexamscore.Text);
            double prlmwrittenTotal = double.Parse(prelimwrittenexamitems.Text);

            //midterm class performance
            double mdtrmss1Score = double.Parse(midtermassign1score.Text);
            double mdtrmass1Total = double.Parse(midtermassign1items.Text);
            double mdtrmass2Score = double.Parse(midtermassign2score.Text);
            double mdtrmass2Total = double.Parse(midtermassign2items.Text);
            double mdtrmseat1Score = double.Parse(midtermseatwork1score.Text);
            double mdtrmseat1Total = double.Parse(midtermseatwork1items.Text);
            double mdtrmseat2Score = double.Parse(midtermseatwork2score.Text);
            double mdtrmseat2Total = double.Parse(midtermseatwork2items.Text);
            double mdtrmrecit1Score = double.Parse(midtermrecitation1score.Text);
            double mdtrmrecit1Total = double.Parse(midtermrecitation1items.Text);
            double mdtrmrecit2Score = double.Parse(midtermrecitation2score.Text);
            double mdtrmrecit2Total = double.Parse(midtermrecitation2items.Text);
            //midterm lab activities
            double mdtrmlab1Score = double.Parse(midtermlab1score.Text);
            double mdtrmlab1Total = double.Parse(midtermlab1items.Text);
            double mdtrmlab2Score = double.Parse(midtermlab2score.Text);
            double mdtrmlab2Total = double.Parse(midtermlab2items.Text);
            double mdtrmlab3Score = double.Parse(midtermlab3score.Text);
            double mdtrmlab3Total = double.Parse(midtermlab3items.Text);
            double mdtrmlab4Score = double.Parse(midtermlab4score.Text);
            double mdtrmlab4Total = double.Parse(midtermlab4items.Text);
            //midterm quizzes
            double mdtrmquiz1Score = double.Parse(midtermquiz1score.Text);
            double mdtrmquiz1Total = double.Parse(midtermquiz1items.Text);
            double mdtrmuiz2Score = double.Parse(midtermquiz2score.Text);
            double mdtrmquiz2Total = double.Parse(midtermquiz2items.Text);
            double mdtrmquiz3Score = double.Parse(midtermquiz3score.Text);
            double mdtrmquiz3Total = double.Parse(midtermquiz3items.Text);
            //midterm labexam
            double mdtrmlabexam1Score = double.Parse(midtermlabexam1score.Text);
            double mdtrmlabexam1Total = double.Parse(midtermlabexam1items.Text);
            double mdtrmlabexam2Score = double.Parse(midtermlabexam2score.Text);
            double mdtrmlabexam2Total = double.Parse(midtermlabexam2items.Text);
            //midterm writtenexam
            double mdtrmwrittenScore = double.Parse(midtermwrittenexamscore.Text);
            double mdtrmwrittenTotal = double.Parse(midtermwrittenexamitems.Text);

            //finals class performance
            double fnlsass1Score = double.Parse(finalsassign1score.Text);
            double fnlsass1Total = double.Parse(finalsassign1items.Text);
            double fnlsass2Score = double.Parse(finalsassign2score.Text);
            double fnlsass2Total = double.Parse(finalsassign2items.Text);
            double fnlsseat1Score = double.Parse(finalsseatwork1score.Text);
            double fnlsseat1Total = double.Parse(finalsseatwork1items.Text);
            double fnlsseat2Score = double.Parse(finalsseatwork2score.Text);
            double fnlsseat2Total = double.Parse(finalsseatwork2items.Text);
            double fnlsrecit1Score = double.Parse(finalsrecitation1score.Text);
            double fnlsrecit1Total = double.Parse(finalsrecitation1items.Text);
            double fnlsrecit2Score = double.Parse(finalsrecitation2score.Text);
            double fnlsrecit2Total = double.Parse(finalsrecitation2items.Text);
            //finals lab activities
            double fnlslab1Score = double.Parse(finalslab1score.Text);
            double fnlslab1Total = double.Parse(finalslab1items.Text);
            double fnlslab2Score = double.Parse(finalslab2score.Text);
            double fnlslab2Total = double.Parse(finalslab2items.Text);
            double fnlslab3Score = double.Parse(finalslab3score.Text);
            double fnlslab3Total = double.Parse(finalslab3items.Text);
            double fnlslab4Score = double.Parse(finalslab4score.Text);
            double fnlslab4Total = double.Parse(finalslab4items.Text);
            //finals quizzes
            double fnlsquiz1Score = double.Parse(finalsquiz1score.Text);
            double fnlsquiz1Total = double.Parse(finalsquiz1items.Text);
            double fnlsquiz2Score = double.Parse(finalsquiz2score.Text);
            double fnlsquiz2Total = double.Parse(finalsquiz2items.Text);
            double fnlsquiz3Score = double.Parse(finalsquiz3score.Text);
            double fnlsquiz3Total = double.Parse(finalsquiz3items.Text);
            //finals project
            double fnlspresentationScore = double.Parse(finalspresentationscore.Text);
            double fnlspresentationTotal = double.Parse(finalspresentationitems.Text);
            double fnlsmanuscriptScore = double.Parse(finalsmanuscriptscore.Text);
            double fnlsmanuscriptTotal = double.Parse(finalsmanuscriptitems.Text);
            //finals writtenexam
            double fnlswrittenScore = double.Parse(finalswrittenexamscore.Text);
            double fnlswrittenTotal = double.Parse(finalswrittenexamitems.Text);


            double prlmass1Percentage = GetValue(prelimassign1percentage.Text);
            double prlmass2Percentage = GetValue(prelimassign2percentage.Text);
            double prlmseat1Percentage = GetValue(prelimseatwork1percentage.Text);
            double prlmseat2Percentage = GetValue(prelimseatwork2percentage.Text);
            double prlmrecit1Percentage = GetValue(prelimrecitation1percentage.Text);
            double prlmrecit2Percentage = GetValue(prelimrecitation2percentage.Text);


            double prlmlab1Percentage = GetValue(prelimlab1percentage.Text);
            double prlmlab2Percentage = GetValue(prelimlab2percentage.Text);
            double prlmlab3Percentage = GetValue(prelimlab3percentage.Text);
            double prlmlab4Percentage = GetValue(prelimlab4percentage.Text);


            double prlmquiz1Percentage = GetValue(prelimquiz1percentage.Text);
            double prlmquiz2Percentage = GetValue(prelimquiz2percentage.Text);
            double prlmquiz3Percentage = GetValue(prelimquiz3percentage.Text);


            double prlmlabexam1Percentage = GetValue(prelimlabexam1percentage.Text);
            double prlmlabexam2Percentage = GetValue(prelimlabexam2percentage.Text);
            double prlmwrittenPercentage = GetValue(prelimwrittenexampercentage.Text);


            double mdtrmass1Percentage = GetValue(midtermassign1percentage.Text);
            double mdtrmass2Percentage = GetValue(midtermassign2percentage.Text);
            double mdtrmseat1Percentage = GetValue(midtermseatwork1percentage.Text);
            double mdtrmseat2Percentage = GetValue(midtermseatwork2percentage.Text);
            double mdtrmrecit1Percentage = GetValue(midtermrecitation1percentage.Text);
            double mdtrmrecit2Percentage = GetValue(midtermrecitation2percentage.Text);


            double mdtrmlab1Percentage = GetValue(midtermlab1percentage.Text);
            double mdtrmlab2Percentage = GetValue(midtermlab2percentage.Text);
            double mdtrmlab3Percentage = GetValue(midtermlab3percentage.Text);
            double mdtrmlab4Percentage = GetValue(midtermlab4percentage.Text);


            double mdtrmquiz1Percentage = GetValue(midtermquiz1percentage.Text);
            double mdtrmquiz2Percentage = GetValue(midtermquiz2percentage.Text);
            double mdtrmquiz3Percentage = GetValue(midtermquiz3percentage.Text);


            double mdtrmlabexam1Percentage = GetValue(midtermlabexam1percentage.Text);
            double mdtrmlabexam2Percentage = GetValue(midtermlabexam2percentage.Text);
            double mdtrmwrittenPercentage = GetValue(midtermwrittenexampercentage.Text);


            double fnlsass1Percentage = GetValue(finalsassign1percentage.Text);
            double fnlsass2Percentage = GetValue(finalsassign2percentage.Text);
            double fnlsseat1Percentage = GetValue(finalsseatwork1percentage.Text);
            double fnlsseat2Percentage = GetValue(finalsseatwork2percentage.Text);
            double fnlsrecit1Percentage = GetValue(finalsrecitation1percentage.Text);
            double fnlsrecit2Percentage = GetValue(finalsrecitation2percentage.Text);


            double fnlslab1Percentage = GetValue(finalslab1percentage.Text);
            double fnlslab2Percentage = GetValue(finalslab2percentage.Text);
            double fnlslab3Percentage = GetValue(finalslab3percentage.Text);
            double fnlslab4Percentage = GetValue(finalslab4percentage.Text);


            double fnlsquiz1Percentage = GetValue(finalsquiz1percentage.Text);
            double fnlsquiz2Percentage = GetValue(finalsquiz2percentage.Text);
            double fnlsquiz3Percentage = GetValue(finalsquiz3percentage.Text);


            double fnlspresentationPercentage = GetValue(finalspresentationpercentage.Text);
            double fnlsmanuscriptPercentage = GetValue(finalsmanuscriptpercentage.Text);
            double fnlswrittenPercentage = GetValue(finalswrittenexampercentage.Text);


            double prlmclassperformancetotalPercentage = GetValue(prelimclassperformancetotalpercentage.Text);
            double prlmlabexercisetotalPErcentage = GetValue(prelimlabexercisetotalpercentage.Text);
            double prlmquizzestotalPercentage = GetValue(prelimquizzestotalpercentage.Text);
            double prlmlabexamtotalPercentage = GetValue(prelimlabexamtotalpercentage.Text);
            double prlmwrittenexamPercentage = GetValue(prelimwrittenexamtotalpercentage.Text);

            double mdtrmclassperformancetotalPercentage = GetValue(midtermclassperformancetotalpercentage.Text);
            double mdtrmlabexercisetotalPercentage = GetValue(midtermlabexercisetotalpercentage.Text);
            double mdtrmquizzestotalPercentage = GetValue(midtermquizzestotalpercentage.Text);
            double mdtrmlabexamtotalPercentage = GetValue(midtermlabexamtotalpercentage.Text);
            double mdtrmwrittenexamPercentage = GetValue(midtermwrittenexamtotalpercentage.Text);

            double fnlsclassperformancetotalPercentage = GetValue(finalsclassperformancetotalpercentage.Text);
            double fnlslabexercisetotalPercentage = GetValue(finalslabexercisetotalpercentage.Text);
            double fnlsquizzestotalPercentage = GetValue(finalsquizzestotalpercentage.Text);
            double fnlsprojecttotalPercentage = GetValue(finalsprojecttotalpercentage.Text);
            double fnlswrittenexamPercentage = GetValue(finalswrittenexamtotalpercentage.Text);

            try
            {
                prlmass1Percentage = (prlmass1Score / prlmass1Total) * 60 + 40;
                prelimassign1percentage.Text = prlmass1Percentage.ToString("F2");

                prlmass2Percentage = (prlmass2Score / prlmass2Total) * 60 + 40;
                prelimassign2percentage.Text = prlmass2Percentage.ToString("F2");

                prlmseat1Percentage = (prlmseat1Score / prlmseat1Total) * 60 + 40;
                prelimseatwork1percentage.Text = prlmseat1Percentage.ToString("F2");

                prlmseat2Percentage = (prlmseat2Score / prlmseat2Total) * 60 + 40;
                prelimseatwork2percentage.Text = prlmseat2Percentage.ToString("F2");

                prlmrecit1Percentage = (prlmrecit1Score / prlmrecit1Total) * 60 + 40;
                prelimrecitation1percentage.Text = prlmrecit1Percentage.ToString("F2");

                prlmrecit2Percentage = (prlmrecit2Score / prlmrecit2Total) * 60 + 40;
                prelimrecitation2percentage.Text = prlmrecit2Percentage.ToString("F2");

                prlmlab1Percentage = (prlmlab1Score / prlmlab1Total) * 60 + 40;
                prelimlab1percentage.Text = prlmlab1Percentage.ToString("F2");

                prlmlab2Percentage = (prlmlab2Score / prlmlab2Total) * 60 + 40;
                prelimlab2percentage.Text = prlmlab2Percentage.ToString("F2");

                prlmlab3Percentage = (prlmlab3Score / prlmlab3Total) * 60 + 40;
                prelimlab3percentage.Text = prlmlab3Percentage.ToString("F2");

                prlmlab4Percentage = (prlmlab4Score / prlmlab4Total) * 60 + 40;
                prelimlab4percentage.Text = prlmlab4Percentage.ToString("F2");

                prlmquiz1Percentage = (prlmquiz1Score / prlmquiz1Total) * 60 + 40;
                prelimquiz1percentage.Text = prlmquiz1Percentage.ToString("F2");

                prlmquiz2Percentage = (prlmquiz2Score / prlmquiz2Total) * 60 + 40;
                prelimquiz2percentage.Text = prlmquiz2Percentage.ToString("F2");

                prlmquiz3Percentage = (prlmquiz3Score / prlmquiz3Total) * 60 + 40;
                prelimquiz3percentage.Text = prlmquiz3Percentage.ToString("F2");

                prlmlabexam1Percentage = (prlmlabexam1Score / prlmlabexam1Total) * 60 + 40;
                prelimlabexam1percentage.Text = prlmlabexam1Percentage.ToString("F2");

                prlmlabexam2Percentage = (prlmlabexam2Score / prlmlabexam2Total) * 60 + 40;
                prelimlabexam2percentage.Text = prlmlabexam2Percentage.ToString("F2");

                prlmwrittenPercentage = (prlmwrittenScore / prlmwrittenTotal) * 60 + 40;
                prelimwrittenexampercentage.Text = prlmwrittenPercentage.ToString("F2");


                double prelimCP = (prlmass1Percentage + prlmass2Percentage + prlmseat1Percentage + prlmseat2Percentage + prlmrecit1Percentage + prlmrecit2Percentage) / 6;
                prelimclassperformancetotalpercentage.Text = prelimCP.ToString("F2");

                double prelimLab = (prlmlab1Percentage + prlmlab2Percentage + prlmlab3Percentage + prlmlab4Percentage) / 4;
                prelimlabexercisetotalpercentage.Text = prelimLab.ToString("F2");

                double prelimQuizzes = (prlmquiz1Percentage + prlmquiz2Percentage + prlmquiz3Percentage) / 3;
                prelimquizzestotalpercentage.Text = prelimQuizzes.ToString("F2");

                double prelimLabExam = (prlmlabexam1Percentage + prlmlabexam2Percentage) / 2;
                prelimlabexamtotalpercentage.Text = prelimLabExam.ToString("F2");

                prelimwrittenexamtotalpercentage.Text = prlmwrittenPercentage.ToString("F2");

                double prelimGrade = (prelimCP * 0.10) + (prelimLab * 0.10) + (prelimQuizzes * 0.20) + (prelimLabExam * 0.20) + (prlmwrittenPercentage * 0.40);
                prelimtotalgrade.Text = prelimGrade.ToString("F2");


                mdtrmass1Percentage = (mdtrmss1Score / mdtrmass1Total) * 60 + 40;
                midtermassign1percentage.Text = mdtrmass1Percentage.ToString("F2");

                mdtrmass2Percentage = (mdtrmass2Score / mdtrmass2Total) * 60 + 40;
                midtermassign2percentage.Text = mdtrmass2Percentage.ToString("F2");

                mdtrmseat1Percentage = (mdtrmseat1Score / mdtrmseat1Total) * 60 + 40;
                midtermseatwork1percentage.Text = mdtrmseat1Percentage.ToString("F2");

                mdtrmseat2Percentage = (mdtrmseat2Score / mdtrmseat2Total) * 60 + 40;
                midtermseatwork2percentage.Text = mdtrmseat2Percentage.ToString("F2");

                mdtrmrecit1Percentage = (mdtrmrecit1Score / mdtrmrecit1Total) * 60 + 40;
                midtermrecitation1percentage.Text = mdtrmrecit1Percentage.ToString("F2");

                mdtrmrecit2Percentage = (mdtrmrecit2Score / mdtrmrecit2Total) * 60 + 40;
                midtermrecitation2percentage.Text = mdtrmrecit2Percentage.ToString("F2");

                mdtrmlab1Percentage = (mdtrmlab1Score / mdtrmlab1Total) * 60 + 40;
                midtermlab1percentage.Text = mdtrmlab1Percentage.ToString("F2");

                mdtrmlab2Percentage = (mdtrmlab2Score / mdtrmlab2Total) * 60 + 40;
                midtermlab2percentage.Text = mdtrmlab2Percentage.ToString("F2");

                mdtrmlab3Percentage = (mdtrmlab3Score / mdtrmlab3Total) * 60 + 40;
                midtermlab3percentage.Text = mdtrmlab3Percentage.ToString("F2");

                mdtrmlab4Percentage = (mdtrmlab4Score / mdtrmlab4Total) * 60 + 40;
                midtermlab4percentage.Text = mdtrmlab4Percentage.ToString("F2");

                mdtrmquiz1Percentage = (mdtrmquiz1Score / mdtrmquiz1Total) * 60 + 40;
                midtermquiz1percentage.Text = mdtrmquiz1Percentage.ToString("F2");

                mdtrmquiz2Percentage = (mdtrmuiz2Score / mdtrmquiz2Total) * 60 + 40;
                midtermquiz2percentage.Text = mdtrmquiz2Percentage.ToString("F2");

                mdtrmquiz3Percentage = (mdtrmquiz3Score / mdtrmquiz3Total) * 60 + 40;
                midtermquiz3percentage.Text = mdtrmquiz3Percentage.ToString("F2");

                mdtrmlabexam1Percentage = (mdtrmlabexam1Score / mdtrmlabexam1Total) * 60 + 40;
                midtermlabexam1percentage.Text = mdtrmlabexam1Percentage.ToString("F2");

                mdtrmlabexam2Percentage = (mdtrmlabexam2Score / mdtrmlabexam2Total) * 60 + 40;
                midtermlabexam2percentage.Text = mdtrmlabexam2Percentage.ToString("F2");

                mdtrmwrittenPercentage = (mdtrmwrittenScore / mdtrmwrittenTotal) * 60 + 40;
                midtermwrittenexampercentage.Text = mdtrmwrittenPercentage.ToString("F2");

                double midtermCP = (mdtrmass1Percentage + mdtrmass2Percentage + mdtrmseat1Percentage + mdtrmseat2Percentage + mdtrmrecit1Percentage + mdtrmrecit2Percentage) / 6;
                midtermclassperformancetotalpercentage.Text = midtermCP.ToString("F2");

                double midtermLab = (mdtrmlab1Percentage + mdtrmlab2Percentage + mdtrmlab3Percentage + mdtrmlab4Percentage) / 4;
                midtermlabexercisetotalpercentage.Text = midtermLab.ToString("F2");

                double midtermQuizzes = (mdtrmquiz1Percentage + mdtrmquiz2Percentage + mdtrmquiz3Percentage) / 3;
                midtermquizzestotalpercentage.Text = midtermQuizzes.ToString("F2");

                double midtermLabExam = (mdtrmlabexam1Percentage + mdtrmlabexam2Percentage) / 2;
                midtermlabexamtotalpercentage.Text = midtermLabExam.ToString("F2");

                midtermwrittenexamtotalpercentage.Text = mdtrmwrittenPercentage.ToString("F2");

                double midtermGrade = (midtermCP * 0.10) + (midtermLab * 0.10) + (midtermQuizzes * 0.20) + (midtermLabExam * 0.20) + (mdtrmwrittenPercentage * 0.40);
                midtermtotalgrade.Text = midtermGrade.ToString("F2");


                fnlsass1Percentage = (fnlsass1Score / fnlsass1Total) * 60 + 40;
                finalsassign1percentage.Text = fnlsass1Percentage.ToString("F2");

                fnlsass2Percentage = (fnlsass2Score / fnlsass2Total) * 60 + 40;
                finalsassign2percentage.Text = fnlsass2Percentage.ToString("F2");

                fnlsseat1Percentage = (fnlsseat1Score / fnlsseat1Total) * 60 + 40;
                finalsseatwork1percentage.Text = fnlsseat1Percentage.ToString("F2");

                fnlsseat2Percentage = (fnlsseat2Score / fnlsseat2Total) * 60 + 40;
                finalsseatwork2percentage.Text = fnlsseat2Percentage.ToString("F2");

                fnlsrecit1Percentage = (fnlsrecit1Score / fnlsrecit1Total) * 60 + 40;
                finalsrecitation1percentage.Text = fnlsrecit1Percentage.ToString("F2");

                fnlsrecit2Percentage = (fnlsrecit2Score / fnlsrecit2Total) * 60 + 40;
                finalsrecitation2percentage.Text = fnlsrecit2Percentage.ToString("F2");

                fnlslab1Percentage = (fnlslab1Score / fnlslab1Total) * 60 + 40;
                finalslab1percentage.Text = fnlslab1Percentage.ToString("F2");

                fnlslab2Percentage = (fnlslab2Score / fnlslab2Total) * 60 + 40;
                finalslab2percentage.Text = fnlslab2Percentage.ToString("F2");

                fnlslab3Percentage = (fnlslab3Score / fnlslab3Total) * 60 + 40;
                finalslab3percentage.Text = fnlslab3Percentage.ToString("F2");

                fnlslab4Percentage = (fnlslab4Score / fnlslab4Total) * 60 + 40;
                finalslab4percentage.Text = fnlslab4Percentage.ToString("F2");

                fnlsquiz1Percentage = (fnlsquiz1Score / fnlsquiz1Total) * 60 + 40;
                finalsquiz1percentage.Text = fnlsquiz1Percentage.ToString("F2");

                fnlsquiz2Percentage = (fnlsquiz2Score / fnlsquiz2Total) * 60 + 40;
                finalsquiz2percentage.Text = fnlsquiz2Percentage.ToString("F2");

                fnlsquiz3Percentage = (fnlsquiz3Score / fnlsquiz3Total) * 60 + 40;
                finalsquiz3percentage.Text = fnlsquiz3Percentage.ToString("F2");

                fnlspresentationPercentage = (fnlspresentationScore / fnlspresentationTotal) * 60 + 40;
                finalspresentationpercentage.Text = fnlspresentationPercentage.ToString("F2");

                fnlsmanuscriptPercentage = (fnlsmanuscriptScore / fnlsmanuscriptTotal) * 60 + 40;
                finalsmanuscriptpercentage.Text = fnlsmanuscriptPercentage.ToString("F2");

                fnlswrittenPercentage = (fnlswrittenScore / fnlswrittenTotal) * 60 + 40;
                finalswrittenexampercentage.Text = fnlswrittenPercentage.ToString("F2");

                double finalsCP = (fnlsass1Percentage + fnlsass2Percentage + fnlsseat1Percentage + fnlsseat2Percentage + fnlsrecit1Percentage + fnlsrecit2Percentage) / 6;
                finalsclassperformancetotalpercentage.Text = finalsCP.ToString("F2");

                double finalsLab = (fnlslab1Percentage + fnlslab2Percentage + fnlslab3Percentage + fnlslab4Percentage) / 4;
                finalslabexercisetotalpercentage.Text = finalsLab.ToString("F2");

                double finalsQuizzes = (fnlsquiz1Percentage + fnlsquiz2Percentage + fnlsquiz3Percentage) / 3;
                finalsquizzestotalpercentage.Text = finalsQuizzes.ToString("F2");

                double finalProject = (fnlspresentationPercentage + fnlsmanuscriptPercentage) / 2;
                finalsprojecttotalpercentage.Text = finalProject.ToString("F2");

                finalswrittenexamtotalpercentage.Text = fnlswrittenPercentage.ToString("F2");

                double finalsGrade = (finalsCP * 0.05) + (finalsLab * 0.10) + (finalsQuizzes * 0.20) + (finalProject * 0.25) + (fnlswrittenPercentage * 0.40);
                finalstotalgrade.Text = finalsGrade.ToString("F2");


                double finalComputedGrade = (prelimGrade * 0.33) + (midtermGrade * 0.33) + (finalsGrade * 0.33);
                finalgrade.Text = finalComputedGrade.ToString("F2");

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void ClearAllTextBoxes(Control container)
        {
            foreach (Control ctrl in container.Controls)
            {
                if (ctrl is TextBox)
                {
                    ((TextBox)ctrl).Clear();
                }

                if (ctrl.HasChildren)
                {
                    ClearAllTextBoxes(ctrl);
                }
            }
        }
        private void clearbtn_Click(object sender, EventArgs e)
        {
            ClearAllTextBoxes(this);

            prelimtotalgrade.Text = "0.00";
            midtermtotalgrade.Text = "0.00";
            finalstotalgrade.Text = "0.00";
            finalgrade.Text = "0.00";
            prelimassign1score.Focus();
        }

        private void exitbtn_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to exit?", "Exit Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)

                Application.Exit();
        }
    }
}
