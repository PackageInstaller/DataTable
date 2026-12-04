using System.Collections.Generic;

namespace IQIGame.Onigao.GamePlay;

public static class APIUIWarehouse
{
	public static List<int> assetBarItems = new List<int> { 1, 2, 3 };

	public static string GetTabName(int tab)
	{
		return ((UIWarehouseTabType)tab) switch
		{
			UIWarehouseTabType.Task => UIAPI.GetText(1000228), 
			UIWarehouseTabType.Material => UIAPI.GetText(1000229), 
			UIWarehouseTabType.Gift => UIAPI.GetText(1000230), 
			UIWarehouseTabType.MazeItem => UIAPI.GetText(1000231), 
			UIWarehouseTabType.Other => UIAPI.GetText(1000054), 
			_ => UIAPI.GetText(1000232), 
		};
	}

	public static string GetTabengTitle(int tab)
	{
		return ((UIWarehouseTabType)tab) switch
		{
			UIWarehouseTabType.Task => "rewu", 
			UIWarehouseTabType.Material => "sucai", 
			UIWarehouseTabType.Gift => "libao", 
			UIWarehouseTabType.MazeItem => "tansuo", 
			UIWarehouseTabType.Other => "qita", 
			_ => "suoyou", 
		};
	}

	public static string GetTabIconPath(int tab)
	{
		return ((UIWarehouseTabType)tab) switch
		{
			UIWarehouseTabType.Task => "Res/05_Images/Sprite/UIWarehouse/Warehouse_Image_4.png", 
			UIWarehouseTabType.Material => "Res/05_Images/Sprite/UIWarehouse/Warehouse_Image_2.png", 
			UIWarehouseTabType.Gift => "Res/05_Images/Sprite/UIWarehouse/Warehouse_Image_5.png", 
			UIWarehouseTabType.MazeItem => "Res/05_Images/Sprite/UIWarehouse/Warehouse_Image_3.png", 
			UIWarehouseTabType.Other => "Res/05_Images/Sprite/UIWarehouse/Warehouse_Image_6.png", 
			_ => "Res/05_Images/Sprite/UIWarehouse/Warehouse_Image_1.png", 
		};
	}

	public static string GetTabOnIconPath(int tab)
	{
		return ((UIWarehouseTabType)tab) switch
		{
			UIWarehouseTabType.Task => "Res/05_Images/Sprite/UIWarehouse/Warehouse_Image_4_1.png", 
			UIWarehouseTabType.Material => "Res/05_Images/Sprite/UIWarehouse/Warehouse_Image_2_1.png", 
			UIWarehouseTabType.Gift => "Res/05_Images/Sprite/UIWarehouse/Warehouse_Image_5_1.png", 
			UIWarehouseTabType.MazeItem => "Res/05_Images/Sprite/UIWarehouse/Warehouse_Image_3_1.png", 
			UIWarehouseTabType.Other => "Res/05_Images/Sprite/UIWarehouse/Warehouse_Image_6_1.png", 
			_ => "Res/05_Images/Sprite/UIWarehouse/Warehouse_Image_1_1.png", 
		};
	}

	public static string GetItemCount(int num)
	{
		return "x" + num;
	}
}
