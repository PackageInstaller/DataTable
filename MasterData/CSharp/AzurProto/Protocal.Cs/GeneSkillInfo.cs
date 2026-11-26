using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GeneSkillInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__geneId;

	private uint? __pbn__geneLv;

	private bool? __pbn__isUr;

	private uint? __pbn__pos;

	private uint? __pbn__listPos;

	[ProtoMember(1, Name = "gene_id")]
	public uint geneId
	{
		get
		{
			return __pbn__geneId.GetValueOrDefault();
		}
		set
		{
			__pbn__geneId = value;
		}
	}

	[ProtoMember(2, Name = "gene_lv")]
	public uint geneLv
	{
		get
		{
			return __pbn__geneLv.GetValueOrDefault();
		}
		set
		{
			__pbn__geneLv = value;
		}
	}

	[ProtoMember(3, Name = "is_ur")]
	public bool isUr
	{
		get
		{
			return __pbn__isUr == true;
		}
		set
		{
			__pbn__isUr = value;
		}
	}

	[ProtoMember(4, Name = "pos")]
	public uint pos
	{
		get
		{
			return __pbn__pos.GetValueOrDefault();
		}
		set
		{
			__pbn__pos = value;
		}
	}

	[ProtoMember(5, Name = "list_pos")]
	public uint listPos
	{
		get
		{
			return __pbn__listPos.GetValueOrDefault();
		}
		set
		{
			__pbn__listPos = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetGeneId(uint geneId)
	{
		if (!ProtoPoolBase.CheckDefault(geneId))
		{
			this.geneId = geneId;
		}
	}

	public bool ShouldSerializeGeneId()
	{
		return __pbn__geneId.HasValue;
	}

	public void ResetGeneId()
	{
		__pbn__geneId = null;
	}

	public void SetGeneLv(uint geneLv)
	{
		if (!ProtoPoolBase.CheckDefault(geneLv))
		{
			this.geneLv = geneLv;
		}
	}

	public bool ShouldSerializeGeneLv()
	{
		return __pbn__geneLv.HasValue;
	}

	public void ResetGeneLv()
	{
		__pbn__geneLv = null;
	}

	public void SetIsUr(bool isUr)
	{
		if (!ProtoPoolBase.CheckDefault(isUr))
		{
			this.isUr = isUr;
		}
	}

	public bool ShouldSerializeIsUr()
	{
		return __pbn__isUr.HasValue;
	}

	public void ResetIsUr()
	{
		__pbn__isUr = null;
	}

	public void SetPos(uint pos)
	{
		if (!ProtoPoolBase.CheckDefault(pos))
		{
			this.pos = pos;
		}
	}

	public bool ShouldSerializePos()
	{
		return __pbn__pos.HasValue;
	}

	public void ResetPos()
	{
		__pbn__pos = null;
	}

	public void SetListPos(uint listPos)
	{
		if (!ProtoPoolBase.CheckDefault(listPos))
		{
			this.listPos = listPos;
		}
	}

	public bool ShouldSerializeListPos()
	{
		return __pbn__listPos.HasValue;
	}

	public void ResetListPos()
	{
		__pbn__listPos = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetGeneId();
		ResetGeneLv();
		ResetIsUr();
		ResetPos();
		ResetListPos();
	}
}
