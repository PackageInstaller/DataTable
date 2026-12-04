using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Model;
using ProtoObject;
using cfg.common;

namespace CSnap.Client;

public class LimitedBPRewardItem : AUILoopCell
{
	private MonoLimitedBPRewardItem monodata;

	private BPRewardCellData _cellData;

	private ActivityBpInfos _modelBPData;

	private ModelBP _modelBP;

	private ComItem normalItem;

	private ComItem advancedItem;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (monodata == null)
		{
			monodata = GetComponent<MonoLimitedBPRewardItem>();
		}
		if (_modelBP == null)
		{
			_modelBP = ModelFacade4Lobby.GetModel<ModelBP>();
		}
		if (normalItem == null)
		{
			normalItem = monodata.goNormalItem.GetComponent<ComItem>();
		}
		if (advancedItem == null)
		{
			advancedItem = monodata.goAdvancedItem.GetComponent<ComItem>();
		}
		normalItem.SetClickItemAction(() =>
		{
			ClikRewardEvent(0);
		});
		advancedItem.SetClickItemAction(() =>
		{
			ClikRewardEvent(1);
		});
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		_cellData = (BPRewardCellData)dataList.get_Item(index);
		_modelBPData = _modelBP.GetBPData(_cellData.actId);
		RefreshLevel();
		RefreshItem();
		RefreshState();
	}

	private void RefreshItem()
	{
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
			UIUtils.SetActive(normalItem.gameObject, num > 0);
			if (num > 0)
			{
				normalItem.ShowItemView(num, num2, hideName: true);
			}
		}
		if (_cellData.bpIds.Count > 1)
		{
			BPReward bPReward = PbConfigManager.GetTables().TbBPReward.Get(_cellData.bpIds.get_Item(1), _cellData.level);
			List<int> list = bPReward.Reward.Keys.ToList();
			if (list.Count > 0)
			{
				int num3 = list.get_Item(0);
				advancedItem.ShowItemView(num3, bPReward.Reward.get_Item(num3), hideName: true);
			}
		}
	}

	private void RefreshLevel()
	{
		monodata.txtBPLv.text = $"{((_modelBPData.Level > _cellData.level) ? _cellData.level : _modelBPData.Level)}/{_cellData.level}";
		monodata.imgMainBPBar.fillAmount = (float)_modelBPData.Level / (float)_cellData.level;
	}

	private void RefreshState()
	{
		if (_modelBPData.Level < _cellData.level)
		{
			normalItem.SetState(ComItem.ItemState.Normal);
			RefreshAdvancedState(ComItem.ItemState.Normal);
		}
		else if (_modelBPData.Level >= _cellData.level)
		{
			if (_modelBPData.BpInfos.get_Item(1).HasGainedLevel.Contains(_cellData.level))
			{
				RefreshAdvancedState(ComItem.ItemState.Received);
			}
			else
			{
				RefreshAdvancedState(ComItem.ItemState.CanReceive);
			}
			if (_modelBPData.BpInfos.get_Item(0).HasGainedLevel.Contains(_cellData.level))
			{
				normalItem.SetState(ComItem.ItemState.Received);
			}
			else
			{
				normalItem.SetState(ComItem.ItemState.CanReceive);
			}
		}
	}

	private void RefreshAdvancedState(ComItem.ItemState state)
	{
		if (_modelBPData.BpInfos.Count < 2 || !_modelBPData.BpInfos.get_Item(1).Own)
		{
			advancedItem.SetState(ComItem.ItemState.Lock);
		}
		else
		{
			advancedItem.SetState(state);
		}
	}

	private void ClikRewardEvent(int index)
	{
		if (_modelBPData.Level < _cellData.level)
		{
			switch (index)
			{
			case 0:
				normalItem.DefaultCallback();
				break;
			case 1:
				advancedItem.DefaultCallback();
				break;
			}
		}
		else if (index == 0)
		{
			if (_modelBPData.BpInfos.get_Item(0).HasGainedLevel.Contains(_cellData.level))
			{
				normalItem.DefaultCallback();
			}
			else
			{
				_modelBP.Req_GainAllBpReward(_cellData.actId);
			}
		}
		else if (_modelBPData.BpInfos.Count < 2 || !_modelBPData.BpInfos.get_Item(1).Own || _modelBPData.BpInfos.get_Item(1).HasGainedLevel.Contains(_modelBPData.Level))
		{
			advancedItem.DefaultCallback();
		}
		else
		{
			_modelBP.Req_GainAllBpReward(_cellData.actId);
		}
	}
}
