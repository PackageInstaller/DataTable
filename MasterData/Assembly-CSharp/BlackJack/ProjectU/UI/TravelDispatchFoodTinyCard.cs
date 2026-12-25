using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TravelDispatchFoodTinyCard : UIControllerBase
{
	public enum State
	{
		None,
		add,
		dish,
		Lock
	}

	public int m_slot = -1;

	public State m_state;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnCard;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_foodIcon;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void SetActive(bool p1)
	{
		gameObject.SetActiveSafely(p1);
		if (!p1)
		{
			m_slot = -1;
			SetState(State.None);
		}
	}

	public void SetCardClickListener(Action<UIControllerBase> p1)
	{
		SetButtonClickListener("m_btnCard", p1);
	}

	public void SetState(State p1)
	{
		m_state = p1;
		if (p1 != State.None)
		{
			m_stateCtrl.SetToUIStateExtra(p1.ToString());
		}
	}

	public void SetFoodInfo(ConfigDataItemInfo p1)
	{
		m_foodIcon.sprite = ((p1 == null) ? null : AssetUtility.GetSprite(p1.ItemIcon));
	}
}
