using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Core.MMap;

public struct ConfigSetBehaviorTreeInfo : IAzurConfig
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

	public Hash128Key fingerprint => new Hash128Key(2055014808831869600uL, 14101236052187020422uL);

	public VString blackBoardNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 0);

	public string blackBoardName => blackBoardNameVS.value;

	public BoardCastBehaviorData.SetBehaviorTreeInfo.EValueType valueType => (BoardCastBehaviorData.SetBehaviorTreeInfo.EValueType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 4);

	public int intValue => AzurConfigReadHelper.ReadInt32(_pointerOffset, 8);

	public float floatValue => AzurConfigReadHelper.ReadSingle(_pointerOffset, 12);

	public bool boolValue => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 16);

	public static bool operator ==(ConfigSetBehaviorTreeInfo a, ConfigSetBehaviorTreeInfo b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigSetBehaviorTreeInfo a, ConfigSetBehaviorTreeInfo b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigSetBehaviorTreeInfo? a, ConfigSetBehaviorTreeInfo? b)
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

	public static bool operator !=(ConfigSetBehaviorTreeInfo? a, ConfigSetBehaviorTreeInfo? b)
	{
		return !(a == b);
	}
}
