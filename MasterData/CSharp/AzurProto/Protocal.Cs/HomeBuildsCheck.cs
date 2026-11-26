using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class HomeBuildsCheck : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "callback_data")]
	public HomeBuildsCheckCallbackData callbackData { get; set; }

	[ProtoMember(2, Name = "build_data")]
	public List<HomeBuildsCheckBuildData> buildDatas { get; } = new List<HomeBuildsCheckBuildData>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (callbackData != null)
		{
			ProtoFactory.Recycle(callbackData);
			callbackData = null;
		}
		foreach (HomeBuildsCheckBuildData buildData in buildDatas)
		{
			if (buildData != null)
			{
				ProtoFactory.Recycle(buildData);
			}
		}
		buildDatas.Clear();
	}
}
