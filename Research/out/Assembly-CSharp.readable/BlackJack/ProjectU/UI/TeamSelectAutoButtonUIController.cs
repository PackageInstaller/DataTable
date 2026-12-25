using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TeamSelectAutoButtonUIController : UIControllerBase
{
	public enum EState
	{
		Normal,
		Disable,
		Cancel
	}

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_btn;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	public Action<EState> actionOnClicked;

	private EState m_curState;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.onClick.AddListener(OnClicked);
	}

	private void OnClicked()
	{
		if (actionOnClicked != null)
		{
			actionOnClicked(m_curState);
		}
	}

	public void SetState(EState p1)
	{
		m_curState = p1;
		m_mainStateCtrl.SetToUIStateExtra(GetStateName(p1));
	}

	private string GetStateName(EState p1)
	{
		return p1 switch
		{
			EState.Normal => "Normal", 
			EState.Disable => "Grey", 
			EState.Cancel => "Red", 
			_ => string.Empty, 
		};
	}
}
