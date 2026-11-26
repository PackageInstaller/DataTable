using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCAbyssGetPassReward : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private AbyssModeType? __pbn__mode;

	[ProtoMember(1, Name = "mode")]
	[DefaultValue(AbyssModeType.AbyssModeNull)]
	public AbyssModeType mode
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

	[ProtoMember(2, Name = "level_info")]
	public List<AbyssLevelInfo> levelInfoes { get; } = new List<AbyssLevelInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetMode(AbyssModeType mode)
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
		ResetMode();
		foreach (AbyssLevelInfo levelInfo in levelInfoes)
		{
			if (levelInfo != null)
			{
				ProtoFactory.Recycle(levelInfo);
			}
		}
		levelInfoes.Clear();
	}
}
