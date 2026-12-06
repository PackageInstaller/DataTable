using HttpProto;

namespace GameLogic.UI;

public delegate void UICmd_UI_Activity_Survival_result__SetResult(int in_activityId, bool in_win, int in_lv, int in_passTime, int in_allTime, ProtoData_Item[] in_levelReward);
