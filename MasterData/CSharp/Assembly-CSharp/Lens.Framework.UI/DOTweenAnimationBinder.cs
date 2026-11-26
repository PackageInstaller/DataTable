using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Framework.UI;

[Binder(typeof(DOTweenAnimation))]
public class DOTweenAnimationBinder : BinderBase
{
	public enum AttributeType
	{
		delay = 10006,
		duration = 20006,
		loops = 30004,
		id = 40005,
		isRelative = 50003,
		isFrom = 60003,
		isIndependentUpdate = 70003,
		autoKill = 80003,
		isActive = 90003,
		isValid = 100003,
		autoPlay = 110003,
		useTargetAsV3 = 120003,
		endValueFloat = 130006,
		endValueV3 = 140001,
		endValueV2 = 150000,
		endValueColor = 160007,
		endValueString = 170005,
		endValueRect = 180010,
		optionalBool0 = 190003,
		optionalFloat0 = 200006,
		optionalInt0 = 210004,
		optionalString = 220005,
		isSpeedBased = 230003,
		hasOnStart = 240003,
		hasOnPlay = 250003,
		hasOnUpdate = 260003,
		hasOnStepComplete = 270003,
		hasOnComplete = 280003,
		hasOnTweenCreated = 290003,
		hasOnRewind = 300003,
		onStart = 310100,
		onPlay = 320100,
		onUpdate = 330100,
		onStepComplete = 340100,
		onComplete = 350100,
		onTweenCreated = 360100,
		onRewind = 370100,
		enabled = 380003
	}

