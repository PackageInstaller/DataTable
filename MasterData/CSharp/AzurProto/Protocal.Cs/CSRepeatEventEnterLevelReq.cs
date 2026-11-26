using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSRepeatEventEnterLevelReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__activity;

	private uint? __pbn__chapter;

	private uint? __pbn__level;

	private uint? __pbn__mode;

	[ProtoMember(1, Name = "activity")]
	public uint activity
	{
		get
		{
			return __pbn__activity.GetValueOrDefault();
		}
		set
		{
			__pbn__activity = value;
		}
	}

	[ProtoMember(2, Name = "chapter")]
	public uint chapter
	{
		get
		{
			return __pbn__chapter.GetValueOrDefault();
		}
		set
		{
			__pbn__chapter = value;
		}
	}

	[ProtoMember(3, Name = "level")]
	public uint level
	{
		get
		{
			return __pbn__level.GetValueOrDefault();
		}
		set
		{
			__pbn__level = value;
		}
	}

	[ProtoMember(4, Name = "mode")]
	public uint mode
	{
		get
		{
			return __pbn__mode.GetValueOrDefault();
		}
		set
		{
			__pbn__mode = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetActivity(uint activity)
	{
		if (!ProtoPoolBase.CheckDefault(activity))
		{
			this.activity = activity;
		}
	}

	public bool ShouldSerializeActivity()
	{
		return __pbn__activity.HasValue;
	}

	public void ResetActivity()
	{
		__pbn__activity = null;
	}

	public void SetChapter(uint chapter)
	{
		if (!ProtoPoolBase.CheckDefault(chapter))
		{
			this.chapter = chapter;
		}
	}

	public bool ShouldSerializeChapter()
	{
		return __pbn__chapter.HasValue;
	}

	public void ResetChapter()
	{
		__pbn__chapter = null;
	}

	public void SetLevel(uint level)
	{
		if (!ProtoPoolBase.CheckDefault(level))
		{
			this.level = level;
		}
	}

	public bool ShouldSerializeLevel()
	{
		return __pbn__level.HasValue;
	}

	public void ResetLevel()
	{
		__pbn__level = null;
	}

	public void SetMode(uint mode)
	{
		if (!ProtoPoolBase.CheckDefault(mode))
		{
			this.mode = mode;
		}
	}

	public bool ShouldSerializeMode()
	{
		return __pbn__mode.HasValue;
	}

	public void ResetMode()
	{
		__pbn__mode = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetActivity();
		ResetChapter();
		ResetLevel();
		ResetMode();
	}
}
