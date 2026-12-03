using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NutriDiario
{
    public partial class PruebasMotor : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string resultado = NutriDiario.Negocio.Evaluacion.CasosDePrueba.Ejecutar();
            Response.Write("<pre>" + Server.HtmlEncode(resultado) + "</pre>");
        }
    }
}