	public override void SetSingle(Object mono, int linkerType, float value)
	{
		base.SetSingle(mono, linkerType, value);
		if (!(mono == null))
		{
			DOTweenAnimation dOTweenAnimation = mono as DOTweenAnimation;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.delay:
				dOTweenAnimation.delay = value;
				break;
			case AttributeType.duration:
				dOTweenAnimation.duration = value;
				break;
			case AttributeType.endValueFloat:
				dOTweenAnimation.endValueFloat = value;
				break;
			case AttributeType.optionalFloat0:
				dOTweenAnimation.optionalFloat0 = value;
				break;
			}
		}
	}

	public override void SetInt32(Object mono, int linkerType, int value)
	{
		base.SetInt32(mono, linkerType, value);
		if (!(mono == null))
		{
			DOTweenAnimation dOTweenAnimation = mono as DOTweenAnimation;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.loops:
				dOTweenAnimation.loops = value;
				break;
			case AttributeType.optionalInt0:
				dOTweenAnimation.optionalInt0 = value;
				break;
			}
		}
	}

	public override void SetString(Object mono, int linkerType, string value)
	{
		base.SetString(mono, linkerType, value);
		if (!(mono == null))
		{
			DOTweenAnimation dOTweenAnimation = mono as DOTweenAnimation;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.id:
				dOTweenAnimation.id = value;
				break;
			case AttributeType.endValueString:
				dOTweenAnimation.endValueString = value;
				break;
			case AttributeType.optionalString:
				dOTweenAnimation.optionalString = value;
				break;
			}
		}
	}

	public override void SetBoolean(Object mono, int linkerType, bool value)
	{
		base.SetBoolean(mono, linkerType, value);
		if (!(mono == null))
		{
			DOTweenAnimation dOTweenAnimation = mono as DOTweenAnimation;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.isRelative:
				dOTweenAnimation.isRelative = value;
				break;
			case AttributeType.isFrom:
				dOTweenAnimation.isFrom = value;
				break;
			case AttributeType.isIndependentUpdate:
				dOTweenAnimation.isIndependentUpdate = value;
				break;
			case AttributeType.autoKill:
				dOTweenAnimation.autoKill = value;
				break;
			case AttributeType.isActive:
				dOTweenAnimation.isActive = value;
				break;
			case AttributeType.isValid:
				dOTweenAnimation.isValid = value;
				break;
			case AttributeType.autoPlay:
				dOTweenAnimation.autoPlay = value;
				break;
			case AttributeType.useTargetAsV3:
				dOTweenAnimation.useTargetAsV3 = value;
				break;
			case AttributeType.optionalBool0:
				dOTweenAnimation.optionalBool0 = value;
				break;
			case AttributeType.isSpeedBased:
				dOTweenAnimation.isSpeedBased = value;
				break;
			case AttributeType.hasOnStart:
				dOTweenAnimation.hasOnStart = value;
				break;
			case AttributeType.hasOnPlay:
				dOTweenAnimation.hasOnPlay = value;
				break;
			case AttributeType.hasOnUpdate:
				dOTweenAnimation.hasOnUpdate = value;
				break;
			case AttributeType.hasOnStepComplete:
				dOTweenAnimation.hasOnStepComplete = value;
				break;
			case AttributeType.hasOnComplete:
				dOTweenAnimation.hasOnComplete = value;
				break;
			case AttributeType.hasOnTweenCreated:
				dOTweenAnimation.hasOnTweenCreated = value;
				break;
			case AttributeType.hasOnRewind:
				dOTweenAnimation.hasOnRewind = value;
				break;
			case AttributeType.enabled:
				dOTweenAnimation.enabled = value;
				break;
			}
		}
	}

	public override void SetVector3(Object mono, int linkerType, Vector3 value)
	{
		base.SetVector3(mono, linkerType, value);
		if (!(mono == null))
		{
			DOTweenAnimation dOTweenAnimation = mono as DOTweenAnimation;
			if (linkerType == 140001)
			{
				dOTweenAnimation.endValueV3 = value;
			}
		}
	}

	public override void SetVector2(Object mono, int linkerType, Vector2 value)
	{
		base.SetVector2(mono, linkerType, value);
		if (!(mono == null))
		{
			DOTweenAnimation dOTweenAnimation = mono as DOTweenAnimation;
			if (linkerType == 150000)
			{
				dOTweenAnimation.endValueV2 = value;
			}
		}
	}

	public override void SetColor(Object mono, int linkerType, Color value)
	{
		base.SetColor(mono, linkerType, value);
		if (!(mono == null))
		{
			DOTweenAnimation dOTweenAnimation = mono as DOTweenAnimation;
			if (linkerType == 160007)
			{
				dOTweenAnimation.endValueColor = value;
			}
		}
	}

	public override void SetRect(Object mono, int linkerType, Rect value)
	{
		base.SetRect(mono, linkerType, value);
		if (!(mono == null))
		{
			DOTweenAnimation dOTweenAnimation = mono as DOTweenAnimation;
			if (linkerType == 180010)
			{
				dOTweenAnimation.endValueRect = value;
			}
		}
	}

	public override void SetAction(Object mono, int linkerType, UnityAction action)
	{
		base.SetAction(mono, linkerType, action);
		if (!(mono == null))
		{
			DOTweenAnimation dOTweenAnimation = mono as DOTweenAnimation;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.onStart:
				dOTweenAnimation.onStart.AddListener(action);
				break;
			case AttributeType.onPlay:
				dOTweenAnimation.onPlay.AddListener(action);
				break;
			case AttributeType.onUpdate:
				dOTweenAnimation.onUpdate.AddListener(action);
				break;
			case AttributeType.onStepComplete:
				dOTweenAnimation.onStepComplete.AddListener(action);
				break;
			case AttributeType.onComplete:
				dOTweenAnimation.onComplete.AddListener(action);
				break;
			case AttributeType.onTweenCreated:
				dOTweenAnimation.onTweenCreated.AddListener(action);
				break;
			case AttributeType.onRewind:
				dOTweenAnimation.onRewind.AddListener(action);
				break;
			}
		}
	}

	public override void RemoveAction(Object mono, int linkerType, UnityAction action)
	{
		if (!(mono == null))
		{
			DOTweenAnimation dOTweenAnimation = mono as DOTweenAnimation;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.onStart:
				dOTweenAnimation.onStart.RemoveListener(action);
				break;
			case AttributeType.onPlay:
				dOTweenAnimation.onPlay.RemoveListener(action);
				break;
			case AttributeType.onUpdate:
				dOTweenAnimation.onUpdate.RemoveListener(action);
				break;
			case AttributeType.onStepComplete:
				dOTweenAnimation.onStepComplete.RemoveListener(action);
				break;
			case AttributeType.onComplete:
				dOTweenAnimation.onComplete.RemoveListener(action);
				break;
			case AttributeType.onTweenCreated:
				dOTweenAnimation.onTweenCreated.RemoveListener(action);
				break;
			case AttributeType.onRewind:
				dOTweenAnimation.onRewind.RemoveListener(action);
				break;
			}
		}
	}

	public override void RemoveAllAction(Object mono)
	{
		if (!(mono == null))
		{
			DOTweenAnimation obj = mono as DOTweenAnimation;
			obj.onStart.RemoveAllListeners();
			obj.onPlay.RemoveAllListeners();
			obj.onUpdate.RemoveAllListeners();
			obj.onStepComplete.RemoveAllListeners();
			obj.onComplete.RemoveAllListeners();
			obj.onTweenCreated.RemoveAllListeners();
			obj.onRewind.RemoveAllListeners();
		}
	}
}
