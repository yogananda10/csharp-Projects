using System;
class Foorlo
{
	public static void Main(string[] args)
	{
		int l = Int32.Parse(args[0]);
		for(int i=1;i<l;i++)          
		
		{
		   for(int j=1;j<i;j++)
		   { 
		   Console.Write("*" +"");
		   }
		   Console.WriteLine();
	    }
	}
}