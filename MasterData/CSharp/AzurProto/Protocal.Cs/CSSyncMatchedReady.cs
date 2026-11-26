using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSSyncMatchedReady : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__matchedTime;

	[ProtoMember(1, Name = "members")]
	public List<MatchedTeamMemberData> members { get; } = new List<MatchedTeamMemberData>();

	[ProtoMember(2, Name = "matched_time")]
	public uint matchedTime
	{
		get
		{
			return __pbn__matchedTime.GetValueOrDefault();
		}
		set
		{
			__pbn__matchedTime = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetMatchedTime(uint matchedTime)
	{
		if (!ProtoPoolBase.CheckDefault(matchedTime))
		{
			this.matchedTime = matchedTime;
		}
	}

	public bool ShouldSerializeMatchedTime()
	{
		return __pbn__matchedTime.HasValue;
	}

	public void ResetMatchedTime()
	{
		__pbn__matchedTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (MatchedTeamMemberData member in members)
		{
			if (member != null)
			{
				ProtoFactory.Recycle(member);
			}
		}
		members.Clear();
		ResetMatchedTime();
	}
}
