using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[BuffType(EBuffTypeEnum.PropertyChange)]
public class PropertyChangeBuff : BuffBase
{
	private PropertyModifier? PropertyModifier;

	private bool bIsChangeOrigin;

	private float realOriginModifyNum;

	private bool bIsDynGetValue;

	private PropertyRegisterHandler? registerHandler_A;

	private PropertyRegisterHandler? registerHandler_B;

	private EPropertyEnum _modifyPropertyEnum;

	private EPropertyEnum ModifyPropertyEnum
	{
		get
		{
			if (_modifyPropertyEnum != EPropertyEnum.None)
			{
				return _modifyPropertyEnum;
			}
			_modifyPropertyEnum = (EPropertyEnum)buffModel.buffCfg.LogicParamA.GetByIndex(0);
			return _modifyPropertyEnum;
		}
	}

	public EPropertyEnum GetModifyPropertyEnum()
	{
		return ModifyPropertyEnum;
	}

	public override void OnCreate()
	{
	}

	protected override void OnExecute()
	{
		if (AttchWorld == null || carrierEntity == null || buffModel.buffCfg.LogicParamA.Count == 0)
		{
			return;
		}
		EPropertyEnum byIndex = (EPropertyEnum)buffModel.buffCfg.LogicParamA.GetByIndex(0);
		EModifyType byIndex2 = (EModifyType)buffModel.buffCfg.LogicParamB.GetByIndex(0);
		bool bIsOpenGamePlayTag = buffModel.buffCfg.LogicParamA.GetByIndex(1) > 0;
		int byIndex3 = buffModel.buffCfg.LogicParamA.GetByIndex(2);
		bIsChangeOrigin = buffModel.buffCfg.LogicParamD.GetByIndex(0) > 0;
		int byIndex4 = buffModel.buffCfg.EffectParamB.GetByIndex(0);
		int byIndex5 = buffModel.buffCfg.EffectParamB.GetByIndex(0);
		float perThousand = (float)buffModel.buffCfg.EffectParamC.GetByIndex(0, 1000) * 0.001f;
		float minValue = (float)buffModel.buffCfg.EffectParamC.GetByIndex(1, -999999000) * 0.001f;
		float maxValue = (float)buffModel.buffCfg.EffectParamC.GetByIndex(2, -999999000) * 0.001f;
		uint iD = carrierEntity.ID;
		Entity entity = AttchWorld.GetEntity(casterEntityID);
		if (byIndex5 == 1 && entity != null)
		{
			iD = entity.ID;
		}
		float num = 0f;
		if (byIndex4 == 0)
		{
			num = (float)buffModel.buffCfg.EffectParamA.GetByIndex(0) * 0.001f;
		}
		else
		{
			bIsDynGetValue = buffModel.buffCfg.EffectParamB.GetByIndex(6) > 0;
			num = GetDynModifyNum(iD, perThousand, minValue, maxValue, byIndex);
			int byIndex6 = buffModel.buffCfg.EffectParamB.GetByIndex(1);
			int byIndex7 = buffModel.buffCfg.EffectParamB.GetByIndex(2);
			bool flag = buffModel.buffCfg.EffectParamB.GetByIndex(3) > 0;
			bool flag2 = buffModel.buffCfg.EffectParamB.GetByIndex(4) > 0;
			if ((bIsDynGetValue & flag) && byIndex6 != (int)byIndex)
			{
				PropertyComponent propertyComponent = AttchWorld.GetEntity(iD)?.GetComponent<PropertyComponent, Game>();
				if (propertyComponent != null)
				{
					registerHandler_A = propertyComponent.RegisterOnValueChangeEvent((EPropertyEnum)byIndex6, OnDynValueChange);
				}
			}
			if ((bIsDynGetValue & flag2) && byIndex7 != (int)byIndex)
			{
				PropertyComponent propertyComponent2 = AttchWorld.GetEntity(iD)?.GetComponent<PropertyComponent, Game>();
				if (propertyComponent2 != null)
				{
					registerHandler_B = propertyComponent2.RegisterOnValueChangeEvent((EPropertyEnum)byIndex7, OnDynValueChange);
				}
			}
		}
		num = RankFactor.Modify(num);
		if (bIsChangeOrigin)
		{
			switch (byIndex2)
			{
			case EModifyType.Add:
				GamePlayStaticUtils.ChangeProperty(AttchWorld, carrierEntity.ID, byIndex, num);
				realOriginModifyNum = num;
				break;
			case EModifyType.Multiplication:
			{
				float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(AttchWorld, carrierEntity.ID, byIndex);
				realOriginModifyNum = finalPropertyValue * num - finalPropertyValue;
				GamePlayStaticUtils.ChangeProperty(AttchWorld, carrierEntity.ID, byIndex, realOriginModifyNum);
				break;
			}
			}
		}
		else
		{
			PropertyModifier value = new PropertyModifier
			{
				modifyNum = num,
				modifyType = byIndex2,
				propertyEnum = byIndex,
				bIsOpenGamePlayTag = bIsOpenGamePlayTag,
				matchModel = (EGamePlayTagMatchType)byIndex3,
				targetGamePlayTags = buffModel.buffCfg.LogicParamE
			};
			PropertyModifier = value;
			(carrierEntity?.GetComponent<PropertyComponent, Game>())?.RefreshPropertyCache(AttchWorld, byIndex, ignoreEvent: false);
		}
	}

