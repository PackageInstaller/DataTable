using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PlayableSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private bool? __pbn__allSync;

	[ProtoMember(3, Name = "finish_plays")]
	public uint[] finishPlays { get; set; }

	[ProtoMember(4, Name = "del_finish_plays")]
	public uint[] delFinishPlays { get; set; }

	[ProtoMember(5, Name = "plays")]
	public List<PlayableData> plays { get; } = new List<PlayableData>();

	[ProtoMember(6, Name = "all_sync")]
	public bool allSync
	{
		get
		{
			return __pbn__allSync == true;
		}
		set
		{
			__pbn__allSync = value;
		}
	}

	[ProtoMember(7, Name = "finish")]
	public List<PlayableFinish> finishs { get; } = new List<PlayableFinish>();

	[ProtoMember(8, Name = "step_flags")]
	public List<PlayableStepRewardFlag> stepFlags { get; } = new List<PlayableStepRewardFlag>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetAllSync(bool allSync)
	{
		if (!ProtoPoolBase.CheckDefault(allSync))
		{
			this.allSync = allSync;
		}
	}

	public bool ShouldSerializeAllSync()
	{
		return __pbn__allSync.HasValue;
	}

	public void ResetAllSync()
	{
		__pbn__allSync = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		finishPlays = null;
		delFinishPlays = null;
		foreach (PlayableData play in plays)
		{
			if (play != null)
			{
				ProtoFactory.Recycle(play);
			}
		}
		plays.Clear();
		ResetAllSync();
		foreach (PlayableFinish finish in finishs)
		{
			if (finish != null)
			{
				ProtoFactory.Recycle(finish);
			}
		}
		finishs.Clear();
		foreach (PlayableStepRewardFlag stepFlag in stepFlags)
		{
			if (stepFlag != null)
			{
				ProtoFactory.Recycle(stepFlag);
			}
		}
		stepFlags.Clear();
	}
}
