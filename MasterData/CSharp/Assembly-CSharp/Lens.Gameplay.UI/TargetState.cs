using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.UI.Util;

namespace Lens.Gameplay.UI;

public struct TargetState(int _targetId, int _maxProgress, string _rewards, int _day, bool _isTop)
{
	public int targetId = _targetId;

	public int progress = 0;

	public int serverProgress = 0;

	public int maxProgress = _maxProgress;

	public int day = _day;

	public bool isTop = _isTop;

	public ETargetState serverState = ETargetState.Progressing;

	public ETargetState state = ETargetState.Lock;

	public List<RewardData> rewards = DataUtil.ParseRewardConfig(_rewards);

	public void Update(int _progress, int _serverProgress, ETargetState _state, ETargetState _serverState)
	{
		progress = _progress;
		serverProgress = _serverProgress;
		state = _state;
		serverState = _serverState;
	}

	public string GetDesc()
	{
		if (!TDBaseTable<TDSevenDayTargetTable, TDSevenDayTarget, int>.GetInstance().HasKey(targetId))
		{
			return "";
		}
		return TDBaseTable<TDSevenDayTargetTable, TDSevenDayTarget, int>.GetData(targetId).desc.value;
	}
}
