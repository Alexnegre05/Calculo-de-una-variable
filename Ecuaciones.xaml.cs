

namespace ProyectoMatematicas;



public partial class Ecuaciones : ContentPage
{
	public Ecuaciones()
	{
		InitializeComponent();
	}

    
    // lista de tokens que permiten saber que tipo de cosa ha escrito el usuario por pantalla, usamos un enum
    public enum TokenType
    {
        Numero,
        Variable,
        Suma,
        Resta,
        Multiplicacion,
        Division,
        Exponenciacion,
        ParentesisIzquierdo,
        ParentesisDerecho,
        End, // token que sirve para decir que es el final
        
    }

    public class Token // craemos una clase para los tokens, usamos el enum de antes para saber el tipo
    {
        public TokenType tipo;
        public string lexema; // se llama a el lexema a la expresion que hemos leido de el texto
        public object? literal; // este es el texto convertido a numero, variable...
        public int posicion; // sirve para idicar la posicion de el string donde se ha encontrado un error

        public Token(TokenType tipo, string lexema, object? literal, int posicion) // constructor(self de python)
        {
            this.tipo = tipo;
            this.lexema = lexema;
            this.literal = literal;
            this.posicion = posicion;
        }
    }

    // ejemplos:
    // Tipo     = Numero
    // Lexema   = "3.1416"
    // Literal  = 3.1416

    // Tipo     = Variable
    // Lexema = "x"
    // Literal  = null




    // clase que lee lo que has introducido y te lo separa en tokens
    public class Escaner
    {
        public string linea; // linea donde tiene todo lo que va a leer
        public List<Token> list_tokens = new List<Token>(); // la lsiat de todos los tokens
        public int posicion_linea; // e que posicion de la linea se encuentra

        public Escaner(string source) 
        {
            this.linea = source;
        }

        // funcion que mira si hemos llegado a el final de el texto
        public int isatend()
        {
            if (posicion_linea >= linea.Length)
            { 
                return 1;
            }
            else
            {
                return 0;
            }
        }

        public Token saber_token()
        {
            char texto = linea[posicion_linea]; // guardamos como char este texto 
            Token token = null;
            switch (texto) // switch para saber en que caso estamos
            {

                // para cada caso creamos el token correspondiente

                // operaciones
                case '+':
                    token = new Token(TokenType.Suma,"+", "+", posicion_linea);
                    break;

                case '-':
                    token = new Token(TokenType.Resta, "-", "-", posicion_linea);
                    break;

                case '*':
                    token = new Token(TokenType.Multiplicacion, "*", "*", posicion_linea);
                    break;

                case '/':
                    token = new Token(TokenType.Division, "/", "/", posicion_linea);
                    break;

                case '^':
                    token = new Token(TokenType.Exponenciacion, "^", "^", posicion_linea);
                    break;

                case '(':
                    token = new Token(TokenType.ParentesisIzquierdo, "(", "(", posicion_linea);
                    break;

                case ')':
                    token = new Token(TokenType.ParentesisDerecho, ")", ")", posicion_linea);
                    break;

                case 'x':
                    token = new Token(TokenType.Variable, "x", "x", posicion_linea);
                    break;

                // casos numero
                case >= '0' and <= '9':


                    posicion_linea = posicion_linea + 1; // miramos la posicion de la linea

                    int final = isatend(); // miramos de que la siguiente posicion sea correcta


                    string num = "" + texto; // con "" forzamos a el char a convertirse en string


                    string num_aux;
                   
                    while(final != 1)
                    {

                        num_aux = comprovar_num(num); // funcion que mira si el siguiente caracter es o no es un numero

                        if (num_aux != "") // si no es "" y por tanto aun es un numero lo que acaba de leer
                        {
                            num = num_aux;

                            posicion_linea = posicion_linea + 1; // miramos la posicion de la linea

                            final = isatend(); // miramos de que la siguiente posicion sea correcta
                        }
                        else // en caso contrario salimos de el bucle directamente
                        {
                            final = 1;
                        }
                       


                    }

                    int numero = Int32.Parse(num);

                    token = new Token(TokenType.Numero, num, numero, posicion_linea);
                    break;

            }


            



            return token; // devolvemos el token
        }


        public string comprovar_num(string num)
        {
            // comprovamos si el siguiente char es o no es un numero, si lo es lo añadimos a el string

            char texto = linea[posicion_linea];
            
            if (texto == '0' || texto == '1'|| texto == '2' || texto == '3' || texto == '4' || texto == '5' || texto == '6' || texto == '7' || texto == '8' || texto == '9')
            {
                string numero_actual = "" + texto;

                num = num + numero_actual;

                return num;
            }
            else // en caso de que no sea un numero devolvemos ""
            {
                return "";
            }
        }


        // funcion que sirve para leer todo el string y ir asignando en tokens
        public List<Token> escanear()
        {

            List<Token> lista_tokens = new List<Token>();
            int final = isatend(); // miramos si no estamos leyendo el final de el archivo

            while(final != 1)
            {
                
                Token token_actual = saber_token(); // funcion para saber el token actual 
                lista_tokens.Add(token_actual); // añadimos el token a la lista

                final = isatend();

                if (token_actual.tipo != TokenType.Numero) // que solo sume uno si el token actual no es un numero
                {
                    posicion_linea = posicion_linea + 1; // sumamos uno a la posicion 
                }
            }

            Token token_final = new Token(TokenType.End, "", null, posicion_linea);
            // creamos el token de el final para decir que hemos finalizado todos los tokens
            lista_tokens.Add(token_final);

            return lista_tokens; // devolvemos la lista de tokens

            
        }
    }

   




    // funcion para eliminar los espacios de la expresion escrita por el usuario
    public string eliminar_espacios(string operacion)
    {
        string operacion_no_espacios = "";

        for (int i = 0; i < operacion.Length; i = i + 1)
        {
            if (operacion[i].ToString() != " ") // si no es un espacio lo añadimos en el nuevo string
            {
                operacion_no_espacios = operacion_no_espacios + operacion[i];
            }
        }

        operacion = operacion_no_espacios.Trim(); // volvemos a poner en operacion el texto pero sin espacios

        return operacion;
    }

   
    protected override void OnAppearing()
    {
        base.OnAppearing();

    }


    // funcion main
    private void OnCalcularClicked(object sender, EventArgs e)
    {
        // vamos a asumir que solo puede escribir botones de el 0 a el 9, la letra x, las operaciones +, -, *, /, ^,(,)

        string operacion = InputOperacion.Text;

        // vamos a eliminar todos los espacios que haya en el string operacion

        operacion = eliminar_espacios(operacion);

        Escaner escaner = new Escaner(operacion);


    }
}

