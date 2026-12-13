using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterSinlgeSoulItemUIController : UIControllerBase
{
	public Action<WeaponInstanceInfo, int> OnEventShowOpenSlot;

	private CommonItemIconUIController m_soulItemCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Lock/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueText;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy;

	[AutoBind("./Empty", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_empty;

	public void ShowInfo(WeaponInstanceInfo _1, int _1, CharSimpleInfo _1)
	{
		if (m_soulItemCtrl == null)
		{
			m_soulItemCtrl = CommonItemIconUIController.CreateItemIcon(m_itemDummy.transform, null);
		}
		m_soulItemCtrl.SetActiveSafely(_1: false);
		ConfigDataCharacterWeaponInfo configDataCharacterWeaponInfo = ConfigDataLoader.Instance.GetConfigDataCharacterWeaponInfo(_1.WeaponId);
		if (configDataCharacterWeaponInfo.OpenSlotEnhanceLevels.Count <= _1)
		{
			Debug.LogError("武器槽位超过了总的槽位数");
			return;
		}
		int num = configDataCharacterWeaponInfo.OpenSlotEnhanceLevels.get_Item(_1);
		m_valueText.text = num.ToString();
		int enhanceLevel = _1.EnhanceLevel;
		SoulItemInfo soulItemInfo = _1.SoulItemInfos[_1];
		if (soulItemInfo != null)
		{
			m_stateCtrl.SetActiveSafely(_1: true);
			m_stateCtrl.SetToUIStateExtra("Skill");
			m_soulItemCtrl.SetItemInfo(soulItemInfo, false);
			m_soulItemCtrl.SetInsertHero(0);
			m_soulItemCtrl.SetLock(_1: false);
			m_soulItemCtrl.UpdateSoulLabel(soulItemInfo, _1: false);
			m_soulItemCtrl.Init();
			m_soulItemCtrl.RegisterItemClickEvent(delegate
			{
				if (OnEventShowOpenSlot != null)
				{
					OnEventShowOpenSlot(_1, _1);
				}
			});
		}
		else if (enhanceLevel >= num)
		{
			m_stateCtrl.SetToUIStateExtra("Empty");
		}
		else
		{
			m_stateCtrl.SetToUIStateExtra("Lock");
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_button.onClick.AddListener(OnClickCb);
	}

	private void OnClickCb()
	{
	}

	private void OnEmptyCb()
	{
	}
}
