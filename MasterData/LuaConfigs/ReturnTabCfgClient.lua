local FLocText = UE.FLocText
return {
  count = 5,
  is_array = true,
  rows = {
    {
      Name = "101",
      TabID = 101,
      LOC_TabName = FLocText("ReturnTabCfgClient", "101_LOC_TabName", "识海归航"),
      WidgetComponentName = "WBP_Activity_WelcomeBack_HotTopics",
      LOC_Tips = FLocText("ReturnTabCfgClient", "101_LOC_Tips", "【活动说明】\n·回归任务：活动期间每日解锁6个任务，完成后可获得活跃积分，积分达标即可领取档位奖励。\n·七日签到：回归期间每日登录即可签到，累计签到7天领完全部奖励。\n·材料加成：「资源搜集」「机动作战」「渗透作战」关卡掉落翻倍。\n\n【活动奖励】\n参与回归活动各玩法，即可获得活跃积分档位奖励、签到奖励、翻倍掉落的养成材料，领航员不要错过哦！"),
      Enabled = 1
    },
    {
      Name = "102",
      TabID = 102,
      LOC_TabName = FLocText("ReturnTabCfgClient", "102_LOC_TabName", "回归任务"),
      WidgetComponentName = "WBP_Activity_WelcomeBack_Task",
      LOC_Tips = FLocText("ReturnTabCfgClient", "102_LOC_Tips", "【活动说明】\n·活动期间每日解锁6个回归任务，共计7天，完成任务即可获得活跃积分。\n·活跃积分达到指定档位后，可领取对应档位的积分奖励。\n\n【活动奖励】\n完成任务累积活跃积分，即可依次领取各档位奖励，档位越高奖励越丰厚。"),
      Enabled = 1
    },
    {
      Name = "103",
      TabID = 103,
      LOC_TabName = FLocText("ReturnTabCfgClient", "103_LOC_TabName", "七日签到"),
      WidgetComponentName = "WBP_Activity_WelcomeBack_SignIn",
      LOC_Tips = FLocText("ReturnTabCfgClient", "103_LOC_Tips", "【活动说明】\n·活动期间，每日登录即可签到并领取当日奖励。\n·累计签到7天，即可领取全部签到奖励。\n·奖励仅在活动期间内可领取；活动结束后，未领取的奖励将不会进行补发。"),
      Enabled = 1
    },
    {
      Name = "104",
      TabID = 104,
      LOC_TabName = FLocText("ReturnTabCfgClient", "104_LOC_TabName", "徽记赠送"),
      WidgetComponentName = "WBP_Activity_WelcomeBack_Badges",
      LOC_Tips = FLocText("ReturnTabCfgClient", "104_LOC_Tips", "【活动说明】\n·回归期间，可从下列藏卡赠礼中任选一份：【思绪凝光×20000】或【起源言纹×100】。\n·仅可领取一次，请谨慎选择。"),
      Enabled = 0
    },
    {
      Name = "105",
      TabID = 105,
      LOC_TabName = FLocText("ReturnTabCfgClient", "105_LOC_TabName", "双倍活动"),
      WidgetComponentName = "WBP_Activity_WelcomeBack_Materials",
      LOC_Tips = FLocText("ReturnTabCfgClient", "105_LOC_Tips", "【活动说明】\n·活动期间，通关「资源搜集」「机动作战」「渗透作战」关卡，掉落奖励翻倍。\n\n【活动奖励】\n加成期间通关「资源搜集」「机动作战」「渗透作战」关卡，即可获得双倍掉落奖励。"),
      Enabled = 1
    }
  }
}
