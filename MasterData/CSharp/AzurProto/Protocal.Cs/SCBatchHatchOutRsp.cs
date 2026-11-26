using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCBatchHatchOutRsp : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "results")]
	public List<BatchHatchResult> results { get; } = new List<BatchHatchResult>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (BatchHatchResult result in results)
		{
			if (result != null)
			{
				ProtoFactory.Recycle(result);
			}
		}
		results.Clear();
	}
}
