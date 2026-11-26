using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class AllPhotoGraphTempletInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "infos")]
	public List<PhotoGraphTempletInfo> infos { get; } = new List<PhotoGraphTempletInfo>();

	[ProtoMember(2, Name = "dels")]
	public uint[] dels { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (PhotoGraphTempletInfo info in infos)
		{
			if (info != null)
			{
				ProtoFactory.Recycle(info);
			}
		}
		infos.Clear();
		dels = null;
	}
}
