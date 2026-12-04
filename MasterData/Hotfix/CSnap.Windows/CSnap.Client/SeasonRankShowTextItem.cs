using CSnap.UIFramework;
using cfg.common;

namespace CSnap.Client;

public class SeasonRankShowTextItem : AUIItemView
{
	private MonoSeasonRankShowTextItem _monoData;

	private int _seasonId;

	private int _index;

	protected override void OnInit()
	{
		base.OnInit();
		_monoData = GetComponent<MonoSeasonRankShowTextItem>();
	}

	protected override void OnOpen()
	{
		Refresh();
	}

	private void Refresh()
	{
		if (_seasonId != 0)
		{
			LadderTime ladderTime = PbConfigManager.GetTables().TbLadderTime.Get(_seasonId);
			if (ladderTime != null)
			{
				_monoData.txtSeasonName.SetTBText(ladderTime.SeasonName);
				_monoData.txtDate.SetText((_index % 2 == 0) ? ladderTime.StartTime : ladderTime.EndTime);
			}
		}
	}

	public void Refresh(int seasonId, int index)
	{
		_seasonId = seasonId;
		_index = index;
		if (_monoData != null)
		{
			Refresh();
		}
	}
}
