using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSTimeScaleSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private float? __pbn__playerScale;

	private ulong? __pbn__time;

	[ProtoMember(1, Name = "player_scale")]
	public float playerScale
	{
		get
		{
			return __pbn__playerScale.GetValueOrDefault();
		}
		set
		{
			__pbn__playerScale = value;
		}
	}

	[ProtoMember(2, Name = "entity_scale")]
	public List<TimeScaleInfo> entityScales { get; } = new List<TimeScaleInfo>();

	[ProtoMember(3, Name = "time")]
	public ulong time
	{
		get
		{
			return __pbn__time.GetValueOrDefault();
		}
		set
		{
			__pbn__time = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetPlayerScale(float playerScale)
	{
		if (!ProtoPoolBase.CheckDefault(playerScale))
		{
			this.playerScale = playerScale;
		}
	}

	public bool ShouldSerializePlayerScale()
	{
		return __pbn__playerScale.HasValue;
	}

	public void ResetPlayerScale()
	{
		__pbn__playerScale = null;
	}

	public void SetTime(ulong time)
	{
		if (!ProtoPoolBase.CheckDefault(time))
		{
			this.time = time;
		}
	}

	public bool ShouldSerializeTime()
	{
		return __pbn__time.HasValue;
	}

	public void ResetTime()
	{
		__pbn__time = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPlayerScale();
		foreach (TimeScaleInfo entityScale in entityScales)
		{
			if (entityScale != null)
			{
				ProtoFactory.Recycle(entityScale);
			}
		}
		entityScales.Clear();
		ResetTime();
	}
}
