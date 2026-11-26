using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Scene;

[ProtoContract]
public class GetGSSvrInfoReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__mapId;

	private uint? __pbn__creatorId;

	private int? __pbn__lineId;

	private string __pbn__nowgsId;

	private uint? __pbn__roleId;

	[ProtoMember(1, Name = "map_id")]
	public uint mapId
	{
		get
		{
			return __pbn__mapId.GetValueOrDefault();
		}
		set
		{
			__pbn__mapId = value;
		}
	}

	[ProtoMember(2, Name = "creator_id")]
	public uint creatorId
	{
		get
		{
			return __pbn__creatorId.GetValueOrDefault();
		}
		set
		{
			__pbn__creatorId = value;
		}
	}

	[ProtoMember(4, Name = "line_id")]
	public int lineId
	{
		get
		{
			return __pbn__lineId.GetValueOrDefault();
		}
		set
		{
			__pbn__lineId = value;
		}
	}

	[ProtoMember(5, Name = "now_gsId")]
	[DefaultValue("")]
	public string nowgsId
	{
		get
		{
			return __pbn__nowgsId ?? "";
		}
		set
		{
			__pbn__nowgsId = value;
		}
	}

	[ProtoMember(6)]
	public uint roleId
	{
		get
		{
			return __pbn__roleId.GetValueOrDefault();
		}
		set
		{
			__pbn__roleId = value;
		}
	}

	[ProtoMember(7, Name = "point_info")]
	public PointInfo pointInfo { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetMapId(uint mapId)
	{
		if (!ProtoPoolBase.CheckDefault(mapId))
		{
			this.mapId = mapId;
		}
	}

	public bool ShouldSerializeMapId()
	{
		return __pbn__mapId.HasValue;
	}

	public void ResetMapId()
	{
		__pbn__mapId = null;
	}

	public void SetCreatorId(uint creatorId)
	{
		if (!ProtoPoolBase.CheckDefault(creatorId))
		{
			this.creatorId = creatorId;
		}
	}

	public bool ShouldSerializeCreatorId()
	{
		return __pbn__creatorId.HasValue;
	}

	public void ResetCreatorId()
	{
		__pbn__creatorId = null;
	}

	public void SetLineId(int lineId)
	{
		if (!ProtoPoolBase.CheckDefault(lineId))
		{
			this.lineId = lineId;
		}
	}

	public bool ShouldSerializeLineId()
	{
		return __pbn__lineId.HasValue;
	}

	public void ResetLineId()
	{
		__pbn__lineId = null;
	}

	public void SetNowgsId(string nowgsId)
	{
		if (!ProtoPoolBase.CheckDefault(nowgsId))
		{
			this.nowgsId = nowgsId;
		}
	}

	public bool ShouldSerializeNowgsId()
	{
		return __pbn__nowgsId != null;
	}

	public void ResetNowgsId()
	{
		__pbn__nowgsId = null;
	}

	public void SetRoleId(uint roleId)
	{
		if (!ProtoPoolBase.CheckDefault(roleId))
		{
			this.roleId = roleId;
		}
	}

	public bool ShouldSerializeRoleId()
	{
		return __pbn__roleId.HasValue;
	}

	public void ResetRoleId()
	{
		__pbn__roleId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetMapId();
		ResetCreatorId();
		ResetLineId();
		ResetNowgsId();
		ResetRoleId();
		if (pointInfo != null)
		{
			ProtoFactory.Recycle(pointInfo);
			pointInfo = null;
		}
	}
}
