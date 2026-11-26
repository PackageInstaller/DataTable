using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class RepeatEventLevelFinishedData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__levelId;

	private uint? __pbn__eventId;

	private uint? __pbn__timeId;

	[ProtoMember(1, Name = "level_id")]
	public uint levelId
	{
		get
		{
			return __pbn__levelId.GetValueOrDefault();
		}
		set
		{
			__pbn__levelId = value;
		}
	}

	[ProtoMember(2, Name = "mode_save_data")]
	public List<RepeatEventLevelFinishedModeSavedData> modeSaveDatas { get; } = new List<RepeatEventLevelFinishedModeSavedData>();

	[ProtoMember(4, Name = "public_data")]
	public RepeatEventLevelFinishedPublicData publicData { get; set; }

	[ProtoMember(5, Name = "event_id")]
	public uint eventId
	{
		get
		{
			return __pbn__eventId.GetValueOrDefault();
		}
		set
		{
			__pbn__eventId = value;
		}
	}

	[ProtoMember(6, Name = "time_id")]
	public uint timeId
	{
		get
		{
			return __pbn__timeId.GetValueOrDefault();
		}
		set
		{
			__pbn__timeId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetLevelId(uint levelId)
	{
		if (!ProtoPoolBase.CheckDefault(levelId))
		{
			this.levelId = levelId;
		}
	}

	public bool ShouldSerializeLevelId()
	{
		return __pbn__levelId.HasValue;
	}

	public void ResetLevelId()
	{
		__pbn__levelId = null;
	}

	public void SetEventId(uint eventId)
	{
		if (!ProtoPoolBase.CheckDefault(eventId))
		{
			this.eventId = eventId;
		}
	}

	public bool ShouldSerializeEventId()
	{
		return __pbn__eventId.HasValue;
	}

	public void ResetEventId()
	{
		__pbn__eventId = null;
	}

	public void SetTimeId(uint timeId)
	{
		if (!ProtoPoolBase.CheckDefault(timeId))
		{
			this.timeId = timeId;
		}
	}

	public bool ShouldSerializeTimeId()
	{
		return __pbn__timeId.HasValue;
	}

	public void ResetTimeId()
	{
		__pbn__timeId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetLevelId();
		foreach (RepeatEventLevelFinishedModeSavedData modeSaveData in modeSaveDatas)
		{
			if (modeSaveData != null)
			{
				ProtoFactory.Recycle(modeSaveData);
			}
		}
		modeSaveDatas.Clear();
		if (publicData != null)
		{
			ProtoFactory.Recycle(publicData);
			publicData = null;
		}
		ResetEventId();
		ResetTimeId();
	}
}
