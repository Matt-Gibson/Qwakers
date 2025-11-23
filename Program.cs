
//Declaring and initializing an array of integers
int[] ints = [1, 2, 3, 4, 5, 6,];

//Test if each value is even, if even set it equal to 0, if it is odd set it equal to 1
for (int i = 0; i < ints.Length; i++)
{
    if (ints[i] % 2 == 0)
    {
        ints[i] = 0;
    }
    else
    {
        ints[i] = 1;
    }
}

//Print final array to check results
//For hard coded array it should be 1 0 1 0 1 0
for (int i = 0; i < ints.Length; i++)
{
    Console.WriteLine(ints[i]);
}

//Pause to be able to read output in prompt boxes
Console.ReadKey();

//It's an MVP.... I know. There were higher aspirations for this project, but life happened.