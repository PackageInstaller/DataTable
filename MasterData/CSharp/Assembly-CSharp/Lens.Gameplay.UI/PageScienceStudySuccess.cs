using System;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Utility;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("pageScienceStudySuccess")]
public class PageScienceStudySuccess : Page
{
	private const string ON_CLICK_CLOSE = "onClick_close";

	private const string GO_MASK = "goMask";

	private const string GO_LEFT_NAME = "go_leftName";

	private const string GO_MID_IMG = "go_midImg";

	private const string GO_RIGHT_NAME = "go_rightName";

	private const string TEXT_LEFT_NAME = "text_leftName";

	private const string TEXT_RIGHT_NAME = "text_rightName";

	private const string TEXT_DESC = "text_desc";

	private const string IMG_TECH_TYPE = "img_techType";

	private const string IMG_TECH = "img_tech";

	private const string GO_MID_NAME = "go_midName";

	private const string TEXT_MID_NAME = "text_midName";

	private LButtonBinderWrap<UnityAction> m_onClickClose;

	private GameObjectBinderWrapBool m_goMask;

	private GameObjectBinderWrapBool m_goLeftName;

	private GameObjectBinderWrapBool m_goMidImg;

	private GameObjectBinderWrapBool m_goRightName;

	private LTextMeshProUGUIBinderWrap<string> m_textLeftName;

	private LTextMeshProUGUIBinderWrap<string> m_textRightName;

	private LTextMeshProUGUIBinderWrap<string> m_textDesc;

	private LImageBinderWrap<string> m_imgTechType;

	private LImageBinderWrap<string> m_imgTech;

	private GameObjectBinderWrapBool m_goMidName;

	private LTextMeshProUGUIBinderWrap<string> m_textMidName;

	private const string LearnSound = "Play_SFX_System_UI_Tech_Learned";

	private const int TechTplIdLevelFactor = 1000;

	private int m_techTreeId;

	private Action m_callback;

	private static readonly Color ColorEnableGreen = LuaUtility.ParseHtmlStringColor("#3C9129");

	public override void BindComponent()
	{
		base.BindComponent();
		m_onClickClose = new LButtonBinderWrap<UnityAction>("onClick_close", bind);
		m_goMask = new GameObjectBinderWrapBool("goMask", bind);
		m_goLeftName = new GameObjectBinderWrapBool("go_leftName", bind);
		m_goMidImg = new GameObjectBinderWrapBool("go_midImg", bind);
		m_goRightName = new GameObjectBinderWrapBool("go_rightName", bind);
		m_textLeftName = new LTextMeshProUGUIBinderWrap<string>("text_leftName", bind);
		m_textRightName = new LTextMeshProUGUIBinderWrap<string>("text_rightName", bind);
		m_textDesc = new LTextMeshProUGUIBinderWrap<string>("text_desc", bind);
		m_imgTechType = new LImageBinderWrap<string>("img_techType", bind);
		m_imgTech = new LImageBinderWrap<string>("img_tech", bind);
		m_goMidName = new GameObjectBinderWrapBool("go_midName", bind);
		m_textMidName = new LTextMeshProUGUIBinderWrap<string>("text_midName", bind);
	}

	public override void Created()
	{
		m_onClickClose.Add = OnClickClose;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		RegisterStoryEvent();
		ApplyOptions(options);
		ShowItem(m_techTreeId);
	}

	public override void OnOpen()
	{
		base.OnOpen();
		GameAudioManager.PlaySound("Play_SFX_System_UI_Tech_Learned");
	}

	public override void OnClose()
	{
		UnregisterStoryEvent();
		base.OnClose();
		m_callback?.Invoke();
	}

	private void ApplyOptions(UIOptions option)
	{
		if (option is PageScienceStudySuccessOptions pageScienceStudySuccessOptions)
		{
			m_techTreeId = pageScienceStudySuccessOptions.techTreeId;
			m_callback = pageScienceStudySuccessOptions.callback;
		}
		else if (option is LuaUIOptions { table: not null, table: var table })
		{
			if (table.ContainsKey("techTreeId"))
			{
				m_techTreeId = table.Get<int>("techTreeId");
			}
			if (table.ContainsKey("callback"))
			{
				m_callback = table.Get<Action>("callback");
			}
		}
	}

	private void RegisterStoryEvent()
	{
		EventAdapter<EStoryEvent>.instance.RegisterEvent(EStoryEvent.StoryStart, OnStoryStart);
	}

	private void UnregisterStoryEvent()
	{
		if (EventAdapter<EStoryEvent>.instance != null)
		{
			EventAdapter<EStoryEvent>.instance.UnregisterEvent(EStoryEvent.StoryStart, OnStoryStart);
		}
	}

