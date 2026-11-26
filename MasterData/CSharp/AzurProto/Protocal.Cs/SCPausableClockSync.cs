using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCPausableClockSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__syncTimeMs;

	private string __pbn__name;

	private long? __pbn__nowMs;

	private long? __pbn__totalPausedMs;

	private bool? __pbn__paused;

	[ProtoMember(1, Name = "sync_time_ms")]
	public ulong syncTimeMs
	{
		get
		{
			return __pbn__syncTimeMs.GetValueOrDefault();
		}
		set
		{
			__pbn__syncTimeMs = value;
		}
	}

	[ProtoMember(2, Name = "name")]
	[DefaultValue("")]
	public string name
	{
		get
		{
			return __pbn__name ?? "";
		}
		set
		{
			__pbn__name = value;
		}
	}

	[ProtoMember(3, Name = "now_ms")]
	public long nowMs
	{
		get
		{
			return __pbn__nowMs.GetValueOrDefault();
		}
		set
		{
			__pbn__nowMs = value;
		}
	}

	[ProtoMember(4, Name = "total_paused_ms")]
	public long totalPausedMs
	{
		get
		{
			return __pbn__totalPausedMs.GetValueOrDefault();
		}
		set
		{
			__pbn__totalPausedMs = value;
		}
	}

	[ProtoMember(5, Name = "paused")]
	public bool paused
	{
		get
		{
			return __pbn__paused == true;
		}
		set
		{
			__pbn__paused = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetSyncTimeMs(ulong syncTimeMs)
	{
		if (!ProtoPoolBase.CheckDefault(syncTimeMs))
		{
			this.syncTimeMs = syncTimeMs;
		}
	}

	public bool ShouldSerializeSyncTimeMs()
	{
		return __pbn__syncTimeMs.HasValue;
	}

	public void ResetSyncTimeMs()
	{
		__pbn__syncTimeMs = null;
	}

	public void SetName(string name)
	{
		if (!ProtoPoolBase.CheckDefault(name))
		{
			this.name = name;
		}
	}

	public bool ShouldSerializeName()
	{
		return __pbn__name != null;
	}

	public void ResetName()
	{
		__pbn__name = null;
	}

	public void SetNowMs(long nowMs)
	{
		if (!ProtoPoolBase.CheckDefault(nowMs))
		{
			this.nowMs = nowMs;
		}
	}

	public bool ShouldSerializeNowMs()
	{
		return __pbn__nowMs.HasValue;
	}

	public void ResetNowMs()
	{
		__pbn__nowMs = null;
	}

	public void SetTotalPausedMs(long totalPausedMs)
	{
		if (!ProtoPoolBase.CheckDefault(totalPausedMs))
		{
			this.totalPausedMs = totalPausedMs;
		}
	}

	public bool ShouldSerializeTotalPausedMs()
	{
		return __pbn__totalPausedMs.HasValue;
	}

	public void ResetTotalPausedMs()
	{
		__pbn__totalPausedMs = null;
	}

	public void SetPaused(bool paused)
	{
		if (!ProtoPoolBase.CheckDefault(paused))
		{
			this.paused = paused;
		}
	}

	public bool ShouldSerializePaused()
	{
		return __pbn__paused.HasValue;
	}

	public void ResetPaused()
	{
		__pbn__paused = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetSyncTimeMs();
		ResetName();
		ResetNowMs();
		ResetTotalPausedMs();
		ResetPaused();
	}
}
