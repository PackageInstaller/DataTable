using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class GameEventData_XiaoYuEntrance : GameEventData
{
	private const int _showNewReddotDays = 3;

	private const string _clickedLocalKeyFmt = "XiaoYuActEntrance_Clicked_{0}";

	private uint[] taskLists;

	public override void PopulateEventData(Activity protoData)
	{
		base.PopulateEventData(protoData);
		if (protoData.data != null && protoData.data.jadeWebGame != null)
		{
			PlayerJadeGameData jadeWebGame = protoData.data.jadeWebGame;
			taskLists = jadeWebGame.taskLists;
		}
	}

	public override bool GetRedState()
	{
		if (!IsUnlock())
		{
			return false;
		}
		return SyncEntranceNewReddot();
	}

	public bool SyncEntranceNewReddot()
	{
		string text = $"GameAct_New_{ID}";
		if (!IsShow())
		{
			AzurWorld.RedDotMgr.MarkNew(text);
			AzurWorld.RedDotMgr.MarkDirty(text);
			AzurWorld.RedDotMgr.MarkDirty("GameAct");
			return false;
		}
		if (IsInNewReddotPeriod())
		{
			if (LuaShitManager.L_ReddotManager.DoFunc<string, int, bool>("haveDailyNew", "GameAct_New_%s", ID))
			{
				AzurWorld.RedDotMgr.ClearNew(text);
			}
			else
			{
				AzurWorld.RedDotMgr.MarkNew(text);
			}
			AzurWorld.RedDotMgr.MarkDirty(text);
		}
		else if (!HasEverClicked())
		{
			AzurWorld.RedDotMgr.ClearNew(text);
			AzurWorld.RedDotMgr.MarkDirty(text);
		}
		return !AzurWorld.RedDotMgr.HaveNew(text);
	}

	public bool IsInNewReddotPeriod()
	{
		if (!IsShow())
		{
			return false;
		}
		int dayRefreshOffset = GetDayRefreshOffset();
		double nowServer = TimeUtility.NowServer;
		double num = TimeUtility.TimestampOfDate(StartTime - dayRefreshOffset);
		int num2 = (int)((TimeUtility.TimestampOfDate(nowServer - (double)dayRefreshOffset) - num) / 86400.0);
		if (num2 >= 0)
		{
			return num2 < 3;
		}
		return false;
	}

	public void ClearEntranceNewReddot()
	{
		MarkEverClicked();
		string text = $"GameAct_New_{ID}";
		LuaShitManager.L_ReddotManager.DoFunc<string, int, bool>("clearDailyNew", "GameAct_New_%s", ID);
		LuaShitManager.L_ReddotManager.DoFunc<string, int, bool>("clearNew", "GameAct_New_%s", ID);
		AzurWorld.RedDotMgr.ClearNew(text);
		AzurWorld.RedDotMgr.MarkDirty(text);
		AzurWorld.RedDotMgr.MarkDirty($"GameAct_Events_{ID}");
		RereshRelatedReddotNodes();
	}

	private int GetDayRefreshOffset()
	{
		return TDGameTable.QueryInt(ConstType.DAILY_REFRESH_TIME) * 3600;
	}

	private string GetClickedLocalKey()
	{
		return $"XiaoYuActEntrance_Clicked_{ID}";
	}

	private bool HasEverClicked()
	{
		return GameUtil.GetLocalIntVal(GetClickedLocalKey()) == 1;
	}

	private void MarkEverClicked()
	{
		GameUtil.SetLocalValue(GetClickedLocalKey(), 1);
	}

	private void RereshRelatedReddotNodes()
	{
		LuaShitManager.L_ReddotManager.DoAction("setDirty", "GameAct_EventsInCenter_%d", t2: true);
		LuaShitManager.L_ReddotManager.DoAction("setDirty", "GameAct_New_Single_%s", t2: true);
	}
}