	public override void OnOverLap(int oldStack, int newStack)
	{
		base.OnOverLap(oldStack, newStack);
		EPropertyEnum byIndex = (EPropertyEnum)buffModel.buffCfg.LogicParamA.GetByIndex(0);
		if (bIsChangeOrigin && buffModel.buffCfg.LogicParamC.GetByIndex(0) == 0)
		{
			int num = newStack - oldStack;
			float num2 = (float)buffModel.buffCfg.EffectParamA.GetByIndex(0) * 0.001f;
			GamePlayStaticUtils.ChangeProperty(AttchWorld, carrierEntity.ID, byIndex, (float)num * num2);
			realOriginModifyNum += (float)num * num2;
		}
		(carrierEntity?.GetComponent<PropertyComponent, Game>())?.RefreshPropertyCache(AttchWorld, byIndex, ignoreEvent: false);
	}

	protected override void OnClientReconnected(in FBuffForceRepInfo buffForceRepInfo)
	{
		if (AttchWorld == null || carrierEntity == null || buffModel.buffCfg.LogicParamA.Count == 0)
		{
			return;
		}
		EPropertyEnum byIndex = (EPropertyEnum)buffModel.buffCfg.LogicParamA.GetByIndex(0);
		EModifyType byIndex2 = (EModifyType)buffModel.buffCfg.LogicParamB.GetByIndex(0);
		bool bIsOpenGamePlayTag = buffModel.buffCfg.LogicParamA.GetByIndex(1) > 0;
		int byIndex3 = buffModel.buffCfg.LogicParamA.GetByIndex(2);
		bIsChangeOrigin = buffModel.buffCfg.LogicParamD.GetByIndex(0) > 0;
		int byIndex4 = buffModel.buffCfg.EffectParamB.GetByIndex(0);
		int byIndex5 = buffModel.buffCfg.EffectParamB.GetByIndex(1);
		float perThousand = (float)buffModel.buffCfg.EffectParamC.GetByIndex(0, 1000) * 0.001f;
		float minValue = (float)buffModel.buffCfg.EffectParamC.GetByIndex(1, -999999000) * 0.001f;
		float maxValue = (float)buffModel.buffCfg.EffectParamC.GetByIndex(2, -999999000) * 0.001f;
		uint iD = carrierEntity.ID;
		Entity entity = AttchWorld.GetEntity(casterEntityID);
		if (byIndex5 == 2 && entity != null)
		{
			iD = entity.ID;
		}
		float num = 0f;
		bIsDynGetValue = buffModel.buffCfg.EffectParamB.GetByIndex(6) > 0;
		if (byIndex4 == 0)
		{
			num = (float)buffModel.buffCfg.EffectParamA.GetByIndex(0) * 0.001f;
			num = RankFactor.Modify(num);
		}
		else if (bIsDynGetValue)
		{
			num = GetDynModifyNum(iD, perThousand, minValue, maxValue, byIndex);
			num = RankFactor.Modify(num);
			int byIndex6 = buffModel.buffCfg.EffectParamB.GetByIndex(1);
			int byIndex7 = buffModel.buffCfg.EffectParamB.GetByIndex(2);
			bool flag = buffModel.buffCfg.EffectParamB.GetByIndex(3) > 0;
			bool flag2 = buffModel.buffCfg.EffectParamB.GetByIndex(4) > 0;
			if ((bIsDynGetValue & flag) && byIndex6 != (int)byIndex)
			{
				PropertyComponent propertyComponent = AttchWorld.GetEntity(iD)?.GetComponent<PropertyComponent, Game>();
				if (propertyComponent != null)
				{
					registerHandler_A = propertyComponent.RegisterOnValueChangeEvent((EPropertyEnum)byIndex6, OnDynValueChange);
				}
			}
			if ((bIsDynGetValue & flag2) && byIndex7 != (int)byIndex)
			{
				PropertyComponent propertyComponent2 = AttchWorld.GetEntity(iD)?.GetComponent<PropertyComponent, Game>();
				if (propertyComponent2 != null)
				{
					registerHandler_B = propertyComponent2.RegisterOnValueChangeEvent((EPropertyEnum)byIndex7, OnDynValueChange);
				}
			}
		}
		else
		{
			num = buffForceRepInfo.RealPropertyModifyNum;
		}
		if (bIsChangeOrigin)
		{
			realOriginModifyNum = 0f;
			return;
		}
		PropertyModifier value = new PropertyModifier
		{
			modifyNum = num,
			modifyType = byIndex2,
			propertyEnum = byIndex,
			bIsOpenGamePlayTag = bIsOpenGamePlayTag,
			matchModel = (EGamePlayTagMatchType)byIndex3,
			targetGamePlayTags = buffModel.buffCfg.LogicParamE
		};
		PropertyModifier = value;
		(carrierEntity?.GetComponent<PropertyComponent, Game>())?.RefreshPropertyCache(AttchWorld, byIndex, ignoreEvent: false);
	}

