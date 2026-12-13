using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JiuRuCompanionRewardIconUIController : UIControllerBase
{
	private ItemInfo m_itemInfo;

	private ConfigDataJiuruCompanionDifficultyInfo m_difficultyInfo;

	public CommonItemIconUIController m_itemCtrl;

	[AutoBind("./LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Dummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		PrefabControllerCreater.CreateAllControllers(GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath), m_itemDummy.transform));
	}

	public void Init(ConfigDataJiuruCompanionDifficultyInfo _1)
	{
		m_difficultyInfo = _1;
		m_itemCtrl = m_itemDummy.GetComponentInChildren<CommonItemIconUIController>();
		List<ItemInfo> list = new List<ItemInfo>();
		UIUtility.AddItemInfoToListByDropGroup(m_difficultyInfo.DropId, list);
		if (list.Count > 0 && m_itemCtrl != null)
		{
			m_itemCtrl.RegisterDefaultItemClick();
			m_itemInfo = list.get_Item(0);
			m_itemCtrl.SetItemInfo(m_itemInfo);
		}
		else
		{
			m_itemInfo = null;
		}
		m_levelText.SetTextSafely(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_OldRegionTip2), m_difficultyInfo.Level));
	}

	public void UpdateItem(int _1)
	{
		HashSet<int> hashSet = GameStaticVar.gamePlayer._0024ltd();
		CommonUIStateController stateCtrl = m_stateCtrl;
		string text;
		if (hashSet.Contains(m_difficultyInfo.ID))
		{
			text = "Got";
		}
		else
		{
			text = ((_1 >= m_difficultyInfo.Level) ? "Normal" : "Lock");
		}
		stateCtrl.SetToUIStateExtra(text);
		gameObject.SetActiveSafely(m_itemInfo != null);
	}
}
