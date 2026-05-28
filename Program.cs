class program
{
    public static void Main(string[] args)
    {
        int[] vetorAtividade = new int[10];

        vetorAtividade[0] = -4;
        vetorAtividade[1] = 0;
        vetorAtividade[2] = 1;
        vetorAtividade[3] = 3;
        vetorAtividade[4] = 4;
        vetorAtividade[5] = 10;
        vetorAtividade[6] = 10;
        vetorAtividade[7] = 10;
        vetorAtividade[8] = 10;
        vetorAtividade[9] = 10;

        string strAtividade = "FURB";

        Console.WriteLine("\n" + encontrarElemento(vetorAtividade, 4, 0, vetorAtividade.GetLength(0) - 1));

        Console.WriteLine("\n" + elementoIgualIndice(vetorAtividade, 0, vetorAtividade.GetLength(0) - 1));

        Console.WriteLine("\n" + reverterString(strAtividade, 0, strAtividade.Length -1));

        Console.WriteLine("\n" + moda50Percent(vetorAtividade, 0, vetorAtividade.GetLength(0) - 1));




        









        static int encontrarElemento(int[] vetor, int userInput, int limEsq, int limDir) 
        { 
        
            if (limEsq > limDir)
            {

                return -1;

            }

            int atual = (limEsq + limDir) / 2;

            if (vetor[atual] == userInput)
            {
                return atual +1;

            }

            if (vetor[atual] > userInput)
            {

               return encontrarElemento(vetor, userInput, limEsq, atual - 1);

            } else
            {

                return encontrarElemento(vetor, userInput, atual + 1, limDir);

            }

        }

        static int elementoIgualIndice(int[] vetor, int limEsq, int limDir)
        {

            if (limEsq > limDir)
            {

                return -1;

            }

            int atual = (limEsq + limDir) / 2;

            if (vetor[atual] == atual)
            {

                return vetor[atual];

            }

            if (vetor[atual] < atual)
            {

                return elementoIgualIndice(vetor, limEsq, atual -1);

            }
            else
            {

                return elementoIgualIndice(vetor, atual +1, limDir);

            }

        }

        static string reverterString(string userInput, int limEsq, int limDir)
        {

            if (limEsq > limDir)
            {

                return "";

            }

            int atual = (limEsq + limDir) / 2;
            
            string reverseString = "";

            if (limEsq == limDir)
            {

                reverseString = userInput[atual].ToString();
                return reverseString;

            }

            reverseString += reverterString(userInput, atual + 1, limDir);

            reverseString += reverterString(userInput, limEsq, atual);


            return reverseString;
            

        }

        static int moda50Percent(int[] vetor, int limEsq, int limDir)
        {
            int modaEsq;
            int modaDir;

            if (limEsq > limDir)
            {

                return 0;

            }

            int atual = (limEsq + limDir) / 2;

            if (indicarQuantElementoVetor(vetor, vetor[atual], limEsq, limDir) >= (vetor.GetLength(0) /2))
            {

                return vetor[atual];

            }

            

            modaEsq = moda50Percent(vetor, limEsq, atual - 1);

            if (modaEsq >= (vetor.GetLength(0) / 2))
            {

                return modaEsq;

            }
            

            modaDir = moda50Percent(vetor, atual + 1, limDir);

            if (modaDir >= (vetor.GetLength(0) / 2))
            {

                return modaDir;

            }

            return -1;

        }

        static int indicarQuantElementoVetor(int[] vetor, int isRepeated, int limEsq, int limDir)
        {

            if (limEsq > limDir)
            {

                return 0;

            }
            int found = 0;
            int atual = (limEsq + limDir) / 2;

            if (vetor[atual] == isRepeated)
            {

                found = 1;

            }

            

            found += indicarQuantElementoVetor(vetor, isRepeated, limEsq, atual - 1);

            
            

            found += indicarQuantElementoVetor(vetor, isRepeated, atual + 1, limDir);

            return found;

        }

    }
}