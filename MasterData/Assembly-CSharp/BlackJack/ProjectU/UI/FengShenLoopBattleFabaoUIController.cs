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

public class FengShenLoopBattleFabaoUIController : UIControllerBase
{
	private BattleSkillDescItemUIController m_skillDetailUIController;

	private BuffDescItemUIController m_buffDetailUIController;

	private int m_selectedFaBaoId;

	private List<int> m_gainedFaBaoIdList = new List<int>();

	private GameObjectPool<FengShenLoopBattleFabaoSkillItemUIController> m_skillItemPool = new GameObjectPool<FengShenLoopBattleFabaoSkillItemUIController>();

	private const string EquippedSlotUIState_Normal = "Normal";

	private const string EquippedSlotUIState_None = "None";

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateController;

	[AutoBind("./Root/CenterDetail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_backButton;

	[AutoBind("./Root/BlackButtonBG", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_closeButton;

	[AutoBind("./Root/CenterDetail/LeftGroup/TopGroup/Item1", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_equippedItem1UIStateCtrl;

	[AutoBind("./Root/CenterDetail/LeftGroup/TopGroup/Item2", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_equippedItem2UIStateCtrl;

	[AutoBind("./Root/CenterDetail/LeftGroup/TopGroup/Item1/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_equippedIconImage1;

	[AutoBind("./Root/CenterDetail/LeftGroup/TopGroup/Item2/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_equippedIconImage2;

	[AutoBind("./Root/CenterDetail/LeftGroup/LowerGroup", AutoBindAttribute.InitState.NotInit, false)]
	private RectTransform m_skillItemRoot;

	[AutoBind("./Root/CenterDetail/LeftGroup/LowerGroup/Item1", AutoBindAttribute.InitState.Inactive, false)]
	private GameObject m_itemPrefab;

	[AutoBind("./Root/CenterDetail/RightGroup/TitleGroup/Item/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_rightSkillIcon;

	[AutoBind("./Root/CenterDetail/RightGroup/TitleGroup/Item/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_rightSkillNameText;

	[AutoBind("./Root/CenterDetail/RightGroup/DetailedGroup/BGImage/Text1", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_typeText;

	[AutoBind("./Root/CenterDetail/RightGroup/DetailedGroup/BGImage1/Text1", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_cdText;

	[AutoBind("./Root/CenterDetail/RightGroup/DetailedGroup/BGImage2/Text1", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_selectRangeText;

	[AutoBind("./Root/CenterDetail/RightGroup/DetailedGroup/BGImage3/Text1", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_rangeText;

	[AutoBind("./Root/CenterDetail/RightGroup/ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_buttonStateCtrl;

	[AutoBind("./Root/CenterDetail/RightGroup/ButtonGroup/AddButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_addButton;

	[AutoBind("./Root/CenterDetail/RightGroup/ButtonGroup/RemoveButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_removeButton;

	[AutoBind("./Root/CenterDetail/RightGroup/EffectGroup/TextScrollView/Viewport/Content/EffectText", AutoBindAttribute.InitState.NotInit, false)]
	private UnderscoreLinkText m_effectText;

	private BattleSkillDescItemUIController SkillDetailUIController
	{
		get
		{
			if (m_skillDetailUIController == null)
			{
				m_skillDetailUIController = BattleSkillDescItemUIController.Create(m_mainStateController.transform);
				m_skillDetailUIController.SetActiveSafely(_1: false);
			}
			return m_skillDetailUIController;
		}
	}

	private BuffDescItemUIController BuffDetailUIController
	{
		get
		{
			if (m_buffDetailUIController == null)
			{
				m_buffDetailUIController = BuffDescItemUIController.Create(m_mainStateController.transform);
				m_buffDetailUIController.SetActiveSafely(_1: false);
			}
			return m_buffDetailUIController;
		}
	}

	public event Action<int, bool> EventOnChangeEquipButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_skillItemPool.Setup(m_itemPrefab, m_skillItemRoot.gameObject);
		m_addButton.AddClickListener(OnChangeEquipButtonClick);
		m_removeButton.AddClickListener(OnChangeEquipButtonClick);
		m_effectText.OnLinkClick.AddListener(OnClickLinkText);
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, _1 ? "Show" : "Close"));
	}

	public void UpdatePanel(List<int> _1, List<int> _1)
	{
		UpdateEquippedSkillPanel(_1);
		if (_1 != null && _1.Count >= 1)
		{
			m_gainedFaBaoIdList = _1;
			m_selectedFaBaoId = _1.get_Item(0);
			UpdateSkillItemUI();
			UpdateRightPanel(m_selectedFaBaoId);
		}
	}

	private void UpdateSkillItemUI()
	{
		m_skillItemPool.Deactive();
		foreach (int gainedFaBaoId in m_gainedFaBaoIdList)
		{
			FengShenLoopBattleFabaoSkillItemUIController fengShenLoopBattleFabaoSkillItemUIController = m_skillItemPool.Allocate(out var );
			fengShenLoopBattleFabaoSkillItemUIController.UpdateSkillItem(gainedFaBaoId, SkillItemUIStateGet(gainedFaBaoId, m_selectedFaBaoId == gainedFaBaoId));
			if ()
			{
				fengShenLoopBattleFabaoSkillItemUIController.EventOnSkillItemClick += OnSkillItemClick;
			}
		}
	}

	private void OnSkillItemClick(FengShenLoopBattleFabaoSkillItemUIController _1)
	{
		m_selectedFaBaoId = _1.FaBaoId;
		UpdateSkillItemUI();
		UpdateRightPanel(_1.FaBaoId);
	}

	private void OnChangeEquipButtonClick()
	{
		int selectedFaBaoId = m_selectedFaBaoId;
		FengShenRoundInfo roundInfo = FengShenGameUtil.GetRoundInfo();
		if (roundInfo != null)
		{
			bool flag = roundInfo.SelectedFaBao.Contains(selectedFaBaoId);
			if (EventOnChangeEquipButtonClick != null)
			{
				EventOnChangeEquipButtonClick(selectedFaBaoId, !flag);
			}
		}
	}

	private void UpdateEquippedSkillPanel(List<int> _1)
	{
		if (_1 == null)
		{
			m_equippedItem1UIStateCtrl.SetToUIStateExtra("None");
			m_equippedItem2UIStateCtrl.SetToUIStateExtra("None");
			return;
		}
		if (_1.Count >= 1)
		{
			ConfigDataSkillInfo skillInfoByFaBaoId = FengShenGameUtil.GetSkillInfoByFaBaoId(_1.get_Item(0));
			m_equippedIconImage1.sprite = AssetUtility.GetAsset<Sprite>(skillInfoByFaBaoId.Icon);
			m_equippedItem1UIStateCtrl.SetToUIStateExtra("Normal");
		}
		else
		{
			m_equippedItem1UIStateCtrl.SetToUIStateExtra("None");
		}
		if (_1.Count >= 2)
		{
			ConfigDataSkillInfo skillInfoByFaBaoId2 = FengShenGameUtil.GetSkillInfoByFaBaoId(_1.get_Item(1));
			m_equippedIconImage2.sprite = AssetUtility.GetAsset<Sprite>(skillInfoByFaBaoId2.Icon);
			m_equippedItem2UIStateCtrl.SetToUIStateExtra("Normal");
		}
		else
		{
			m_equippedItem2UIStateCtrl.SetToUIStateExtra("None");
		}
	}

	private void UpdateRightPanel(int _1)
	{
		ConfigDataSkillInfo skillInfoByFaBaoId = FengShenGameUtil.GetSkillInfoByFaBaoId(_1);
		SkillTypeEnum skillType = SBSectMechanismUIUtil.GetSkillType(skillInfoByFaBaoId.ID);
		SkillUIInfo skillUIInfo = new SkillUIInfo(skillInfoByFaBaoId.ID, skillType);
		m_rightSkillIcon.sprite = AssetUtility.GetAsset<Sprite>(skillInfoByFaBaoId.Icon);
		m_rightSkillNameText.text = skillInfoByFaBaoId.Name;
		m_typeText.text = skillUIInfo.m_typeValue;
		m_cdText.text = skillUIInfo.m_cdValue;
		m_selectRangeText.text = skillUIInfo.m_selectRangleValue;
		m_rangeText.text = skillUIInfo.m_rangeValue;
		m_effectText.SetContentText(skillUIInfo.m_desc);
		bool flag = FengShenGameUtil.GetRoundInfo().SelectedFaBao.Contains(_1);
		m_buttonStateCtrl.SetToUIStateExtra(flag ? "Remove" : "Add");
	}

	private string SkillItemUIStateGet(int _1, bool _1)
	{
		FengShenRoundInfo roundInfo = FengShenGameUtil.GetRoundInfo();
		if (roundInfo == null)
		{
			return "Normal";
		}
		if (roundInfo.SelectedFaBao.Contains(_1))
		{
			if (!_1)
			{
				return "Selected1";
			}
			return "SelectedAll";
		}
		if (!_1)
		{
			return "Normal";
		}
		return "Selected";
	}

	private void OnClickLinkText(string _1, string _1)
	{
		if (int.TryParse(_1, out var result))
		{
			if (_1 == "skill")
			{
				SkillDetailUIController.UpdateSkillInfoWithId(result, SkillTypeEnum.PositiveSkill, _1: false);
			}
			else if (_1 == "buff")
			{
				BuffDetailUIController.UpdateAndShow(result);
			}
		}
	}
}
