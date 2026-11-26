using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SavePointList : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "save_points")]
	public List<SavePointInfo> savePoints { get; } = new List<SavePointInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (SavePointInfo savePoint in savePoints)
		{
			if (savePoint != null)
			{
				ProtoFactory.Recycle(savePoint);
			}
		}
		savePoints.Clear();
	}
}
