using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Core.MMap;

public struct ConfigStackElementLayerInfo : IAzurConfig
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

	public int bodySize => 33;

	public Hash128Key fingerprint => new Hash128Key(17101459638158070260uL, 17524505628039315319uL);

	public MyFloat layerDisperseTime => AzurConfigReadHelper.Read<MyFloat>(_pointerOffset, 0);

	public ConfigArray<int> elementList => AzurConfigReadHelper.ReadArray<int>(_pointerOffset, 8);

	public ConfigArray<UObjectId> elementDataList => AzurConfigReadHelper.ReadArray<UObjectId>(_pointerOffset, 12);

	public ConfigElementEffect effect => new ConfigElementEffect
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 16)
	};

	public int layerCnt => AzurConfigReadHelper.ReadInt32(_pointerOffset, 20);

	public int layerDisperse => AzurConfigReadHelper.ReadInt32(_pointerOffset, 24);

	public int iconId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 28);

	public bool hasEffect => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 32);

	public static bool operator ==(ConfigStackElementLayerInfo a, ConfigStackElementLayerInfo b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigStackElementLayerInfo a, ConfigStackElementLayerInfo b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigStackElementLayerInfo? a, ConfigStackElementLayerInfo? b)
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

	public static bool operator !=(ConfigStackElementLayerInfo? a, ConfigStackElementLayerInfo? b)
	{
		return !(a == b);
	}
}
