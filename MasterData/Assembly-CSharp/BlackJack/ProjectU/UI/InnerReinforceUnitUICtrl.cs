using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class InnerReinforceUnitUICtrl : MonoBehaviour, IInnerUpgradeUnitInfoUIController
{
	private class InnerReinforceUnitPrefabCtrl : UIControllerBase
	{
		[AutoBind("./MainRoot", AutoBindAttribute.InitState.NotInit, false)]
		public CanvasGroup m_canvasGroup;

		[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
		public CommonUIStateController m_stateCtrl;

		[AutoBind("./MainRoot/DescGroup/WuNeiInternalForceGroup/SkillNodeGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
		public Text m_skillNameText;

		[AutoBind("./MainRoot/DescGroup/WuNeiInternalForceGroup/SkillNodeGroup/SkillDummy/SkillItemUIPrefab/SkillIconImage", AutoBindAttribute.InitState.NotInit, false)]
		public Image m_skillIcon;

		[AutoBind("./MainRoot/DescGroup/WuNeiInternalForceGroup/SkillNodeGroup/SkillDummy/SkillItemUIPrefab", AutoBindAttribute.InitState.NotInit, false)]
		public ButtonEx m_skillIconBtn;

		[AutoBind("./MainRoot/DescGroup/WuNeiInternalForceGroup/SkillNodeGroup/SkillDummy/SkillItemUIPrefab", AutoBindAttribute.InitState.NotInit, false)]
		public CommonUIStateController m_skillIconState;

		[AutoBind("./MainRoot/DescGroup/ScrollRect/InfoGroup/Type/InfoText", AutoBindAttribute.InitState.NotInit, false)]
		public Text m_typeText;

		[AutoBind("./MainRoot/DescGroup/ScrollRect/InfoGroup/ClamDown/InfoText", AutoBindAttribute.InitState.NotInit, false)]
		public Text m_cdText;

		[AutoBind("./MainRoot/DescGroup/ScrollRect/InfoGroup/Range/InfoText", AutoBindAttribute.InitState.NotInit, false)]
		public Text m_rangeText;

		[AutoBind("./MainRoot/DescGroup/ScrollRect/InfoGroup/Scope/InfoText", AutoBindAttribute.InitState.NotInit, false)]
		public Text m_scopeText;

		[AutoBind("./MainRoot/DescGroup/ScrollRect/Desc/Scroll View/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
		public UnderscoreLinkText m_descText;

		[AutoBind("./MainRoot/DescGroup/ScrollRect/DescState", AutoBindAttribute.InitState.NotInit, false)]
		public CommonUIStateController m_descState;

		[AutoBind("./MainRoot/DescGroup/ScrollRect/DescScrollView_New", AutoBindAttribute.InitState.NotInit, false)]
		public GameObject m_formatDescScrollView;

		[AutoBind("./MainRoot/DescGroup/ScrollRect/DescScrollView_New/Viewport/Content/DescItem", AutoBindAttribute.InitState.NotInit, false)]
		public GameObject m_formatDescItemPrefab;

		[AutoBind("./MainRoot/RsualtGroupNew", AutoBindAttribute.InitState.NotInit, false)]
		public CommonUIStateController m_skillStateUI;

		[AutoBind("./MainRoot/RsualtGroupNew/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
		public ButtonEx m_confirmButton;

		[AutoBind("./MainRoot/RsualtGroupNew/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
		public CommonUIStateController m_confirmBtnState;

		[AutoBind("./MainRoot/RsualtGroupNew/LvGroupText", AutoBindAttribute.InitState.NotInit, false)]
		public GameObject m_lockGroupTxt;

		[AutoBind("./MainRoot/RsualtGroupNew/ItemCost", AutoBindAttribute.InitState.NotInit, false)]
		public GameObject m_itemCost;
	}

	private SkillDescFormatScrollViewUIController m_formatDescCtrl;

	private InnerReinforceUnitPrefabCtrl m_uiCtrl;

	private SkillUIInfo m_skillUIInfo;

	private int m_reinforceId;

	private int m_charId;

	public event Action<ItemInfo> EventOnNeedMaterialClick;

	public event Action<int> EventOnLearnClick;

	private void Awake()
	{
		m_uiCtrl = gameObject.AddPrefabController<InnerReinforceUnitPrefabCtrl>();
		m_uiCtrl.m_skillIconBtn.OnClick.AddListener(OnSkillIconClick);
		m_uiCtrl.m_descText.OnLinkClick.AddListener(OnContentLinkTextClick);
		m_uiCtrl.m_confirmButton.onClick.AddListener(OnConfirmClick);
		if (m_uiCtrl.m_formatDescScrollView != null)
		{
			m_formatDescCtrl = GameObjectUtility.AddControllerToGameObject<SkillDescFormatScrollViewUIController>(m_uiCtrl.m_formatDescScrollView);
			m_formatDescCtrl.Init(m_uiCtrl.m_formatDescItemPrefab, m_uiCtrl.m_formatDescItemPrefab.transform.parent.gameObject);
			m_formatDescCtrl.EventOnLinkTextClick = OnContentLinkTextClick;
		}
	}

	public void UpdateView(int _1, ConfigDataInnerPowerUnitInfo _1, bool _1 = true, int _1 = 0)
	{
		m_uiCtrl.m_stateCtrl.SetToUIStateExtra("Show", false, false);
		m_charId = _1;
		m_reinforceId = _1;
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024qmD(_1);
		if (m_reinforceId == 0)
		{
			m_reinforceId = staticActor._0024Old().ReInforceIds.get_Item(0);
		}
		ConfigDataCharacterReInforceInfo configDataCharacterReInforceInfo = ConfigDataLoader.Instance.GetConfigDataCharacterReInforceInfo(_1);
		int skillId = configDataCharacterReInforceInfo.GetSkillId(staticActor._0024BFC(), _1: true);
		if (m_skillUIInfo == null)
		{
			m_skillUIInfo = new SkillUIInfo(skillId, SkillTypeEnum.PositiveSkill);
		}
		else
		{
			m_skillUIInfo._0024ZSb(skillId, SkillTypeEnum.PositiveSkill);
		}
		bool flag = staticActor._0024ehC().Any();
		m_uiCtrl.m_skillIconState.SetToUIStateExtra(flag ? "Normal" : "Grey");
		string text = SkillUIInfo._0024atb(skillId, SkillTypeEnum.PositiveSkill);
		m_uiCtrl.m_skillIcon.sprite = AssetUtility.GetSprite(text);
		Text text2 = m_uiCtrl.m_descText;
		if (ShowFormatSkillDesc(m_skillUIInfo))
		{
			text2 = null;
		}
		CommonSkillDescUIControllder.ShowSkillDescByInfoTool(m_skillUIInfo, null, m_uiCtrl.m_skillNameText, text2);
		CommonSkillDescUIControllder.ShowSkillDescByInfoTool(m_skillUIInfo, m_uiCtrl.m_cdText, m_uiCtrl.m_typeText, m_uiCtrl.m_scopeText, m_uiCtrl.m_rangeText);
		int _2;
		if (flag)
		{
			m_uiCtrl.m_skillStateUI.SetToUIStateExtra("Done");
		}
		else if (!staticActor._0024dhC(_1, out _2))
		{
			m_uiCtrl.m_skillStateUI.SetToUIStateExtra("Locked");
			GameObjectUtility.SetGameObjectChildrenActiveCount(m_uiCtrl.m_lockGroupTxt, 2);
			UpdateUnlockInfo(0, StringTableId.StringTableId_ReinforceTips14.GetString(), staticActor._0024BFC() >= 4);
			UpdateUnlockInfo(1, StringTableId.StringTableId_ReinforceTips15.GetString(), staticActor._0024hmd() >= 1.0);
		}
		else
		{
			m_uiCtrl.m_skillStateUI.SetToUIStateExtra("Normal");
			UpdateMaterials(_1, configDataCharacterReInforceInfo.UnlockNeedItems);
			bool flag2 = GameStaticVar.gamePlayer._0024ShD(configDataCharacterReInforceInfo.UnlockNeedItems);
			m_uiCtrl.m_confirmBtnState.SetToUIStateExtra(flag2 ? "Normal" : "Grey");
		}
	}

	public void Close()
	{
		if (!m_uiCtrl.m_stateCtrl.CheckCurrentUIState("Close") && !(m_uiCtrl.m_canvasGroup.alpha < float.Epsilon))
		{
			m_uiCtrl.m_stateCtrl.SetToUIStateExtra("Close");
		}
	}

	private void UpdateUnlockInfo(int _1, string _1, bool _1)
	{
		Transform child = m_uiCtrl.m_lockGroupTxt.transform.GetChild(_1);
		child.Find("Text").GetComponent<Text>().SetTextSafely(_1);
		child.GetComponent<CommonUIStateController>().SetToUIStateExtra(_1 ? "Normal" : "Red");
	}

	private void UpdateMaterials(int _1, List<ItemInfo> _1)
	{
		GameObjectUtility.SetGameObjectChildrenActiveCount(m_uiCtrl.m_itemCost, _1.Count);
		int childCount = m_uiCtrl.m_itemCost.transform.childCount;
		for (int i = 0; i < childCount && i < _1.Count; i++)
		{
			m_uiCtrl.m_itemCost.transform.GetChild(i).gameObject.GetOrAddComponent<CharacterInnerMatUIController>().ShowView(_1, _1.get_Item(i), OnNeedMaterialClick);
		}
	}

	private void OnConfirmClick()
	{
		if (EventOnLearnClick != null)
		{
			EventOnLearnClick(m_reinforceId);
		}
	}

	private void OnSkillIconClick()
	{
		ReinforceSkillUITask.StartTask(m_charId, m_reinforceId);
	}

	private void OnNeedMaterialClick(CharacterInnerMatUIController _1)
	{
		if (EventOnNeedMaterialClick != null)
		{
			EventOnNeedMaterialClick(_1.ItemInfo);
		}
	}

	private void OnContentLinkTextClick(string _1, string _1)
	{
		Transform transform = m_uiCtrl.m_canvasGroup.transform;
		if (_1.Equals("skill"))
		{
			float width = transform.GetComponent<RectTransform>().rect.width;
			CommonSkillSimpleDescUIController.ShowSkillDesc(_1, transform, new Vector2(0f - width, 0f));
		}
		else if (_1.Equals("buff"))
		{
			float width2 = transform.GetComponent<RectTransform>().rect.width;
			CommonSkillSimpleDescUIController.ShowBuffDesc(_1, transform, new Vector2(0f - width2, 0f));
		}
	}

	private bool ShowFormatSkillDesc(SkillUIInfo _1)
	{
		if (m_uiCtrl.m_descState == null || m_formatDescCtrl == null || _1 == null)
		{
			return false;
		}
		if (!m_formatDescCtrl.ShowFormatDesc(_1.m_desc, _1.m_skillType))
		{
			m_uiCtrl.m_descState.SetToUIStateExtra("Normal");
			return false;
		}
		m_uiCtrl.m_descState.SetToUIStateExtra("Format");
		return true;
	}
}
