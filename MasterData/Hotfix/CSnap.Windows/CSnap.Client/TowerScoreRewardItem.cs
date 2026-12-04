using System.Collections;
using Model;
using cfg.common;

namespace CSnap.Client;

public class TowerScoreRewardItem : AUILoopCell
{
	private MonoTowerScoreRewardItem monoData;

	private ModelTower _modelTower;

	private InfinityModeRewardPool _data;

	public override void OnInitCell()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoTowerScoreRewardItem>();
		}
		if (_modelTower == null)
		{
			_modelTower = ModelFacade4Lobby.GetModel<ModelTower>();
		}
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		if (index >= 0 && index < dataList.Count)
		{
			_data = (InfinityModeRewardPool)dataList.get_Item(index);
			monoData.txtScoreRange.SetText($"{_data.ScoreRange.get_Item(0)}-{_data.ScoreRange.get_Item(1)}");
			monoData.listReward.Clear();
			for (int i = 0; i < _data.GRewardShow.Length; i++)
			{
				ComItem component = monoData.listReward.AddListItem().transform.GetChild(0).GetComponent<ComItem>();
				RewardData data = new RewardData
				{
					id = (uint)_data.GRewardShow[i][0]
				};
				int num = _data.GRewardShow[i][1];
				data.count = ((num > 1) ? _data.GRewardShow[i][1] : 0);
				data.isGet = false;
				component.ShowItemView(data, hideName: true);
			}
		}
	}
}
