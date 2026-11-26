using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Core.MMap;

public struct ConfigToggleableValue_TranslationMethod : IAzurConfig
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

	public int bodySize => 13;

	public Hash128Key fingerprint => new Hash128Key(9895839249802952647uL, 17658673170834189360uL);

	public VString labelNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 0);

	public string labelName => labelNameVS.value;

	public VString paramNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 4);

	public string paramName => paramNameVS.value;

	public MoveControlBehavior.TranslationMethod value => (MoveControlBehavior.TranslationMethod)AzurConfigReadHelper.ReadInt32(_pointerOffset, 8);

	public bool toggled => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 12);

	public static bool operator ==(ConfigToggleableValue_TranslationMethod a, ConfigToggleableValue_TranslationMethod b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigToggleableValue_TranslationMethod a, ConfigToggleableValue_TranslationMethod b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigToggleableValue_TranslationMethod? a, ConfigToggleableValue_TranslationMethod? b)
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

	public static bool operator !=(ConfigToggleableValue_TranslationMethod? a, ConfigToggleableValue_TranslationMethod? b)
	{
		return !(a == b);
	}
}
