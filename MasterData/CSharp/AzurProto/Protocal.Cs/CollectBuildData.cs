using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CollectBuildData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__guid;

	private uint? __pbn__buildId;

	private uint? __pbn__startTime;

	private ulong? __pbn__petGuid;

	private uint? __pbn__productChooseId;

	private ulong? __pbn__chooseTime;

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

	[ProtoMember(3, Name = "product_infos")]
	public List<CollectProductInfo> productInfos { get; } = new List<CollectProductInfo>();

	[ProtoMember(4, Name = "start_time")]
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

	[ProtoMember(5, Name = "pet_guid")]
	public ulong petGuid
	{
		get
		{
			return __pbn__petGuid.GetValueOrDefault();
		}
		set
		{
			__pbn__petGuid = value;
		}
	}

	[ProtoMember(7, Name = "items")]
	public List<CollectItem> items { get; } = new List<CollectItem>();

	[ProtoMember(8, Name = "product_choose_id")]
	public uint productChooseId
	{
		get
		{
			return __pbn__productChooseId.GetValueOrDefault();
		}
		set
		{
			__pbn__productChooseId = value;
		}
	}

	[ProtoMember(9, Name = "choose_time")]
	public ulong chooseTime
	{
		get
		{
			return __pbn__chooseTime.GetValueOrDefault();
		}
		set
		{
			__pbn__chooseTime = value;
		}
	}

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

	public void SetPetGuid(ulong petGuid)
	{
		if (!ProtoPoolBase.CheckDefault(petGuid))
		{
			this.petGuid = petGuid;
		}
	}

	public bool ShouldSerializePetGuid()
	{
		return __pbn__petGuid.HasValue;
	}

	public void ResetPetGuid()
	{
		__pbn__petGuid = null;
	}

	public void SetProductChooseId(uint productChooseId)
	{
		if (!ProtoPoolBase.CheckDefault(productChooseId))
		{
			this.productChooseId = productChooseId;
		}
	}

	public bool ShouldSerializeProductChooseId()
	{
		return __pbn__productChooseId.HasValue;
	}

	public void ResetProductChooseId()
	{
		__pbn__productChooseId = null;
	}

	public void SetChooseTime(ulong chooseTime)
	{
		if (!ProtoPoolBase.CheckDefault(chooseTime))
		{
			this.chooseTime = chooseTime;
		}
	}

	public bool ShouldSerializeChooseTime()
	{
		return __pbn__chooseTime.HasValue;
	}

	public void ResetChooseTime()
	{
		__pbn__chooseTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetGuid();
		ResetBuildId();
		foreach (CollectProductInfo productInfo in productInfos)
		{
			if (productInfo != null)
			{
				ProtoFactory.Recycle(productInfo);
			}
		}
		productInfos.Clear();
		ResetStartTime();
		ResetPetGuid();
		foreach (CollectItem item in items)
		{
			if (item != null)
			{
				ProtoFactory.Recycle(item);
			}
		}
		items.Clear();
		ResetProductChooseId();
		ResetChooseTime();
	}
}