	public override void OnRemove()
	{
		if (AttchWorld != null && carrierEntity != null)
		{
			if (bIsChangeOrigin && buffModel.buffCfg.LogicParamC.Count > 0 && buffModel.buffCfg.LogicParamC.GetByIndex(0) == 0 && buffModel.buffCfg.LogicParamA.Count > 0)
			{
				EPropertyEnum byIndex = (EPropertyEnum)buffModel.buffCfg.LogicParamA.GetByIndex(0);
				GamePlayStaticUtils.ChangeProperty(AttchWorld, carrierEntity.ID, byIndex, realOriginModifyNum * -1f);
			}
			if (!bIsChangeOrigin && buffModel.buffCfg.LogicParamA.Count > 0)
			{
				EPropertyEnum byIndex2 = (EPropertyEnum)buffModel.buffCfg.LogicParamA.GetByIndex(0);
				PropertyModifier = null;
				(carrierEntity?.GetComponent<PropertyComponent, Game>())?.RefreshPropertyCache(AttchWorld, byIndex2, ignoreEvent: false);
			}
			ReleaseRegister();
		}
	}

	public float ApplyModifier(World world, EPropertyEnum type, float value, GamePlayTagContainerCfg targetTagContainer)
	{
		float result = value;
		if (carrierEntity == null)
		{
			return result;
		}
		if (PropertyModifier.HasValue)
		{
			result = PropertyModifier.Value.ApplyPropertyModifier(world, type, value, stack, targetTagContainer, carrierEntity.ID, buffModel.GetGamePlayTagContainer());
		}
		return result;
	}

	public void ChangeModifierNum(World world, EModifyType type, float changeNum)
	{
		float num = 0f;
		if (bIsChangeOrigin)
		{
			float num2 = realOriginModifyNum;
			switch (type)
			{
			case EModifyType.Add:
				realOriginModifyNum += changeNum;
				break;
			case EModifyType.Multiplication:
				realOriginModifyNum *= changeNum;
				break;
			}
			num = realOriginModifyNum - num2;
			EPropertyEnum byIndex = (EPropertyEnum)buffModel.buffCfg.LogicParamA.GetByIndex(0);
			GamePlayStaticUtils.ChangeProperty(world, carrierEntity.ID, byIndex, num);
		}
		else if (PropertyModifier.HasValue)
		{
			PropertyModifier value = PropertyModifier.Value;
			float modifyNum = value.modifyNum;
			switch (type)
			{
			case EModifyType.Add:
				value.modifyNum += changeNum;
				break;
			case EModifyType.Multiplication:
				value.modifyNum *= changeNum;
				break;
			}
			num = value.modifyNum - modifyNum;
			PropertyModifier = value;
			(carrierEntity?.GetComponent<PropertyComponent, Game>())?.RefreshPropertyCache(world, PropertyModifier.Value.propertyEnum, ignoreEvent: true);
		}
	}

