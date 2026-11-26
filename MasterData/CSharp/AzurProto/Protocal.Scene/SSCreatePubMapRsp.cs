using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Scene;

[ProtoContract]
public class SSCreatePubMapRsp : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__lineId;

	private uint? __pbn__mapId;

	private int? __pbn__err;

	private string __pbn__worldUidStr;

	[ProtoMember(1, Name = "line_id")]
	public uint lineId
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

	[ProtoMember(2, Name = "map_id")]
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

	[ProtoMember(3, Name = "err")]
	public int err
	{
		get
		{
			return __pbn__err.GetValueOrDefault();
		}
		set
		{
			__pbn__err = value;
		}
	}

	[ProtoMember(4, Name = "world_uid_str")]
	[DefaultValue("")]
	public string worldUidStr
	{
		get
		{
			return __pbn__worldUidStr ?? "";
		}
		set
		{
			__pbn__worldUidStr = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetLineId(uint lineId)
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

	public void SetErr(int err)
	{
		if (!ProtoPoolBase.CheckDefault(err))
		{
			this.err = err;
		}
	}

	public bool ShouldSerializeErr()
	{
		return __pbn__err.HasValue;
	}

	public void ResetErr()
	{
		__pbn__err = null;
	}

	public void SetWorldUidStr(string worldUidStr)
	{
		if (!ProtoPoolBase.CheckDefault(worldUidStr))
		{
			this.worldUidStr = worldUidStr;
		}
	}

	public bool ShouldSerializeWorldUidStr()
	{
		return __pbn__worldUidStr != null;
	}

	public void ResetWorldUidStr()
	{
		__pbn__worldUidStr = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetLineId();
		ResetMapId();
		ResetErr();
		ResetWorldUidStr();
	}
}
