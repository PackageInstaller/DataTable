using System.Collections.Generic;
using GF.DarKov.Cutscene;

public static class BMMOFAPKDPB
{
	public static bool OMIMMIPHJMO(DarKovCutsceneData DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL == null || DMLAAAJAFLL.tracks == null)
		{
			return false;
		}
		foreach (DarKovCutsceneTrackData track in DMLAAAJAFLL.tracks)
		{
			if (track == null || track.marks == null)
			{
				continue;
			}
			foreach (DarKovCutsceneMarkData mark in track.marks)
			{
				if (mark != null && (mark.taskKey == "Battle.Freeze" || mark.taskKey == "Battle.Visible" || mark.taskKey == "Battle.Encounter" || mark.taskKey == "Actor.Shoot"))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static string DPDOMOFBFAB(DarKovCutsceneData DMLAAAJAFLL)
	{
		if (!OMIMMIPHJMO(DMLAAAJAFLL))
		{
			return null;
		}
		if (!INHPOOJPCNB(DMLAAAJAFLL.duration) || DMLAAAJAFLL.duration <= 0f)
		{
			return "Battle cutscene duration must be finite and positive";
		}
		List<DarKovCutsceneMarkData> list = new List<DarKovCutsceneMarkData>();
		CDLHMDKHJHI cDLHMDKHJHI = new CDLHMDKHJHI();
		HashSet<int> hashSet = new HashSet<int>();
		HashSet<int> hashSet2 = new HashSet<int>();
		int num = 0;
		if (DMLAAAJAFLL.cast != null)
		{
			foreach (DarKovCutsceneCastData item in DMLAAAJAFLL.cast)
			{
				if (item == null || item.castId <= 0 || item.layer != 1 || !hashSet2.Add(item.castId))
				{
					return "Battle cutscenes require unique Spawn actors";
				}
			}
		}
		foreach (DarKovCutsceneTrackData track in DMLAAAJAFLL.tracks)
		{
			if (track == null || track.marks == null)
			{
				continue;
			}
			foreach (DarKovCutsceneMarkData mark in track.marks)
			{
				if (mark == null || mark.param == null || !cDLHMDKHJHI.IFJABGMAMOB(mark.taskKey))
				{
					return "Unknown or incomplete battle cutscene mark";
				}
				list.Add(mark);
				if (!hashSet.Add(mark.markOrder) || !INHPOOJPCNB(mark.startTime) || !INHPOOJPCNB(mark.duration) || mark.startTime < 0f || mark.duration < 0f || mark.startTime + mark.duration > DMLAAAJAFLL.duration + 0.001f)
				{
					return "Battle cutscene marks require unique order and nonnegative timing";
				}
				if (mark.taskKey == "Battle.Freeze" && DMLAAAJAFLL.freezeWorld)
				{
					return "Battle.Freeze cannot be combined with freezeWorld";
				}
				if (mark.taskKey == "Battle.Visible" && DMLAAAJAFLL.hideOthersMode != 0)
				{
					return "Battle.Visible cannot be combined with hideOthersMode";
				}
				if (mark.taskKey.StartsWith("Actor.") && !hashSet2.Contains(track.castId))
				{
					return "Actor marks require a declared Spawn actor";
				}
				if (mark.taskKey == "Actor.Shoot")
				{
					DarKovCutsceneMarkParam param = mark.param;
					if (mark.updateType != 2 || string.IsNullOrEmpty(param.clipName) || param.layerIndex < 0 || param.reactionLayer < 0 || !INHPOOJPCNB(param.fireDelay) || !INHPOOJPCNB(param.flightSeconds) || !INHPOOJPCNB(param.fadeSeconds) || param.fireDelay < 0f || param.flightSeconds < 0f || param.fadeSeconds < 0f || mark.duration <= 0f || mark.duration < param.fireDelay + param.flightSeconds || (param.targetCastId != 0 && !hashSet2.Contains(param.targetCastId)) || (!string.IsNullOrEmpty(param.reactionClip) && param.targetCastId == 0) || !INHPOOJPCNB(param.target.x) || !INHPOOJPCNB(param.target.y) || !INHPOOJPCNB(param.target.z))
					{
						return "Actor.Shoot requires valid animation, target and shot timing";
					}
				}
				if (mark.param.skipExit)
				{
					num++;
					if (mark.taskKey != "Battle.Freeze" || !mark.param.frozen)
					{
						return "Skip exit must start with Battle.Freeze(true)";
					}
				}
				if (mark.taskKey == "Battle.Encounter" && (mark.param.encounterId == 0 || mark.param.encounterAction < 0 || mark.param.encounterAction > 1))
				{
					return "Battle.Encounter requires an encounter and a valid action";
				}
			}
		}
		if (num != 1)
		{
			return "Battle cutscene requires exactly one skip exit";
		}
		list.Sort((DarKovCutsceneMarkData a, DarKovCutsceneMarkData b) => (a.startTime == b.startTime) ? a.markOrder.CompareTo(b.markOrder) : a.startTime.CompareTo(b.startTime));
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		HashSet<uint> hashSet3 = new HashSet<uint>();
		foreach (DarKovCutsceneMarkData item2 in list)
		{
			DarKovCutsceneMarkParam param2 = item2.param;
			flag3 |= param2.skipExit;
			if (item2.taskKey == "Battle.Freeze")
			{
				if (!param2.frozen && (flag2 || !flag3))
				{
					return "Battle freeze may only release after exit restores visibility";
				}
				flag = param2.frozen;
			}
			else if (item2.taskKey == "Battle.Visible")
			{
				if (!flag || (param2.visible && !flag3))
				{
					return "Battle visibility requires freeze; restoration belongs to exit";
				}
				flag2 = !param2.visible;
			}
			else if (item2.taskKey == "Battle.Encounter")
			{
				if (!flag)
				{
					return "Battle encounter actions require freeze";
				}
				if (param2.encounterAction == 0)
				{
					if (flag3)
					{
						hashSet3.Add(param2.encounterId);
					}
				}
				else if (!flag3 || !hashSet3.Contains(param2.encounterId))
				{
					return "Encounter activation requires an exit reset for direct skip";
				}
			}
			else if (item2.taskKey.StartsWith("Actor."))
			{
				if (flag3)
				{
					return "Exit cannot use performance actors after skip cleanup";
				}
				if ((!flag || !flag2) && (item2.taskKey != "Actor.Visible" || param2.visible))
				{
					return "Performance actors require frozen and hidden battle units";
				}
			}
		}
		if (!(flag | flag2))
		{
			return null;
		}
		return "Battle cutscene must restore visibility and release freeze";
	}

	private static bool INHPOOJPCNB(float IMBDBDFDNLH)
	{
		if (!float.IsNaN(IMBDBDFDNLH))
		{
			return !float.IsInfinity(IMBDBDFDNLH);
		}
		return false;
	}
}
