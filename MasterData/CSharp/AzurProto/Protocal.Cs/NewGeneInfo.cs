using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class NewGeneInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__pos;

	private uint? __pbn__geneId;

	private uint? __pbn__geneLv;

	[ProtoMember(1, Name = "pos")]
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

	[ProtoMember(2, Name = "gene_id")]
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

	[ProtoMember(3, Name = "gene_lv")]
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

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPos();
		ResetGeneId();
		ResetGeneLv();
	}
}
