using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.QTE;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class BattleQTEBehaviorData : SkillBehaviorData, IElementSkillBehaviourData
{
	public string qtePrefabPath;

	public Vector2 prefabAnchoredPosition;

	public List<TElementParams> successElementDataList = new List<TElementParams>();

	public List<TElementParams> failureElementDataList = new List<TElementParams>();

	public BattleQTEInputType inputType;

	public QTERuntimeOperationMode operationMode = QTERuntimeOperationMode.SingleTap;

	public float qteDuration = 1f;

	public float clickIncreaseValue = 0.1f;

	public float autoDecreasePerSecond = 0.2f;

	public float targetProgress = 1f;

	public BattleQTETimeScaleMode timeScaleMode = BattleQTETimeScaleMode.AutoTimeScale;

	public float qteTimeScale = 1f;

	public TimeScalePriority timeScalePriority = TimeScalePriority.Dodge;

	public bool waitPresentationBeforeDispatchResult = true;

	public BattleQTEResultAction successAction;

	public int successSubSkillIndex = -1;

	public BattleQTEResultAction failureAction;

	public int failureSubSkillIndex = -1;

	public BattleQTEResultExecuteTiming resultExecuteTiming = BattleQTEResultExecuteTiming.OnBehaviorEnd;

	public bool enableTimeScale;

	public bool blockMove;

	public bool blockAttack;

	public bool blockEvade;

	public bool blockSkill;

	public bool blockCountermeasures;

	public override Type runtimeType => typeof(BattleQTEBehavior);

	public override bool runOnRemote => false;

	public List<TElementParams> GetDirectlyUsedElements()
	{
		List<TElementParams> list = new List<TElementParams>();
		if (successAction == BattleQTEResultAction.InjectElement)
		{
			list.AddRange(successElementDataList);
		}
		if (failureAction == BattleQTEResultAction.InjectElement)
		{
			list.AddRange(failureElementDataList);
		}
		return list;
	}

	public void CollectReferencedElements(HashSet<TElementParams> referencedElements)
	{
		if (successAction == BattleQTEResultAction.InjectElement)
		{
			CollectReferencedElements(successElementDataList, referencedElements);
		}
		if (failureAction == BattleQTEResultAction.InjectElement)
		{
			CollectReferencedElements(failureElementDataList, referencedElements);
		}
	}

	private static void CollectReferencedElements(List<TElementParams> elementDataList, HashSet<TElementParams> referencedElements)
	{
		foreach (TElementParams elementData in elementDataList)
		{
			elementData?.CollectReferencedElements(referencedElements);
		}
	}
}
