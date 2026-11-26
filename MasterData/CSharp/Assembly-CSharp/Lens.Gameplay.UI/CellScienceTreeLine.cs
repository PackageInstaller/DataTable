using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Framework.Utility;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellScienceTreeLine : UIModule
{
	private const string STAR_COLOR = "starColor";

	private const string LINE_COLOR = "lineColor";

	private LImageBinderWrapColor m_starColor;

	private LImageBinderWrapColor m_lineColor;

	private const string LINE = "line";

	private const string STAR = "star";

	private RectTransform m_line;

	private RectTransform m_star;

	private static readonly Color ColorLockStar = LuaUtility.ParseHtmlStringColor("#c9bcaf");

	private CellScienceTreeLineData m_data;

	public int lineId;

	public CellScienceTreeLineData data => m_data;

	public override void BindComponent()
	{
		base.BindComponent();
		m_line = bind.GetComponent<RectTransform>("line");
		m_star = bind.GetComponent<RectTransform>("star");
		m_starColor = new LImageBinderWrapColor("starColor", bind);
		m_lineColor = new LImageBinderWrapColor("lineColor", bind);
	}

	public override void Created()
	{
	}

	public void Refresh(CellScienceTreeLineData data)
	{
		m_data = data;
		ApplyData();
	}

	public void SetLength(float length)
	{
		m_line.sizeDelta = new Vector2(length, m_line.sizeDelta.y);
	}

	public void Clear()
	{
		m_data = null;
	}

	private void ApplyData()
	{
		if (m_data != null && bind != null)
		{
			RefreshLine();
			RefreshStar();
		}
	}

	private void RefreshLine()
	{
	}

	private void RefreshStar()
	{
		m_star.gameObject.ActiveTrans(m_data.hasStar);
	}
}
