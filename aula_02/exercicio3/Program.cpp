#include <iostream>
#include <string>
#include <iomanip>

using namespace std;

int main()
{
    int horas = 3;
    double valor = 320.86;

    double salario = horas * valor;
    cout << "salario do funcionário" << setprecision(2)<< salario;
}