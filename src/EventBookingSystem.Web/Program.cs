using EventBookingSystem.Web.Components;
using EventBookingSystem.Web.Data;
using EventBookingSystem.Web.Services;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();