	private void OnStoryStart(EStoryEvent id, VarList args)
	{
		UIManager.Close(name);
	}

	private void OnClickClose()
	{
		UIManager.Close(name);
	}

	private void ShowItem(int techTreeId)
	{
		if (bind == null || techTreeId <= 0)
		{
			return;
		}
		TechnologyStore store = TechnologyStore.GetStore();
		int num = store?.getCurTechnologyLevelById(techTreeId) ?? 0;
		int technologyTplId = store.GetTechnologyTplId(techTreeId, num);
		TDHomeTechnology tDHomeTechnology = ((technologyTplId > 0) ? TDBaseTable<TDHomeTechnologyTable, TDHomeTechnology, int>.GetData(technologyTplId) : default(TDHomeTechnology));
		if (!(tDHomeTechnology == default(TDHomeTechnology)))
		{
			if (num == 1)
			{
				m_goLeftName.Value = false;
				m_goMidImg.Value = false;
				m_goRightName.Value = false;
				m_goMidName.Value = true;
				m_textMidName.Value = tDHomeTechnology.objName.ToString();
			}
			else if (num > 1)
			{
				m_goLeftName.Value = true;
				m_goMidImg.Value = true;
				m_goRightName.Value = true;
				m_goMidName.Value = false;
				int level = num - 1;
				int level2 = num;
				int technologyTplId2 = store.GetTechnologyTplId(techTreeId, level);
				int technologyTplId3 = store.GetTechnologyTplId(techTreeId, level2);
				TDHomeTechnology tDHomeTechnology2 = ((technologyTplId2 > 0) ? TDBaseTable<TDHomeTechnologyTable, TDHomeTechnology, int>.GetData(technologyTplId2) : default(TDHomeTechnology));
				TDHomeTechnology tDHomeTechnology3 = ((technologyTplId3 > 0) ? TDBaseTable<TDHomeTechnologyTable, TDHomeTechnology, int>.GetData(technologyTplId3) : default(TDHomeTechnology));
				m_textLeftName.Value = ((tDHomeTechnology2 != default(TDHomeTechnology)) ? tDHomeTechnology2.objName.ToString() : string.Empty);
				m_textRightName.Value = ((tDHomeTechnology3 != default(TDHomeTechnology)) ? tDHomeTechnology3.objName.ToString() : string.Empty);
			}
			else
			{
				m_goLeftName.Value = false;
				m_goMidImg.Value = false;
				m_goRightName.Value = false;
				m_goMidName.Value = false;
			}
			m_textDesc.Value = GetTechnologyBuffDesc(tDHomeTechnology, isActive: true);
			TDHomeTechnologyTree data = TDBaseTable<TDHomeTechnologyTreeTable, TDHomeTechnologyTree, int>.GetData(techTreeId);
			TDHomeTechnologyType tDHomeTechnologyType = ((data != default(TDHomeTechnologyTree)) ? TDBaseTable<TDHomeTechnologyTypeTable, TDHomeTechnologyType, int>.GetData(data.category) : default(TDHomeTechnologyType));
			m_imgTechType.Value = ((tDHomeTechnologyType != default(TDHomeTechnologyType) && tDHomeTechnologyType.technologyCurrencyPageIcon != null && tDHomeTechnologyType.technologyCurrencyPageIcon.Length != 0) ? tDHomeTechnologyType.technologyCurrencyPageIcon[0] : string.Empty);
			m_imgTech.Value = ((data != default(TDHomeTechnologyTree) && data.icon != null && data.icon.Length != 0) ? data.icon[0] : string.Empty);
		}
	}

	private string GetTechnologyBuffDesc(TDHomeTechnology techTpl, bool isActive)
	{
		if (techTpl.buffId.Count == 0)
		{
			return string.Empty;
		}
		TDHomeBuff data = TDBaseTable<TDHomeBuffTable, TDHomeBuff, int>.GetData(techTpl.buffId.get_Item(0));
		string text = (isActive ? $"<color=${ColorEnableGreen}>{{0}}</color>" : "{0}");
		switch (data.type)
		{
		case 1:
			text = string.Format(text, techTpl.buffParams.get_Item(0).get_Item(0));
			break;
		case 2:
			text = string.Format(text, ((float)techTpl.buffParams.get_Item(0).get_Item(0) / 100f).ToString("G"));
			break;
		case 3:
			text = string.Format(text, techTpl.buffParams.get_Item(0).get_Item(0));
			break;
		case 4:
			text = string.Format(text, techTpl.buffParams.get_Item(0).get_Item(0));
			break;
		}
		return string.Format(techTpl.effectDescription.value, text);
	}
}
