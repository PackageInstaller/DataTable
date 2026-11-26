using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class DungeonMaterialInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__materialId;

	private uint? __pbn__materialStar;

	private ulong? __pbn__successTime;

	private uint? __pbn__difficultyId;

	private uint? __pbn__successCount;

	[ProtoMember(1, Name = "material_id")]
	public uint materialId
	{
		get
		{
			return __pbn__materialId.GetValueOrDefault();
		}
		set
		{
			__pbn__materialId = value;
		}
	}

	[ProtoMember(2, Name = "material_star")]
	public uint materialStar
	{
		get
		{
			return __pbn__materialStar.GetValueOrDefault();
		}
		set
		{
			__pbn__materialStar = value;
		}
	}

	[ProtoMember(3, Name = "success_time")]
	public ulong successTime
	{
		get
		{
			return __pbn__successTime.GetValueOrDefault();
		}
		set
		{
			__pbn__successTime = value;
		}
	}

	[ProtoMember(4, Name = "difficulty_id")]
	public uint difficultyId
	{
		get
		{
			return __pbn__difficultyId.GetValueOrDefault();
		}
		set
		{
			__pbn__difficultyId = value;
		}
	}

	[ProtoMember(5, Name = "success_count")]
	public uint successCount
	{
		get
		{
			return __pbn__successCount.GetValueOrDefault();
		}
		set
		{
			__pbn__successCount = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetMaterialId(uint materialId)
	{
		if (!ProtoPoolBase.CheckDefault(materialId))
		{
			this.materialId = materialId;
		}
	}

	public bool ShouldSerializeMaterialId()
	{
		return __pbn__materialId.HasValue;
	}

	public void ResetMaterialId()
	{
		__pbn__materialId = null;
	}

	public void SetMaterialStar(uint materialStar)
	{
		if (!ProtoPoolBase.CheckDefault(materialStar))
		{
			this.materialStar = materialStar;
		}
	}

	public bool ShouldSerializeMaterialStar()
	{
		return __pbn__materialStar.HasValue;
	}

	public void ResetMaterialStar()
	{
		__pbn__materialStar = null;
	}

	public void SetSuccessTime(ulong successTime)
	{
		if (!ProtoPoolBase.CheckDefault(successTime))
		{
			this.successTime = successTime;
		}
	}

	public bool ShouldSerializeSuccessTime()
	{
		return __pbn__successTime.HasValue;
	}

	public void ResetSuccessTime()
	{
		__pbn__successTime = null;
	}

	public void SetDifficultyId(uint difficultyId)
	{
		if (!ProtoPoolBase.CheckDefault(difficultyId))
		{
			this.difficultyId = difficultyId;
		}
	}

	public bool ShouldSerializeDifficultyId()
	{
		return __pbn__difficultyId.HasValue;
	}

	public void ResetDifficultyId()
	{
		__pbn__difficultyId = null;
	}

	public void SetSuccessCount(uint successCount)
	{
		if (!ProtoPoolBase.CheckDefault(successCount))
		{
			this.successCount = successCount;
		}
	}

	public bool ShouldSerializeSuccessCount()
	{
		return __pbn__successCount.HasValue;
	}

	public void ResetSuccessCount()
	{
		__pbn__successCount = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetMaterialId();
		ResetMaterialStar();
		ResetSuccessTime();
		ResetDifficultyId();
		ResetSuccessCount();
	}
}
