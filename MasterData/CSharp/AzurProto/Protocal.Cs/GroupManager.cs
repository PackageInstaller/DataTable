using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GroupManager : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__curGroup;

	private uint? __pbn__type;

	private uint? __pbn__lastGroup;

	private GroupManagerChangeSrc? __pbn__src;

	[ProtoMember(1, Name = "groups")]
	public List<Group> groups { get; } = new List<Group>();

	[ProtoMember(3, Name = "cur_group")]
	public uint curGroup
	{
		get
		{
			return __pbn__curGroup.GetValueOrDefault();
		}
		set
		{
			__pbn__curGroup = value;
		}
	}

	[ProtoMember(4, Name = "type")]
	public uint type
	{
		get
		{
			return __pbn__type.GetValueOrDefault();
		}
		set
		{
			__pbn__type = value;
		}
	}

	[ProtoMember(5, Name = "last_group")]
	public uint lastGroup
	{
		get
		{
			return __pbn__lastGroup.GetValueOrDefault();
		}
		set
		{
			__pbn__lastGroup = value;
		}
	}

	[ProtoMember(6, Name = "src")]
	[DefaultValue(GroupManagerChangeSrc.GmsDeaulft)]
	public GroupManagerChangeSrc src
	{
		get
		{
			return __pbn__src.GetValueOrDefault();
		}
		set
		{
			__pbn__src = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetCurGroup(uint curGroup)
	{
		if (!ProtoPoolBase.CheckDefault(curGroup))
		{
			this.curGroup = curGroup;
		}
	}

	public bool ShouldSerializeCurGroup()
	{
		return __pbn__curGroup.HasValue;
	}

	public void ResetCurGroup()
	{
		__pbn__curGroup = null;
	}

	public void SetType(uint type)
	{
		if (!ProtoPoolBase.CheckDefault(type))
		{
			this.type = type;
		}
	}

	public bool ShouldSerializeType()
	{
		return __pbn__type.HasValue;
	}

	public void ResetType()
	{
		__pbn__type = null;
	}

	public void SetLastGroup(uint lastGroup)
	{
		if (!ProtoPoolBase.CheckDefault(lastGroup))
		{
			this.lastGroup = lastGroup;
		}
	}

	public bool ShouldSerializeLastGroup()
	{
		return __pbn__lastGroup.HasValue;
	}

	public void ResetLastGroup()
	{
		__pbn__lastGroup = null;
	}

	public void SetSrc(GroupManagerChangeSrc src)
	{
		if (!ProtoPoolBase.CheckDefault(in src))
		{
			this.src = src;
		}
	}

	public bool ShouldSerializeSrc()
	{
		return __pbn__src.HasValue;
	}

	public void ResetSrc()
	{
		__pbn__src = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (Group group in groups)
		{
			if (group != null)
			{
				ProtoFactory.Recycle(group);
			}
		}
		groups.Clear();
		ResetCurGroup();
		ResetType();
		ResetLastGroup();
		ResetSrc();
	}
}
