using System;

namespace HttpProto;

[Serializable]
public class Proto_getServerCsvData
{
	public Proto_getServerCsvData_shop Shop;

	public Proto_getServerCsvData_shopMall ShopMall;

	public Proto_getServerCsvData_shopDailyGift ShopDailyGift;

	public Proto_getServerCsvData_shopType ShopType;

	public Proto_getServerCsvData_shopPay ShopPay;

	public Proto_getServerCsvData_systemOpen SystemOpen;

	public Proto_getServerCsvData_levelEffect LevelEffect;

	public Proto_getServerCsvData_gachaItem GachaItem;

	public Proto_getServerCsvData_gachaDetail GachaDetail;

	public Proto_getServerCsvData_gachaStage GachaStage;

	public Proto_getServerCsvData_activity Activity;

	public Proto_getServerCsvData_activitySign ActivitySignIn;
}
