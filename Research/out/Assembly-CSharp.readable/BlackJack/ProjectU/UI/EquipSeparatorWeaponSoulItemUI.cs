using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class EquipSeparatorWeaponSoulItemUI : UIControllerBase
{
	public SoulItemInfo m_soulItemInfo;

	public CommonItemIconUIController m_itemIconUIController;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUiState;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy;

	[AutoBind("./Lock/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject p = Object.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath), m_itemDummy.transform);
		m_itemIconUIController = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(p);
		m_itemIconUIController.Init();
		m_itemIconUIController.RegisterItemClickEvent((UIControllerBase uIControllerBase) =>
		{
			if (m_soulItemInfo != null)
			{
				SoulItemInfo obj = m_soulItemInfo._0024fid() as SoulItemInfo;
				obj.InstanceId = 0L;
				SoulStoneDesTask.StartTask(obj, gameObject, SoulStoneDesTask.ItemForgeMode.SoulTipRwdMode);
			}
		});
	}

	public void RefreshUI(SoulItemInfo p1, bool p2, string p3 = null)
	{
		m_soulItemInfo = p1;
		if (p2)
		{
			m_mainUiState.SetToUIStateExtra("Lock", p2: true);
			m_valueText.text = p3;
			return;
		}
		if (p1 == null)
		{
			m_mainUiState.SetToUIStateExtra("Empty", p2: true);
			return;
		}
		m_mainUiState.SetToUIStateExtra("Skill", p2: true);
		m_itemIconUIController.SetItemInfo(p1.ItemConfig);
		m_itemIconUIController.SetSoulLevelGroup(p1: true);
		m_itemIconUIController.m_soulLevelText.text = p1.Level.ToString();
	}
}
