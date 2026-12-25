using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CaveRaidSliderItemUIController : UIControllerBase
{
	public enum EState
	{
		NotArrived,
		Arrived,
		Completed
	}

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private RectTransform m_rTrans;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void UpdateView()
	{
	}

	public void SetHorzRatePos(float p1)
	{
		m_rTrans.anchorMin = new Vector2(p1, m_rTrans.anchorMin.y);
		m_rTrans.anchorMax = new Vector2(p1, m_rTrans.anchorMax.y);
		m_rTrans.anchoredPosition = Vector2.zero;
	}

	public void SetState(EState p1, bool p2 = false, bool p3 = true, Action<bool> p4 = null)
	{
		m_mainStateCtrl.SetToUIStateExtra(GetStateName(p1), p2, p3, p4);
	}

	private string GetStateName(EState p1)
	{
		return p1 switch
		{
			EState.Arrived => "Now", 
			EState.Completed => "Complete", 
			EState.NotArrived => "Future", 
			_ => string.Empty, 
		};
	}
}
