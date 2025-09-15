// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

/*reglas de blackjack:
 * 1. si el jugador se pasa de 21 pierde
 * 2. si el jugador tiene cartas menor que el dealer el jugador pierde
 * 3.si el jugador tiene numero de cartas menor que 21 y mayor que el dealer, el jugador gana
 */

//se instancian las variables
int totjug = 10, totdeal = 15;
string message = "";
string switchctrl= "menu";


switch (switchctrl)//entramos al switch
{
    case "menu"://si es menu entonces:
        Console.WriteLine("Bienvenido al casino\n " +
            "Escriba '21 para jugar al 21'");
        switchctrl = Console.ReadLine();
        
        switch (switchctrl)//si pone 21 entonces:
        {
            case "21":      
                //si el jugador gana al dealer
                if (totjug > totdeal)
                {
                    message = "venciste al dealer";
                }
                else if (totjug <= totdeal)//si el jugador tiene igual o menor de 21 pierde
                {
                    message = "el dealer gano";
                }
                else if (totjug > 21)// si el jugador se pasa de 21 pierde
                {
                    message = "te pasaste de 21, perdiste";
                }
                else // validando 
                {
                    message = "condicion no valida";
                }

                Console.WriteLine(message);
                break;
            default:
                Console.WriteLine("error");
                break;
        }
        break;
    default://si hay algun error invalidado
        Console.WriteLine("valor ingresado no valido para el casino");
break;
}




