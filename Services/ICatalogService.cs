

using EShop.ViewModels;

using Microsoft.AspNetCore.Mvc.Rendering;

namespace EShop.Services;

public interface ICatalogService
{
  Task<Catalog>GetCatalogItems(int pageIndex, int itemsPage,
      int? brandId, int? typeId);

  Task<IEnumerable<SelectListItem>> GetBrands();
  Task<IEnumerable<SelectListItem>> GetTypes();
}
