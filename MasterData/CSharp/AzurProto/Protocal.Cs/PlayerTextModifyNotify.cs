using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PlayerTextModifyNotify : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private bool? __pbn__all;

	private string __pbn__reason;

	[ProtoMember(1, Name = "modify")]
	public List<PlayerTextModify> modifies { get; } = new List<PlayerTextModify>();

	[ProtoMember(2, Name = "all")]
	public bool all
	{
		get
		{
			return __pbn__all == true;
		}
		set
		{
			__pbn__all = value;
		}
	}

	[ProtoMember(3, Name = "reason")]
	[DefaultValue("")]
	public string reason
	{
		get
		{
			return __pbn__reason ?? "";
		}
		set
		{
			__pbn__reason = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetAll(bool all)
	{
		if (!ProtoPoolBase.CheckDefault(all))
		{
			this.all = all;
		}
	}

	public bool ShouldSerializeAll()
	{
		return __pbn__all.HasValue;
	}

	public void ResetAll()
	{
		__pbn__all = null;
	}

	public void SetReason(string reason)
	{
		if (!ProtoPoolBase.CheckDefault(reason))
		{
			this.reason = reason;
		}
	}

	public bool ShouldSerializeReason()
	{
		return __pbn__reason != null;
	}

	public void ResetReason()
	{
		__pbn__reason = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (PlayerTextModify modify in modifies)
		{
			if (modify != null)
			{
				ProtoFactory.Recycle(modify);
			}
		}
		modifies.Clear();
		ResetAll();
		ResetReason();
	}
}
