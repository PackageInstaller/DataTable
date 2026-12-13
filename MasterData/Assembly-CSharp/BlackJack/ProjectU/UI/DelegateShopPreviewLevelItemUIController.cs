using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class DelegateShopPreviewLevelItemUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./RelationGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_relationStateCtrl;

	[AutoBind("./Detail/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectPool m_itemPool;

	[AutoBind("./Detail/PatternGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectPool m_dotPool;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemPool.Init(OnItemInit);
		m_dotPool.Init();
	}

	public void UpdateView(PrestigeLevel _1, List<ItemInfo> _1)
	{
		m_relationStateCtrl.SetToUIStateExtra(GetStateName(_1));
		m_itemPool.ReleaseAll();
		m_dotPool.ReleaseAll();
		for (int i = 0; i < _1.Count; i++)
		{
			m_itemPool.FetchComponent<DelegateShopPreviewItemUIController>().UpdateView(_1.get_Item(i));
			m_dotPool.Fetch();
		}
		m_mainStateCtrl.SetToUIStateExtra("Show");
	}

	private void OnItemInit(GameObjectPool.PoolObjHolder _1)
	{
		DelegateShopPreviewItemUIController delegateShopPreviewItemUIController = GameObjectUtility.AddControllerToGameObject<DelegateShopPreviewItemUIController>(_1.obj);
		_1.AddComponent(delegateShopPreviewItemUIController);
	}

	private string GetStateName(PrestigeLevel _1)
	{
		return _1 switch
		{
			PrestigeLevel.PrestigeLevel_P0 => "Cold", 
			PrestigeLevel.PrestigeLevel_P1 => "Neutrality", 
			PrestigeLevel.PrestigeLevel_P2 => "Friend", 
			PrestigeLevel.PrestigeLevel_P3 => "Intimacy", 
			PrestigeLevel.PrestigeLevel_P4 => "Illustrious", 
			PrestigeLevel.PrestigeLevel_P5 => "Respect", 
			_ => string.Empty, 
		};
	}
}
