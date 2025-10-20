using System;
class Prediction
{
	public static void Main(string [] args)
	{  int n = Int32.Parse(args[0]);
		string today = Console.ReadLine();
	   string Rain = "RainFalling";
	   if( today == Rain)
	   {
		   
		   Console.WriteLine("I am going to school");
		 
		   for(int i=1;i<=n;i++)
		   {
			   for(int j=1;j<=i;j++)
			   {
				   Console.Write(j +" ");
			   }
			   
			   Console.WriteLine(" ");
		   }
		   
	   }
	   else
	   {
			Console.WriteLine("I am not going to  School");
		   
	   }
	}
}