#include <iostream>
#include <string>
#include <iomanip>
using namespace std;

int main()
{
 int horas = 3; double valor = 360.67;

 double salario = horas * valor;
 cout<< " salário do funcionário"<< fixed <<setprecision(2) << salario;
}