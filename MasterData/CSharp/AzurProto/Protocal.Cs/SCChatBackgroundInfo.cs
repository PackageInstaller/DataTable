using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCChatBackgroundInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__useBackground;

	[ProtoMember(1, Name = "use_background")]
	public uint useBackground
	{
		get
		{
			return __pbn__useBackground.GetValueOrDefault();
		}
		set
		{
			__pbn__useBackground = value;
		}
	}

	[ProtoMember(2, Name = "unlock_background")]
	public uint[] unlockBackgrounds { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetUseBackground(uint useBackground)
	{
		if (!ProtoPoolBase.CheckDefault(useBackground))
		{
			this.useBackground = useBackground;
		}
	}

	public bool ShouldSerializeUseBackground()
	{
		return __pbn__useBackground.HasValue;
	}

	public void ResetUseBackground()
	{
		__pbn__useBackground = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetUseBackground();
		unlockBackgrounds = null;
	}
}
