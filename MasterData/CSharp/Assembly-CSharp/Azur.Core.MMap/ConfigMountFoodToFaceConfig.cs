using Azur.Core.Collection;
using Azur.Gameplay.PlayerModule;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Core.MMap;

public struct ConfigMountFoodToFaceConfig : IAzurConfig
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

	public int bodySize => 17;

	public Hash128Key fingerprint => new Hash128Key(6938699569974402984uL, 11979685461090198954uL);

	public EMountStaminaType staminaType => (EMountStaminaType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 0);

	public EmoteIndexType moteIndexType => (EmoteIndexType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 4);

	public EmoteIndexType eyeEmote => (EmoteIndexType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 8);

	public EmoteIndexType mouthEmote => (EmoteIndexType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 12);

	public bool separateConfig => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 16);

	public static bool operator ==(ConfigMountFoodToFaceConfig a, ConfigMountFoodToFaceConfig b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigMountFoodToFaceConfig a, ConfigMountFoodToFaceConfig b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigMountFoodToFaceConfig? a, ConfigMountFoodToFaceConfig? b)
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

	public static bool operator !=(ConfigMountFoodToFaceConfig? a, ConfigMountFoodToFaceConfig? b)
	{
		return !(a == b);
	}
}
