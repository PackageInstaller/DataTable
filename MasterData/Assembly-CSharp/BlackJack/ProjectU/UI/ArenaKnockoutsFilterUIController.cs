using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class ArenaKnockoutsFilterUIController : UIControllerBase
{
	public ArenaKnockoutsGroupType m_selectGroupType = ArenaKnockoutsGroupType.GroupA;

	public List<ButtonEx> m_teamBtns;

	[AutoBind("./Detail/AToZGroup/FinalCard", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_finalCard;

	[AutoBind("./Detail/AToZGroup/Viewport/Content/TeamA", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_teamA;

	[AutoBind("./Detail/AToZGroup/Viewport/Content/TeamB", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_teamB;

	[AutoBind("./Detail/AToZGroup/Viewport/Content/TeamC", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_teamC;

	[AutoBind("./Detail/AToZGroup/Viewport/Content/TeamD", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_teamD;

	[AutoBind("./Detail/AToZGroup/Viewport/Content/TeamE", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_teamE;

	[AutoBind("./Detail/AToZGroup/Viewport/Content/TeamF", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_teamF;

	[AutoBind("./Detail/AToZGroup/Viewport/Content/TeamG", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_teamG;

	[AutoBind("./Detail/AToZGroup/Viewport/Content/TeamH", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_teamH;

	[AutoBind("./Detail/AToZGroup/Viewport/Content/TeamI", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_teamI;

	[AutoBind("./Detail/AToZGroup/Viewport/Content/TeamJ", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_teamJ;

	[AutoBind("./Detail/AToZGroup/Viewport/Content/TeamK", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_teamK;

	[AutoBind("./Detail/AToZGroup/Viewport/Content/TeamL", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_teamL;

	[AutoBind("./Detail/AToZGroup/Viewport/Content/TeamM", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_teamM;

	[AutoBind("./Detail/AToZGroup/Viewport/Content/TeamN", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_teamN;

	[AutoBind("./Detail/AToZGroup/Viewport/Content/TeamO", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_teamO;

	[AutoBind("./Detail/AToZGroup/Viewport/Content/TeamP", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_teamP;

	[AutoBind("./Detail/AToZGroup/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_closeButton;

	public event Action<ArenaKnockoutsGroupType> EventOnTeamBtnClick;

	public event Action EventOnCloseFilterBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		Init();
		SetButtonActive(ArenaKnockoutsGroupType.GroupA, p2: true);
	}

	public void SetButtonSelectUI(ArenaKnockoutsGroupType p1)
	{
		if (p1 != m_selectGroupType)
		{
			SetButtonActive(m_selectGroupType, p2: false);
			SetButtonActive(p1, p2: true);
			m_selectGroupType = p1;
		}
	}

	public void SetPlayerTag(ArenaKnockoutsGroupType p1)
	{
		int num = (int)p1;
		for (int i = 1; i < 17; i++)
		{
			Transform p2 = m_teamBtns.get_Item(i).transform.Find("LableGroup");
			if (num == i)
			{
				p2.SetActiveSafely(p2: true);
			}
			else
			{
				p2.SetActiveSafely(p2: false);
			}
		}
		Debug.Log($"ArenaKnockouts SetPlayerTag： {p1.ToString()}");
	}

	private void Init()
	{
		m_teamBtns = new List<ButtonEx>
		{
			m_finalCard, m_teamA, m_teamB, m_teamC, m_teamD, m_teamE, m_teamF, m_teamG, m_teamH, m_teamI,
			m_teamJ, m_teamK, m_teamL, m_teamM, m_teamN, m_teamO, m_teamP
		};
		for (int i = 0; i < m_teamBtns.Count; i++)
		{
			m_teamBtns.get_Item(i).OnClick.RemoveAllListeners();
			int i2 = i;
			m_teamBtns.get_Item(i).OnClick.AddListener(() =>
			{
				if (EventOnTeamBtnClick != null)
				{
					EventOnTeamBtnClick((ArenaKnockoutsGroupType)i2);
				}
			});
		}
		m_closeButton.OnClick.AddListener(() =>
		{
			if (EventOnCloseFilterBtnClick != null)
			{
				EventOnCloseFilterBtnClick();
			}
		});
	}

	private void SetButtonActive(ArenaKnockoutsGroupType p1, bool p2)
	{
		m_teamBtns.get_Item((int)p1).GetComponent<CommonUIStateController>().SetToUIStateExtra(p2 ? "Active" : "Inactive");
	}
}
