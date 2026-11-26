using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class NestCoopLevelHistory : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__levelId;

	private SceneMode? __pbn__mode;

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

	[ProtoMember(2, Name = "mode")]
	[DefaultValue(SceneMode.SceneModeDefault)]
	public SceneMode mode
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

	public void SetMode(SceneMode mode)
	{
		if (!ProtoPoolBase.CheckDefault(in mode))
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
		ResetLevelId();
		ResetMode();
	}
}
