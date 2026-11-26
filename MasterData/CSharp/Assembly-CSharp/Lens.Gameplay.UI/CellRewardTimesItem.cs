using System;
using Azur.Gameplay.UI;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellRewardTimesItem : UIModule
{
	private const string TXT_W = "textW";

	private const string TXT_G = "textG";

	private const string ACTIVE_W = "wObj";

	private const string ACTIVE_G = "gObj";

	private const string ACTIVE_LINE = "line";

	private const string ON_CLICK_ITEM = "onClick";

	private LTextMeshProUGUIBinderWrap<string> m_txtW;

	private LTextMeshProUGUIBinderWrap<string> m_txtG;

	private GameObjectBinderWrapBool m_activeW;

	private GameObjectBinderWrapBool m_activeG;

	private GameObjectBinderWrapBool m_activeLine;

	private LButtonBinderWrap<UnityAction> m_onClickItem;

	private Action<int> m_callBack;

	private int m_index;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtW = new LTextMeshProUGUIBinderWrap<string>("textW", bind);
		m_txtG = new LTextMeshProUGUIBinderWrap<string>("textG", bind);
		m_activeW = new GameObjectBinderWrapBool("wObj", bind);
		m_activeG = new GameObjectBinderWrapBool("gObj", bind);
		m_activeLine = new GameObjectBinderWrapBool("line", bind);
		m_onClickItem = new LButtonBinderWrap<UnityAction>("onClick", bind);
	}

	public override void Created()
	{
		m_onClickItem.Add = OnClickItem;
	}

	public override void OnClose()
	{
		m_onClickItem.Remove = OnClickItem;
		base.OnClose();
	}

	public void OnRefresh(int index, string textW, string textG, bool isFocus, bool isLine, Action<int> callBack)
	{
		m_index = index;
		m_txtW.Value = textW;
		m_txtG.Value = textG;
		m_activeLine.Value = isLine;
		m_callBack = callBack;
		OnSetFocus(isFocus);
	}

	public void OnSetFocus(bool isFocus)
	{
		if (isFocus)
		{
			m_activeW.Value = true;
			m_activeG.Value = false;
		}
		else
		{
			m_activeW.Value = false;
			m_activeG.Value = true;
		}
	}

	private void OnClickItem()
	{
		m_callBack?.Invoke(m_index);
	}
}
