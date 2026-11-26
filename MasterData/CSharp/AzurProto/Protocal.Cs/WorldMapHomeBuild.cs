using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class WorldMapHomeBuild : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__guid;

	private uint? __pbn__buildId;

	private uint? __pbn__status;

	private uint? __pbn__startTime;

	private ulong? __pbn__stationPetGuid;

	private uint? __pbn__buildType;

	private uint? __pbn__satietyReducePer;

	private uint? __pbn__satietyReduceRemainder;

	private uint? __pbn__buildLevel;

	[ProtoMember(1, Name = "guid")]
	public uint guid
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

	[ProtoMember(2, Name = "build_id")]
	public uint buildId
	{
		get
		{
			return __pbn__buildId.GetValueOrDefault();
		}
		set
		{
			__pbn__buildId = value;
		}
	}

	[ProtoMember(3, Name = "locate")]
	public HomeBuildLocate locate { get; set; }

	[ProtoMember(4, Name = "status")]
	public uint status
	{
		get
		{
			return __pbn__status.GetValueOrDefault();
		}
		set
		{
			__pbn__status = value;
		}
	}

	[ProtoMember(5, Name = "start_time")]
	public uint startTime
	{
		get
		{
			return __pbn__startTime.GetValueOrDefault();
		}
		set
		{
			__pbn__startTime = value;
		}
	}

	[ProtoMember(6, Name = "product")]
	public List<HomeBuildProduct> products { get; } = new List<HomeBuildProduct>();

	[ProtoMember(9, Name = "station_pet_guid")]
	public ulong stationPetGuid
	{
		get
		{
			return __pbn__stationPetGuid.GetValueOrDefault();
		}
		set
		{
			__pbn__stationPetGuid = value;
		}
	}

	[ProtoMember(10, Name = "extra_product")]
	public List<ExtraProduct> extraProducts { get; } = new List<ExtraProduct>();

	[ProtoMember(11, Name = "pet_canteen")]
	public HomeBuildPetCanteen petCanteen { get; set; }

	[ProtoMember(12, Name = "hatch")]
	public HomeBuildHatchInfo hatch { get; set; }

	[ProtoMember(13, Name = "specials")]
	public List<SpecialProductInfos> specials { get; } = new List<SpecialProductInfos>();

	[ProtoMember(14, Name = "auto_info")]
	public HomePetAutoWorkInfo autoInfo { get; set; }

	[ProtoMember(15, Name = "collect_build_data")]
	public CollectBuildData collectBuildData { get; set; }

	[ProtoMember(16, Name = "ranch_pet_work_info")]
	public HomeRanchPetWorkInfo ranchPetWorkInfo { get; set; }

	[ProtoMember(17, Name = "tech_exp")]
	public List<techExpInfo> techExps { get; } = new List<techExpInfo>();

	[ProtoMember(18, Name = "crop_info")]
	public WorldMapBuildCrop cropInfo { get; set; }

	[ProtoMember(19, Name = "dorm")]
	public HomeDormInfo dorm { get; set; }

	[ProtoMember(20, Name = "build_type")]
	public uint buildType
	{
		get
		{
			return __pbn__buildType.GetValueOrDefault();
		}
		set
		{
			__pbn__buildType = value;
		}
	}

	[ProtoMember(21, Name = "satiety_reduce_per")]
	public uint satietyReducePer
	{
		get
		{
			return __pbn__satietyReducePer.GetValueOrDefault();
		}
		set
		{
			__pbn__satietyReducePer = value;
		}
	}

	[ProtoMember(22, Name = "satiety_reduce_remainder")]
	public uint satietyReduceRemainder
	{
		get
		{
			return __pbn__satietyReduceRemainder.GetValueOrDefault();
		}
		set
		{
			__pbn__satietyReduceRemainder = value;
		}
	}

	[ProtoMember(23, Name = "batch_hatch")]
	public HomeBuildBatchHatchInfo batchHatch { get; set; }

	[ProtoMember(24, Name = "build_level")]
	public uint buildLevel
	{
		get
		{
			return __pbn__buildLevel.GetValueOrDefault();
		}
		set
		{
			__pbn__buildLevel = value;
		}
	}

	[ProtoMember(25, Name = "pet_show_info")]
	public HomeBuildPetShowInfo petShowInfo { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetGuid(uint guid)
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

	public void SetBuildId(uint buildId)
	{
		if (!ProtoPoolBase.CheckDefault(buildId))
		{
			this.buildId = buildId;
		}
	}

	public bool ShouldSerializeBuildId()
	{
		return __pbn__buildId.HasValue;
	}

	public void ResetBuildId()
	{
		__pbn__buildId = null;
	}

	public void SetStatus(uint status)
	{
		if (!ProtoPoolBase.CheckDefault(status))
		{
			this.status = status;
		}
	}

	public bool ShouldSerializeStatus()
	{
		return __pbn__status.HasValue;
	}

	public void ResetStatus()
	{
		__pbn__status = null;
	}

	public void SetStartTime(uint startTime)
	{
		if (!ProtoPoolBase.CheckDefault(startTime))
		{
			this.startTime = startTime;
		}
	}

	public bool ShouldSerializeStartTime()
	{
		return __pbn__startTime.HasValue;
	}

	public void ResetStartTime()
	{
		__pbn__startTime = null;
	}

	public void SetStationPetGuid(ulong stationPetGuid)
	{
		if (!ProtoPoolBase.CheckDefault(stationPetGuid))
		{
			this.stationPetGuid = stationPetGuid;
		}
	}

	public bool ShouldSerializeStationPetGuid()
	{
		return __pbn__stationPetGuid.HasValue;
	}

	public void ResetStationPetGuid()
	{
		__pbn__stationPetGuid = null;
	}

	public void SetBuildType(uint buildType)
	{
		if (!ProtoPoolBase.CheckDefault(buildType))
		{
			this.buildType = buildType;
		}
	}

	public bool ShouldSerializeBuildType()
	{
		return __pbn__buildType.HasValue;
	}

	public void ResetBuildType()
	{
		__pbn__buildType = null;
	}

	public void SetSatietyReducePer(uint satietyReducePer)
	{
		if (!ProtoPoolBase.CheckDefault(satietyReducePer))
		{
			this.satietyReducePer = satietyReducePer;
		}
	}

	public bool ShouldSerializeSatietyReducePer()
	{
		return __pbn__satietyReducePer.HasValue;
	}

	public void ResetSatietyReducePer()
	{
		__pbn__satietyReducePer = null;
	}

	public void SetSatietyReduceRemainder(uint satietyReduceRemainder)
	{
		if (!ProtoPoolBase.CheckDefault(satietyReduceRemainder))
		{
			this.satietyReduceRemainder = satietyReduceRemainder;
		}
	}

	public bool ShouldSerializeSatietyReduceRemainder()
	{
		return __pbn__satietyReduceRemainder.HasValue;
	}

	public void ResetSatietyReduceRemainder()
	{
		__pbn__satietyReduceRemainder = null;
	}

	public void SetBuildLevel(uint buildLevel)
	{
		if (!ProtoPoolBase.CheckDefault(buildLevel))
		{
			this.buildLevel = buildLevel;
		}
	}

	public bool ShouldSerializeBuildLevel()
	{
		return __pbn__buildLevel.HasValue;
	}

	public void ResetBuildLevel()
	{
		__pbn__buildLevel = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetGuid();
		ResetBuildId();
		if (locate != null)
		{
			ProtoFactory.Recycle(locate);
			locate = null;
		}
		ResetStatus();
		ResetStartTime();
		foreach (HomeBuildProduct product in products)
		{
			if (product != null)
			{
				ProtoFactory.Recycle(product);
			}
		}
		products.Clear();
		ResetStationPetGuid();
		foreach (ExtraProduct extraProduct in extraProducts)
		{
			if (extraProduct != null)
			{
				ProtoFactory.Recycle(extraProduct);
			}
		}
		extraProducts.Clear();
		if (petCanteen != null)
		{
			ProtoFactory.Recycle(petCanteen);
			petCanteen = null;
		}
		if (hatch != null)
		{
			ProtoFactory.Recycle(hatch);
			hatch = null;
		}
		foreach (SpecialProductInfos special in specials)
		{
			if (special != null)
			{
				ProtoFactory.Recycle(special);
			}
		}
		specials.Clear();
		if (autoInfo != null)
		{
			ProtoFactory.Recycle(autoInfo);
			autoInfo = null;
		}
		if (collectBuildData != null)
		{
			ProtoFactory.Recycle(collectBuildData);
			collectBuildData = null;
		}
		if (ranchPetWorkInfo != null)
		{
			ProtoFactory.Recycle(ranchPetWorkInfo);
			ranchPetWorkInfo = null;
		}
		foreach (techExpInfo techExp in techExps)
		{
			if (techExp != null)
			{
				ProtoFactory.Recycle(techExp);
			}
		}
		techExps.Clear();
		if (cropInfo != null)
		{
			ProtoFactory.Recycle(cropInfo);
			cropInfo = null;
		}
		if (dorm != null)
		{
			ProtoFactory.Recycle(dorm);
			dorm = null;
		}
		ResetBuildType();
		ResetSatietyReducePer();
		ResetSatietyReduceRemainder();
		if (batchHatch != null)
		{
			ProtoFactory.Recycle(batchHatch);
			batchHatch = null;
		}
		ResetBuildLevel();
		if (petShowInfo != null)
		{
			ProtoFactory.Recycle(petShowInfo);
			petShowInfo = null;
		}
	}
}
