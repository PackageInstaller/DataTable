using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SavePointInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__saveId;

	private uint? __pbn__dungeonId;

	private uint? __pbn__timestamp;

	private string __pbn__dungeonName;

	private uint? __pbn__progress;

	[ProtoMember(1, Name = "save_id")]
	public uint saveId
	{
		get
		{
			return __pbn__saveId.GetValueOrDefault();
		}
		set
		{
			__pbn__saveId = value;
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

	[ProtoMember(3, Name = "timestamp")]
	public uint timestamp
	{
		get
		{
			return __pbn__timestamp.GetValueOrDefault();
		}
		set
		{
			__pbn__timestamp = value;
		}
	}

	[ProtoMember(4, Name = "dungeon_name")]
	[DefaultValue("")]
	public string dungeonName
	{
		get
		{
			return __pbn__dungeonName ?? "";
		}
		set
		{
			__pbn__dungeonName = value;
		}
	}

	[ProtoMember(5, Name = "progress")]
	public uint progress
	{
		get
		{
			return __pbn__progress.GetValueOrDefault();
		}
		set
		{
			__pbn__progress = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetSaveId(uint saveId)
	{
		if (!ProtoPoolBase.CheckDefault(saveId))
		{
			this.saveId = saveId;
		}
	}

	public bool ShouldSerializeSaveId()
	{
		return __pbn__saveId.HasValue;
	}

	public void ResetSaveId()
	{
		__pbn__saveId = null;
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

	public void SetTimestamp(uint timestamp)
	{
		if (!ProtoPoolBase.CheckDefault(timestamp))
		{
			this.timestamp = timestamp;
		}
	}

	public bool ShouldSerializeTimestamp()
	{
		return __pbn__timestamp.HasValue;
	}

	public void ResetTimestamp()
	{
		__pbn__timestamp = null;
	}

	public void SetDungeonName(string dungeonName)
	{
		if (!ProtoPoolBase.CheckDefault(dungeonName))
		{
			this.dungeonName = dungeonName;
		}
	}

	public bool ShouldSerializeDungeonName()
	{
		return __pbn__dungeonName != null;
	}

	public void ResetDungeonName()
	{
		__pbn__dungeonName = null;
	}

	public void SetProgress(uint progress)
	{
		if (!ProtoPoolBase.CheckDefault(progress))
		{
			this.progress = progress;
		}
	}

	public bool ShouldSerializeProgress()
	{
		return __pbn__progress.HasValue;
	}

	public void ResetProgress()
	{
		__pbn__progress = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetSaveId();
		ResetDungeonId();
		ResetTimestamp();
		ResetDungeonName();
		ResetProgress();
	}
}
