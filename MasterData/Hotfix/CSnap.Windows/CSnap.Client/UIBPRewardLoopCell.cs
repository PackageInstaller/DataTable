using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Model;
using ProtoObject;
using cfg.common;

namespace CSnap.Client;

public class UIBPRewardLoopCell : AUILoopCell
{
	private MonoUIBPTwoRewardItem _monoData;

	private ComItem _normalRewad;

	private ComItem _HighRewad1;

	private ComItem _HighRewad2;

	private int[] _itemSlots = new int[3];

	private ModelBP _modelBP;

	private BPRewardCellData _cellData;

	private ActivityBpInfos _modelBPData;

	public override void OnInitCell()
	{
		if (_monoData == null)
		{
			_monoData = gameObject.GetComponent<MonoUIBPTwoRewardItem>();
		}
		if (_normalRewad == null)
		{
			_normalRewad = _monoData.transNormalComItem.GetComponent<ComItem>();
		}
		if (_HighRewad1 == null)
		{
			_HighRewad1 = _monoData.transHighComItem1.GetComponent<ComItem>();
		}
		if (_HighRewad2 == null)
		{
			_HighRewad2 = _monoData.transHighComItem2.GetComponent<ComItem>();
		}
		if (_modelBP == null)
		{
			_modelBP = ModelFacade4Lobby.GetModel<ModelBP>();
		}
		_normalRewad.SetClickItemAction(() =>
		{
			OnClickItem(0);
		});
		_HighRewad1.SetClickItemAction(() =>
		{
			OnClickItem(1);
		});
		_HighRewad2.SetClickItemAction(() =>
		{
			OnClickItem(2);
		});
	}

	public override void OnReleaseCell()
	{
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		_cellData = (BPRewardCellData)dataList.get_Item(index);
		_monoData.txtLv.SetText("Lv." + _cellData.level);
		_modelBPData = _modelBP.GetBPData(_cellData.actId);
		RefreshItem();
		RefreshState();
	}

	private void RefreshItem()
	{
		Array.Clear(_itemSlots, 0, _itemSlots.Length);
		if (_cellData.bpIds.Count > 0)
		{
			int num = 0;
			int num2 = 0;
			using (Dictionary<int, int>.Enumerator enumerator = PbConfigManager.GetTables().TbBPReward.Get(_cellData.bpIds.get_Item(0), _cellData.level).Reward.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					KeyValuePair<int, int> current = enumerator.Current;
					num = current.Key;
					num2 = current.Value;
				}
			}
			UIUtils.SetActive(_normalRewad.gameObject, num > 0);
			if (num > 0)
			{
				_itemSlots[0] = num;
				_normalRewad.ShowItemView(num, num2, hideName: true);
			}
		}
		if (_cellData.bpIds.Count > 1)
		{
			BPReward bPReward = PbConfigManager.GetTables().TbBPReward.Get(_cellData.bpIds.get_Item(1), _cellData.level);
			List<int> list = bPReward.Reward.Keys.ToList();
			UIUtils.SetActive(_HighRewad1.gameObject, list.Count > 0);
			UIUtils.SetActive(_HighRewad2.gameObject, list.Count > 1);
			if (list.Count > 0)
			{
				int num3 = list.get_Item(0);
				_itemSlots[1] = num3;
				_HighRewad1.ShowItemView(num3, bPReward.Reward.get_Item(num3), hideName: true);
			}
			if (list.Count > 1)
			{
				int num4 = list.get_Item(1);
				_itemSlots[2] = num4;
				_HighRewad2.ShowItemView(num4, bPReward.Reward.get_Item(num4), hideName: true);
			}
		}
		else
		{
			UIUtils.SetActive(_HighRewad1.gameObject, flag: false);
			UIUtils.SetActive(_HighRewad2.gameObject, flag: false);
		}
	}

	private void RefreshState()
	{
		bool flag = _modelBPData.Level >= _cellData.level;
		bool flag2 = false;
		if (_modelBPData.BpInfos.Count >= 1 && !_modelBP.IsEmptyReward(_modelBPData.BpInfos.get_Item(0).BpId, _cellData.level))
		{
			if (!_modelBPData.BpInfos.get_Item(0).Own)
			{
				ItemSetState(0, ComItem.ItemState.Lock);
			}
			else if (!flag)
			{
				ItemSetState(0, ComItem.ItemState.Normal);
			}
			else if (_modelBPData.BpInfos.get_Item(0).HasGainedLevel.Contains(_cellData.level))
			{
				ItemSetState(0, ComItem.ItemState.Received);
			}
			else
			{
				ItemSetState(0, ComItem.ItemState.CanReceive);
				flag2 = true;
			}
		}
		if (_modelBPData.BpInfos.Count >= 2 && !_modelBP.IsEmptyReward(_modelBPData.BpInfos.get_Item(1).BpId, _cellData.level))
		{
			if (!_modelBPData.BpInfos.get_Item(1).Own)
			{
				ItemSetState(1, ComItem.ItemState.Lock);
				ItemSetState(2, ComItem.ItemState.Lock);
			}
			else if (!flag)
			{
				ItemSetState(1, ComItem.ItemState.Normal);
				ItemSetState(2, ComItem.ItemState.Normal);
			}
			else if (_modelBPData.BpInfos.get_Item(1).HasGainedLevel.Contains(_cellData.level))
			{
				ItemSetState(1, ComItem.ItemState.Received);
				ItemSetState(2, ComItem.ItemState.Received);
			}
			else
			{
				ItemSetState(1, ComItem.ItemState.CanReceive);
				ItemSetState(2, ComItem.ItemState.CanReceive);
				flag2 = true;
			}
		}
		UIUtils.SetActive(_monoData.goCanReceive, flag2);
	}

	private void ItemSetState(int index, ComItem.ItemState state)
	{
		if (index >= 0 && index <= 2 && _itemSlots[index] != 0)
		{
			switch (index)
			{
			case 0:
				_normalRewad.SetState(state);
				break;
			case 1:
				_HighRewad1.SetState(state);
				break;
			case 2:
				_HighRewad2.SetState(state);
				break;
			}
		}
	}

	private void OnClickItem(int index)
	{
		if (_modelBPData.Level < _cellData.level)
		{
			switch (index)
			{
			case 0:
				_normalRewad.DefaultCallback();
				break;
			case 1:
				_HighRewad1.DefaultCallback();
				break;
			case 2:
				_HighRewad2.DefaultCallback();
				break;
			}
		}
		else if (index == 0)
		{
			if (_modelBPData.BpInfos.get_Item(0).HasGainedLevel.Contains(_cellData.level))
			{
				_normalRewad.DefaultCallback();
			}
			else
			{
				_modelBP.Req_GainAllBpReward(_cellData.actId);
			}
		}
		else if (_modelBPData.BpInfos.Count < 2 || !_modelBPData.BpInfos.get_Item(1).Own || _modelBPData.BpInfos.get_Item(1).HasGainedLevel.Contains(_modelBPData.Level))
		{
			switch (index)
			{
			case 1:
				_HighRewad1.DefaultCallback();
				break;
			case 2:
				_HighRewad2.DefaultCallback();
				break;
			}
		}
		else
		{
			_modelBP.Req_GainAllBpReward(_cellData.actId);
		}
	}
}
