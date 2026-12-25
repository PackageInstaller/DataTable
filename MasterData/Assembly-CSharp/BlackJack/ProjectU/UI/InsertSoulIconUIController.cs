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

	public void ShowInfo(WeaponInfo p1, int p2, bool p3, Rarity p4, IStaticActor p5)
	{
		SlotIndex = p2;
		ConfigDataCharacterWeaponInfo config = p1.Config;
		int num = 0;
		if (config.OpenSlotEnhanceLevels.Count <= p2)
		{
			Debug.LogError("武器槽位超过了总的槽位数");
			return;
		}
		num = config.OpenSlotEnhanceLevels.get_Item(p2);
		m_levelTxt.text = num.ToString();
		p5._0024WgC();
		KeyValuePair<WeaponSlotStatus, SoulItemInfo> keyValuePair = p5._0024iNd()[p2];
		WeaponSlotStatus key = keyValuePair.Key;
		SoulItemInfo value = keyValuePair.Value;
		m_slotImage.SetActiveSafely(p2: true);
		m_propstateCtrl.SetActiveSafely(p2: false);
		m_tagBgImage.SetSpriteSafely(SoulUIUtil.GetSoulTagBg(value?.ItemConfig.ID ?? 0));
		m_circleBgImage.SetSpriteSafely(SoulUIUtil.GetSoulCircleBg(value?.ItemConfig.ID ?? 0));
		switch (key)
		{
		case WeaponSlotStatus.CantUnlock:
		case WeaponSlotStatus.CanUnlock:
			m_stateCtrl.SetToUIStateExtra("Lock");
			m_slotImage.SetActiveSafely(p2: false);
			break;
		case WeaponSlotStatus.Unlocked:
			m_stateCtrl.SetToUIStateExtra("Opened");
			break;
		default:
			if (p3)
			{
				ShowSuitFlagFlash(p4 != Rarity.Rarity_None);
				m_stateCtrl.SetToUIStateExtra("Insetting", p2: false, p3: true, (bool flag) =>
				{
					ShowSuitFlagFlash(p1: false);
				});
			}
			else
			{
				m_stateCtrl.SetToUIStateExtra("Insetted");
			}
			if (value == null)
			{
				Debug.LogError($"Missing Slot Item,CharID:{p1.CharacterId},SlotIdx:{p2}");
				return;
			}
			m_soulImage.sprite = AssetUtility.GetSprite(value.ItemConfig.ItemIcon);
			m_soullevelTxt.text = value.Level.ToString();
			m_propstateCtrl.SetActiveSafely(p2: true);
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
			ShowFrame(p1: false);
			break;
		}
		SetSuitFlag(p4);
		RedPointComponent componentInChildren = GetComponentInChildren<RedPointComponent>();
		if (componentInChildren != null)
		{
			componentInChildren._0024OPb(0, p1.CharacterId, p3: false);
			componentInChildren._0024OPb(1, p2);
			componentInChildren._0024nPb();
		}
	}

	public void ShowInfo(SoulItemInfo p1, int p2, Rarity p3)
	{
		SlotIndex = p2;
		SlotItem = p1;
		m_slotImage.SetActiveSafely(p2: true);
		m_propstateCtrl.SetActiveSafely(p2: false);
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
			m_propstateCtrl.SetActiveSafely(p2: true);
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
			ShowFrame(p1: false);
		}
		SetSuitFlag(p3);
	}

	public string GetSlotStateName()
	{
		return m_stateCtrl.GetCurrentUIState().StateName;
	}

	public void ShowFrame(bool p1)
	{
		m_selectImage.SetActiveSafely(p1);
	}

	public void ShowSuitFlagFlash(bool p1)
	{
	}

	public void SetSuitFlag(Rarity p1)
	{
		m_suitFX.SetActiveSafely(p2: false);
		switch (p1)
		{
		case Rarity.Rarity_SSR:
			m_suitFX.SetActiveSafely(p2: true);
			break;
		case Rarity.Rarity_SR:
			m_suitFX.SetActiveSafely(p2: true);
			break;
		case Rarity.Rarity_R:
			m_suitFX.SetActiveSafely(p2: true);
			break;
		}
		m_suitflag.SetActiveSafely(p1 != Rarity.Rarity_None);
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
