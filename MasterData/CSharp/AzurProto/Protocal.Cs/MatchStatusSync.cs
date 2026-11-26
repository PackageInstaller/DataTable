using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class MatchStatusSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__status;

	private uint? __pbn__dungeonId;

	private uint? __pbn__ts;

	private long? __pbn__tsMs;

	private uint? __pbn__reason;

	[ProtoMember(1, Name = "status")]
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

	[ProtoMember(2, Name = "dungeon_id")]
	public uint dungeonId
	{
		get
		{
			return __pbn__dungeonId.GetValueOrDefault();
		}
		set
		{
			__pbn__dungeonId = value;
		}
	}

	[ProtoMember(3, Name = "ts")]
	public uint ts
	{
		get
		{
			return __pbn__ts.GetValueOrDefault();
		}
		set
		{
			__pbn__ts = value;
		}
	}

	[ProtoMember(6, Name = "ts_ms")]
	public long tsMs
	{
		get
		{
			return __pbn__tsMs.GetValueOrDefault();
		}
		set
		{
			__pbn__tsMs = value;
		}
	}

	[ProtoMember(4, Name = "reason")]
	public uint reason
	{
		get
		{
			return __pbn__reason.GetValueOrDefault();
		}
		set
		{
			__pbn__reason = value;
		}
	}

	[ProtoMember(5, Name = "data")]
	public List<byte[]> datas { get; } = new List<byte[]>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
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

	public void SetDungeonId(uint dungeonId)
	{
		if (!ProtoPoolBase.CheckDefault(dungeonId))
		{
			this.dungeonId = dungeonId;
		}
	}

	public bool ShouldSerializeDungeonId()
	{
		return __pbn__dungeonId.HasValue;
	}

	public void ResetDungeonId()
	{
		__pbn__dungeonId = null;
	}

	public void SetTs(uint ts)
	{
		if (!ProtoPoolBase.CheckDefault(ts))
		{
			this.ts = ts;
		}
	}

	public bool ShouldSerializeTs()
	{
		return __pbn__ts.HasValue;
	}

	public void ResetTs()
	{
		__pbn__ts = null;
	}

	public void SetTsMs(long tsMs)
	{
		if (!ProtoPoolBase.CheckDefault(tsMs))
		{
			this.tsMs = tsMs;
		}
	}

	public bool ShouldSerializeTsMs()
	{
		return __pbn__tsMs.HasValue;
	}

	public void ResetTsMs()
	{
		__pbn__tsMs = null;
	}

	public void SetReason(uint reason)
	{
		if (!ProtoPoolBase.CheckDefault(reason))
		{
			this.reason = reason;
		}
	}

	public bool ShouldSerializeReason()
	{
		return __pbn__reason.HasValue;
	}

	public void ResetReason()
	{
		__pbn__reason = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetStatus();
		ResetDungeonId();
		ResetTs();
		ResetTsMs();
		ResetReason();
		datas.Clear();
	}
}
