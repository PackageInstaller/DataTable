using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class RankRewardItemUIController : UIControllerBase
{
	protected GameObject m_itemPrefab;

	protected List<CommonItemIconUIController> m_itemCtrls = new List<CommonItemIconUIController>();

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_uiState;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_icon;

	[AutoBind("./ValueText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_value;

	[AutoBind("./ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_itemParent;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemPrefab = AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath);
		PrefabControllerCreater.CreateAllControllers(m_itemPrefab);
	}

	public override void Clear()
	{
		base.Clear();
		foreach (CommonItemIconUIController itemCtrl in m_itemCtrls)
		{
			itemCtrl.Clear();
		}
		m_itemCtrls.Clear();
	}

	public void UpdatView(ConfigDataArenaLevelInfo p1)
	{
		m_uiState.SetToUIStateExtra((p1.UpgradePoints > 0) ? "Normal" : "None", p2: true);
		m_value.text = p1.UpgradePoints.ToString();
		ConfigDataMailInfo configDataMailInfo = ConfigDataLoader.Instance.GetConfigDataMailInfo(p1.LevelRewardMailTemplateId);
		if (configDataMailInfo == null || configDataMailInfo.Attachments == null || configDataMailInfo.Attachments.Count <= 0)
		{
			return;
		}
		foreach (ItemInfo attachment in configDataMailInfo.Attachments)
		{
			CommonItemIconUIController component = GameObjectInstanteUtil.Instantiate(m_itemPrefab, m_itemParent).GetComponent<CommonItemIconUIController>();
			component.SetItemInfo(attachment);
			component.RegisterDefaultItemClick();
			m_itemCtrls.Add(component);
		}
	}
}
