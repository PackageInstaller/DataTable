using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCJourneySync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__traceId;

	private uint? __pbn__rewardIndex;

	private bool? __pbn__proposalPage;

	private uint? __pbn__pointVal;

	private uint? __pbn__windowShow;

	[ProtoMember(1, Name = "journey_group")]
	public List<JourneyGroup> journeyGroups { get; } = new List<JourneyGroup>();

	[ProtoMember(2, Name = "journey_task")]
	public List<JourneyTask> journeyTasks { get; } = new List<JourneyTask>();

	[ProtoMember(3, Name = "journey_target")]
	public List<JourneyTarget> journeyTargets { get; } = new List<JourneyTarget>();

	[ProtoMember(4, Name = "trace_id")]
	public uint traceId
	{
		get
		{
			return __pbn__traceId.GetValueOrDefault();
		}
		set
		{
			__pbn__traceId = value;
		}
	}

	[ProtoMember(5, Name = "reward_index")]
	public uint rewardIndex
	{
		get
		{
			return __pbn__rewardIndex.GetValueOrDefault();
		}
		set
		{
			__pbn__rewardIndex = value;
		}
	}

	[ProtoMember(6, Name = "proposal_page")]
	public bool proposalPage
	{
		get
		{
			return __pbn__proposalPage == true;
		}
		set
		{
			__pbn__proposalPage = value;
		}
	}

	[ProtoMember(7, Name = "point_val")]
	public uint pointVal
	{
		get
		{
			return __pbn__pointVal.GetValueOrDefault();
		}
		set
		{
			__pbn__pointVal = value;
		}
	}

	[ProtoMember(8, Name = "proposal_progress")]
	public List<ProgressVal> proposalProgresses { get; } = new List<ProgressVal>();

	[ProtoMember(9, Name = "special_item")]
	public CommonItem specialItem { get; set; }

	[ProtoMember(10, Name = "window_show")]
	public uint windowShow
	{
		get
		{
			return __pbn__windowShow.GetValueOrDefault();
		}
		set
		{
			__pbn__windowShow = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetTraceId(uint traceId)
	{
		if (!ProtoPoolBase.CheckDefault(traceId))
		{
			this.traceId = traceId;
		}
	}

	public bool ShouldSerializeTraceId()
	{
		return __pbn__traceId.HasValue;
	}

	public void ResetTraceId()
	{
		__pbn__traceId = null;
	}

	public void SetRewardIndex(uint rewardIndex)
	{
		if (!ProtoPoolBase.CheckDefault(rewardIndex))
		{
			this.rewardIndex = rewardIndex;
		}
	}

	public bool ShouldSerializeRewardIndex()
	{
		return __pbn__rewardIndex.HasValue;
	}

	public void ResetRewardIndex()
	{
		__pbn__rewardIndex = null;
	}

	public void SetProposalPage(bool proposalPage)
	{
		if (!ProtoPoolBase.CheckDefault(proposalPage))
		{
			this.proposalPage = proposalPage;
		}
	}

	public bool ShouldSerializeProposalPage()
	{
		return __pbn__proposalPage.HasValue;
	}

	public void ResetProposalPage()
	{
		__pbn__proposalPage = null;
	}

	public void SetPointVal(uint pointVal)
	{
		if (!ProtoPoolBase.CheckDefault(pointVal))
		{
			this.pointVal = pointVal;
		}
	}

	public bool ShouldSerializePointVal()
	{
		return __pbn__pointVal.HasValue;
	}

	public void ResetPointVal()
	{
		__pbn__pointVal = null;
	}

	public void SetWindowShow(uint windowShow)
	{
		if (!ProtoPoolBase.CheckDefault(windowShow))
		{
			this.windowShow = windowShow;
		}
	}

	public bool ShouldSerializeWindowShow()
	{
		return __pbn__windowShow.HasValue;
	}

	public void ResetWindowShow()
	{
		__pbn__windowShow = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (JourneyGroup journeyGroup in journeyGroups)
		{
			if (journeyGroup != null)
			{
				ProtoFactory.Recycle(journeyGroup);
			}
		}
		journeyGroups.Clear();
		foreach (JourneyTask journeyTask in journeyTasks)
		{
			if (journeyTask != null)
			{
				ProtoFactory.Recycle(journeyTask);
			}
		}
		journeyTasks.Clear();
		foreach (JourneyTarget journeyTarget in journeyTargets)
		{
			if (journeyTarget != null)
			{
				ProtoFactory.Recycle(journeyTarget);
			}
		}
		journeyTargets.Clear();
		ResetTraceId();
		ResetRewardIndex();
		ResetProposalPage();
		ResetPointVal();
		foreach (ProgressVal proposalProgress in proposalProgresses)
		{
			if (proposalProgress != null)
			{
				ProtoFactory.Recycle(proposalProgress);
			}
		}
		proposalProgresses.Clear();
		if (specialItem != null)
		{
			ProtoFactory.Recycle(specialItem);
			specialItem = null;
		}
		ResetWindowShow();
	}
}
