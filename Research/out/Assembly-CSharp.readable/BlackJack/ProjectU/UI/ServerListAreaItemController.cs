using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ServerListAreaItemController : UIControllerBase
{
	public Action<int> EventOnAreaSelected;

	private LoginUIServerInfo.AreaInfo m_areaInfo;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_confirm;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_uiState;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_root;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_areaName;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_confirm", OnConfirm);
	}

	public void UpdateInfo(LoginUIServerInfo.AreaInfo p1)
	{
		m_areaInfo = p1;
		m_areaName.text = p1.m_areaName;
	}

	public void Select(int p1)
	{
		Select(m_areaInfo.m_areaId == p1);
	}

	public void Select(bool p1)
	{
		if (p1)
		{
			m_uiState.SetToUIStateExtra("Select");
		}
		else
		{
			m_uiState.SetToUIStateExtra("Unselect");
		}
	}

	private void OnConfirm(UIControllerBase p1)
	{
		if (EventOnAreaSelected != null)
		{
			EventOnAreaSelected(m_areaInfo.m_areaId);
		}
	}
}
