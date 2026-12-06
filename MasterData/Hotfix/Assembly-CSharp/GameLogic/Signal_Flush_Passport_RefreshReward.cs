using System.Collections.Generic;
using GameLogic.Data;

namespace GameLogic;

public delegate void Signal_Flush_Passport_RefreshReward(List<GameData_PassportReward> passportRewards, List<int> free_list, List<int> pay_list);
