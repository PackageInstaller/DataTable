using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HomeXianLinItemBaseCtrl : UIControllerBase
{
	public Action<HomeBuilding> EventOnClick;

	protected HomeBuilding m_building;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_btn;

	public void ShowItem(HomeBuilding p1)
	{
		m_building = p1;
		ShowInternal();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (m_btn != null)
		{
			m_btn.onClick.AddListener(OnClickCb);
		}
	}

	protected void OnClickCb()
	{
		if (EventOnClick != null)
		{
			EventOnClick(m_building);
		}
	}

	protected virtual void ShowInternal()
	{
	}
}
