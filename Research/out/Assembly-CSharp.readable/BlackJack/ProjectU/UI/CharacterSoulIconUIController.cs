using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using ProjectU.LogicComp.DataStruct;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterSoulIconUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./SlotImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_slotImage;

	[AutoBind("./SoulImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_soulImage;

	[AutoBind("./SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_selectImage;

	[AutoBind("./LevelGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_levelText;

	[AutoBind("./SlotBGImage1", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_button;

	[AutoBind("./SameGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_suitflag;

	[AutoBind("./ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelTxt;

	[AutoBind("./PropertyImage", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_propstateCtrl;

	[AutoBind("./PropertyImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_tagBgImage;

	[AutoBind("./FrameImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_circleBgImage;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public RedPointComponent m_redPointComponent;

	[AutoBind("./ArrowImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_arrowImage;

	[AutoBind("./FXTH_Loop", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_fXTH_Loop;

	[AutoBind("./FXTH_start", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_fXTH_start;

	public WeaponInfo WeaponInfo { get; private set; }

	public int SlotIndex { get; private set; }

	public event Action<CharacterSoulIconUIController> OnEventShowOpenSlot;

	public void ShowInfo(WeaponInfo p1, int p2, StaticActor p3)
	{
		WeaponInfo = p1;
		SlotIndex = p2;
		ConfigDataCharacterWeaponInfo config = WeaponInfo.Config;
		int num = 0;
		if (config.OpenSlotEnhanceLevels.Count <= p2)
		{
			Debug.LogError("武器槽位超过了总的槽位数");
			return;
		}
		num = config.OpenSlotEnhanceLevels.get_Item(p2);
		m_levelTxt.text = num.ToString();
		_ = p1.EnhanceLevel;
		KeyValuePair<WeaponSlotStatus, SoulItemInfo> keyValuePair = p3._0024iNd()[p2];
		WeaponSlotStatus key = keyValuePair.Key;
		SoulItemInfo value = keyValuePair.Value;
		m_propstateCtrl.SetActiveSafely(p2: false);
		m_soulImage.SetActiveSafely(p2: false);
		m_arrowImage.SetActiveSafely(p2: false);
		ShowFrame(p1: false);
		m_tagBgImage.SetSpriteSafely(SoulUIUtil.GetSoulTagBg(value?.ItemConfig.ID ?? 0));
		m_circleBgImage.SetSpriteSafely(SoulUIUtil.GetSoulCircleBg(value?.ItemConfig.ID ?? 0));
		switch (key)
		{
		case WeaponSlotStatus.CantUnlock:
			m_stateCtrl.SetToUIStateExtra("Lock", p2: true);
			return;
		case WeaponSlotStatus.CanUnlock:
			m_stateCtrl.SetToUIStateExtra("CanOpen", p2: true);
			return;
		case WeaponSlotStatus.Unlocked:
			m_stateCtrl.SetToUIStateExtra("Opened", p2: true);
			return;
		}
		m_stateCtrl.SetToUIStateExtra("Insetted", p2: true);
		if (value == null)
		{
			Debug.LogError("CharacterSoulIconUIController error !");
			return;
		}
		m_soulImage.sprite = AssetUtility.GetSprite(value.ItemConfig.ItemIcon);
		m_soulImage.SetActiveSafely(p2: true);
		m_propstateCtrl.SetActiveSafely(p2: true);
		m_levelText.text = value.Level.ToString();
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
		m_arrowImage.SetActiveSafely(SoulIntensifyUITask.IsShowUpgrade(value));
	}

	public void SetSuitFlag(Rarity p1)
	{
		m_suitflag.SetActiveSafely(p2: false);
		m_fXTH_Loop.SetActiveSafely(p1 != Rarity.Rarity_None);
	}

	public void UpdateRedPoint()
	{
		m_redPointComponent._0024OPb(0, WeaponInfo.CharacterId, p3: false);
		m_redPointComponent._0024OPb(1, SlotIndex);
		m_redPointComponent._0024nPb();
	}

	public void ShowSlotOpening()
	{
		m_stateCtrl.SetToUIStateExtra("Opening");
		m_soulImage.SetActiveSafely(p2: false);
	}

	public UIProcess CreateSlotOpeningProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_stateCtrl, "Opening", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public string GetSlotStateName()
	{
		return m_stateCtrl.GetCurrentUIState().StateName;
	}

	public void ShowFrame(bool p1)
	{
		m_selectImage.SetActiveSafely(p1);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_button.onClick.AddListener(OnClickCb);
		m_fXTH_start.SetActiveSafely(p2: false);
		m_fXTH_Loop.SetActiveSafely(p2: false);
	}

	private void OnClickCb()
	{
		if (OnEventShowOpenSlot != null)
		{
			OnEventShowOpenSlot(this);
		}
	}
}
