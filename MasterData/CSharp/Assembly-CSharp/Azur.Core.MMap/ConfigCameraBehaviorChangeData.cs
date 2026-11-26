using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Core.MMap;

public struct ConfigCameraBehaviorChangeData : IAzurConfig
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

	public int bodySize => 195;

	public Hash128Key fingerprint => new Hash128Key(7063109898334031759uL, 17143887750461675706uL);

	public MyVector3 vecParam4 => AzurConfigReadHelper.Read<MyVector3>(_pointerOffset, 0);

	public MyVector3 vecParam3 => AzurConfigReadHelper.Read<MyVector3>(_pointerOffset, 24);

	public MyVector3 vecParam2 => AzurConfigReadHelper.Read<MyVector3>(_pointerOffset, 48);

	public MyVector3 vecParam1 => AzurConfigReadHelper.Read<MyVector3>(_pointerOffset, 72);

	public ConfigMyCurve animationCurve2 => new ConfigMyCurve
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 96)
	};

	public ConfigMyCurve animationCurve => new ConfigMyCurve
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 100)
	};

	public ERotateType rotateXType => (ERotateType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 104);

	public ERotateType rotateYType => (ERotateType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 108);

	public int intParam1 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 112);

	public int frame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 116);

	public int intParam4 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 120);

	public int intParam5 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 124);

	public int intParam2 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 128);

	public int intParam3 => AzurConfigReadHelper.ReadInt32(_pointerOffset, 132);

	public float floatParam5 => AzurConfigReadHelper.ReadSingle(_pointerOffset, 136);

	public float floatParam3 => AzurConfigReadHelper.ReadSingle(_pointerOffset, 140);

	public float floatParam2 => AzurConfigReadHelper.ReadSingle(_pointerOffset, 144);

	public float floatParam1 => AzurConfigReadHelper.ReadSingle(_pointerOffset, 148);

	public float floatParam4 => AzurConfigReadHelper.ReadSingle(_pointerOffset, 152);

	public float floatParam6 => AzurConfigReadHelper.ReadSingle(_pointerOffset, 156);

	public float floatParam11 => AzurConfigReadHelper.ReadSingle(_pointerOffset, 160);

	public float floatParam10 => AzurConfigReadHelper.ReadSingle(_pointerOffset, 164);

	public float floatParam9 => AzurConfigReadHelper.ReadSingle(_pointerOffset, 168);

	public float floatParam8 => AzurConfigReadHelper.ReadSingle(_pointerOffset, 172);

	public float floatParam7 => AzurConfigReadHelper.ReadSingle(_pointerOffset, 176);

	public bool boolParam15 => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 180);

	public bool boolParam14 => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 181);

	public bool boolParam13 => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 182);

	public bool boolParam9 => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 183);

	public bool boolParam11 => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 184);

	public bool boolParam10 => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 185);

	public bool boolParam8 => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 186);

	public bool boolParam7 => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 187);

	public bool boolParam6 => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 188);

	public bool boolParam5 => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 189);

	public bool boolParam3 => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 190);

	public bool boolParam2 => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 191);

	public bool boolParam1 => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 192);

	public bool boolParam12 => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 193);

	public bool boolParam4 => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 194);

	public static bool operator ==(ConfigCameraBehaviorChangeData a, ConfigCameraBehaviorChangeData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigCameraBehaviorChangeData a, ConfigCameraBehaviorChangeData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigCameraBehaviorChangeData? a, ConfigCameraBehaviorChangeData? b)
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

	public static bool operator !=(ConfigCameraBehaviorChangeData? a, ConfigCameraBehaviorChangeData? b)
	{
		return !(a == b);
	}
}
