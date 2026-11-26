using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSAbyssChallengeReset : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private AbyssModeType? __pbn__mode;

	private uint? __pbn__abyssLevel;

	[ProtoMember(1, Name = "mode")]
	[DefaultValue(AbyssModeType.AbyssModeNull)]
	public AbyssModeType mode
	{
		get
		{
			return __pbn__mode.GetValueOrDefault();
		}
		set
		{
			__pbn__mode = value;
		}
	}

	[ProtoMember(2, Name = "abyss_level")]
	public uint abyssLevel
	{
		get
		{
			return __pbn__abyssLevel.GetValueOrDefault();
		}
		set
		{
			__pbn__abyssLevel = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetMode(AbyssModeType mode)
	{
		if (!ProtoPoolBase.CheckDefault(in mode))
		{
			this.mode = mode;
		}
	}

	public bool ShouldSerializeMode()
	{
		return __pbn__mode.HasValue;
	}

	public void ResetMode()
	{
		__pbn__mode = null;
	}

	public void SetAbyssLevel(uint abyssLevel)
	{
		if (!ProtoPoolBase.CheckDefault(abyssLevel))
		{
			this.abyssLevel = abyssLevel;
		}
	}

	public bool ShouldSerializeAbyssLevel()
	{
		return __pbn__abyssLevel.HasValue;
	}

	public void ResetAbyssLevel()
	{
		__pbn__abyssLevel = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetMode();
		ResetAbyssLevel();
	}
}
