using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class HomeBuildsCheckBuildData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__objId;

	private uint? __pbn__assetid;

	private uint? __pbn__materialid1;

	private uint? __pbn__materialid2;

	[ProtoMember(1, Name = "obj_id")]
	public uint objId
	{
		get
		{
			return __pbn__objId.GetValueOrDefault();
		}
		set
		{
			__pbn__objId = value;
		}
	}

	[ProtoMember(2, Name = "assetid")]
	public uint assetid
	{
		get
		{
			return __pbn__assetid.GetValueOrDefault();
		}
		set
		{
			__pbn__assetid = value;
		}
	}

	[ProtoMember(3)]
	public Position3f relativeLocation { get; set; }

	[ProtoMember(4)]
	public RelativeRotation relativeRotation { get; set; }

	[ProtoMember(5)]
	public RelativeScale3D relativeScale3D { get; set; }

	[ProtoMember(6)]
	public Position3f barycenter { get; set; }

	[ProtoMember(7, Name = "Material_id1")]
	public uint materialid1
	{
		get
		{
			return __pbn__materialid1.GetValueOrDefault();
		}
		set
		{
			__pbn__materialid1 = value;
		}
	}

	[ProtoMember(8, Name = "Material_id2")]
	public uint materialid2
	{
		get
		{
			return __pbn__materialid2.GetValueOrDefault();
		}
		set
		{
			__pbn__materialid2 = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetObjId(uint objId)
	{
		if (!ProtoPoolBase.CheckDefault(objId))
		{
			this.objId = objId;
		}
	}

	public bool ShouldSerializeObjId()
	{
		return __pbn__objId.HasValue;
	}

	public void ResetObjId()
	{
		__pbn__objId = null;
	}

	public void SetAssetid(uint assetid)
	{
		if (!ProtoPoolBase.CheckDefault(assetid))
		{
			this.assetid = assetid;
		}
	}

	public bool ShouldSerializeAssetid()
	{
		return __pbn__assetid.HasValue;
	}

	public void ResetAssetid()
	{
		__pbn__assetid = null;
	}

	public void SetMaterialid1(uint materialid1)
	{
		if (!ProtoPoolBase.CheckDefault(materialid1))
		{
			this.materialid1 = materialid1;
		}
	}

	public bool ShouldSerializeMaterialid1()
	{
		return __pbn__materialid1.HasValue;
	}

	public void ResetMaterialid1()
	{
		__pbn__materialid1 = null;
	}

	public void SetMaterialid2(uint materialid2)
	{
		if (!ProtoPoolBase.CheckDefault(materialid2))
		{
			this.materialid2 = materialid2;
		}
	}

	public bool ShouldSerializeMaterialid2()
	{
		return __pbn__materialid2.HasValue;
	}

	public void ResetMaterialid2()
	{
		__pbn__materialid2 = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetObjId();
		ResetAssetid();
		if (relativeLocation != null)
		{
			ProtoFactory.Recycle(relativeLocation);
			relativeLocation = null;
		}
		if (relativeRotation != null)
		{
			ProtoFactory.Recycle(relativeRotation);
			relativeRotation = null;
		}
		if (relativeScale3D != null)
		{
			ProtoFactory.Recycle(relativeScale3D);
			relativeScale3D = null;
		}
		if (barycenter != null)
		{
			ProtoFactory.Recycle(barycenter);
			barycenter = null;
		}
		ResetMaterialid1();
		ResetMaterialid2();
	}
}
