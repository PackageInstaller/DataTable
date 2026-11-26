using Azur.Core.Collection;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Core.MMap;

public struct ConfigEarlyWaringBehaviorData : IAzurConfig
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

	public int bodySize => 193;

	public Hash128Key fingerprint => new Hash128Key(1760410094719027820uL, 11421511234338352910uL);

	public MyVector3 _eulerVector => AzurConfigReadHelper.Read<MyVector3>(_pointerOffset, 0);

	public MyVector3 _offsetVector => AzurConfigReadHelper.Read<MyVector3>(_pointerOffset, 24);

	public MyVector3 _effectScale => AzurConfigReadHelper.Read<MyVector3>(_pointerOffset, 48);

	public Vector3 lineDirection => AzurConfigReadHelper.Read<Vector3>(_pointerOffset, 72);

	public VString _effectPathVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 84);

	public string _effectPath => _effectPathVS.value;

	public VString _mediaPackNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 88);

	public string _mediaPackName => _mediaPackNameVS.value;

	public VString audioPackNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 92);

	public string audioPackName => audioPackNameVS.value;

	public VString _bindPointNameVS => AzurConfigReadHelper.ReadVString(_pointerOffset, 96);

	public string _bindPointName => _bindPointNameVS.value;

	public VString _bindPointName2VS => AzurConfigReadHelper.ReadVString(_pointerOffset, 100);

	public string _bindPointName2 => _bindPointName2VS.value;

	public ConfigMyCurve _ScaleCurve => new ConfigMyCurve
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 104)
	};

	public ConfigMyCurve scanCurve => new ConfigMyCurve
	{
		pointerOffset = AzurConfigReadHelper.ReadPointer(_pointerOffset, 108)
	};

	public SkillEarlyWaringBehaviorData.CircleScaleType _circleScaleType => (SkillEarlyWaringBehaviorData.CircleScaleType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 112);

	public EEffectBindType _effectBindType => (EEffectBindType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 116);

	public EEffectScaleType _effectScaleType => (EEffectScaleType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 120);

	public SkillEarlyWaringBehaviorData.EarlyWaringType _curEarlyWaringType => (SkillEarlyWaringBehaviorData.EarlyWaringType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 124);

	public SkillEarlyWaringBehaviorData.RectangeScaleType _rectangeScaleType => (SkillEarlyWaringBehaviorData.RectangeScaleType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 128);

	public SkillEarlyWaringBehaviorData.TargetType _positionTargetType => (SkillEarlyWaringBehaviorData.TargetType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 132);

	public SkillEarlyWaringBehaviorData.TargetType _rotationTargetType => (SkillEarlyWaringBehaviorData.TargetType)AzurConfigReadHelper.ReadInt32(_pointerOffset, 136);

	public int _flashFrame => AzurConfigReadHelper.ReadInt32(_pointerOffset, 140);

	public int duration => AzurConfigReadHelper.ReadInt32(_pointerOffset, 144);

	public int _effectDuration => AzurConfigReadHelper.ReadInt32(_pointerOffset, 148);

	public float _circleAngle => AzurConfigReadHelper.ReadSingle(_pointerOffset, 152);

	public float fadeDuration => AzurConfigReadHelper.ReadSingle(_pointerOffset, 156);

	public float _cutSceneTime => AzurConfigReadHelper.ReadSingle(_pointerOffset, 160);

	public float _rotationAngle => AzurConfigReadHelper.ReadSingle(_pointerOffset, 164);

	public float _circleInnerRadius => AzurConfigReadHelper.ReadSingle(_pointerOffset, 168);

	public float maxDistance => AzurConfigReadHelper.ReadSingle(_pointerOffset, 172);

	public float _rectangeHeight => AzurConfigReadHelper.ReadSingle(_pointerOffset, 176);

	public float _rectangeWidth => AzurConfigReadHelper.ReadSingle(_pointerOffset, 180);

	public float _circleRadius => AzurConfigReadHelper.ReadSingle(_pointerOffset, 184);

	public bool lockTarget => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 188);

	public bool passObstacle => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 189);

	public bool fllowBindPointRot => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 190);

	public bool ignoreRotate => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 191);

	public bool passEnemy => AzurConfigReadHelper.ReadBoolean(_pointerOffset, 192);

	public static bool operator ==(ConfigEarlyWaringBehaviorData a, ConfigEarlyWaringBehaviorData b)
	{
		return a._pointerOffset == b._pointerOffset;
	}

	public static bool operator !=(ConfigEarlyWaringBehaviorData a, ConfigEarlyWaringBehaviorData b)
	{
		return !(a == b);
	}

	public static bool operator ==(ConfigEarlyWaringBehaviorData? a, ConfigEarlyWaringBehaviorData? b)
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

	public static bool operator !=(ConfigEarlyWaringBehaviorData? a, ConfigEarlyWaringBehaviorData? b)
	{
		return !(a == b);
	}
}
