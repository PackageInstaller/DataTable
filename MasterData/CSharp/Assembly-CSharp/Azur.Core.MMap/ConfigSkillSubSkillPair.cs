using Azur.Core.Collection;

namespace Azur.Core.MMap;

public struct ConfigSkillSubSkillPair : IAzurConfig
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

	public int bodySize => 8;

	public Hash128Key fingerprint => new Hash128Key(11121414343698636397uL, 17383447422420424450uL);

	public int skillId => AzurConfigReadHelper.ReadInt32(_pointerOffset, 0);

	public int subSkillIndex => AzurConfigReadHelper.ReadInt32(_pointerOffset, 4);

	public static bool operator ==(ConfigSkillSubSkillPair a, ConfigSkillSubSkillPair b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigSkillSubSkillPair a, ConfigSkillSubSkillPair b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigSkillSubSkillPair? a, ConfigSkillSubSkillPair? b)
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

	public static bool operator !=(ConfigSkillSubSkillPair? a, ConfigSkillSubSkillPair? b)
	{
		return !(a == b);
	}
}
