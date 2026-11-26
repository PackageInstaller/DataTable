using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellMainMenuLeftTopButton : UIModule
{
	protected const string ONCLICK_BTN = "onclick_btn";

	protected const string IMG_ICON = "img_icon";

	protected const string IMG_ICON_SHADOW = "img_icon_shadow";

	protected const string ACTIVE_REDOT = "active_redot";

	protected const string ACTIVE_LINE = "active_line";

	protected const string TEXT_ICON = "text_icon";

	protected LButtonBinderWrap<UnityAction> m_onclickBtn;

	protected LImageBinderWrap<string> m_imgIcon;

	protected LImageBinderWrap<string> m_imgIconShadow;

	protected GameObjectBinderWrapBool m_activeRedot;

	protected GameObjectBinderWrapBool m_activeLine;

	protected LTextMeshProUGUIBinderWrap<string> m_textIcon;

	public static readonly Dictionary<int, string> SystemId2LuaRedDotDic = new Dictionary<int, string> { { 59, "Announcement" } };

	public static readonly Dictionary<int, string> SystemId2CppRedDotDic = new Dictionary<int, string>
	{
		{ 15, "Mail" },
		{ 32, "Setting" }
	};

	public int m_systemId;

	private string m_boundCppRedDot;

	private string m_boundLuaRedDot;

	public override void BindComponent()
	{
		base.BindComponent();
		m_onclickBtn = new LButtonBinderWrap<UnityAction>("onclick_btn", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_imgIconShadow = new LImageBinderWrap<string>("img_icon_shadow", bind);
		m_activeRedot = new GameObjectBinderWrapBool("active_redot", bind);
		m_activeLine = new GameObjectBinderWrapBool("active_line", bind);
		m_textIcon = new LTextMeshProUGUIBinderWrap<string>("text_icon", bind);
	}

	public override void Created()
	{
		m_onclickBtn.Add = OnBtnClick;
	}

	public void Refresh(int systemId, bool isLast)
	{
		ClearRedDot();
		m_systemId = systemId;
		TDEscLefttopButtons data = TDBaseTable<TDEscLefttopButtonsTable, TDEscLefttopButtons, int>.GetData(systemId);
		if (data.icon != null && data.icon.Length != 0 && !string.IsNullOrEmpty(data.icon[0]))
		{
			m_imgIcon.Value = data.icon[0];
			m_imgIconShadow.Value = data.icon[0];
		}
		m_textIcon.Value = data.comment.value;
		m_activeLine.Value = !isLast;
		InitRedDot();
	}

	public void TriggerClick()
	{
		OnBtnClick();
	}

	public override void OnClose()
	{
		ClearRedDot();
		base.OnClose();
	}

	private void OnBtnClick()
	{
		LuaShitManager.SystemBreakManager.DoAction("jumpTo", m_systemId);
	}

	private void InitRedDot()
	{
		GameObject gameObject = m_activeRedot.bindData.obj as GameObject;
		if (!(gameObject == null))
		{
			m_activeRedot.Value = false;
			if (SystemId2LuaRedDotDic.TryGetValue(m_systemId, out var value))
			{
				LuaShitManager.ReddotManager.DoAction("registerReddot", gameObject.transform as RectTransform, value);
				m_boundLuaRedDot = value;
			}
			if (SystemId2CppRedDotDic.TryGetValue(m_systemId, out var value2))
			{
				AzurWorld.RedDotMgr.BindRedDotRenderer(value2, gameObject);
				m_boundCppRedDot = value2;
			}
		}
	}

	private void ClearRedDot()
	{
		if (!string.IsNullOrEmpty(m_boundCppRedDot))
		{
			AzurWorld.RedDotMgr.UnBindRedDotRenderer(m_boundCppRedDot);
			m_boundCppRedDot = null;
		}
		m_boundLuaRedDot = null;
	}
}
