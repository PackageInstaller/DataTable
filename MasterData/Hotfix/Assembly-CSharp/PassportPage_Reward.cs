using System.Collections.Generic;
using Framework.Helper;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class PassportPage_Reward : MonoBehaviour
{
	public NewCommonLoopScrollList loopScrollList;

	public Compenent_PassportRewardItem _targetItem;

	public UIPanel panel_scroll;

	public UIScrollView uIScrollView;

	private List<GameData_PassportReward> _rewardList = new List<GameData_PassportReward>();

	private List<int> _rewardId_free_list = new List<int>();

	private List<int> _rewardId_pay_list = new List<int>();

	private int _level;

	private bool _isAdvance;

	private int _showIndex;

	private int _minIndex;

	private Ctrl_Passport ctrl_Passport;

	public void Show()
	{
		GLMisc.SetActive(transform, in_enable: true);
	}

	public void Hide()
	{
		GLMisc.SetActive(transform, in_enable: false);
	}

	public void RefreshList(List<GameData_PassportReward> passportRewards, List<int> free_list, List<int> pay_list, int level, bool isAdvance)
	{
		_rewardList = passportRewards;
		_rewardId_free_list = free_list;
		_rewardId_pay_list = pay_list;
		_level = level;
		_isAdvance = isAdvance;
		ctrl_Passport = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Passport>();
		loopScrollList.refreshFunc = RefreshRewardItem;
		loopScrollList.RefreshList(_rewardList.Count);
		loopScrollList.AutoMove(GetScrollAutoMoveIndex());
		loopScrollList.PlayShowAnim();
		UpdateTargetItem(isForce: true);
	}

	private void RefreshRewardItem(int dataIndex, Transform trans)
	{
		if (dataIndex >= _rewardList.Count)
		{
			return;
		}
		Compenent_PassportRewardItem component = trans.GetComponent<Compenent_PassportRewardItem>();
		if (component == null)
		{
			return;
		}
		GameData_PassportReward rewardData = _rewardList.get_Item(dataIndex);
		if (rewardData != null)
		{
			component.RefreshData(rewardData, _level, IsFreeGetted(rewardData.Level), IsPayGetted(rewardData.Level), _isAdvance, () =>
			{
				ctrl_Passport.RP_PassportGetReward(rewardData);
			});
		}
	}

	private void LateUpdate()
	{
		UpdateTargetItem();
	}

	private void UpdateTargetItem(bool isForce = false)
	{
		if (_rewardList.Count > 0 || isForce)
		{
			int minIndex = Mathf.CeilToInt((panel_scroll.height + panel_scroll.transform.localPosition.y) / loopScrollList.RowSpace);
			RefreshTargetItem(minIndex, isForce);
		}
	}

	private void RefreshTargetItem(int minIndex, bool isForce = false)
	{
		if (_minIndex == minIndex && !isForce)
		{
			return;
		}
		_minIndex = minIndex;
		int num = -1;
		for (int i = 0; i < _rewardList.Count; i++)
		{
			if (_rewardList.get_Item(i).Target == 1)
			{
				if (i >= _minIndex)
				{
					num = i;
					break;
				}
				num = i;
			}
		}
		if (_showIndex == num && !isForce)
		{
			return;
		}
		_showIndex = num;
		if (_showIndex == -1 || _showIndex >= _rewardList.Count)
		{
			return;
		}
		GameData_PassportReward rewardData = _rewardList.get_Item(_showIndex);
		if (rewardData != null)
		{
			_targetItem.RefreshData(rewardData, _level, IsFreeGetted(rewardData.Level), IsPayGetted(rewardData.Level), _isAdvance, () =>
			{
				ctrl_Passport.RP_PassportGetReward(rewardData);
			});
		}
	}

	private bool IsFreeGetted(int rewardId)
	{
		return _rewardId_free_list.Contains(rewardId);
	}

	private bool IsPayGetted(int rewardId)
	{
		return _rewardId_pay_list.Contains(rewardId);
	}

	private int GetScrollAutoMoveIndex()
	{
		int result = 0;
		for (int i = 0; i < _rewardList.Count; i++)
		{
			int level = _rewardList.get_Item(i).Level;
			if (!_rewardId_free_list.Contains(level) || (_isAdvance && !_rewardId_pay_list.Contains(level)))
			{
				break;
			}
			result = i;
		}
		return result;
	}
}
