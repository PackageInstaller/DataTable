using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCElementSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__forceFlushAgent;

	private ElementSyncReason? __pbn__reason;

	[ProtoMember(1, Name = "add_elements")]
	public List<SCElementInfo> addElements { get; } = new List<SCElementInfo>();

	[ProtoMember(2, Name = "del_elements")]
	public List<SCElementInfo> delElements { get; } = new List<SCElementInfo>();

	[ProtoMember(3, Name = "force_flush_agent")]
	public ulong forceFlushAgent
	{
		get
		{
			return __pbn__forceFlushAgent.GetValueOrDefault();
		}
		set
		{
			__pbn__forceFlushAgent = value;
		}
	}

	[ProtoMember(4, Name = "reason")]
	[DefaultValue(ElementSyncReason.ESRNone)]
	public ElementSyncReason reason
	{
		get
		{
			return __pbn__reason.GetValueOrDefault();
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

	public void SetForceFlushAgent(ulong forceFlushAgent)
	{
		if (!ProtoPoolBase.CheckDefault(forceFlushAgent))
		{
			this.forceFlushAgent = forceFlushAgent;
		}
	}

	public bool ShouldSerializeForceFlushAgent()
	{
		return __pbn__forceFlushAgent.HasValue;
	}

	public void ResetForceFlushAgent()
	{
		__pbn__forceFlushAgent = null;
	}

	public void SetReason(ElementSyncReason reason)
	{
		if (!ProtoPoolBase.CheckDefault(in reason))
		{
			this.reason = reason;
		}
	}

	public bool ShouldSerializeReason()
	{
		return __pbn__reason.HasValue;
	}

	public void ResetReason()
	{
		__pbn__reason = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (SCElementInfo addElement in addElements)
		{
			if (addElement != null)
			{
				ProtoFactory.Recycle(addElement);
			}
		}
		addElements.Clear();
		foreach (SCElementInfo delElement in delElements)
		{
			if (delElement != null)
			{
				ProtoFactory.Recycle(delElement);
			}
		}
		delElements.Clear();
		ResetForceFlushAgent();
		ResetReason();
	}
}
