using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class DamageTextAnimationRuntimeBakedConfig
{
	public List<AnimationRuntimeBakedData> animationRuntimeBakedData = new List<AnimationRuntimeBakedData>();

	public List<AnimationRuntimeBakedData> globalAnimationRuntimeBakedData = new List<AnimationRuntimeBakedData>();

	public List<AnimationRuntimeBakedData> additionBakeDatas = new List<AnimationRuntimeBakedData>();

	public List<AnimationRuntimeBakedData> upIcon1BakeDatas = new List<AnimationRuntimeBakedData>();

	public List<AnimationRuntimeBakedData> upIcon2BakeDatas = new List<AnimationRuntimeBakedData>();

	public List<AnimationRuntimeBakedData> upIcon3BakeDatas = new List<AnimationRuntimeBakedData>();

	public ETexureSizeType bigTexType;

	public ETexureSizeType middleTexType;

	public ETexureSizeType smallTexType;

	public float time;

	public int fontSize;

	public int fontType;

	public int id;

	public float interval;

	public float spaceX;

	public DamageTextDistributionInfo damageTextDistributionInfo;

	public AdditionFontInfo additionCowFontInfo;

	public KiBoIconInfo kiBoIconInfo;

	public bool enableUpIcon;

	public float upIconOffset;

	public float upIconDelayTime;

	private Vector3 GetPosition(List<AnimationRuntimeBakedData> _animationRuntimeBakedData, float _time)
	{
		float timeScale = GetTimeScale(_time, out var _index, _animationRuntimeBakedData);
		if (_index > 0 && _index < _animationRuntimeBakedData.Count - 1)
		{
			return Vector3.Lerp(_animationRuntimeBakedData.get_Item(_index - 1).position, _animationRuntimeBakedData.get_Item(_index).position, timeScale);
		}
		return _animationRuntimeBakedData.get_Item(_index).position;
	}

	public Vector3 GetPosition(float time)
	{
		if (animationRuntimeBakedData.Count == 0)
		{
			return Vector3.zero;
		}
		return GetPosition(animationRuntimeBakedData, time);
	}

	public Vector3 GetMainPosition(float time)
	{
		if (globalAnimationRuntimeBakedData.Count == 0)
		{
			return Vector3.zero;
		}
		return GetPosition(globalAnimationRuntimeBakedData, time);
	}

	public Vector3 GetAdditionPosition(float time)
	{
		if (additionBakeDatas.Count == 0)
		{
			return Vector3.zero;
		}
		return GetPosition(additionBakeDatas, time);
	}

	private Color GetColorTop(List<AnimationRuntimeBakedData> _animationRuntimeBakedData, float _time)
	{
		float timeScale = GetTimeScale(_time, out var _index, _animationRuntimeBakedData);
		if (_index > 0 && _index < _animationRuntimeBakedData.Count - 1)
		{
			return Color.Lerp(_animationRuntimeBakedData.get_Item(_index - 1).colorTop, _animationRuntimeBakedData.get_Item(_index).colorTop, timeScale);
		}
		return _animationRuntimeBakedData.get_Item(_index).colorTop;
	}

	public Color GetColorTop(float time)
	{
		if (animationRuntimeBakedData.Count == 0)
		{
			return Color.white;
		}
		return GetColorTop(animationRuntimeBakedData, time);
	}

	private Vector4 GetSweepColor(List<AnimationRuntimeBakedData> _animationRuntimeBakedData, float _time)
	{
		float timeScale = GetTimeScale(_time, out var _index, _animationRuntimeBakedData);
		if (_index > 0 && _index < _animationRuntimeBakedData.Count - 1)
		{
			return Vector4.Lerp(_animationRuntimeBakedData.get_Item(_index - 1).sweepColor, _animationRuntimeBakedData.get_Item(_index).sweepColor, timeScale);
		}
		return _animationRuntimeBakedData.get_Item(_index).sweepColor;
	}

	public Vector4 GetSweepColor(float _time)
	{
		if (animationRuntimeBakedData.Count > 0)
		{
			return GetSweepColor(animationRuntimeBakedData, _time);
		}
		return GetSweepColor(globalAnimationRuntimeBakedData, _time);
	}

	public Vector4 GetAdditionSweepColor(float _time)
	{
		if (additionBakeDatas.Count > 0)
		{
			return GetSweepColor(additionBakeDatas, _time);
		}
		return GetSweepColor(globalAnimationRuntimeBakedData, _time);
	}

	private Vector4 GetDarkenColor(List<AnimationRuntimeBakedData> _animationRuntimeBakedData, float _time)
	{
		float timeScale = GetTimeScale(_time, out var _index, _animationRuntimeBakedData);
		if (_index > 0 && _index < _animationRuntimeBakedData.Count - 1)
		{
			return Vector4.Lerp(_animationRuntimeBakedData.get_Item(_index - 1).darkenColor, _animationRuntimeBakedData.get_Item(_index).darkenColor, timeScale);
		}
		return _animationRuntimeBakedData.get_Item(_index).darkenColor;
	}

	public Vector4 GetDarkenColor(float _time)
	{
		if (animationRuntimeBakedData.Count > 0)
		{
			return GetDarkenColor(animationRuntimeBakedData, _time);
		}
		return GetDarkenColor(globalAnimationRuntimeBakedData, _time);
	}

	public Vector4 GetAdditionDarkenColor(float _time)
	{
		if (additionBakeDatas.Count > 0)
		{
			return GetDarkenColor(additionBakeDatas, _time);
		}
		return GetDarkenColor(globalAnimationRuntimeBakedData, _time);
	}

	private float GetSweepValue(List<AnimationRuntimeBakedData> _animationRuntimeBakedData, float _time)
	{
		float timeScale = GetTimeScale(_time, out var _index, _animationRuntimeBakedData);
		if (_index > 0 && _index < _animationRuntimeBakedData.Count - 1)
		{
			return Mathf.Lerp(_animationRuntimeBakedData.get_Item(_index - 1).sweepValue, _animationRuntimeBakedData.get_Item(_index).sweepValue, timeScale);
		}
		return _animationRuntimeBakedData.get_Item(_index).sweepValue;
	}

	public float GetSweepValue(float _time)
	{
		if (animationRuntimeBakedData.Count > 0)
		{
			return GetSweepValue(animationRuntimeBakedData, _time);
		}
		return GetSweepValue(globalAnimationRuntimeBakedData, _time);
	}

	public float GetAdditionSweepValue(float _time)
	{
		if (additionBakeDatas.Count > 0)
		{
			return GetSweepValue(additionBakeDatas, _time);
		}
		return GetSweepValue(globalAnimationRuntimeBakedData, _time);
	}

	private float GetSweepWidth(List<AnimationRuntimeBakedData> _animationRuntimeBakedData, float _time)
	{
		float timeScale = GetTimeScale(_time, out var _index, _animationRuntimeBakedData);
		if (_index > 0 && _index < _animationRuntimeBakedData.Count - 1)
		{
			return Mathf.Lerp(_animationRuntimeBakedData.get_Item(_index - 1).sweepWidth, _animationRuntimeBakedData.get_Item(_index).sweepWidth, timeScale);
		}
		return _animationRuntimeBakedData.get_Item(_index).sweepWidth;
	}

	public float GetSweepWidth(float _time)
	{
		if (animationRuntimeBakedData.Count > 0)
		{
			return GetSweepWidth(animationRuntimeBakedData, _time);
		}
		return GetSweepWidth(globalAnimationRuntimeBakedData, _time);
	}

	public float GetAdditionSweepWidth(float _time)
	{
		if (additionBakeDatas.Count > 0)
		{
			return GetSweepWidth(additionBakeDatas, _time);
		}
		return GetSweepWidth(globalAnimationRuntimeBakedData, _time);
	}

	private float GetSweepInterval(List<AnimationRuntimeBakedData> _animationRuntimeBakedData, float _time)
	{
		float timeScale = GetTimeScale(_time, out var _index, _animationRuntimeBakedData);
		if (_index > 0 && _index < _animationRuntimeBakedData.Count - 1)
		{
			return Mathf.Lerp(_animationRuntimeBakedData.get_Item(_index - 1).sweepInterval, _animationRuntimeBakedData.get_Item(_index).sweepInterval, timeScale);
		}
		return _animationRuntimeBakedData.get_Item(_index).sweepInterval;
	}

	public float GetSweepInterval(float _time)
	{
		if (animationRuntimeBakedData.Count > 0)
		{
			return GetSweepInterval(animationRuntimeBakedData, _time);
		}
		return GetSweepInterval(globalAnimationRuntimeBakedData, _time);
	}

	public float GetAdditionSweepInterval(float _time)
	{
		if (additionBakeDatas.Count > 0)
		{
			return GetSweepInterval(additionBakeDatas, _time);
		}
		return GetSweepInterval(globalAnimationRuntimeBakedData, _time);
	}

	private Color GetColorBottom(List<AnimationRuntimeBakedData> _animationRuntimeBakedData, float _time)
	{
		float timeScale = GetTimeScale(_time, out var _index, _animationRuntimeBakedData);
		if (_index > 0 && _index < _animationRuntimeBakedData.Count - 1)
		{
			return Color.Lerp(_animationRuntimeBakedData.get_Item(_index - 1).colorBottom, _animationRuntimeBakedData.get_Item(_index).colorBottom, timeScale);
		}
		return _animationRuntimeBakedData.get_Item(_index).colorBottom;
	}

	private Vector4 GetMainColor(List<AnimationRuntimeBakedData> _animationRuntimeBakedData, float _time)
	{
		float timeScale = GetTimeScale(_time, out var _index, _animationRuntimeBakedData);
		if (_index > 0 && _index < _animationRuntimeBakedData.Count - 1)
		{
			return Vector4.Lerp(_animationRuntimeBakedData.get_Item(_index - 1).mainColor, _animationRuntimeBakedData.get_Item(_index).mainColor, timeScale);
		}
		return _animationRuntimeBakedData.get_Item(_index).mainColor;
	}

	private Quaternion GetRotation(List<AnimationRuntimeBakedData> _animationRuntimeBakedData, float _time)
	{
		float timeScale = GetTimeScale(_time, out var _index, _animationRuntimeBakedData);
		if (_index > 0 && _index < _animationRuntimeBakedData.Count - 1)
		{
			return Quaternion.Lerp(_animationRuntimeBakedData.get_Item(_index - 1).quaternion, _animationRuntimeBakedData.get_Item(_index).quaternion, timeScale);
		}
		return _animationRuntimeBakedData.get_Item(_index).quaternion;
	}

	public Color GetColorBottom(float _time)
	{
		if (animationRuntimeBakedData.Count == 0)
		{
			return Color.white;
		}
		return GetColorBottom(animationRuntimeBakedData, _time);
	}

	private float GetAlpha(List<AnimationRuntimeBakedData> _animationRuntimeBakedData, float _time)
	{
		float timeScale = GetTimeScale(_time, out var _index, _animationRuntimeBakedData);
		if (_index > 0 && _index < _animationRuntimeBakedData.Count - 1)
		{
			return Mathf.Lerp(_animationRuntimeBakedData.get_Item(_index - 1).alpha, _animationRuntimeBakedData.get_Item(_index).alpha, timeScale);
		}
		return _animationRuntimeBakedData.get_Item(_index).alpha;
	}

	public float GetAlpha(float _time)
	{
		if (animationRuntimeBakedData.Count == 0)
		{
			return 1f;
		}
		return GetAlpha(animationRuntimeBakedData, _time);
	}

	public float GetMainAlpha(float _time)
	{
		if (globalAnimationRuntimeBakedData.Count == 0)
		{
			return 1f;
		}
		return GetAlpha(globalAnimationRuntimeBakedData, _time);
	}

	public float GetAdditionAlpha(float _time)
	{
		if (additionBakeDatas.Count == 0)
		{
			return 1f;
		}
		return GetAlpha(additionBakeDatas, _time);
	}

	private float GetFlash(List<AnimationRuntimeBakedData> _animationRuntimeBakedData, float _time)
	{
		float timeScale = GetTimeScale(_time, out var _index, _animationRuntimeBakedData);
		if (_index > 0 && _index < _animationRuntimeBakedData.Count - 1)
		{
			return Mathf.Lerp(_animationRuntimeBakedData.get_Item(_index - 1).flash, _animationRuntimeBakedData.get_Item(_index).flash, timeScale);
		}
		return _animationRuntimeBakedData.get_Item(_index).flash;
	}

	public float GetFlash(float _time)
	{
		if (animationRuntimeBakedData.Count == 0)
		{
			return 0f;
		}
		return GetFlash(animationRuntimeBakedData, _time);
	}

	public float GetAdditionFlash(float _time)
	{
		if (additionBakeDatas.Count == 0)
		{
			return 0f;
		}
		return GetFlash(additionBakeDatas, _time);
	}

	private float GetTimeScale(float _time, out int _index, List<AnimationRuntimeBakedData> _animationRuntimeBakedData)
	{
		_index = 0;
		if (_animationRuntimeBakedData == null || _animationRuntimeBakedData.Count <= 1)
		{
			return 0f;
		}
		if (_time >= _animationRuntimeBakedData.get_Item(_animationRuntimeBakedData.Count - 1).time)
		{
			_index = _animationRuntimeBakedData.Count - 1;
			return 1f;
		}
		_index = Mathf.Clamp((int)(_time / 0.017f), 1, _animationRuntimeBakedData.Count - 1);
		return (_time - _animationRuntimeBakedData.get_Item(_index - 1).time) / (_animationRuntimeBakedData.get_Item(_index).time - _animationRuntimeBakedData.get_Item(_index - 1).time);
	}

	private Vector3 GetScale(List<AnimationRuntimeBakedData> _animationRuntimeBakedData, float _time)
	{
		float timeScale = GetTimeScale(_time, out var _index, _animationRuntimeBakedData);
		if (_index > 0 && _index < _animationRuntimeBakedData.Count - 1)
		{
			return Vector3.Lerp(_animationRuntimeBakedData.get_Item(_index - 1).scale, _animationRuntimeBakedData.get_Item(_index).scale, timeScale);
		}
		return _animationRuntimeBakedData.get_Item(_index).scale;
	}

	public Vector3 GetScale(float _time)
	{
		if (animationRuntimeBakedData == null || animationRuntimeBakedData.Count == 0)
		{
			return Vector3.one;
		}
		return GetScale(animationRuntimeBakedData, _time);
	}

	public Vector3 GetMainScale(float _time)
	{
		if (globalAnimationRuntimeBakedData == null || globalAnimationRuntimeBakedData.Count == 0)
		{
			return Vector3.one;
		}
		return GetScale(globalAnimationRuntimeBakedData, _time);
	}

	public Vector3 GetAdditionScale(float _time)
	{
		if (additionBakeDatas == null || additionBakeDatas.Count == 0)
		{
			return Vector3.one;
		}
		return GetScale(additionBakeDatas, _time);
	}

	private List<AnimationRuntimeBakedData> GetUpIconData(int index)
	{
		List<AnimationRuntimeBakedData> list = index switch
		{
			0 => upIcon1BakeDatas, 
			1 => upIcon2BakeDatas, 
			2 => upIcon3BakeDatas, 
			_ => upIcon1BakeDatas, 
		};
		if (list == null || list.Count == 0)
		{
			return null;
		}
		return list;
	}

	public float GetUpIconAlpha(float _time, int index)
	{
		List<AnimationRuntimeBakedData> upIconData = GetUpIconData(index);
		if (upIconData == null)
		{
			return 1f;
		}
		return GetAlpha(upIconData, _time);
	}

	public float GetUpIconFlash(float _time, int index)
	{
		List<AnimationRuntimeBakedData> upIconData = GetUpIconData(index);
		if (upIconData == null)
		{
			return 0f;
		}
		return GetFlash(upIconData, _time);
	}

	public Vector3 GetUpIconScale(float _time, int index)
	{
		List<AnimationRuntimeBakedData> upIconData = GetUpIconData(index);
		if (upIconData == null)
		{
			return Vector3.one;
		}
		return GetScale(upIconData, _time);
	}

	public Vector3 GetUpIconPosition(float _time, int index)
	{
		List<AnimationRuntimeBakedData> upIconData = GetUpIconData(index);
		if (upIconData == null)
		{
			return Vector3.zero;
		}
		return GetPosition(upIconData, _time);
	}

	public Vector4 GetUpIconSweepColor(float _time, int index)
	{
		List<AnimationRuntimeBakedData> upIconData = GetUpIconData(index);
		if (upIconData == null)
		{
			return GetSweepColor(globalAnimationRuntimeBakedData, _time);
		}
		return GetSweepColor(upIconData, _time);
	}

	public float GetUpIconSweepInterval(float _time, int index)
	{
		List<AnimationRuntimeBakedData> upIconData = GetUpIconData(index);
		if (upIconData == null)
		{
			return GetSweepInterval(globalAnimationRuntimeBakedData, _time);
		}
		return GetSweepInterval(upIconData, _time);
	}

	public float GetUpIconSweepValue(float _time, int index)
	{
		List<AnimationRuntimeBakedData> upIconData = GetUpIconData(index);
		if (upIconData == null)
		{
			return GetSweepValue(globalAnimationRuntimeBakedData, _time);
		}
		return GetSweepValue(upIconData, _time);
	}

	public float GetUpIconSweepWidth(float _time, int index)
	{
		List<AnimationRuntimeBakedData> upIconData = GetUpIconData(index);
		if (upIconData == null)
		{
			return GetSweepWidth(globalAnimationRuntimeBakedData, _time);
		}
		return GetSweepWidth(upIconData, _time);
	}

	public Vector4 GetUpIconDarkenColor(float _time, int index)
	{
		List<AnimationRuntimeBakedData> upIconData = GetUpIconData(index);
		if (upIconData == null)
		{
			return GetDarkenColor(globalAnimationRuntimeBakedData, _time);
		}
		return GetDarkenColor(upIconData, _time);
	}

	public void Parse(DamageTextAnimationBakedData data)
	{
		id = data.id;
		time = data.time;
		fontSize = data.fontSize;
		fontType = data.fontType;
		interval = data.interval;
		spaceX = data.fontSpaceX;
		enableUpIcon = data.enableUpIcon;
		upIconOffset = data.upIconOffset;
		upIconDelayTime = data.upIconDelayTime;
		smallTexType = data.smallTexType;
		middleTexType = data.middleTexType;
		bigTexType = data.bigTexType;
		if (data.BakedDatas != null)
		{
			animationRuntimeBakedData = new List<AnimationRuntimeBakedData>();
			BuildRuntimeBakeData(data.BakedDatas, animationRuntimeBakedData);
		}
		if (data.globalBakeDatas != null)
		{
			BuildRuntimeBakeData(data.globalBakeDatas, globalAnimationRuntimeBakedData);
		}
		if (data.additionBakeDatas != null)
		{
			BuildRuntimeBakeData(data.additionBakeDatas, additionBakeDatas);
		}
		if (data.upIcon1BakeDatas != null)
		{
			BuildRuntimeBakeData(data.upIcon1BakeDatas, upIcon1BakeDatas);
		}
		if (data.upIcon2BakeDatas != null)
		{
			BuildRuntimeBakeData(data.upIcon2BakeDatas, upIcon2BakeDatas);
		}
		if (data.upIcon3BakeDatas != null)
		{
			BuildRuntimeBakeData(data.upIcon3BakeDatas, upIcon3BakeDatas);
		}
		if (data.kiBoIconInfo != null)
		{
			kiBoIconInfo = new KiBoIconInfo();
			kiBoIconInfo.iconScale = data.kiBoIconInfo.iconScale;
			kiBoIconInfo.spaceX = data.kiBoIconInfo.spaceX;
		}
		damageTextDistributionInfo = new DamageTextDistributionInfo();
		if (data.damageTextDistributionInfo != null)
		{
			damageTextDistributionInfo.widthRange = data.damageTextDistributionInfo.widthRange;
			damageTextDistributionInfo.heightRange = data.damageTextDistributionInfo.heightRange;
			damageTextDistributionInfo.offsetX = data.damageTextDistributionInfo.offsetX;
			damageTextDistributionInfo.offsetY = data.damageTextDistributionInfo.offsetY;
			damageTextDistributionInfo.revertTime = data.damageTextDistributionInfo.revertTime;
			damageTextDistributionInfo.centerOffsetX = data.damageTextDistributionInfo.centerOffsetX;
			damageTextDistributionInfo.centerOffsetY = data.damageTextDistributionInfo.centerOffsetY;
			damageTextDistributionInfo.scaleTimePer = data.damageTextDistributionInfo.scaleTimePer;
			damageTextDistributionInfo.scaleTimeSpeed = data.damageTextDistributionInfo.scaleTimeSpeed;
		}
		if (data.additionCowFontInfo != null)
		{
			additionCowFontInfo = new AdditionFontInfo();
			additionCowFontInfo.fontSize = data.additionCowFontInfo.fontSize;
			additionCowFontInfo.fontSpaceX = data.additionCowFontInfo.fontSpaceX;
			additionCowFontInfo.sdfFontWidth = data.additionCowFontInfo.sdfFontWidth;
			additionCowFontInfo.sdfInterval = data.additionCowFontInfo.sdfInterval;
			additionCowFontInfo.sdfFontItalic = data.additionCowFontInfo.sdfFontItalic;
			additionCowFontInfo.sdfOutLineColor = data.additionCowFontInfo.sdfOutLineColor;
			additionCowFontInfo.sdfOutLineWidth = data.additionCowFontInfo.sdfOutLineWidth;
			additionCowFontInfo.sdfFontColorTop = data.additionCowFontInfo.sdfFontColorTop;
			additionCowFontInfo.sdfFontColorBot = data.additionCowFontInfo.sdfFontColorBot;
			additionCowFontInfo.sdfGlowColor = data.additionCowFontInfo.sdfGlowColor;
			additionCowFontInfo.sdfGlowWidth = data.additionCowFontInfo.sdfGlowWidth;
			additionCowFontInfo.sdfGlowBlur = data.additionCowFontInfo.sdfGlowBlur;
			additionCowFontInfo.cowY = data.additionCowFontInfo.cowY;
		}
	}

	private void BuildRuntimeBakeData(List<AnimationBakedData> data, List<AnimationRuntimeBakedData> runtimeData)
	{
		if (data == null)
		{
			return;
		}
		foreach (AnimationBakedData datum in data)
		{
			AnimationRuntimeBakedData item = new AnimationRuntimeBakedData
			{
				position = datum.position.ToVector3(),
				scale = datum.scale.ToVector3(),
				colorTop = new Color(datum.colorTop.x, datum.colorTop.y, datum.colorTop.z, 1f),
				colorBottom = new Color(datum.colorBottom.x, datum.colorBottom.y, datum.colorBottom.z, 1f),
				alpha = datum.alpha,
				time = datum.time,
				flash = datum.flash
			};
			MyColor darkenColor = datum.darkenColor;
			item.darkenColor = darkenColor.ToUnityColor();
			darkenColor = datum.sweepColor;
			item.sweepColor = darkenColor.ToVector4();
			item.sweepValue = datum.sweepValue;
			item.sweepWidth = datum.sweepWidth;
			item.sweepInterval = datum.sweepInterval;
			darkenColor = datum.mainColor;
			item.mainColor = darkenColor.ToVector4();
			item.quaternion = datum.quaternion;
			runtimeData.Add(item);
		}
	}
}
