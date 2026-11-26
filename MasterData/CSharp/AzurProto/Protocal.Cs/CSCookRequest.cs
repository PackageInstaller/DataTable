using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSCookRequest : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__buildGuid;

	private uint? __pbn__cookId;

	private uint? __pbn__cookCount;

	[ProtoMember(1, Name = "build_guid")]
	public uint buildGuid
	{
		get
		{
			return __pbn__buildGuid.GetValueOrDefault();
		}
		set
		{
			__pbn__buildGuid = value;
		}
	}

	[ProtoMember(2, Name = "cook_id")]
	public uint cookId
	{
		get
		{
			return __pbn__cookId.GetValueOrDefault();
		}
		set
		{
			__pbn__cookId = value;
		}
	}

	[ProtoMember(3, Name = "cook_material")]
	public List<SimpleItem> cookMaterials { get; } = new List<SimpleItem>();

	[ProtoMember(4, Name = "cook_count")]
	public uint cookCount
	{
		get
		{
			return __pbn__cookCount.GetValueOrDefault();
		}
		set
		{
			__pbn__cookCount = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetBuildGuid(uint buildGuid)
	{
		if (!ProtoPoolBase.CheckDefault(buildGuid))
		{
			this.buildGuid = buildGuid;
		}
	}

	public bool ShouldSerializeBuildGuid()
	{
		return __pbn__buildGuid.HasValue;
	}

	public void ResetBuildGuid()
	{
		__pbn__buildGuid = null;
	}

	public void SetCookId(uint cookId)
	{
		if (!ProtoPoolBase.CheckDefault(cookId))
		{
			this.cookId = cookId;
		}
	}

	public bool ShouldSerializeCookId()
	{
		return __pbn__cookId.HasValue;
	}

	public void ResetCookId()
	{
		__pbn__cookId = null;
	}

	public void SetCookCount(uint cookCount)
	{
		if (!ProtoPoolBase.CheckDefault(cookCount))
		{
			this.cookCount = cookCount;
		}
	}

	public bool ShouldSerializeCookCount()
	{
		return __pbn__cookCount.HasValue;
	}

	public void ResetCookCount()
	{
		__pbn__cookCount = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetBuildGuid();
		ResetCookId();
		foreach (SimpleItem cookMaterial in cookMaterials)
		{
			if (cookMaterial != null)
			{
				ProtoFactory.Recycle(cookMaterial);
			}
		}
		cookMaterials.Clear();
		ResetCookCount();
	}
}
