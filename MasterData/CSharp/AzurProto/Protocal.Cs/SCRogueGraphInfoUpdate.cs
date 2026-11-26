using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCRogueGraphInfoUpdate : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "graph_data", IsRequired = true)]
	public GraphData graphData { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (graphData != null)
		{
			ProtoFactory.Recycle(graphData);
			graphData = null;
		}
	}
}
