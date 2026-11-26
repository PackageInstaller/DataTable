using UnityEngine;
using UnityEngine.Events;

namespace Lens.Framework.UI;

[Binder(typeof(LAnimation))]
public class LAnimationBinder : BinderBase
{
	public enum AttributeType
	{
		playAnimation = 10005,
		playQueueAnimation = 20005,
		stop = 30003,
		onEnd = 40104,
		enabled = 50003,
		onEndTaskId = 60103,
		onAnimEvent = 70104
	}

	public override void SetString(Object mono, int linkerType, string value)
	{
		base.SetString(mono, linkerType, value);
		if (!(mono == null))
		{
			LAnimation lAnimation = mono as LAnimation;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.playAnimation:
				lAnimation.playAnimation = value;
				break;
			case AttributeType.playQueueAnimation:
				lAnimation.playQueueAnimation = value;
				break;
			}
		}
	}

	public override void SetBoolean(Object mono, int linkerType, bool value)
	{
		base.SetBoolean(mono, linkerType, value);
		if (!(mono == null))
		{
			LAnimation lAnimation = mono as LAnimation;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.stop:
				lAnimation.stop = value;
				break;
			case AttributeType.enabled:
				lAnimation.enabled = value;
				break;
			}
		}
	}

	public override void SetActionString(Object mono, int linkerType, UnityAction<string> action)
	{
		base.SetActionString(mono, linkerType, action);
		if (!(mono == null))
		{
			LAnimation lAnimation = mono as LAnimation;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.onEnd:
				lAnimation.onEnd.AddListener(action);
				break;
			case AttributeType.onAnimEvent:
				lAnimation.onAnimEvent.AddListener(action);
				break;
			}
		}
	}

	public override void RemoveActionString(Object mono, int linkerType, UnityAction<string> action)
	{
		if (!(mono == null))
		{
			LAnimation lAnimation = mono as LAnimation;
			switch ((AttributeType)linkerType)
			{
			case AttributeType.onEnd:
				lAnimation.onEnd.RemoveListener(action);
				break;
			case AttributeType.onAnimEvent:
				lAnimation.onAnimEvent.RemoveListener(action);
				break;
			}
		}
	}

	public override void SetActionInt32(Object mono, int linkerType, UnityAction<int> action)
	{
		base.SetActionInt32(mono, linkerType, action);
		if (!(mono == null))
		{
			LAnimation lAnimation = mono as LAnimation;
			if (linkerType == 60103)
			{
				lAnimation.onEndTaskId.AddListener(action);
			}
		}
	}

	public override void RemoveActionInt32(Object mono, int linkerType, UnityAction<int> action)
	{
		if (!(mono == null))
		{
			LAnimation lAnimation = mono as LAnimation;
			if (linkerType == 60103)
			{
				lAnimation.onEndTaskId.RemoveListener(action);
			}
		}
	}

	public override void RemoveAllAction(Object mono)
	{
		if (!(mono == null))
		{
			LAnimation obj = mono as LAnimation;
			obj.onEnd.RemoveAllListeners();
			obj.onEndTaskId.RemoveAllListeners();
			obj.onAnimEvent.RemoveAllListeners();
		}
	}
}
