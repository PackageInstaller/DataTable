using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PetMutationInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__guid;

	private uint? __pbn__sourceGeneId;

	private uint? __pbn__mutationGeneId;

	[ProtoMember(1, Name = "guid")]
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

	[ProtoMember(2, Name = "source_gene_id")]
	public uint sourceGeneId
	{
		get
		{
			return __pbn__sourceGeneId.GetValueOrDefault();
		}
		set
		{
			__pbn__sourceGeneId = value;
		}
	}

	[ProtoMember(3, Name = "mutation_gene_id")]
	public uint mutationGeneId
	{
		get
		{
			return __pbn__mutationGeneId.GetValueOrDefault();
		}
		set
		{
			__pbn__mutationGeneId = value;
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

	public void SetSourceGeneId(uint sourceGeneId)
	{
		if (!ProtoPoolBase.CheckDefault(sourceGeneId))
		{
			this.sourceGeneId = sourceGeneId;
		}
	}

	public bool ShouldSerializeSourceGeneId()
	{
		return __pbn__sourceGeneId.HasValue;
	}

	public void ResetSourceGeneId()
	{
		__pbn__sourceGeneId = null;
	}

	public void SetMutationGeneId(uint mutationGeneId)
	{
		if (!ProtoPoolBase.CheckDefault(mutationGeneId))
		{
			this.mutationGeneId = mutationGeneId;
		}
	}

	public bool ShouldSerializeMutationGeneId()
	{
		return __pbn__mutationGeneId.HasValue;
	}

	public void ResetMutationGeneId()
	{
		__pbn__mutationGeneId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetGuid();
		ResetSourceGeneId();
		ResetMutationGeneId();
	}
}
