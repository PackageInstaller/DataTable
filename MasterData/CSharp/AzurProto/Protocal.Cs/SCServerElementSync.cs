using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCServerElementSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private bool? __pbn__forceSync;

	[ProtoMember(1, Name = "elements")]
	public List<ServerElementInfo> elements { get; } = new List<ServerElementInfo>();

	[ProtoMember(2, Name = "del_elements")]
	public List<ServerElementInfo> delElements { get; } = new List<ServerElementInfo>();

	[ProtoMember(3, Name = "force_sync")]
	public bool forceSync
	{
		get
		{
			return __pbn__forceSync == true;
		}
		set
		{
			__pbn__forceSync = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetForceSync(bool forceSync)
	{
		if (!ProtoPoolBase.CheckDefault(forceSync))
		{
			this.forceSync = forceSync;
		}
	}

	public bool ShouldSerializeForceSync()
	{
		return __pbn__forceSync.HasValue;
	}

	public void ResetForceSync()
	{
		__pbn__forceSync = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (ServerElementInfo element in elements)
		{
			if (element != null)
			{
				ProtoFactory.Recycle(element);
			}
		}
		elements.Clear();
		foreach (ServerElementInfo delElement in delElements)
		{
			if (delElement != null)
			{
				ProtoFactory.Recycle(delElement);
			}
		}
		delElements.Clear();
		ResetForceSync();
	}
}
