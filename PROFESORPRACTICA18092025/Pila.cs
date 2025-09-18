using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PROFESORPRACTICA18092025
{
    internal class Pila
    {

        Nodo cima = null;
        int cont = 0;
        public void Apilar(string nom) { 
        
            Nodo nuevo = new Nodo();
            nuevo.Nombre = nom;

            nuevo.Sgt = cima;
            cima = nuevo;
            cont++;
        }


        public void mostrar(ListBox list) {

            Nodo actual = cima;
            while (actual != null) { 

             list.Items.Add(actual.Nombre);
                actual = actual.Sgt;
            
            }
        
        }
        public string desapilar() {
            if (cima != null) {
                string nom = cima.Nombre;
                cima = cima.Sgt;
                cont--;
                return nom;
            }
            return null;
            
            
        }
        public string vistaso() {

            if (cima != null) {

                MessageBox.Show("Ultimo elemento: "+cima.Nombre);
                return cima.Nombre;
            
            }
            return null;


        }
        public int Contador() {

            MessageBox.Show("Contador es: "+cont);
         return cont;

        
        }
        public void Clear() {
            MessageBox.Show("Lista vacia");
            cima = null;
            cont = 0;
        
        }
    }
}
