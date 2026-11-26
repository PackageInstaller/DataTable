using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GeneList : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private bool? __pbn__isLock;

	[ProtoMember(1, Name = "gene_infos")]
	public List<GeneSkillInfo> geneInfos { get; } = new List<GeneSkillInfo>();

	[ProtoMember(2, Name = "is_lock")]
	public bool isLock
	{
		get
		{
			return __pbn__isLock == true;
		}
		set
		{
			__pbn__isLock = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetIsLock(bool isLock)
	{
		if (!ProtoPoolBase.CheckDefault(isLock))
		{
			this.isLock = isLock;
		}
	}

	public bool ShouldSerializeIsLock()
	{
		return __pbn__isLock.HasValue;
	}

	public void ResetIsLock()
	{
		__pbn__isLock = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (GeneSkillInfo geneInfo in geneInfos)
		{
			if (geneInfo != null)
			{
				ProtoFactory.Recycle(geneInfo);
			}
		}
		geneInfos.Clear();
		ResetIsLock();
	}
}
