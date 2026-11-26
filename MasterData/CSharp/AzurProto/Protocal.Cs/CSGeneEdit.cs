using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSGeneEdit : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__guid;

	[ProtoMember(1, Name = "gene_infos")]
	public List<NewGeneInfo> geneInfos { get; } = new List<NewGeneInfo>();

	[ProtoMember(2, Name = "guid")]
	public ulong guid
	{
		get
		{
			return __pbn__guid.GetValueOrDefault();
		}
		set
		{
			__pbn__guid = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetGuid(ulong guid)
	{
		if (!ProtoPoolBase.CheckDefault(guid))
		{
			this.guid = guid;
		}
	}

	public bool ShouldSerializeGuid()
	{
		return __pbn__guid.HasValue;
	}

	public void ResetGuid()
	{
		__pbn__guid = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (NewGeneInfo geneInfo in geneInfos)
		{
			if (geneInfo != null)
			{
				ProtoFactory.Recycle(geneInfo);
			}
		}
		geneInfos.Clear();
		ResetGuid();
	}
}
