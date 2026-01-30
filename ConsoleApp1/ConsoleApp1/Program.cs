// See https://aka.ms/new-console-template for more information


using System;

class ConsoleApp1
{
    static void Main(string[] args)
    {

        //1
        /*
        int [,] arr1 = new int[3,3];
        
        for (int row=0;row< arr1.GetLength(0); row++) {

            for (int col = 0; col < arr1.GetLength(1);col++) {
                Console.WriteLine("enter value for row{0} ,column{1}",row,col);
                String? value = Console.ReadLine();
                int val = Convert.ToInt32(value);
                arr1[row,col] = val;


            }//for col

        }//for row

        //print
        Console.WriteLine("_______");
        for (int row = 0; row < arr1.GetLength(0); row++)
        {

            for (int col = 0; col < arr1.GetLength(1); col++)
            {
                Console.Write($"{arr1[row, col]}" +"|");
                


            }//for col

            Console.WriteLine();
            Console.WriteLine("_______");
        }//for row
        
         */

        ////////////////////////////////////////////////////////

        //2

        /*

        int[,] arr2 = new int[4, 4];

        for (int row = 0; row < arr2.GetLength(0); row++) {

            for (int col = 0; col < arr2.GetLength(1); col++)
            {
                arr2[row, col] = col;
            }//col loop

        }//row loop

       
        for (int row = 0; row < arr2.GetLength(0); row++)
        {
            int row_sum = 0;
          

            for (int col = 0; col < arr2.GetLength(1); col++)
            {
                row_sum += arr2[row,col];
            }//col loop
            Console.WriteLine("row number{0}:sum={1}",row,row_sum);
        }//row loop


        for (int col = 0; col < arr2.GetLength(1); col++)
        {
            int col_sum = 0;


            for (int row = 0; row < arr2.GetLength(0); row++)
            {
                col_sum += arr2[row, col];
            }//row loop
         Console.WriteLine("col number{0}:sum={1}",col , col_sum);
        }//col loop

        ///////////////////////////////////////////////////////
        */

        //3

        /*
        int[,] arr2 = new int[5,5];
        Random random = new Random();

        for (int row = 0; row < arr2.GetLength(0); row++)
        {

            for (int col = 0; col < arr2.GetLength(1); col++)
            {
                arr2[row, col] = random.Next(1,51);
            }//col loop

        }//row loop



        for (int row = 0; row < arr2.GetLength(0); row++)
        {
            int row_lg = 0;


            for (int col = 0; col < arr2.GetLength(1); col++)
            {
                if (arr2[row, col] > row_lg) { row_lg = arr2[row, col]; }
            }//col loop
            Console.WriteLine("row number{0}:large value={1}", row, row_lg);
        }//row loop


        for (int col = 0; col < arr2.GetLength(1); col++)
        {
            int col_sm = 100;


            for (int row = 0; row < arr2.GetLength(0); row++)
            {
                if (arr2[row, col] <= col_sm) { col_sm = arr2[row, col]; } 
            }//row loop
            Console.WriteLine("col number{0}:smallest value={1}", col, col_sm);
        }//col loop

        ///////////////////////////////////////////////////////
      */


        /*
        //4
        Random random = new Random();
        int[][] arr2 =new int[3][];
        int i = 3;
        for (int row = 0; row < arr2.Length; row++)
        {
            
            arr2[row]=new int [i];
            for (int col = 0; col < i; col++)
            {
                Console.WriteLine("enter value for row{0} ,column{1}", row, col);
                String? value = Console.ReadLine();
                int val = Convert.ToInt32(value);
                arr2[row][col]=val;
            }//col loop
            i += 1;
        }//row loop

        for (int row = 0; row < arr2.Length; row++)
        {

            for (int col = 0; col < arr2[0].Length; col++)
            {
                Console.Write($"{arr2[row][col]}" + "|");



            }//for col

            Console.WriteLine();
            Console.WriteLine("_______");
        }//for row

        */


        /*
        //5
        Console.WriteLine("enter the row length of array");
        String input = Console.ReadLine();
        int num = Convert.ToInt32(input);

        int[][] arr2 = new int[num][];
        int i = 3;
        for (int row = 0; row < arr2.Length; row++)
        {

            arr2[row] = new int[i];
            for (int col = 0; col < i; col++)
            {
                Console.WriteLine("enter value for row{0} ,column{1}", row, col);
                String? value = Console.ReadLine();
                int val = Convert.ToInt32(value);
                arr2[row][col] = val;
            }//col loop
            i += 1;
        }//row loop

        for (int row = 0; row < arr2.Length; row++)
        {

            for (int col = 0; col < arr2[0].Length; col++)
            {
                Console.Write($"{arr2[row][col]}" + "|");



            }//for col

            Console.WriteLine();
            Console.WriteLine("_______");
        }//for row
        */

        //6

      
        Random random = new Random();

        int[][] arr2 = new int[5][];
        
        for (int row = 0; row < arr2.Length; row++)
        {
            int i = (row+1)*2;
            arr2[row] = new int[i];
            for (int col = 0; col < i; col++)
            {
                arr2[row][col] =random.Next(1,101) ;
            }//col loop
         
        }//row loop


        //print

        for (int row = 0; row < arr2.Length; row++)
        {
            int sum = 0;
            for (int col = 0; col < arr2[row].Length; col++)
            {
                sum+=arr2[row][col];



            }//for col

            Console.WriteLine("row{0}sum={1}",row,sum);
            
        }//for row




    }

}
