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
		GameObject gameObject = Object.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath), m_itemDummy.transform);
		m_itemIconUIController = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(gameObject);
		m_itemIconUIController.Init();
		m_itemIconUIController.RegisterItemClickEvent(delegate
		{
			if (m_soulItemInfo != null)
			{
				SoulItemInfo obj = m_soulItemInfo._0024dhd() as SoulItemInfo;
				obj.InstanceId = 0L;
				SoulStoneDesTask.StartTask(obj, base.gameObject, SoulStoneDesTask.ItemForgeMode.SoulTipRwdMode);
			}
		});
	}

	public void RefreshUI(SoulItemInfo _1, bool _1, string _1 = null)
	{
		m_soulItemInfo = _1;
		if (_1)
		{
			m_mainUiState.SetToUIStateExtra("Lock", true);
			m_valueText.text = _1;
			return;
		}
		if (_1 == null)
		{
			m_mainUiState.SetToUIStateExtra("Empty", true);
			return;
		}
		m_mainUiState.SetToUIStateExtra("Skill", true);
		m_itemIconUIController.SetItemInfo(_1.ItemConfig);
		m_itemIconUIController.SetSoulLevelGroup(_1: true);
		m_itemIconUIController.m_soulLevelText.text = _1.Level.ToString();
	}
}
