using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UI_ExploreReward : UIBase
{
	private static readonly Vector3 REWARD_INIT_POS = new Vector3(-466f, 390f, 0f);

	private static readonly Vector3 REWARD_MOVE_INTERVAL = new Vector3(0f, 110f, 0f);

	private static readonly float REWARD_SHOW_DURATION = 0.3f;

	public UIGrid uiGrid_reward;

	private List<UIComponent_exploreReward> _listReward = new List<UIComponent_exploreReward>();

	private int _index;

	private float _startTime;

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	protected override void setupDelegateCmd()
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ExploreReward_AddReward>(CallBack_AddRewards);
		_startTime = 0f;
	}

	protected override void UIUpdate()
	{
		base.UIUpdate();
		if (_index < _listReward.Count && Time.time - _startTime >= REWARD_SHOW_DURATION)
		{
			if (_index > 0)
			{
				Vector3 localPosition = uiGrid_reward.transform.localPosition;
				TweenPosition tweenPosition = TweenPosition.Begin(uiGrid_reward.gameObject, 0.1f, localPosition + REWARD_MOVE_INTERVAL);
				int index = _index;
				tweenPosition.SetOnFinished(() =>
				{
					if (_listReward != null && index < _listReward.Count && _listReward.get_Item(index) != null)
					{
						_listReward.get_Item(index).Play();
					}
				});
			}
			else
			{
				_listReward.get_Item(_index).Play();
			}
			_startTime = Time.time;
			_index++;
		}
		if (_listReward != null && _listReward.Count > 0 && _index >= _listReward.Count && _listReward.get_Item(_listReward.Count - 1).Faded)
		{
			_index = 0;
			ClearComponent();
			ResetPanelPosition();
		}
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ExploreReward_AddReward>(CallBack_AddRewards);
		_index = 0;
		ClearComponent();
	}

	public void ResetPanelPosition()
	{
		uiGrid_reward.transform.localPosition = REWARD_INIT_POS;
	}

	public void ClearComponent()
	{
		for (int i = 0; i < _listReward.Count; i++)
		{
			GLMisc.ReleaseUIComponent(_listReward.get_Item(i));
		}
		_listReward.Clear();
	}

	public void CallBack_AddRewards(List<VecInt2> listReward)
	{
		if (listReward != null)
		{
			for (int i = 0; i < listReward.Count; i++)
			{
				CreateComponent(listReward.get_Item(i));
			}
			uiGrid_reward.Reposition();
		}
	}

	private void CreateComponent(VecInt2 reward)
	{
		UIComponent_exploreReward uIComponent = GLMisc.GetUIComponent<UIComponent_exploreReward>(Name_UIComponent.UIComponent_exploreReward, uiGrid_reward.transform);
		if (!(uIComponent == null))
		{
			uIComponent.RefreshData(reward);
			_listReward.Add(uIComponent);
		}
	}
}
