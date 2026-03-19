using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Cadena_consulta_3381027
{
    public partial class ProductConfirmQueryStrings : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // 1. Validar y asignar la Categoría
            string categoriaQuery = Request.QueryString["ddlCategory"];
            if (categoriaQuery != null)
            {
                // Si la categoría que viene de la URL no está en la lista exacta, la agregamos al vuelo
                if (ddlCategory.Items.FindByValue(categoriaQuery) == null)
                {
                    ddlCategory.Items.Add(categoriaQuery);
                }
                ddlCategory.SelectedValue = categoriaQuery;
            }

            // 2. Validar y asignar el Proveedor (Supplier)
            string proveedorQuery = Request.QueryString["ddlSupplier"];
            if (proveedorQuery != null)
            {
                // Hacemos lo mismo para el proveedor
                if (ddlSupplier.Items.FindByValue(proveedorQuery) == null)
                {
                    ddlSupplier.Items.Add(proveedorQuery);
                }
                ddlSupplier.SelectedValue = proveedorQuery;
            }
            // Retrieve the query string's parameters from the encoded URL.
            ddlCategory.SelectedValue = Request.QueryString["ddlCategory"];
            ddlSupplier.SelectedValue = Request.QueryString["ddlSupplier"];
            lblProduct.Text = Request.QueryString["strProduct"];
            txtDescription.Text = Request.QueryString["strDescription"];
            lblImage.Text = Request.QueryString["strImage"];
            Decimal decPrice =
                Convert.ToDecimal(Request.QueryString["decPrice"]);
            lblPrice.Text = decPrice.ToString("c");
            lblNumberInStock.Text = Request.QueryString["bytNumberInStock"];
            lblNumberOnOrder.Text = Request.QueryString["bytNumberOnOrder"];
            lblReorderLevel.Text = Request.QueryString["bytReorderLevel"];
            // Compute and display the value in stock and the value on order.
            Byte bytNumberInStock =
                Convert.ToByte(Request.QueryString["bytNumberInStock"]);
            Byte bytNumberOnOrder =
                Convert.ToByte(Request.QueryString["bytNumberOnOrder"]);
            Decimal decValueInStock = decPrice * bytNumberInStock;
            Decimal decValueOnOrder = decPrice * bytNumberOnOrder;
            lblValueInStock.Text = decValueInStock.ToString("c");
            lblValueOnOrder.Text = decValueOnOrder.ToString("c");
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("WebForm1.aspx");
        }
    }
}