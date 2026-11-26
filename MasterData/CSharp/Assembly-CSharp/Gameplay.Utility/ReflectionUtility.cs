using System;
using System.Collections.Generic;
using System.Reflection;
using Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld;

namespace Gameplay.Utility;

public static class ReflectionUtility
{
	public static void PasteProperties(object data, Dictionary<string, object> propertyDic)
	{
		if (data == null)
		{
			return;
		}
		PropertyInfo[] properties = data.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (propertyInfo.GetCustomAttributes(typeof(BattleDebugNotCollectAttribute), inherit: true).Length == 0 && propertyDic.ContainsKey(propertyInfo.Name))
			{
				try
				{
					propertyInfo.SetValue(data, propertyDic.get_Item(propertyInfo.Name));
				}
				catch (Exception value)
				{
					Console.WriteLine(value);
				}
			}
		}
	}

	public static void CopyProperties(object data, Dictionary<string, object> propertyDic, bool collectAttribute)
	{
		if (data == null)
		{
			return;
		}
		PropertyInfo[] properties = data.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		foreach (PropertyInfo propertyInfo in properties)
		{
			if ((!collectAttribute || propertyInfo.GetCustomAttributes(typeof(BattleDebugCollectAttribute), inherit: true).Length != 0) && propertyInfo.GetCustomAttributes(typeof(BattleDebugNotCollectAttribute), inherit: true).Length == 0)
			{
				try
				{
					string name = propertyInfo.Name;
					object value = propertyInfo.GetValue(data);
					propertyDic.Add(name, value);
				}
				catch (Exception value2)
				{
					Console.WriteLine(value2);
				}
			}
		}
	}

	public static void CopyField(object data, Dictionary<string, object> propertyDic, bool useCustomAttribute)
	{
		if (data == null)
		{
			return;
		}
		FieldInfo[] fields = data.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		foreach (FieldInfo fieldInfo in fields)
		{
			if ((!useCustomAttribute || fieldInfo.GetCustomAttributes(typeof(BattleDebugCollectAttribute), inherit: true).Length != 0) && fieldInfo.GetCustomAttributes(typeof(BattleDebugNotCollectAttribute), inherit: true).Length == 0)
			{
				string name = fieldInfo.Name;
				object value = fieldInfo.GetValue(data);
				propertyDic.Add(name, value);
			}
		}
	}

	public static BattleDebugEntityData Snapshot(this Entity entity)
	{
		BaseData data = entity.data;
		RelativeTransform transform = entity.transform;
		BattleDebugEntityData battleDebugEntityData = new BattleDebugEntityData();
		battleDebugEntityData.entityID = data.entityId;
		battleDebugEntityData.transformData = new BattleDebugTransformData();
		battleDebugEntityData.transformData.positon = transform.position;
		battleDebugEntityData.transformData.rotation = transform.rotation;
		battleDebugEntityData.dataPropertyDic.Clear();
		CopyProperties(transform, battleDebugEntityData.transformData.transformPropertyDic, collectAttribute: true);
		CopyField(transform, battleDebugEntityData.transformData.transformPropertyDic, useCustomAttribute: true);
		battleDebugEntityData.animatorData = new BattleDebugAnimatorData();
		battleDebugEntityData.animatorData.animatorPropertyDic.Clear();
		CopyProperties(data.animator, battleDebugEntityData.animatorData.animatorPropertyDic, collectAttribute: false);
		CopyField(data.animator, battleDebugEntityData.animatorData.animatorPropertyDic, useCustomAttribute: false);
		return battleDebugEntityData;
	}

	public static void RollBack(this Entity entity, BattleDebugEntityData rollbackEntityData)
	{
		if (rollbackEntityData != null)
		{
			BaseData data = entity.data;
			PasteProperties(entity.transform, rollbackEntityData.transformData.transformPropertyDic);
			PasteProperties(data.animator, rollbackEntityData.animatorData.animatorPropertyDic);
			data.animator?.Evaluate();
		}
	}
}
