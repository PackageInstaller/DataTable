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

	public void SetHorzRatePos(float _1)
	{
		m_rTrans.anchorMin = new Vector2(_1, m_rTrans.anchorMin.y);
		m_rTrans.anchorMax = new Vector2(_1, m_rTrans.anchorMax.y);
		m_rTrans.anchoredPosition = Vector2.zero;
	}

	public void SetState(EState _1, bool _1 = false, bool _1 = true, Action<bool> _1 = null)
	{
		m_mainStateCtrl.SetToUIStateExtra(GetStateName(_1), _1, _1, _1);
	}

	private string GetStateName(EState _1)
	{
		return _1 switch
		{
			EState.Arrived => "Now", 
			EState.Completed => "Complete", 
			EState.NotArrived => "Future", 
			_ => string.Empty, 
		};
	}
}
