using Google.Protobuf.Reflection;

public enum FIHOABOGGBN
{
	[OriginalName("RichmanActivateCondition_none")]
	None = 0,
	[OriginalName("dice_points")]
	DicePoints = 1,
	[OriginalName("not_buy_goods")]
	NotBuyGoods = 2,
	[OriginalName("cum_pass_grid")]
	CumPassGrid = 3,
	[OriginalName("cum_stop_grid")]
	CumStopGrid = 4,
	[OriginalName("use_card_num")]
	UseCardNum = 5,
	[OriginalName("have_lv_land_num")]
	HaveLvLandNum = 6,
	[OriginalName("every_cum_pass_grid")]
	EveryCumPassGrid = 7,
	[OriginalName("every_cum_stop_grid")]
	EveryCumStopGrid = 8,
	[OriginalName("every_use_card_num")]
	EveryUseCardNum = 9,
	[OriginalName("every_cum_stop_building")]
	EveryCumStopBuilding = 201,
	[OriginalName("every_cum_pass_building")]
	EveryCumPassBuilding = 202,
	[OriginalName("every_cum_trigger_penalty")]
	EveryCumTriggerPenalty = 203,
	[OriginalName("get_building_id")]
	GetBuildingId = 204
}
