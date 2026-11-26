using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCPlayableStep : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "play")]
	public PlayableData play { get; set; }

	[ProtoMember(2, Name = "pos")]
	public Position pos { get; set; }

	[ProtoMember(3, Name = "rewards")]
	public Rewards rewards { get; set; }

	[ProtoMember(4, Name = "drop_id")]
	public uint[] dropIds { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (play != null)
		{
			ProtoFactory.Recycle(play);
			play = null;
		}
		if (pos != null)
		{
			ProtoFactory.Recycle(pos);
			pos = null;
		}
		if (rewards != null)
		{
			ProtoFactory.Recycle(rewards);
			rewards = null;
		}
		dropIds = null;
	}
}
