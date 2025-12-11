//task1
// void Count(int[] arr , int n)
// {
//     arr = new int[n];
//     int cnt=1;
//     for(int i=0 ; i<n ; i++)
//     {
//         arr[i]=Convert.ToInt32(Console.ReadLine());
//     }
//     for(int i=0 ; i<n-1 ; i++)
//     {
//         if (arr[i] != arr[i + 1])
//         {
//             cnt++;
//         }
//     }
//     System.Console.WriteLine($"Kolichestvo : {cnt}");
// }

// System.Console.WriteLine("Vvedite razmer : ");
// int n=Convert.ToInt32(Console.ReadLine());
// int[] arr=new int[n];
// System.Console.WriteLine("vvedite elementi : ");
// Count(arr , n);



//task2


// void Udalit(int[] arr , int n)
// {
// arr =new int[n];
// System.Console.WriteLine("Vvedite elementi : ");
// for(int i=0 ; i<n ; i++)
// {
//     arr[i]=Convert.ToInt32(Console.ReadLine());
// }
//     System.Console.WriteLine("vvedite index : ");
//     int a=Convert.ToInt32(Console.ReadLine());
//     for(int i=0 ; i<n ; i++)
//     {
//         if (i != a)
//         {
//             System.Console.Write($"{arr[i]} ");
//         }
//     }
// }
// System.Console.WriteLine("Vvedite razmer : ");
// int n=Convert.ToInt32(Console.ReadLine());
// int[] arr=new int[n];
// Udalit(arr,n);







//task3


// void Otrezok(int[] arr , int n)
// {
//      arr =new int[n];
//     System.Console.WriteLine("Vvedite elementi : ");
//     for(int i=0 ; i<n ; i++)
//     {
//         arr[i]=Convert.ToInt32(Console.ReadLine());
//     }
//     int max=-99999 , min=99999;
//     int maxI=0 , minI=0;
//     for(int i=0 ; i<n ; i++)
//     {
//         if (arr[i] > max)
//         {
//             max=arr[i];
//             maxI=i;
//         }
//         if (arr[i] < min)
//         {
//             min=arr[i];
//             minI=i;
//         }
//     }
//     if (minI < maxI)
//     {
//         for(int i=minI ; i<=maxI ; i++)
//         {
//             System.Console.Write($"{arr[i]} ");
//         }
//     }
//     else
//     {
//           for(int i=maxI ; i<=minI ; i++)
//         {
//             System.Console.Write($"{arr[i]} ");
//         }
//     }
// }

// System.Console.WriteLine("Vvedite razmer :");
// int n=Convert.ToInt32(Console.ReadLine());
// int[] arr=new int[n];
// Otrezok(arr,n);









//task4


// void Zamena(int[] arr , int n)
// {
//          arr =new int[n];
//     System.Console.WriteLine("Vvedite elementi : ");
//     for(int i=0 ; i<n ; i++)
//     {
//         arr[i]=Convert.ToInt32(Console.ReadLine());
//     }
//     for(int i=0 ; i<n ; i++)
//     {
//         if (arr[i] > 0)
//         {
//             arr[i]=0;
//         } 
//         System.Console.Write($"{arr[i]} ");
//     }

// }
// System.Console.WriteLine("Vvedite razmer :");
// int n=Convert.ToInt32(Console.ReadLine());
// int[] arr=new int[n];
// Zamena(arr,n);








//task5



// void Count(int[] arr , int n)
// {
//           arr =new int[n];
//     System.Console.WriteLine("Vvedite elementi : ");
//     for(int i=0 ; i<n ; i++)
//     {
//         arr[i]=Convert.ToInt32(Console.ReadLine());
//     }   
//     System.Console.Write("Vvedite iskomoe : ");
//     int a=Convert.ToInt32(Console.ReadLine());
//     int cnt=0;
//     for(int i=0 ; i<n ; i++)
//     {
//         if (arr[i] == a)
//         {
//             cnt++;
//         }
//     }
//     System.Console.WriteLine($"Vstrechaetsya : {cnt} raz");
// }
// System.Console.WriteLine("Vvedite razmer :");
// int n=Convert.ToInt32(Console.ReadLine());
// int[] arr=new int[n];
// Count(arr,n);








//task6


// int Fibonacci(int n)
// {
//     if(n<=2 && n > 0)
//     {
//         return 1;
//     }
//     if (n == 0)
//     {
//         return 0;
//     }
//     return Fibonacci(n-1)+Fibonacci(n-2);
// }
// System.Console.Write("Vvedite nomer Fibonachi : ");
// int n=Convert.ToInt32(Console.ReadLine());
// for(int i=0 ; i<n ; i++)
// {
//     System.Console.Write($"{Fibonacci(i)} ");
// }






//task7


// int SumofDigits(int n)
// {
//     int sum=0;
//     for(int i=n ; i>0 ; i/=10)
//     {
//         sum+=(i%10);
//     }
//     return sum;
// }
// System.Console.Write("Vvedite chislo : ");
// int n=Convert.ToInt32(Console.ReadLine());
// System.Console.Write($"The sum of the digits of the number {n} is : {SumofDigits(n)}");







//task8


// void Swap(ref int a , ref int b)
// {
//     int temp=0;
//     temp=a;
//     a=b;
//     b=temp;
//     System.Console.WriteLine($" a = {a}");
//     System.Console.WriteLine($" b = {b}");
// }
// System.Console.Write("Vvedite a : ");
// int a=Convert.ToInt32(Console.ReadLine());
// System.Console.Write("Vvedite b : ");
// int b=Convert.ToInt32(Console.ReadLine());
// Swap(ref a , ref b);







//task9


// void Inc(ref int[] arr , int n , ref int a)
// {
//     arr=new int[n];
//     System.Console.WriteLine("Vvedite elementi : ");
//     for(int i=0 ; i<n ; i++)
//     {
//         arr[i]=Convert.ToInt32(Console.ReadLine());
//     }
//     System.Console.WriteLine($"Increment of {a}");
//     for(int i=0 ; i<n ; i++)
//     {
//         System.Console.Write($" {arr[i]+a} ");
//     }
// }
// System.Console.WriteLine("Vvedite razmer :");
// int n=Convert.ToInt32(Console.ReadLine());
// System.Console.WriteLine("Vvedite increment : ");
// int a=Convert.ToInt32(Console.ReadLine());
// int[] arr=new int[n];
// Inc(ref arr, n , ref a);








//task10


// void PrintO(int a , int b)
// {
//     if (a > b)
//     {
//     return ;        
//     }
//     if(a%2!=0 && a<=b){
//     System.Console.Write($"{a} ");
//     }
//     PrintO(a+1,b);
// }
// void PrintE(int a,int b)
// {
//       if (a > b)
//     {
//     return ;        
//     }
//     if (a % 2 == 0 && a<=b)
//     {
//         System.Console.Write($"{a} ");
//     } 
//         PrintE(a+1,b);
// }

// System.Console.Write("Vvedite a : ");
// int a=Convert.ToInt32(Console.ReadLine());
// System.Console.Write("Vvedite b : ");
// int b=Convert.ToInt32(Console.ReadLine());
// PrintE(a,b);
// System.Console.WriteLine();
// PrintO(a,b);

