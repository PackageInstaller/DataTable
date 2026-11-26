using System.Collections.Generic;
using Azur.Gameplay.Condition;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellScienceConditon : UIModule
{
	private struct StyleConfig
	{
		public string bgEnable;

		public string bgDisable;

		public Color textEnableColor;

		public Color textDisableColor;
	}

	private const string BG = "bg";

	private LImageBinderWrap<string> m_bg;

	private const string DESC = "desc";

	private const string GOU = "gou";

	private const string CHA = "cha";

	private LTextMeshProUGUI m_desc;

	private LImage m_gou;

	private LImage m_cha;

	private List<int> conditionParam;

	private int style;

	private int condId;

	private static readonly List<StyleConfig> STYLE_LIST = InitialStyleList();

	public override void BindComponent()
	{
		base.BindComponent();
		m_desc = bind.GetComponent<LTextMeshProUGUI>("desc");
		m_gou = bind.GetComponent<LImage>("gou");
		m_cha = bind.GetComponent<LImage>("cha");
		m_bg = new LImageBinderWrap<string>("bg", bind);
	}

	private static List<StyleConfig> InitialStyleList()
	{
		return new List<StyleConfig>
		{
			new StyleConfig
			{
				bgEnable = "Assets/Arts/UI/Page/HomeScience/tex_home_technology02_bg02_s.png",
				bgDisable = "Assets/Arts/UI/Page/HomeScience/tex_home_technology02_bg03_s.png",
				textEnableColor = LuaUtility.ParseHtmlStringColor("#94A175"),
				textDisableColor = LuaUtility.ParseHtmlStringColor("#FAF7F4")
			}
		};
	}

	public override void Created()
	{
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	public override void OnClose()
	{
		base.OnClose();
		if (condId != 0)
		{
			AzurWorld.ConditionMgr.Free(condId);
			condId = 0;
		}
	}

	public void SetData(List<int> conditionParam, int style = 0)
	{
		if (condId != 0)
		{
			AzurWorld.ConditionMgr.Free(condId);
			condId = 0;
		}
		this.conditionParam = conditionParam;
		this.style = style;
		Refresh();
	}

	public void Refresh()
	{
		if (bind == null)
		{
			return;
		}
		ConditionManager conditionMgr = AzurWorld.ConditionMgr;
		if (condId == 0)
		{
			TDCommonCondition data = TDBaseTable<TDCommonConditionTable, TDCommonCondition, int>.GetData(conditionParam.get_Item(0));
			condId = conditionMgr.CreateCond(conditionParam, data.descShow.ToString(), null);
		}
		IWorldCond cond = conditionMgr.GetCond(condId);
		if (cond != null)
		{
			bool flag = cond.CheckCond();
			m_desc.text = cond.ShowMsg();
			m_gou.gameObject.ActiveTrans(flag);
			m_cha.gameObject.ActiveTrans(!flag);
			if (flag)
			{
				m_bg.Value = STYLE_LIST.get_Item(style).bgEnable;
				m_desc.color = STYLE_LIST.get_Item(style).textEnableColor;
			}
			else
			{
				m_bg.Value = STYLE_LIST.get_Item(style).bgDisable;
				m_desc.color = STYLE_LIST.get_Item(style).textDisableColor;
			}
		}
	}
}
