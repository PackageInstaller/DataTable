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

	public void UpdateView(int p1, ConfigDataInnerPowerUnitInfo p2, bool p3 = true, int p4 = 0)
	{
		m_uiCtrl.m_stateCtrl.SetToUIStateExtra("Show", p2: false, p3: false);
		m_charId = p1;
		m_reinforceId = p4;
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024snD(p1);
		if (m_reinforceId == 0)
		{
			m_reinforceId = staticActor._0024Qmd().ReInforceIds.get_Item(0);
		}
		ConfigDataCharacterReInforceInfo configDataCharacterReInforceInfo = ConfigDataLoader.Instance.GetConfigDataCharacterReInforceInfo(p4);
		int skillId = configDataCharacterReInforceInfo.GetSkillId(staticActor._0024xgC(), p2: true);
		if (m_skillUIInfo == null)
		{
			m_skillUIInfo = new SkillUIInfo(skillId, SkillTypeEnum.PositiveSkill);
		}
		else
		{
			m_skillUIInfo._0024hTb(skillId, SkillTypeEnum.PositiveSkill);
		}
		bool flag = staticActor._0024aiC().Any();
		m_uiCtrl.m_skillIconState.SetToUIStateExtra(flag ? "Normal" : "Grey");
		string p5 = SkillUIInfo._0024HTb(skillId, SkillTypeEnum.PositiveSkill);
		m_uiCtrl.m_skillIcon.sprite = AssetUtility.GetSprite(p5);
		Text p6 = m_uiCtrl.m_descText;
		if (ShowFormatSkillDesc(m_skillUIInfo))
		{
			p6 = null;
		}
		CommonSkillDescUIControllder.ShowSkillDescByInfoTool(m_skillUIInfo, null, m_uiCtrl.m_skillNameText, p6);
		CommonSkillDescUIControllder.ShowSkillDescByInfoTool(m_skillUIInfo, m_uiCtrl.m_cdText, m_uiCtrl.m_typeText, m_uiCtrl.m_scopeText, m_uiCtrl.m_rangeText);
		int p7;
		if (flag)
		{
			m_uiCtrl.m_skillStateUI.SetToUIStateExtra("Done");
		}
		else if (!staticActor._0024zHC(p4, out p7))
		{
			m_uiCtrl.m_skillStateUI.SetToUIStateExtra("Locked");
			GameObjectUtility.SetGameObjectChildrenActiveCount(m_uiCtrl.m_lockGroupTxt, 2);
			UpdateUnlockInfo(0, StringTableId.StringTableId_ReinforceTips14.GetString(), staticActor._0024xgC() >= 4);
			UpdateUnlockInfo(1, StringTableId.StringTableId_ReinforceTips15.GetString(), staticActor._0024jnd() >= 1.0);
		}
		else
		{
			m_uiCtrl.m_skillStateUI.SetToUIStateExtra("Normal");
			UpdateMaterials(p1, configDataCharacterReInforceInfo.UnlockNeedItems);
			bool flag2 = GameStaticVar.gamePlayer._0024UiD(configDataCharacterReInforceInfo.UnlockNeedItems);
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

	private void UpdateUnlockInfo(int p1, string p2, bool p3)
	{
		Transform child = m_uiCtrl.m_lockGroupTxt.transform.GetChild(p1);
		child.Find("Text").GetComponent<Text>().SetTextSafely(p2);
		child.GetComponent<CommonUIStateController>().SetToUIStateExtra(p3 ? "Normal" : "Red");
	}

	private void UpdateMaterials(int p1, List<ItemInfo> p2)
	{
		GameObjectUtility.SetGameObjectChildrenActiveCount(m_uiCtrl.m_itemCost, p2.Count);
		int childCount = m_uiCtrl.m_itemCost.transform.childCount;
		for (int i = 0; i < childCount && i < p2.Count; i++)
		{
			m_uiCtrl.m_itemCost.transform.GetChild(i).gameObject.GetOrAddComponent<CharacterInnerMatUIController>().ShowView(p1, p2.get_Item(i), OnNeedMaterialClick);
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

	private void OnNeedMaterialClick(CharacterInnerMatUIController p1)
	{
		if (EventOnNeedMaterialClick != null)
		{
			EventOnNeedMaterialClick(p1.ItemInfo);
		}
	}

	private void OnContentLinkTextClick(string p1, string p2)
	{
		Transform transform = m_uiCtrl.m_canvasGroup.transform;
		if (p1.Equals("skill"))
		{
			float width = transform.GetComponent<RectTransform>().rect.width;
			CommonSkillSimpleDescUIController.ShowSkillDesc(p2, transform, new Vector2(0f - width, 0f));
		}
		else if (p1.Equals("buff"))
		{
			float width2 = transform.GetComponent<RectTransform>().rect.width;
			CommonSkillSimpleDescUIController.ShowBuffDesc(p2, transform, new Vector2(0f - width2, 0f));
		}
	}

	private bool ShowFormatSkillDesc(SkillUIInfo p1)
	{
		if (m_uiCtrl.m_descState == null || m_formatDescCtrl == null || p1 == null)
		{
			return false;
		}
		if (!m_formatDescCtrl.ShowFormatDesc(p1.m_desc, p1.m_skillType))
		{
			m_uiCtrl.m_descState.SetToUIStateExtra("Normal");
			return false;
		}
		m_uiCtrl.m_descState.SetToUIStateExtra("Format");
		return true;
	}
}