	private void OnDynValueChange(PropertyChangeInfo propertyChangeInfo)
	{
		if (AttchWorld != null && AttchWorld.WorldState == EWorldState.Running && !bIsChangeOrigin && carrierEntity != null)
		{
			int byIndex = buffModel.buffCfg.EffectParamB.GetByIndex(0);
			uint iD = carrierEntity.ID;
			Entity entity = AttchWorld.GetEntity(casterEntityID);
			if (byIndex == 2 && entity != null)
			{
				iD = entity.ID;
			}
			float perThousand = (float)buffModel.buffCfg.EffectParamC.GetByIndex(0, 1000) * 0.001f;
			float minValue = (float)buffModel.buffCfg.EffectParamC.GetByIndex(1, -999999000) * 0.001f;
			float maxValue = ((buffModel.buffCfg.EffectParamC.Count > 2) ? ((float)buffModel.buffCfg.EffectParamC.GetByIndex(2) / 1000f) : 9999099f);
			EPropertyEnum byIndex2 = (EPropertyEnum)buffModel.buffCfg.LogicParamA.GetByIndex(0);
			float dynModifyNum = GetDynModifyNum(iD, perThousand, minValue, maxValue, byIndex2);
			dynModifyNum = RankFactor.Modify(dynModifyNum);
			if (PropertyModifier.HasValue)
			{
				PropertyModifier value = PropertyModifier.Value;
				value.SetModifyNum(dynModifyNum);
				PropertyModifier = value;
				(carrierEntity?.GetComponent<PropertyComponent, Game>())?.RefreshPropertyCache(AttchWorld, PropertyModifier.Value.propertyEnum, ignoreEvent: true);
			}
		}
	}

	public float GetDynModifyNum(uint targetEntityId, float perThousand, float minValue, float maxValue, EPropertyEnum propertyEnum)
	{
		if (AttchWorld == null)
		{
			return 0f;
		}
		int byIndex = buffModel.buffCfg.EffectParamB.GetByIndex(1);
		int byIndex2 = buffModel.buffCfg.EffectParamB.GetByIndex(2);
		int byIndex3 = buffModel.buffCfg.EffectParamB.GetByIndex(3);
		int byIndex4 = buffModel.buffCfg.EffectParamB.GetByIndex(4);
		int byIndex5 = buffModel.buffCfg.EffectParamB.GetByIndex(5);
		if ((propertyEnum == (EPropertyEnum)byIndex && byIndex3 == 1) || (propertyEnum == (EPropertyEnum)byIndex2 && byIndex4 == 1))
		{
			return 0f;
		}
		float num = 0f;
		num = byIndex3 switch
		{
			1 => GamePlayStaticUtils.GetFinalPropertyValue(AttchWorld, targetEntityId, (EPropertyEnum)byIndex), 
			2 => GamePlayStaticUtils.GetOriginPropertyValue(AttchWorld, targetEntityId, (EPropertyEnum)byIndex), 
			_ => (float)byIndex / 1000f, 
		};
		float num2 = 0f;
		num2 = byIndex4 switch
		{
			1 => GamePlayStaticUtils.GetFinalPropertyValue(AttchWorld, targetEntityId, (EPropertyEnum)byIndex2), 
			2 => GamePlayStaticUtils.GetOriginPropertyValue(AttchWorld, targetEntityId, (EPropertyEnum)byIndex2), 
			_ => (float)byIndex2 / 1000f, 
		};
		float num3 = num;
		switch (byIndex5)
		{
		case 0:
			num3 = num + num2;
			break;
		case 1:
			num3 = num - num2;
			break;
		case 2:
			num3 = num * num2;
			break;
		case 3:
			num3 = ((math.abs(num2) < 0.001f) ? 0f : (num / num2));
			break;
		}
		num3 *= perThousand;
		return math.clamp(num3, minValue, maxValue);
	}

	public override void Reset()
	{
		ReleaseRegister();
		PropertyModifier = null;
		bIsChangeOrigin = false;
		realOriginModifyNum = 0f;
		BDSource = default;
		base.Reset();
	}

	protected override void OnGetBuffForceRepInfo(ref FBuffForceRepInfo fBuffForceRepInfo)
	{
		if (PropertyModifier.HasValue)
		{
			fBuffForceRepInfo.RealPropertyModifyNum = PropertyModifier.Value.modifyNum;
		}
		else
		{
			fBuffForceRepInfo.RealPropertyModifyNum = realOriginModifyNum;
		}
	}

	private void ReleaseRegister()
	{
		if (registerHandler_A.HasValue)
		{
			(carrierEntity?.GetComponent<PropertyComponent, Game>())?.UnRegisterOnValueChangeEvent(registerHandler_A);
			registerHandler_A = null;
		}
		if (registerHandler_B.HasValue)
		{
			(carrierEntity?.GetComponent<PropertyComponent, Game>())?.UnRegisterOnValueChangeEvent(registerHandler_B);
			registerHandler_B = null;
		}
	}

	public float GetDebugModifyNum()
	{
		if (PropertyModifier.HasValue)
		{
			return PropertyModifier.Value.modifyNum;
		}
		return realOriginModifyNum;
	}
}
