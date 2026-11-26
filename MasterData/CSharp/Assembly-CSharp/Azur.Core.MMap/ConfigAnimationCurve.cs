using Azur.Core.Collection;
using UnityEngine;

namespace Azur.Core.MMap;

public struct ConfigAnimationCurve : IAzurConfig
{
	private int _pointerOffset;

	public float Length
	{
		get
		{
			int count = keys.Count;
			if (count > 0)
			{
				return keys[count - 1].time;
			}
			return 0f;
		}
	}

	public int pointerOffset
	{
		get
		{
			return _pointerOffset;
		}
		set
		{
			_pointerOffset = value;
		}
	}

	public bool isValidConfig => _pointerOffset > 0;

	public int bodySize => 12;

	public Hash128Key fingerprint => new Hash128Key(13443048741896324493uL, 17303404045312413799uL);

	public ConfigArray<ConfigKeyframe> keys => AzurConfigReadHelper.ReadArray<ConfigKeyframe>(_pointerOffset, 0);

	public WrapMode postWrapMode => (WrapMode)AzurConfigReadHelper.ReadInt32(_pointerOffset, 4);

	public WrapMode preWrapMode => (WrapMode)AzurConfigReadHelper.ReadInt32(_pointerOffset, 8);

	public AnimationCurve ToAnimationCurve()
	{
		return ConfigConvertPool.Instance.ToAnimationCurve(this);
	}

	public AnimationCurve ConvertToAnimationCurve()
	{
		return new AnimationCurve(ConfigKeyframe.ToKeyframeArray(keys))
		{
			preWrapMode = preWrapMode,
			postWrapMode = postWrapMode
		};
	}

	public static bool operator ==(ConfigAnimationCurve a, ConfigAnimationCurve b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigAnimationCurve a, ConfigAnimationCurve b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigAnimationCurve? a, ConfigAnimationCurve? b)
	{
		if (!a.HasValue)
		{
			if (b.HasValue)
			{
				return b.Value._pointerOffset == 0;
			}
			return true;
		}
		if (!b.HasValue)
		{
			return a.Value._pointerOffset == 0;
		}
		return a.Value._pointerOffset == b.Value._pointerOffset;
	}

	public static bool operator !=(ConfigAnimationCurve? a, ConfigAnimationCurve? b)
	{
		return !(a == b);
	}
}
