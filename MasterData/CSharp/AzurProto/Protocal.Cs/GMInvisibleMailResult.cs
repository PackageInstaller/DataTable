using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GMInvisibleMailResult : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private bool? __pbn__reset;

	private bool? __pbn__complete;

	private byte[] __pbn__error;

	[ProtoMember(1, Name = "reset")]
	public bool reset
	{
		get
		{
			return __pbn__reset == true;
		}
		set
		{
			__pbn__reset = value;
		}
	}

	[ProtoMember(2, Name = "entries")]
	public List<GMInvisibleMailEntry> entries { get; } = new List<GMInvisibleMailEntry>();

	[ProtoMember(3, Name = "complete")]
	public bool complete
	{
		get
		{
			return __pbn__complete == true;
		}
		set
		{
			__pbn__complete = value;
		}
	}

	[ProtoMember(4, Name = "error")]
	public byte[] error
	{
		get
		{
			return __pbn__error;
		}
		set
		{
			__pbn__error = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetReset(bool reset)
	{
		if (!ProtoPoolBase.CheckDefault(reset))
		{
			this.reset = reset;
		}
	}

	public bool ShouldSerializeReset()
	{
		return __pbn__reset.HasValue;
	}

	public void ResetReset()
	{
		__pbn__reset = null;
	}

	public void SetComplete(bool complete)
	{
		if (!ProtoPoolBase.CheckDefault(complete))
		{
			this.complete = complete;
		}
	}

	public bool ShouldSerializeComplete()
	{
		return __pbn__complete.HasValue;
	}

	public void ResetComplete()
	{
		__pbn__complete = null;
	}

	public void SetError(byte[] error)
	{
		if (!ProtoPoolBase.CheckDefault(error))
		{
			this.error = error;
		}
	}

	public bool ShouldSerializeError()
	{
		return __pbn__error != null;
	}

	public void ResetError()
	{
		__pbn__error = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetReset();
		foreach (GMInvisibleMailEntry entry in entries)
		{
			if (entry != null)
			{
				ProtoFactory.Recycle(entry);
			}
		}
		entries.Clear();
		ResetComplete();
		ResetError();
	}
}
