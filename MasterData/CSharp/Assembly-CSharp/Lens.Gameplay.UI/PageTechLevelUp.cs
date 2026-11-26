using System;
using Azur.Gameplay;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("pageTechLevelUp")]
public class PageTechLevelUp : Page
{
	private const string TXT_LEVEL = "txt_level";

	private const string TXT_CONTENT = "txt_content";

	private const string COLOR_CONTENT = "color_content";

	private const string IMG_LINE1 = "img_line1";

	private const string IMG_LINE2 = "img_line2";

	private LTextMeshProUGUIBinderWrap<string> m_txtLevel;

	private LTextMeshProUGUIBinderWrap<string> m_txtContent;

	private LTextMeshProUGUIBinderWrap<string> m_colorContent;

	private LImageBinderWrap<string> m_imgLine1;

	private LImageBinderWrap<string> m_imgLine2;

	private const string ANIMATION = "animation";

	private const string PAGE_TECH_LEVEL_UP = "pageTechLevelUp";

	private Animation m_animation;

	private LBlurBackground m_pageTechLevelUp;

	private const string AUTO_CLOSE_TIMER = "autoClose";

	private const float AUTO_CLOSE_DELAY = 1.3f;

	private static readonly string[] s_txtColorStyle = new string[5] { null, "FFA6A6", "BCF6DE", "C4E8FF", "FBDD95" };

	private static readonly string[] s_animName = new string[5] { null, "anim_science_levelup_red", "anim_science_levelup_green", "anim_science_levelup_blue", "anim_science_levelup_yellow" };

	private static readonly string[] s_lineName = new string[5] { null, "UI/Atlas/HomeScience/tex_battlepass_lvup_bg_02_red.png", "UI/Atlas/HomeScience/tex_battlepass_lvup_bg_02_green.png", "UI/Atlas/HomeScience/tex_battlepass_lvup_bg_02_blue.png", "UI/Atlas/HomeScience/tex_battlepass_lvup_bg_02_yellow.png" };

	private TimerComponent m_timer;

	private int m_techType;

	private int m_level;

	private Action m_closeCB;

	public override void BindComponent()
	{
		base.BindComponent();
		m_animation = bind.GetComponent<Animation>("animation");
		m_pageTechLevelUp = bind.GetComponent<LBlurBackground>("pageTechLevelUp");
		m_txtLevel = new LTextMeshProUGUIBinderWrap<string>("txt_level", bind);
		m_txtContent = new LTextMeshProUGUIBinderWrap<string>("txt_content", bind);
		m_colorContent = new LTextMeshProUGUIBinderWrap<string>("color_content", bind);
		m_imgLine1 = new LImageBinderWrap<string>("img_line1", bind);
		m_imgLine2 = new LImageBinderWrap<string>("img_line2", bind);
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
	}

	public override void OnClose()
	{
		base.OnClose();
		m_timer?.ClearTimer();
		if (m_closeCB != null)
		{
			m_closeCB();
			m_closeCB = null;
		}
	}

	public override void OnOpen()
	{
		base.OnOpen();
		if (!(options is PageTechLevelUpOptions pageTechLevelUpOptions))
		{
			MJLog.LogError("PageTechLevelUp | UI Options类型错误");
			return;
		}
		m_techType = pageTechLevelUpOptions.techType;
		m_level = pageTechLevelUpOptions.level;
		m_closeCB = pageTechLevelUpOptions.closeCB;
		UpdatePage();
		m_timer?.RemoveTimer("autoClose");
		m_timer?.AddTimerOnce("autoClose", OnAutoClose, 1.3f);
	}

	private void UpdatePage()
	{
		int validTypeIndex = GetValidTypeIndex(m_techType);
		string value = TDWordsTable.Get("ui_home_technology_level_upgrade", TDBaseTable<TDHomeTechnologyTypeTable, TDHomeTechnologyType, int>.GetData(validTypeIndex).technologyName.ToString());
		m_txtContent.Value = value;
		m_txtLevel.Value = m_level.ToString();
		m_colorContent.Value = s_txtColorStyle[validTypeIndex];
		m_imgLine1.Value = s_lineName[validTypeIndex];
		m_imgLine2.Value = s_lineName[validTypeIndex];
		if (m_animation != null)
		{
			m_animation.Play(s_animName[validTypeIndex]);
		}
	}

	private void OnAutoClose(float dt)
	{
		UIManager.Close(name);
	}

	private static int GetValidTypeIndex(int techType)
	{
		if (techType <= 0 || techType >= s_txtColorStyle.Length)
		{
			return 1;
		}
		return techType;
	}
}
