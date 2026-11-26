using Azur.Core.Collection;

namespace Azur.Core.MMap;

public struct ConfigSOExampleB : IAzurConfig
{
	private int _pointerOffset;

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

	public int bodySize => 64;

	public Hash128Key fingerprint => new Hash128Key(8037376830064945521uL, 9478315421774974933uL);

	public ConfigKeyframe keyframe => AzurConfigReadHelper.ReadKeyframe(_pointerOffset, 0);

	public UObjectId soExampleAUID => AzurConfigReadHelper.ReadUObjectId(_pointerOffset, 32);

	public ConfigObject soExampleA => AzurConfigReadHelper.GetConfigObject(AzurConfigReadHelper.ReadUObjectId(_pointerOffset, 32));

	public ConfigDictionary<VString, int> stringDic => AzurConfigReadHelper.ReadDictionary<VString, int>(_pointerOffset, 44);

	public ConfigDictionary<int, int> intDic => AzurConfigReadHelper.ReadDictionary<int, int>(_pointerOffset, 48);

	public ConfigArray<VString> stringList => AzurConfigReadHelper.ReadArray<VString>(_pointerOffset, 52);

	public int a => AzurConfigReadHelper.ReadInt32(_pointerOffset, 56);

	public int propertyA => AzurConfigReadHelper.ReadInt32(_pointerOffset, 60);

	public static bool operator ==(ConfigSOExampleB a, ConfigSOExampleB b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigSOExampleB a, ConfigSOExampleB b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigSOExampleB? a, ConfigSOExampleB? b)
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

	public static bool operator !=(ConfigSOExampleB? a, ConfigSOExampleB? b)
	{
		return !(a == b);
	}
}
