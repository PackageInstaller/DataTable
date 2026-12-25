using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class MoziRoadSelectSkillUIController : UIControllerBase
{
	private enum SaveAction
	{
		None,
		Change,
		Unload
	}

	public Action<bool, int, int, int> EventOnChangeID;

	public Action<int> EventOnCloseBtnClick;

	private bool m_isCore;

	private bool m_isCoreHighLevel;

	private bool m_isPlaying;

	private int m_prevID;

	private int m_mainSlotIndex;

	private int m_curID;

	private List<int> m_optionalCores = new List<int>();

	private List<int> m_selectSkills = new List<int>();

	private List<int> m_optionalSkills = new List<int>();

	private List<int> m_unlockedSkills = new List<int>();

	private MoziRoadSelectSkillSlotItemController[] m_slotItems = new MoziRoadSelectSkillSlotItemController[5];

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./Detail/LineGroup/LineGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_line1;

	[AutoBind("./Detail/LineGroup/LineGroup2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_line2;

	[AutoBind("./Detail/LineGroup/LineGroup3", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_line3;

	[AutoBind("./Detail/LineGroup/LineGroup4", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_line4;

	[AutoBind("./Detail/LineGroup/LineGroup5", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_line5;

	[AutoBind("./Detail/SlotGroup/Slot1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_slotObj1;

	[AutoBind("./Detail/SlotGroup/Slot2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_slotObj2;

	[AutoBind("./Detail/SlotGroup/Slot3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_slotObj3;

	[AutoBind("./Detail/SlotGroup/Slot4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_slotObj4;

	[AutoBind("./Detail/SlotGroup/Slot5", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_slotObj5;

	[AutoBind("./Detail/CenterGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_centerGroup;

	[AutoBind("./Detail/CenterGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_centerBtn;

	[AutoBind("./Detail/CenterGroup/EquipGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_equipGroup;

	[AutoBind("./Detail/CenterGroup/EquipGroup/ItemSelectImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_equipSelectedObj;

	[AutoBind("./Detail/CenterGroup/CoreGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_coreGroup;

	[AutoBind("./Detail/CenterGroup/CoreGroup/CoreSelectImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_coreSelectedObj;

	[AutoBind("./Detail/CenterGroup/AddImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_AddObj;

	[AutoBind("./Detail/CenterGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./Detail/CenterGroup/CoreGroup/QualityState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_coreQualityStateCtrl;

	[AutoBind("./Detail/DescGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_descGroup;

	[AutoBind("./Detail/DescGroup/EquipInfoGroup/Detail", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_skillDescStateCtrl;

	[AutoBind("./Detail/DescGroup/EquipInfoGroup/Detail/PropretyGroup/Type/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_skillTypeValueText;

	[AutoBind("./Detail/DescGroup/EquipInfoGroup/Detail/PropretyGroup/CD/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_skillCDValueText;

	[AutoBind("./Detail/DescGroup/EquipInfoGroup/Detail/PropretyGroup/Range/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_skillRangeValueText;

	[AutoBind("./Detail/DescGroup/EquipInfoGroup/Detail/PropretyGroup/Area/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_skillAreaValueText;

	[AutoBind("./Detail/DescGroup/EquipInfoGroup/Detail/DescScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_skillDescValueText;

	[AutoBind("./Detail/DescGroup/EquipInfoGroup/Detail/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_skillIconImage;

	[AutoBind("./Detail/DescGroup/EquipInfoGroup/Detail/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_skillNameText;

	[AutoBind("./Detail/DescGroup/EquipInfoGroup/Detail/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_skillTipText;

	[AutoBind("./Detail/DescGroup/CoreInfoGroup/Detail", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_coreDescStateCtrl;

	[AutoBind("./Detail/DescGroup/CoreInfoGroup/Detail/SlotCountGroup/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_currSlotNumText;

	[AutoBind("./Detail/DescGroup/CoreInfoGroup/Detail/LevelGroup/NowLevel/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_currCoreLevelText;

	[AutoBind("./Detail/DescGroup/CoreInfoGroup/Detail/DescScrollView/Viewport/Content/BeforeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_currCoreDescText;

	[AutoBind("./Detail/DescGroup/CoreInfoGroup/Detail/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_coreNameText;

	[AutoBind("./Detail/DescGroup/CoreInfoGroup/Detail/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_coreTipText;

	[AutoBind("./Detail/SaveButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_saveBtnState;

	[AutoBind("./Detail/SaveButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_saveBtn;

	[AutoBind("./BGImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_blackBGBtn;

	[AutoBind("./Detail/SelectEffectGroup/Fx", AutoBindAttribute.InitState.NotInit, false)]
	public ParticleSystem m_selectParticleEffect;

	[AutoBind("./Detail/DescGroup/EquipInfoGroup/Detail/NoneGroup/NoneText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_skillNoneText;

	[AutoBind("./Detail/DescGroup/CoreInfoGroup/Detail/NoneGroup/NoneText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_coreNoneText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_saveBtn", OnSaveBtnClick);
		SetButtonClickListener("m_blackBGBtn", OnCancelBtnClick);
		InitSlotItem(0, m_line1, m_slotObj1);
		InitSlotItem(1, m_line2, m_slotObj2);
		InitSlotItem(2, m_line3, m_slotObj3);
		InitSlotItem(3, m_line4, m_slotObj4);
		InitSlotItem(4, m_line5, m_slotObj5);
		if (m_skillDescValueText is UnderscoreLinkText)
		{
			(m_skillDescValueText as UnderscoreLinkText).OnLinkClick.AddListener(OnContentLinkTextClick);
		}
	}

	public UIProcess GetShowUIProcess(bool p1)
	{
		string p2 = (p2 = (p1 ? "CoreShow" : "EquipShow"));
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, p2, p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public UIProcess GetCloseUIProcess()
	{
		string p = (p = (m_isCore ? "CoreClose" : "EquipClose"));
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, p, p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void ChooseCore(int p1, int p2, List<int> p3)
	{
		m_isCore = true;
		m_isPlaying = false;
		m_prevID = p1;
		m_mainSlotIndex = p2;
		m_curID = m_prevID;
		m_optionalCores.Clear();
		m_optionalCores.AddRange(p3);
		UpdateAll();
	}

	public void ChooseSkill(int p1, int p2, int p3, List<int> p4, List<int> p5, List<int> p6)
	{
		m_isCore = false;
		m_isPlaying = false;
		m_prevID = p1;
		m_mainSlotIndex = p2;
		m_curID = m_prevID;
		m_selectSkills.Clear();
		m_selectSkills.AddRange(p4);
		m_optionalSkills.Clear();
		m_optionalSkills.AddRange(p5);
		m_unlockedSkills.Clear();
		m_unlockedSkills.AddRange(p6);
		m_isCoreHighLevel = IsCoreHighLevel(p3);
		UpdateAll();
	}

	private void InitSlotItem(int p1, CommonUIStateController p2, GameObject p3)
	{
		MoziRoadSelectSkillSlotItemController moziRoadSelectSkillSlotItemController = GameObjectUtility.AddControllerToGameObject<MoziRoadSelectSkillSlotItemController>(p3);
		moziRoadSelectSkillSlotItemController.Init(p1, p2);
		moziRoadSelectSkillSlotItemController.EventOnSlotBtnClick = OnSlotBtnClick;
		m_slotItems[p1] = moziRoadSelectSkillSlotItemController;
	}

	private void UpdateAll()
	{
		if (m_isCore)
		{
			UpdateCores();
		}
		else
		{
			UpdateSkills();
		}
		UpdateCenter();
		UpdateDesc();
		UpdateBtns();
	}

	private void UpdateCores()
	{
		for (int i = 0; i < m_slotItems.Length; i++)
		{
			MoziRoadSelectSkillSlotItemController moziRoadSelectSkillSlotItemController = m_slotItems[i];
			int num = MoziRoadUITask.s_moziContentId * 100 + 1 + i;
			if (m_optionalCores.Contains(num))
			{
				if (m_curID == num && m_prevID == num)
				{
					moziRoadSelectSkillSlotItemController.SetSlotState("SelectEquiped");
				}
				else if (m_prevID == num)
				{
					moziRoadSelectSkillSlotItemController.SetSlotState("Equiped");
				}
				else if (m_curID == num)
				{
					moziRoadSelectSkillSlotItemController.SetSlotState("Select");
				}
				else
				{
					moziRoadSelectSkillSlotItemController.SetSlotState("Nomal");
				}
				if (m_prevID == num)
				{
					moziRoadSelectSkillSlotItemController.SetLineState("Linked");
				}
				else
				{
					moziRoadSelectSkillSlotItemController.SetLineState("None");
				}
				ConfigDataMoziCoreUnit configDataMoziCoreUnit = ConfigDataLoader.Instance.GetConfigDataMoziCoreUnit(num);
				moziRoadSelectSkillSlotItemController.SetIcon((configDataMoziCoreUnit != null) ? configDataMoziCoreUnit.Icon : string.Empty);
				moziRoadSelectSkillSlotItemController.SetId(num);
			}
			else
			{
				moziRoadSelectSkillSlotItemController.SetSlotState("Lock");
				moziRoadSelectSkillSlotItemController.SetLineState("None");
				moziRoadSelectSkillSlotItemController.SetId(num);
			}
		}
	}

	private void UpdateSkills()
	{
		for (int i = 0; i < m_slotItems.Length; i++)
		{
			MoziRoadSelectSkillSlotItemController moziRoadSelectSkillSlotItemController = m_slotItems[i];
			int num = 1000 * MoziRoadUITask.s_moziContentId + 1 + i;
			if (!m_unlockedSkills.Contains(num))
			{
				moziRoadSelectSkillSlotItemController.SetSlotState("Lock");
				moziRoadSelectSkillSlotItemController.SetLineState("None");
				moziRoadSelectSkillSlotItemController.SetId(num);
			}
			else if (m_prevID == num || m_selectSkills.Contains(num))
			{
				if (m_curID == num)
				{
					moziRoadSelectSkillSlotItemController.SetSlotState("SelectEquiped");
				}
				else
				{
					moziRoadSelectSkillSlotItemController.SetSlotState("Equiped");
				}
				if (m_prevID == num)
				{
					moziRoadSelectSkillSlotItemController.SetLineState("Linked");
				}
				else
				{
					moziRoadSelectSkillSlotItemController.SetLineState("None");
				}
				ConfigDataMoziSkillUnit configDataMoziSkillUnit = ConfigDataLoader.Instance.GetConfigDataMoziSkillUnit(num);
				moziRoadSelectSkillSlotItemController.SetIcon((configDataMoziSkillUnit != null) ? configDataMoziSkillUnit.Icon : string.Empty);
				moziRoadSelectSkillSlotItemController.SetId(num);
			}
			else if (m_optionalSkills.Contains(num))
			{
				if (m_curID == num)
				{
					moziRoadSelectSkillSlotItemController.SetSlotState("Select");
				}
				else
				{
					moziRoadSelectSkillSlotItemController.SetSlotState("Nomal");
				}
				if (m_prevID == num)
				{
					moziRoadSelectSkillSlotItemController.SetLineState("Linked");
				}
				else
				{
					moziRoadSelectSkillSlotItemController.SetLineState("None");
				}
				ConfigDataMoziSkillUnit configDataMoziSkillUnit2 = ConfigDataLoader.Instance.GetConfigDataMoziSkillUnit(num);
				moziRoadSelectSkillSlotItemController.SetIcon((configDataMoziSkillUnit2 != null) ? configDataMoziSkillUnit2.Icon : string.Empty);
				moziRoadSelectSkillSlotItemController.SetId(num);
			}
			else
			{
				if (m_curID == num)
				{
					moziRoadSelectSkillSlotItemController.SetSlotState("Select");
				}
				else
				{
					moziRoadSelectSkillSlotItemController.SetSlotState("Nomal");
				}
				moziRoadSelectSkillSlotItemController.SetLineState("None");
				ConfigDataMoziSkillUnit configDataMoziSkillUnit3 = ConfigDataLoader.Instance.GetConfigDataMoziSkillUnit(num);
				moziRoadSelectSkillSlotItemController.SetIcon((configDataMoziSkillUnit3 != null) ? configDataMoziSkillUnit3.Icon : string.Empty);
				moziRoadSelectSkillSlotItemController.SetId(num);
			}
		}
	}

	private void UpdateCenter()
	{
		if (m_curID > 0)
		{
			m_AddObj.SetActive(value: false);
			m_iconImage.SetActiveSafely(p2: true);
			m_coreSelectedObj.SetActive(m_isCore && m_prevID == m_curID);
			m_equipSelectedObj.SetActive(!m_isCore && m_prevID == m_curID);
			if (m_isCore)
			{
				ConfigDataMoziCoreUnit configDataMoziCoreUnit = ConfigDataLoader.Instance.GetConfigDataMoziCoreUnit(m_curID);
				m_iconImage.sprite = AssetUtility.GetSprite((configDataMoziCoreUnit != null) ? configDataMoziCoreUnit.Icon : string.Empty);
			}
			else
			{
				ConfigDataMoziSkillUnit configDataMoziSkillUnit = ConfigDataLoader.Instance.GetConfigDataMoziSkillUnit(m_curID);
				m_iconImage.sprite = AssetUtility.GetSprite((configDataMoziSkillUnit != null) ? configDataMoziSkillUnit.Icon : string.Empty);
			}
		}
		else
		{
			m_AddObj.SetActive(value: true);
			m_iconImage.SetActiveSafely(p2: false);
			m_coreSelectedObj.SetActive(value: false);
			m_equipSelectedObj.SetActive(value: false);
		}
	}

	private void UpdateDesc()
	{
		if (m_isCore)
		{
			ConfigDataMoziCoreUnit configDataMoziCoreUnit = ConfigDataLoader.Instance.GetConfigDataMoziCoreUnit(m_curID);
			if (configDataMoziCoreUnit != null)
			{
				m_coreDescStateCtrl.SetToUIStateExtra("Normal");
				m_coreNameText.text = ConfigDataUtils._0024Shb(configDataMoziCoreUnit.NameStrKey);
				m_coreTipText.text = ConfigDataUtils._0024Shb(configDataMoziCoreUnit.WarningInfoStrKey);
				m_currSlotNumText.text = configDataMoziCoreUnit.BossSkillNum.ToString();
				m_currCoreLevelText.text = configDataMoziCoreUnit.BossLevel.ToString();
				ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ((configDataMoziCoreUnit.InherentBufID > 0) ? ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(configDataMoziCoreUnit.InherentBufID) : null);
				m_currCoreDescText.text = ((configDataPassiveSkillInfo != null) ? ConfigDataUtils._0024Shb(configDataPassiveSkillInfo.DescStrKey) : string.Empty);
				string p = "None";
				switch (configDataMoziCoreUnit.CoreQuality)
				{
				case 1:
					p = "N";
					break;
				case 2:
					p = "R";
					break;
				case 3:
					p = "SR";
					break;
				case 4:
					p = "SSR";
					break;
				case 5:
					p = "SP";
					break;
				}
				m_coreQualityStateCtrl.SetToUIStateExtra(p);
			}
			else
			{
				m_coreNoneText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_MoziNonePutCoreOrSkillDetailInfo), ConfigDataUtils._0024Shb(ConfigDataLoader.Instance.GetConfigDataMoziContent(MoziRoadUITask.s_moziContentId).CoreTitleStrKey));
				m_coreDescStateCtrl.SetToUIStateExtra("None");
				m_coreQualityStateCtrl.SetToUIStateExtra("None");
			}
			return;
		}
		ConfigDataMoziSkillUnit configDataMoziSkillUnit = ((m_curID > 0) ? ConfigDataLoader.Instance.GetConfigDataMoziSkillUnit(m_curID) : null);
		m_coreQualityStateCtrl.SetToUIStateExtra("None");
		if (configDataMoziSkillUnit != null)
		{
			m_skillDescStateCtrl.SetToUIStateExtra("Normal");
			SkillUIInfo skillUIInfo = new SkillUIInfo(m_isCoreHighLevel ? configDataMoziSkillUnit.SkillID2 : configDataMoziSkillUnit.SkillID, (SkillTypeEnum)configDataMoziSkillUnit.Type);
			string text = ConfigDataUtils._0024Shb(configDataMoziSkillUnit.NameStrKey);
			m_skillNameText.text = text;
			m_skillIconImage.sprite = AssetUtility.GetSprite(skillUIInfo.m_icon);
			m_skillTypeValueText.text = skillUIInfo.m_typeValue;
			m_skillCDValueText.text = skillUIInfo.m_cdValue;
			m_skillRangeValueText.text = skillUIInfo.m_selectRangleValue;
			m_skillAreaValueText.text = skillUIInfo.m_rangeValue;
			if (m_skillDescValueText is UnderscoreLinkText)
			{
				(m_skillDescValueText as UnderscoreLinkText).SetContentText(skillUIInfo.m_desc);
			}
			else
			{
				m_skillDescValueText.SetTextSafely(UnderscoreLinkText.ReplaceLink(skillUIInfo.m_desc));
			}
			m_skillTipText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_MoziSkillInfo), text);
		}
		else
		{
			m_skillNoneText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_MoziNonePutCoreOrSkillDetailInfo), ConfigDataUtils._0024Shb(ConfigDataLoader.Instance.GetConfigDataMoziContent(MoziRoadUITask.s_moziContentId).SkillTitleStrKey));
			m_skillDescStateCtrl.SetToUIStateExtra("None");
		}
	}

	private void UpdateBtns()
	{
		switch (GetSaveAction())
		{
		case SaveAction.None:
			m_saveBtnState.SetToUIStateExtra("SaveGrey");
			break;
		case SaveAction.Change:
			m_saveBtnState.SetToUIStateExtra("SaveNormal");
			break;
		case SaveAction.Unload:
			m_saveBtnState.SetToUIStateExtra("RemoveNormal");
			break;
		default:
			m_saveBtnState.SetToUIStateExtra("SaveGrey");
			break;
		}
	}

	private void OnCenterBtnClick(UIControllerBase p1)
	{
		if (IsCanOperate() && m_curID > 0)
		{
			m_curID = 0;
			UpdateAll();
		}
	}

	private void OnSlotBtnClick(int p1, int p2)
	{
		if (!IsCanOperate() || p2 == m_curID)
		{
			return;
		}
		if (m_isCore)
		{
			if (!m_optionalCores.Contains(p2))
			{
				ConfigDataMoziCoreUnit configDataMoziCoreUnit = ConfigDataLoader.Instance.GetConfigDataMoziCoreUnit(p2);
				if (configDataMoziCoreUnit != null)
				{
					TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024Shb(configDataMoziCoreUnit.UnlockMessageStrKey));
				}
				else
				{
					TipWindowUITask.ShowTipWindow("Locked：" + p2);
				}
				return;
			}
		}
		else if (!m_unlockedSkills.Contains(p2))
		{
			ConfigDataMoziSkillUnit configDataMoziSkillUnit = ConfigDataLoader.Instance.GetConfigDataMoziSkillUnit(p2);
			if (configDataMoziSkillUnit != null)
			{
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024Shb(configDataMoziSkillUnit.UnlockMessageStrKey));
			}
			else
			{
				TipWindowUITask.ShowTipWindow("Locked：" + p2);
			}
			return;
		}
		m_curID = p2;
		UpdateAll();
	}

	private bool IsCanOperate()
	{
		return !m_isPlaying;
	}

	private bool IsCoreHighLevel(int p1)
	{
		ConfigDataMoziCoreUnit configDataMoziCoreUnit = ConfigDataLoader.Instance.GetConfigDataMoziCoreUnit(p1);
		if (configDataMoziCoreUnit != null)
		{
			return configDataMoziCoreUnit.SkillStage == 1;
		}
		return false;
	}

	private SaveAction GetSaveAction()
	{
		if (m_isCore)
		{
			if (m_prevID != m_curID)
			{
				if (m_curID <= 0)
				{
					return SaveAction.Unload;
				}
				return SaveAction.Change;
			}
			if (m_curID <= 0)
			{
				return SaveAction.None;
			}
			return SaveAction.Unload;
		}
		if (m_prevID != m_curID)
		{
			if (m_curID > 0)
			{
				if (!m_optionalSkills.Contains(m_curID))
				{
					return SaveAction.None;
				}
				return SaveAction.Change;
			}
			return SaveAction.Unload;
		}
		if (m_curID <= 0)
		{
			return SaveAction.None;
		}
		return SaveAction.Unload;
	}

	private void OnSaveBtnClick(UIControllerBase p1)
	{
		if (!IsCanOperate())
		{
			return;
		}
		SaveAction saveAction = GetSaveAction();
		if (saveAction == SaveAction.None)
		{
			return;
		}
		int prevId = m_prevID;
		int curId = ((saveAction != SaveAction.Unload) ? m_curID : 0);
		m_prevID = (m_curID = curId);
		CommonUIStateController commonUIStateController = null;
		for (int i = 0; i < m_slotItems.Length; i++)
		{
			MoziRoadSelectSkillSlotItemController moziRoadSelectSkillSlotItemController = m_slotItems[i];
			moziRoadSelectSkillSlotItemController.SetLineState("None");
			if (curId > 0 && moziRoadSelectSkillSlotItemController.Id == curId)
			{
				commonUIStateController = moziRoadSelectSkillSlotItemController.m_lineState;
			}
		}
		if (commonUIStateController != null)
		{
			m_isPlaying = true;
			m_selectParticleEffect.Stop();
			m_selectParticleEffect.Play();
			AudioPlayUtility.PlaySoundIndependently("UI_MoZhiDao_Replace_Items");
			commonUIStateController.SetToUIStateExtra("Ani", p2: false, p3: true, (bool flag) =>
			{
				UpdateAll();
				m_isPlaying = false;
				if (EventOnChangeID != null)
				{
					EventOnChangeID(m_isCore, m_mainSlotIndex, prevId, curId);
				}
			});
		}
		else
		{
			UpdateAll();
			if (EventOnChangeID != null)
			{
				EventOnChangeID(m_isCore, m_mainSlotIndex, prevId, curId);
			}
		}
	}

	private void OnCancelBtnClick(UIControllerBase p1)
	{
		if (IsCanOperate() && EventOnCloseBtnClick != null)
		{
			EventOnCloseBtnClick(m_mainSlotIndex);
		}
	}

	private void OnContentLinkTextClick(string p1, string p2)
	{
		UIUtility.OnContentLinkTextClick(p1, p2, m_skillDescValueText.gameObject);
	}
}
