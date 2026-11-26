using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Name("创建自定义Trigger", 0)]
[Description("创建自定义Trigger")]
public class CreateTrigger : CommonOneBaseAction
{
	[Serializable]
	public enum ETriggerType
	{
		[InspectorName("圆柱体")]
		Cylinder,
		[InspectorName("长方体")]
		Box
	}

	public static int TriggerUUIDGenerator = 1;

	public static Dictionary<int, HelperChecker> Triggers = new Dictionary<int, HelperChecker>();

	[Name("触发器ID", 0)]
	public BBParameter<int> TriggerID;

	[SerializeField]
	[Name("触发器形状", 0)]
	public ETriggerType TriggerType;

	[Name("半径", 0)]
	[ShowIf("TriggerType", 0, false)]
	public float Radius;

	[Name("一半高度(默认是圆心的默认是圆柱体的一半)", 0)]
	[ShowIf("TriggerType", 0, false)]
	public float HalfHeight;

	[Name("长方体方向X", 0)]
	[ShowIf("TriggerType", 1, false)]
	public float BoxX;

	[Name("长方体方向Y", 0)]
	[ShowIf("TriggerType", 1, false)]
	public float BoxY;

	[Name("长方体方向Z", 0)]
	[ShowIf("TriggerType", 1, false)]
	public float BoxZ;

	[Name("附加对象(默认是当前对象原点)", 0)]
	public BBParameter<EntityWrap> AttachedTarget;

	[SerializeField]
	[Name("位置偏移", 0)]
	public BBParameter<Vector3> Contact = Vector3.zero;

	private HelperChecker m_rangeChecker;

	protected override bool OnPlay()
	{
		if (m_rangeChecker != null)
		{
			return true;
		}
		switch (TriggerType)
		{
		case ETriggerType.Cylinder:
			m_rangeChecker = new CylinderChecker();
			(m_rangeChecker as CylinderChecker).Init(Contact.value, Radius, HalfHeight * 2f, Quaternion.identity);
			break;
		case ETriggerType.Box:
			m_rangeChecker = new BoxRangeChecker();
			(m_rangeChecker as BoxRangeChecker).Init(Contact.value, BoxX, BoxY, BoxZ, Quaternion.identity);
			break;
		}
		if (AttachedTarget != null && AttachedTarget.value.entity != null)
		{
			m_rangeChecker.SetAtrachedTarget(AttachedTarget.value.entity.entity.transform);
		}
		TriggerID.value = TriggerUUIDGenerator;
		Triggers.set_Item(TriggerUUIDGenerator, m_rangeChecker);
		TriggerUUIDGenerator++;
		return true;
	}

	private void DestoryTrigger()
	{
		if (m_rangeChecker != null)
		{
			m_rangeChecker = null;
			Triggers.Remove(TriggerID.value);
		}
	}

	public static bool IsInRange(int triggerID, Entity entity)
	{
		if (entity != null && entity.IsValid() && Triggers.TryGetValue(triggerID, out var value))
		{
			return value.IsInRange(entity.transform.position);
		}
		return false;
	}
}
