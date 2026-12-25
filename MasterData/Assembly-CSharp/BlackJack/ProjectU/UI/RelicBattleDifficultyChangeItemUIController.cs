using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class RelicBattleDifficultyChangeItemUIController : UIControllerBase
{
	private int m_difficulty;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./TagImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_curObj;

	[AutoBind("./LevelGroup/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	public event Action<int> EventOnButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_button", OnButtonClick);
	}

	public void UpdateItem(int p1, int p2, int p3)
	{
		m_difficulty = p1;
		m_levelText.SetTextSafely(p1);
		m_curObj.SetActiveSafely(p2 == p1);
		m_stateCtrl.SetToUIStateExtra((p3 == p1) ? "Select" : "UnSelect");
	}

	private void OnButtonClick(UIControllerBase p1)
	{
		if (EventOnButtonClick != null)
		{
			EventOnButtonClick(m_difficulty);
		}
	}
}
