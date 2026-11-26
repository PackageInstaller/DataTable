using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class MiniGameChangeMode : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private MiniGameMode? __pbn__mode;

	private bool? __pbn__agree;

	[ProtoMember(1, Name = "mode")]
	[DefaultValue(MiniGameMode.MiniGameModeFair)]
	public MiniGameMode mode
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

	[ProtoMember(2, Name = "agree")]
	public bool agree
	{
		get
		{
			return __pbn__agree == true;
		}
		set
		{
			__pbn__agree = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetMode(MiniGameMode mode)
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

	public void SetAgree(bool agree)
	{
		if (!ProtoPoolBase.CheckDefault(agree))
		{
			this.agree = agree;
		}
	}

	public bool ShouldSerializeAgree()
	{
		return __pbn__agree.HasValue;
	}

	public void ResetAgree()
	{
		__pbn__agree = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetMode();
		ResetAgree();
	}
}
