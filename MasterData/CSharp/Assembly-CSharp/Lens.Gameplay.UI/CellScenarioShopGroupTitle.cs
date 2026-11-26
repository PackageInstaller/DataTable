using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Scenario;

namespace Lens.Gameplay.UI;

public class CellScenarioShopGroupTitle : UIModule
{
	protected const string TXT_NAME = "txt_name";

	protected const string TXT_LIMIT = "txt_limit";

	protected const string ACTIVE_LIMIT = "active_limit";

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLimit;

	protected GameObjectBinderWrapBool m_activeLimit;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_txtLimit = new LTextMeshProUGUIBinderWrap<string>("txt_limit", bind);
		m_activeLimit = new GameObjectBinderWrapBool("active_limit", bind);
	}

	public override void Created()
	{
	}

	public void SetData(int goodsType)
	{
		TDGameEventsCulGoodstype data = TDBaseTable<TDGameEventsCulGoodstypeTable, TDGameEventsCulGoodstype, int>.GetData(goodsType);
		if (data == null)
		{
			m_txtName.Value = string.Empty;
			m_activeLimit.Value = false;
			m_txtLimit.Value = string.Empty;
			return;
		}
		m_txtName.Value = data.name.value ?? string.Empty;
		string value = data.limitshoptips.value;
		if (string.IsNullOrEmpty(value))
		{
			m_activeLimit.Value = false;
			m_txtLimit.Value = string.Empty;
		}
		else
		{
			GetLimitCounts(goodsType, data, out var curBuyCount, out var limitCount);
			m_activeLimit.Value = true;
			m_txtLimit.Value = string.Format(value, curBuyCount, limitCount);
		}
	}

	private static void GetLimitCounts(int goodsType, TDGameEventsCulGoodstype typeCfg, out int curBuyCount, out int limitCount)
	{
		curBuyCount = 0;
		limitCount = 0;
		GrowUpSubTypeInfo subTypeInfo = AzurWorld.scenarioManager.RuntimeData.growUpShopData.GetSubTypeInfo(goodsType);
		if (typeCfg.limitbyday > 0)
		{
			limitCount = ((subTypeInfo != null && subTypeInfo.dayBuyMaxTimes > 0) ? subTypeInfo.dayBuyMaxTimes : typeCfg.limitbyday);
			curBuyCount = subTypeInfo?.curDayBuyTimes ?? 0;
		}
		else if (typeCfg.limitbyall > 0)
		{
			limitCount = ((subTypeInfo != null && subTypeInfo.totalBuyMaxTimes > 0) ? subTypeInfo.totalBuyMaxTimes : typeCfg.limitbyall);
			curBuyCount = subTypeInfo?.curBuyTimes ?? 0;
		}
	}
}
