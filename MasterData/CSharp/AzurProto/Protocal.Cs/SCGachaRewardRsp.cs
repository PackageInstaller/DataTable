using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCGachaRewardRsp : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "rewards")]
	public Rewards rewards { get; set; }

	[ProtoMember(2)]
	public GachaPool gachaPool { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (rewards != null)
		{
			ProtoFactory.Recycle(rewards);
			rewards = null;
		}
		if (gachaPool != null)
		{
			ProtoFactory.Recycle(gachaPool);
			gachaPool = null;
		}
	}
}
