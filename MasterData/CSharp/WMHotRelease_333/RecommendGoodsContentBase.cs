using System.Collections.Generic;

public class RecommendGoodsContentBase : HotBehaviour, IRecommendGoodsContent
{
	protected int _tabId;

	protected IReadOnlyDictionary<string, string> _tabConfig;

	protected IReadOnlyDictionary<string, string> _goodsConfig;

	public static Dictionary<string, Dictionary<string, object>> netGoodsInfoDic;

	public virtual void Init(int tabId, IReadOnlyDictionary<string, string> tabConfig)
	{
		_tabId = tabId;
		_tabConfig = tabConfig;
		if (LogicCache.DicGoodsConfig.ContainsKey(_tabConfig.get_Item("goods")))
		{
			_goodsConfig = LogicCache.DicGoodsConfig.get_Item(_tabConfig.get_Item("goods"));
		}
		else
		{
			_goodsConfig = new Dictionary<string, string>();
		}
	}
}
