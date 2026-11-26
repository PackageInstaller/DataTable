using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CatchPetInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__uuid;

	private uint? __pbn__grade;

	private uint? __pbn__geneSize;

	private uint? __pbn__rank;

	private uint? __pbn__petLenId;

	[ProtoMember(1, Name = "uuid")]
	public ulong uuid
	{
		get
		{
			return __pbn__uuid.GetValueOrDefault();
		}
		set
		{
			__pbn__uuid = value;
		}
	}

	[ProtoMember(2, Name = "grade")]
	public uint grade
	{
		get
		{
			return __pbn__grade.GetValueOrDefault();
		}
		set
		{
			__pbn__grade = value;
		}
	}

	[ProtoMember(3, Name = "gene_size")]
	public uint geneSize
	{
		get
		{
			return __pbn__geneSize.GetValueOrDefault();
		}
		set
		{
			__pbn__geneSize = value;
		}
	}

	[ProtoMember(4, Name = "gene_infos")]
	public List<NewGeneInfo> geneInfos { get; } = new List<NewGeneInfo>();

	[ProtoMember(5, Name = "rank")]
	public uint rank
	{
		get
		{
			return __pbn__rank.GetValueOrDefault();
		}
		set
		{
			__pbn__rank = value;
		}
	}

	[ProtoMember(6, Name = "catch_pet_times")]
	public List<CatchPetTimes> catchPetTimes { get; } = new List<CatchPetTimes>();

	[ProtoMember(7, Name = "pet_len_id")]
	public uint petLenId
	{
		get
		{
			return __pbn__petLenId.GetValueOrDefault();
		}
		set
		{
			__pbn__petLenId = value;
		}
	}

	[ProtoMember(8, Name = "comprehension")]
	public List<Comprehension> comprehensions { get; } = new List<Comprehension>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetUuid(ulong uuid)
	{
		if (!ProtoPoolBase.CheckDefault(uuid))
		{
			this.uuid = uuid;
		}
	}

	public bool ShouldSerializeUuid()
	{
		return __pbn__uuid.HasValue;
	}

	public void ResetUuid()
	{
		__pbn__uuid = null;
	}

	public void SetGrade(uint grade)
	{
		if (!ProtoPoolBase.CheckDefault(grade))
		{
			this.grade = grade;
		}
	}

	public bool ShouldSerializeGrade()
	{
		return __pbn__grade.HasValue;
	}

	public void ResetGrade()
	{
		__pbn__grade = null;
	}

	public void SetGeneSize(uint geneSize)
	{
		if (!ProtoPoolBase.CheckDefault(geneSize))
		{
			this.geneSize = geneSize;
		}
	}

	public bool ShouldSerializeGeneSize()
	{
		return __pbn__geneSize.HasValue;
	}

	public void ResetGeneSize()
	{
		__pbn__geneSize = null;
	}

	public void SetRank(uint rank)
	{
		if (!ProtoPoolBase.CheckDefault(rank))
		{
			this.rank = rank;
		}
	}

	public bool ShouldSerializeRank()
	{
		return __pbn__rank.HasValue;
	}

	public void ResetRank()
	{
		__pbn__rank = null;
	}

	public void SetPetLenId(uint petLenId)
	{
		if (!ProtoPoolBase.CheckDefault(petLenId))
		{
			this.petLenId = petLenId;
		}
	}

	public bool ShouldSerializePetLenId()
	{
		return __pbn__petLenId.HasValue;
	}

	public void ResetPetLenId()
	{
		__pbn__petLenId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetUuid();
		ResetGrade();
		ResetGeneSize();
		foreach (NewGeneInfo geneInfo in geneInfos)
		{
			if (geneInfo != null)
			{
				ProtoFactory.Recycle(geneInfo);
			}
		}
		geneInfos.Clear();
		ResetRank();
		foreach (CatchPetTimes catchPetTime in catchPetTimes)
		{
			if (catchPetTime != null)
			{
				ProtoFactory.Recycle(catchPetTime);
			}
		}
		catchPetTimes.Clear();
		ResetPetLenId();
		foreach (Comprehension comprehension in comprehensions)
		{
			if (comprehension != null)
			{
				ProtoFactory.Recycle(comprehension);
			}
		}
		comprehensions.Clear();
	}
}
