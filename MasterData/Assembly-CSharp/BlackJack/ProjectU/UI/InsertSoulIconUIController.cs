using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using ProjectU.LogicComp.DataStruct;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class InsertSoulIconUIController : UIControllerBase
{
	public SoulItemInfo SlotItem;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./SlotImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_slotImage;

	[AutoBind("./SoulImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_soulImage;

	[AutoBind("./SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_selectImage;

	[AutoBind("./SlotBGImage1", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_lockbutton;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_button;

	[AutoBind("./ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelTxt;

	[AutoBind("./PropertyImage", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_propstateCtrl;

	[AutoBind("./PropertyImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_tagBgImage;

	[AutoBind("./FrameImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_circleBgImage;

	[AutoBind("./SameImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_suitflag;

	[AutoBind("./FXTH", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_suitFX;

	[AutoBind("./SoulLevel/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_soullevelTxt;

	public int SlotIndex { get; private set; }

	public ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action<InsertSoulIconUIController> OnEventShowOpenSlot;

	public void ShowInfo(WeaponInfo _1, int _1, bool _1, Rarity _1, IStaticActor _1)
	{
		SlotIndex = _1;
		ConfigDataCharacterWeaponInfo config = _1.Config;
		int num = 0;
		if (config.OpenSlotEnhanceLevels.Count <= _1)
		{
			Debug.LogError("武器槽位超过了总的槽位数");
			return;
		}
		num = config.OpenSlotEnhanceLevels.get_Item(_1);
		m_levelTxt.text = num.ToString();
		_1._0024fbC();
		KeyValuePair<WeaponSlotStatus, SoulItemInfo> keyValuePair = _1._0024Did()[_1];
		WeaponSlotStatus key = keyValuePair.Key;
		SoulItemInfo value = keyValuePair.Value;
		m_slotImage.SetActiveSafely(_1: true);
		m_propstateCtrl.SetActiveSafely(_1: false);
		m_tagBgImage.SetSpriteSafely(SoulUIUtil.GetSoulTagBg(value?.ItemConfig.ID ?? 0));
		m_circleBgImage.SetSpriteSafely(SoulUIUtil.GetSoulCircleBg(value?.ItemConfig.ID ?? 0));
		switch (key)
		{
		case WeaponSlotStatus.CantUnlock:
		case WeaponSlotStatus.CanUnlock:
			m_stateCtrl.SetToUIStateExtra("Lock");
			m_slotImage.SetActiveSafely(_1: false);
			break;
		case WeaponSlotStatus.Unlocked:
			m_stateCtrl.SetToUIStateExtra("Opened");
			break;
		default:
			if (_1)
			{
				ShowSuitFlagFlash(_1 != Rarity.Rarity_None);
				m_stateCtrl.SetToUIStateExtra("Insetting", _1: false, _1: true, delegate
				{
					ShowSuitFlagFlash(_1: false);
				});
			}
			else
			{
				m_stateCtrl.SetToUIStateExtra("Insetted");
			}
			if (value == null)
			{
				Debug.LogError($"Missing Slot Item,CharID:{_1.CharacterId},SlotIdx:{_1}");
				return;
			}
			m_soulImage.sprite = AssetUtility.GetSprite(value.ItemConfig.ItemIcon);
			m_soullevelTxt.text = value.Level.ToString();
			m_propstateCtrl.SetActiveSafely(_1: true);
			switch (value.Config.SoulType)
			{
			case SoulStoneType.SoulStoneType_Desolate:
				m_propstateCtrl.SetToUIStateExtra("Huang");
				break;
			case SoulStoneType.SoulStoneType_Earth:
				m_propstateCtrl.SetToUIStateExtra("Di");
				break;
			case SoulStoneType.SoulStoneType_Heaven:
				m_propstateCtrl.SetToUIStateExtra("Tian");
				break;
			}
			ShowFrame(_1: false);
			break;
		}
		SetSuitFlag(_1);
		RedPointComponent componentInChildren = GetComponentInChildren<RedPointComponent>();
		if (componentInChildren != null)
		{
			componentInChildren._0024Dpb(0, _1.CharacterId, _1: false);
			componentInChildren._0024Dpb(1, _1);
			componentInChildren._0024cpb();
		}
	}

	public void ShowInfo(SoulItemInfo _1, int _1, Rarity _1)
	{
		SlotIndex = _1;
		SlotItem = _1;
		m_slotImage.SetActiveSafely(_1: true);
		m_propstateCtrl.SetActiveSafely(_1: false);
		m_tagBgImage.SetSpriteSafely(SoulUIUtil.GetSoulTagBg((SlotItem != null) ? SlotItem.ItemConfig.ID : 0));
		m_circleBgImage.SetSpriteSafely(SoulUIUtil.GetSoulCircleBg((SlotItem != null) ? SlotItem.ItemConfig.ID : 0));
		if (SlotItem == null)
		{
			m_stateCtrl.SetToUIStateExtra("Opened");
		}
		else
		{
			m_stateCtrl.SetToUIStateExtra("Insetted");
			m_soulImage.sprite = AssetUtility.GetSprite(SlotItem.ItemConfig.ItemIcon);
			m_soullevelTxt.text = SlotItem.Level.ToString();
			m_propstateCtrl.SetActiveSafely(_1: true);
			switch (SlotItem.Config.SoulType)
			{
			case SoulStoneType.SoulStoneType_Desolate:
				m_propstateCtrl.SetToUIStateExtra("Huang");
				break;
			case SoulStoneType.SoulStoneType_Earth:
				m_propstateCtrl.SetToUIStateExtra("Di");
				break;
			case SoulStoneType.SoulStoneType_Heaven:
				m_propstateCtrl.SetToUIStateExtra("Tian");
				break;
			}
			ShowFrame(_1: false);
		}
		SetSuitFlag(_1);
	}

	public string GetSlotStateName()
	{
		return m_stateCtrl.GetCurrentUIState().StateName;
	}

	public void ShowFrame(bool _1)
	{
		m_selectImage.SetActiveSafely(_1);
	}

	public void ShowSuitFlagFlash(bool _1)
	{
	}

	public void SetSuitFlag(Rarity _1)
	{
		m_suitFX.SetActiveSafely(_1: false);
		switch (_1)
		{
		case Rarity.Rarity_SSR:
			m_suitFX.SetActiveSafely(_1: true);
			break;
		case Rarity.Rarity_SR:
			m_suitFX.SetActiveSafely(_1: true);
			break;
		case Rarity.Rarity_R:
			m_suitFX.SetActiveSafely(_1: true);
			break;
		}
		m_suitflag.SetActiveSafely(_1 != Rarity.Rarity_None);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_button.onClick.AddListener(OnClickCb);
		m_lockbutton.onClick.AddListener(OnClickCb);
	}

	private void OnClickCb()
	{
		if (OnEventShowOpenSlot != null)
		{
			OnEventShowOpenSlot(this);
		}
	}
}
