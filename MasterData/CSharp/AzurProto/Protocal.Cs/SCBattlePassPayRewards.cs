using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCBattlePassPayRewards : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__upLevel;

	[ProtoMember(1, Name = "rewards")]
	public Rewards rewards { get; set; }

	[ProtoMember(2, Name = "up_level")]
	public uint upLevel
	{
		get
		{
			return __pbn__upLevel.GetValueOrDefault();
		}
		set
		{
			__pbn__upLevel = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetUpLevel(uint upLevel)
	{
		if (!ProtoPoolBase.CheckDefault(upLevel))
		{
			this.upLevel = upLevel;
		}
	}

	public bool ShouldSerializeUpLevel()
	{
		return __pbn__upLevel.HasValue;
	}

	public void ResetUpLevel()
	{
		__pbn__upLevel = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (rewards != null)
		{
			ProtoFactory.Recycle(rewards);
			rewards = null;
		}
		ResetUpLevel();
	}
}
