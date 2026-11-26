using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PlayerAttrInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "attrs")]
	public List<AttrInfo> attrs { get; } = new List<AttrInfo>();

	[ProtoMember(2, Name = "act_attrs")]
	public List<ActivityAttrInfo> actAttrs { get; } = new List<ActivityAttrInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (AttrInfo attr in attrs)
		{
			if (attr != null)
			{
				ProtoFactory.Recycle(attr);
			}
		}
		attrs.Clear();
		foreach (ActivityAttrInfo actAttr in actAttrs)
		{
			if (actAttr != null)
			{
				ProtoFactory.Recycle(actAttr);
			}
		}
		actAttrs.Clear();
	}
}
