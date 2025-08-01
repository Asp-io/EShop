
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore.SqlServer;
using Microsoft.EntityFrameworkCore;

using EShop.Infastructure;
using EShop.ViewModels;
using EShop.Models;

namespace EShop.Services;

public class CatalogService : ICatalogService
{
  private readonly CatalogContext _context;

  public  CatalogService(CatalogContext context)
  {
    _context = context;

  }
  public async Task<Catalog> GetCatalogItems(int pageIndex, int itemPage,
      int? brandId, int? typeId)
  {
    var root = (IQueryable<CatalogItem>) _context.CatalogItems; 
    if (typeId.HasValue) 
      {
        root = root.Where(ci=>ci.CatalogTypeId == typeId.Value);
      }
    if (brandId.HasValue) 
      {
        root = root.Where(ci => ci.CatalogBrandId == brandId.Value);
      }

    var totalItems = await root.LongCountAsync();
    var itemOnPage = await root
      .Skip(itemPage * pageIndex)
      .Take(itemPage)
      .ToListAsync();
    
    itemOnPage = ComposePictureUri(itemOnPage);
    return new Catalog
    {
      Data = itemOnPage,
      PageIndex = pageIndex,
      Count = (int)totalItems
    };


    throw new NotImplementedException();
  }

  public Task<IEnumerable<SelectListItem>> GetBrands()
  {
    throw new NotImplementedException(); 
  }

  public Task<IEnumerable<SelectListItem>> GetTypes()
  {
    throw new NotImplementedException();
  }


  private List<CatalogItem> ComposePictureUri (List<CatalogItem> items )
  {
    var baseUri = "";
    items.ForEach ( x => x.PictureUri
        .Replace("http://catalogbaseurltobereplaced", baseUri));
    return items; 
    throw new NotImplementedException();
  }


  
}
