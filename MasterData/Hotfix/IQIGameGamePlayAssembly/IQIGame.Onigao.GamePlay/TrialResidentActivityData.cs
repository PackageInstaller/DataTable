using System;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class TrialResidentActivityData : IReusableClass
{
	public uint MaxStore => 5u;

	public int activityID { get; set; }

	public string activityName { get; set; }

	public string activityDescription { get; set; }

	public string activityTrialBg { get; set; }

	public DateTime startTime { get; set; }

	public DateTime endTime { get; set; }

	public DateTime closeTime { get; set; }

	public TrialResidentActivitiesType activityType { get; set; }

	public string coustomText { get; set; }

	public string bigBg_fullPath { get; set; }

	public TrialResidentActivityData Sync(int activityID, string activityName, string activityDes, TrialResidentActivitiesType activitiesType, string activityTrialBg = null, DateTime startTime = default(DateTime), DateTime endTime = default(DateTime), DateTime closeTime = default(DateTime), string coustomText = null, string bigBg_fullPath = null)
	{
		this.activityID = activityID;
		this.activityName = activityName;
		activityDescription = activityDes;
		activityType = activitiesType;
		this.activityTrialBg = activityTrialBg;
		this.startTime = startTime;
		this.endTime = endTime;
		this.closeTime = closeTime;
		this.coustomText = coustomText;
		this.bigBg_fullPath = bigBg_fullPath;
		return this;
	}

	public void OnReset()
	{
		activityID = 0;
		activityName = null;
		activityDescription = null;
		activityType = TrialResidentActivitiesType.None;
		activityTrialBg = null;
		startTime = default;
		endTime = default;
		closeTime = default;
		coustomText = null;
		bigBg_fullPath = null;
	}
}
