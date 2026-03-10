using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Sesión_state
{
    public partial class ProductConfirmSessionVariables : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Retrieve the session variables.
            if (Session == null)
            {
                // Sesión no disponible: redirige o muestra mensaje corto
                Response.Redirect("ProductEntry.aspx");
                return;
            }

            if (Session["ddlCategory"] != null) ddlCategory.SelectedValue = Session["ddlCategory"].ToString();
            if (Session["ddlSupplier"] != null) ddlSupplier.SelectedValue = Session["ddlSupplier"].ToString();
            if (Session["strProduct"] != null) lblProduct.Text = Session["strProduct"].ToString();
            if (Session["strDescription"] != null) txtDescription.Text = Session["strDescription"].ToString();
            if (Session["strImage"] != null) lblImage.Text = Session["strImage"].ToString();

            decimal decPrice = 0m;
            if (Session["decPrice"] != null) decimal.TryParse(Session["decPrice"].ToString(), out decPrice);
            lblPrice.Text = decPrice.ToString("c");

            if (Session["bytNumberInStock"] != null) lblNumberInStock.Text = Session["bytNumberInStock"].ToString();
            if (Session["bytNumberOnOrder"] != null) lblNumberOnOrder.Text = Session["bytNumberOnOrder"].ToString();
            if (Session["bytReorderLevel"] != null) lblReorderLevel.Text = Session["bytReorderLevel"].ToString();

            // Conversión segura y corrección del typo: usar "bytNumberOnOrder"
            byte.TryParse(Session["bytNumberInStock"]?.ToString(), out byte bytNumberInStock);
            byte.TryParse(Session["bytNumberOnOrder"]?.ToString(), out byte bytNumberOnOrder);

            decimal decValueInStock = decPrice * bytNumberInStock;
            decimal decValueOnOrder = decPrice * bytNumberOnOrder;

            lblValueInStock.Text = decValueInStock.ToString("c");
            lblValueOnOrder.Text = decValueOnOrder.ToString("c");
        }
    }
}