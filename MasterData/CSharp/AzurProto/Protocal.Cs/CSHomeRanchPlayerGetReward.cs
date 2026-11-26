using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSHomeRanchPlayerGetReward : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__blockId;

	[ProtoMember(1, Name = "block_id")]
	public uint blockId
	{
		get
		{
			return __pbn__blockId.GetValueOrDefault();
		}
		set
		{
			__pbn__blockId = value;
		}
	}

	[ProtoMember(2, Name = "reward_guids")]
	public uint[] rewardGuids { get; set; }

	[ProtoMember(3, Name = "egg_guids")]
	public uint[] eggGuids { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetBlockId(uint blockId)
	{
		if (!ProtoPoolBase.CheckDefault(blockId))
		{
			this.blockId = blockId;
		}
	}

	public bool ShouldSerializeBlockId()
	{
		return __pbn__blockId.HasValue;
	}

	public void ResetBlockId()
	{
		__pbn__blockId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetBlockId();
		rewardGuids = null;
		eggGuids = null;
	}
}
