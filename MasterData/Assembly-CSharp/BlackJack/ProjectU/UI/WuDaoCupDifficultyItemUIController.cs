using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class WuDaoCupDifficultyItemUIController : UIControllerBase
{
	private int m_difficulty;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./TagImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_currentObj;

	[AutoBind("./LevelGroup/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	public event Action<int> EventOnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_button", OnButtonClick);
	}

	public void UpdateItem(int p1, int p2, int p3)
	{
		m_difficulty = p1;
		m_levelText.SetTextSafely(p1.ToString());
		m_currentObj.SetActiveSafely(p1 == p2);
		if (m_stateCtrl != null)
		{
			m_stateCtrl.SetToUIStateExtra((p1 == p3) ? "Select" : "UnSelect");
		}
	}

	private void OnButtonClick(UIControllerBase p1)
	{
		if (EventOnClick != null)
		{
			EventOnClick(m_difficulty);
		}
	}
}
