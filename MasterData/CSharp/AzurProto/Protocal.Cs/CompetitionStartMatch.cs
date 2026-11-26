using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CompetitionStartMatch : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__mode;

	private bool? __pbn__cancel;

	[ProtoMember(1, Name = "mode")]
	public uint mode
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

	[ProtoMember(2, Name = "cancel")]
	public bool cancel
	{
		get
		{
			return __pbn__cancel == true;
		}
		set
		{
			__pbn__cancel = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetMode(uint mode)
	{
		if (!ProtoPoolBase.CheckDefault(mode))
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

	public void SetCancel(bool cancel)
	{
		if (!ProtoPoolBase.CheckDefault(cancel))
		{
			this.cancel = cancel;
		}
	}

	public bool ShouldSerializeCancel()
	{
		return __pbn__cancel.HasValue;
	}

	public void ResetCancel()
	{
		__pbn__cancel = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetMode();
		ResetCancel();
	}
}
