using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class TeamV2Match : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private TeamV2MatchState? __pbn__state;

	private long? __pbn__timestamp;

	[ProtoMember(1, Name = "state")]
	[DefaultValue(TeamV2MatchState.T2msNone)]
	public TeamV2MatchState state
	{
		get
		{
			return __pbn__state.GetValueOrDefault();
		}
		set
		{
			__pbn__state = value;
		}
	}

	[ProtoMember(2, Name = "target")]
	public TeamV2MatchTarget target { get; set; }

	[ProtoMember(3, Name = "timestamp")]
	public long timestamp
	{
		get
		{
			return __pbn__timestamp.GetValueOrDefault();
		}
		set
		{
			__pbn__timestamp = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetState(TeamV2MatchState state)
	{
		if (!ProtoPoolBase.CheckDefault(in state))
		{
			this.state = state;
		}
	}

	public bool ShouldSerializeState()
	{
		return __pbn__state.HasValue;
	}

	public void ResetState()
	{
		__pbn__state = null;
	}

	public void SetTimestamp(long timestamp)
	{
		if (!ProtoPoolBase.CheckDefault(timestamp))
		{
			this.timestamp = timestamp;
		}
	}

	public bool ShouldSerializeTimestamp()
	{
		return __pbn__timestamp.HasValue;
	}

	public void ResetTimestamp()
	{
		__pbn__timestamp = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetState();
		if (target != null)
		{
			ProtoFactory.Recycle(target);
			target = null;
		}
		ResetTimestamp();
	}
}
