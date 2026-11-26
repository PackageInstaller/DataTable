using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSAddPetFood : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__buildGuid;

	private uint? __pbn__operateType;

	[ProtoMember(1, Name = "items")]
	public List<CommonItem> items { get; } = new List<CommonItem>();

	[ProtoMember(2, Name = "build_guid")]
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

	[ProtoMember(3, Name = "operate_type")]
	public uint operateType
	{
		get
		{
			return __pbn__operateType.GetValueOrDefault();
		}
		set
		{
			__pbn__operateType = value;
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

	public void SetOperateType(uint operateType)
	{
		if (!ProtoPoolBase.CheckDefault(operateType))
		{
			this.operateType = operateType;
		}
	}

	public bool ShouldSerializeOperateType()
	{
		return __pbn__operateType.HasValue;
	}

	public void ResetOperateType()
	{
		__pbn__operateType = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (CommonItem item in items)
		{
			if (item != null)
			{
				ProtoFactory.Recycle(item);
			}
		}
		items.Clear();
		ResetBuildGuid();
		ResetOperateType();
	}
}
