using System;
using System.Collections.Generic;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public class CustomPropertyComponent : TComponent
{
	public Unit unit;

	public BattleUpdateResultContrller resultCtrl;

	public readonly Dictionary<int, TAny> propertyHash = new Dictionary<int, TAny>(201);

	public readonly Dictionary<string, int> customHash = new Dictionary<string, int>();

	public T GetProperty<T>(ECustomProperty rType)
	{
		return GetProperty<T>((int)rType);
	}

	public T GetProperty<T>(int nKey)
	{
		if (propertyHash.TryGetValue(nKey, out var value))
		{
			return TAnyHelper.GetAny<T>(value);
		}
		return default;
	}

	public void SetProperty<T>(ECustomProperty rType, T rValue, ETAnyType rAnyType)
	{
		SetProperty((int)rType, rValue, rAnyType);
	}

	public void SetProperty<T>(int nKey, T rValue, ETAnyType rAnyType)
	{
		if (!TryGetPropertyAny(nKey, out var rAny))
		{
			rAny = AddProperty(nKey, rAnyType);
		}
		TAnyHelper.SetAny(rAny, rValue);
		if (resultCtrl == null)
		{
			resultCtrl = unit.battle.playCtrl.resultCtrl;
		}
		BattleUpdatePOD rPOD = BattleUpdateFactory.CreateUnitCustomProperty(unit.guid, nKey, rAnyType, rValue);
		resultCtrl.Add(rPOD);
		if (rAnyType == ETAnyType.Int32)
		{
			unit.battle.playCtrl.triggerCtrl.Broadcast(EBattleTriggerType.Battle_SetCustomProperty, (ECustomProperty)nKey, string.Empty, unit);
		}
	}

	private TAny AddProperty(int nKey, ETAnyType rAnyType)
	{
		propertyHash.set_Item(nKey, TAnyHelper.NewAny(rAnyType));
		return propertyHash.get_Item(nKey);
	}

	private bool TryGetPropertyAny(int nKey, out TAny rAny)
	{
		return propertyHash.TryGetValue(nKey, out rAny);
	}

	public void ModifyIntProperty(ECustomProperty nKey, bool bAdd)
	{
		int property = GetProperty<int>(nKey);
		property = Math.Max(0, property + (bAdd ? 1 : (-1)));
		SetProperty(nKey, property, ETAnyType.Int32);
	}

	public int GetProperty(string key)
	{
		if (customHash.TryGetValue(key, out var value))
		{
			return value;
		}
		return 0;
	}

	public void SetProperty(string key, int nValue)
	{
		customHash.set_Item(key, nValue);
		unit.battle.playCtrl.triggerCtrl.Broadcast(EBattleTriggerType.Battle_SetCustomProperty, ECustomProperty.Min, key, unit);
	}

	protected override void OnDispose()
	{
		propertyHash.Clear();
		customHash.Clear();
	}

	public override void OnCreate(TEntity entity)
	{
		unit = entity as Unit;
	}
}
