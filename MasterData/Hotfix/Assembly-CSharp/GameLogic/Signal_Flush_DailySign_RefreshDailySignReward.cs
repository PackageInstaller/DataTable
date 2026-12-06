using System.Collections.Generic;
using GameLogic.Data;
using GameLogic.UI;

namespace GameLogic;

public delegate void Signal_Flush_DailySign_RefreshDailySignReward(List<GameData_DailySign> data, List<RewardGet> state, int signCount);
