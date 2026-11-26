using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Lens.Framework.UI;

[RequireComponent(typeof(RectTransform))]
public class LAnimCurveLayoutGroup : UIBehaviour, ILayoutGroup, ILayoutController
{
	[Tooltip("为元素应用的动画")]
	public AnimationClip animationClip;

	[SerializeField]
	[Tooltip("每个元素之间的动画时间差")]
	protected float timeDelta = 0.1f;

	[SerializeField]
	[Tooltip("第一个元素的动画起始时间")]
	protected float timeOffset = 0.1f;

	[SerializeField]
	[Tooltip("倒序播动画，元素之间重叠方式会反过来")]
	protected bool reverseLayout;

	[NonSerialized]
	protected float p_timeShift;

	[SerializeField]
	[Tooltip("手动处理目标收集")]
	public bool collectTargetManually;

	private List<GameObject> targetList;

	public float timeDeltaProperty
	{
		get
		{
			return timeDelta;
		}
		set
		{
			timeDelta = value;
			CalculateAnimCurveLayout();
		}
	}

	public float timeOffsetProperty
	{
		get
		{
			return timeOffset;
		}
		set
		{
			timeOffset = value;
			CalculateAnimCurveLayout();
		}
	}

	public bool reverseLayoutProperty
	{
		get
		{
			return reverseLayout;
		}
		set
		{
			reverseLayout = value;
			CalculateAnimCurveLayout();
		}
	}

	public float timeShift
	{
		get
		{
			return p_timeShift;
		}
		set
		{
			p_timeShift = value;
			CalculateAnimCurveLayout();
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		CalculateAnimCurveLayout();
	}

	protected override void OnDidApplyAnimationProperties()
	{
		base.OnDidApplyAnimationProperties();
		CalculateAnimCurveLayout();
	}

	public virtual void SetLayoutHorizontal()
	{
		CalculateAnimCurveLayout();
	}

	public virtual void SetLayoutVertical()
	{
		CalculateAnimCurveLayout();
	}

	public void CalculateAnimCurveLayout()
	{
		if (enabled && !(animationClip == null))
		{
			if (collectTargetManually)
			{
				UpdateLayoutByCollect();
			}
			else
			{
				UpdateLayoutByChild();
			}
		}
	}

	public void UpdateLayoutByChild()
	{
		int num = 0;
		int num2 = transform.childCount;
		int num3 = 1;
		if (reverseLayout)
		{
			num = num2 - 1;
			num2 = -1;
			num3 = -1;
		}
		float num4 = timeOffset + p_timeShift;
		for (int i = num; i != num2; i += num3)
		{
			Transform child = transform.GetChild(i);
			if (child.gameObject.activeSelf)
			{
				Animation component = child.GetComponent<Animation>();
				if (component != null && component.GetClip(animationClip.name) == animationClip)
				{
					AnimationState animationState = component.get_Item(animationClip.name);
					animationState.time = Math.Clamp(num4, 0f, animationClip.length);
					animationState.enabled = true;
					animationState.weight = 1f;
					component.Sample();
					animationState.enabled = false;
				}
				num4 += timeDelta;
			}
		}
	}

	public void SetTargetList(List<GameObject> gameObjectList)
	{
		targetList = gameObjectList;
	}

	public void UpdateLayoutByCollect()
	{
		if (targetList == null)
		{
			return;
		}
		int num = 0;
		int num2 = targetList.Count;
		int num3 = 1;
		if (reverseLayout)
		{
			num = num2 - 1;
			num2 = -1;
			num3 = -1;
		}
		float num4 = timeOffset + p_timeShift;
		float num5 = num4;
		for (int i = num; i != num2; i += num3)
		{
			Transform transform = targetList.get_Item(i).transform;
			Animation component = transform.GetComponent<Animation>();
			if (component != null && component.GetClip(animationClip.name) == animationClip)
			{
				LAnimCurveLayoutItem component2 = transform.GetComponent<LAnimCurveLayoutItem>();
				if (component2 != null)
				{
					num5 += component2.timeOffset;
				}
				AnimationState animationState = component.get_Item(animationClip.name);
				animationState.time = Math.Clamp(num5, 0f, animationClip.length);
				animationState.enabled = true;
				animationState.weight = 1f;
				component.Sample();
				animationState.enabled = false;
			}
			num4 += timeDelta;
			num5 = num4;
		}
	}
}
