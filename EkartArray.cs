using System;
class EkartArray
{
	static void Main()
	{
	string [] prdnames = new string[5];
	int[] prices = new int[5];
	for(int index=0; index<prdnames.Length; index++)
	{
		
	Console.Write("Enter the name of product -"  +( index + 1)+":");
	prdnames[index]= Console.ReadLine();
	
	Console.Write("Enter the cost of " + prdnames[index]+ ":");
	prices[index] = Int32.Parse(Console.ReadLine());
	
	
	
	
	}
	Console.WriteLine("\n\n ALL product details are taken successfully \n\n ");
	Console.WriteLine(" Product Name \t\t\t  Product Price");
	Console.WriteLine("------------------------------");
	 
	 for(int index=0;index<prdnames.Length; index++)
       {
			Console.WriteLine(prdnames[index] + "\t\t\t" + prices[index]);
		
	   
	   }	
	   Console.WriteLine("============================");
	
	}


}