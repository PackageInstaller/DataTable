using Azur.Core.MMap;
using Lens.Framework;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(16)]
public class EffectElement : BaseElement
{
	private new MyFloat duration;

	private EEffectElementType m_effectType;

	private int outPut_1;

	private int outPut_2;

	private int outPut_3;

	private int outPut_4;

	private int outPut_5;

	private int outPut_6;

	private int outPut_7;

	public override bool BeforeExecute()
	{
		if (WorldAdapter.GetPlayerIsUnbelievable() && p_attacker.entity?.data.campType != p_executor.entity.data.campType)
		{
			return false;
		}
		base.BeforeExecute();
		float num = BattleConfigManager.elementFormulaConfig[baseIntParams[0]].Calculate(this, functionParams, p_attackerData, p_executeData, p_sourceData);
		if ((float)BuffService.RandomRange(this, 0, 10000) > num * 10000f)
		{
			free = true;
			return false;
		}
		return true;
	}

	public override void Execute()
	{
	}

	public override void Parse(ConfigObject param, SkillSourceStruct source, CustomBattleVerifyInfo verifyInfo)
	{
		ConfigTEffectElementParams configTEffectElementParams = param.ReadAs<ConfigTEffectElementParams>();
		ParseBase(configTEffectElementParams, source, verifyInfo);
		ConfigTEffectElementParams configTEffectElementParams2 = configTEffectElementParams;
		isLasting = false;
		m_effectType = configTEffectElementParams2.effectElementType;
		outPut_1 = configTEffectElementParams2.outPut_1;
		outPut_2 = configTEffectElementParams2.outPut_2;
		outPut_3 = configTEffectElementParams2.outPut_3;
		outPut_4 = configTEffectElementParams2.outPut_4;
		outPut_5 = configTEffectElementParams2.outPut_5;
		outPut_6 = configTEffectElementParams2.outPut_6;
		outPut_7 = configTEffectElementParams2.outPut_7;
	}

	public override void CopyTo(ref IElement element)
	{
		base.CopyTo(ref element);
		EffectElement obj = element as EffectElement;
		obj.m_effectType = m_effectType;
		obj.outPut_1 = outPut_1;
		obj.outPut_2 = outPut_2;
		obj.outPut_3 = outPut_3;
		obj.outPut_4 = outPut_4;
		obj.outPut_5 = outPut_5;
		obj.outPut_6 = outPut_6;
		obj.outPut_7 = outPut_7;
	}

	protected override void OnReset_Internal()
	{
	}

	private void ExecuteKnockBack()
	{
		using KnockTransmitArgs knockTransmitArgs = ClassManager.Get<KnockTransmitArgs>();
		float num = BattleConfigManager.elementFormulaConfig[baseIntParams[1]].Calculate(this, functionParams, p_attackerData, p_executeData, p_sourceData);
		if (!(p_executor.entity.data is AliveData aliveData))
		{
			if (Macro.log)
			{
				LogManager.LogError("Knock Back element doesn't support non-alive unit");
			}
		}
		else if (!(aliveData.aliveProperty.mass <= 0f) && !((float)outPut_2 <= aliveData.aliveProperty.GetBattlePropertyCurrentValue(998)))
		{
			knockTransmitArgs.distance = num;
			knockTransmitArgs.force = outPut_3;
			knockTransmitArgs.direction = (p_executeData.transform.position - p_attackerData.transform.position).normalized;
			p_executor.entity.Transmit(ETransmitType.KnockBack, knockTransmitArgs);
			base.Execute();
		}
	}

	private void ExecuteKnockUp()
	{
		if (!(p_executor.entity.data is AliveData aliveData))
		{
			if (Macro.log)
			{
				LogManager.LogError("knock up element doesn't support non-alive unit");
			}
		}
		else if (!(aliveData.aliveProperty.mass <= 0f) && !((float)outPut_3 <= aliveData.aliveProperty.GetBattlePropertyCurrentValue(998)))
		{
			MyVector3 myVector = MyVector3.zero;
			if (outPut_6 == 0)
			{
				myVector = p_executor.entity.data.transform.position - p_attacker.entity.data.transform.position;
			}
			if (outPut_6 == 1)
			{
				myVector = p_attacker.entity.data.transform.forward;
			}
			if (outPut_7 != 0)
			{
				myVector = MyQuaternion.AngleAxis(outPut_7, MyVector3.up) * myVector;
			}
			myVector.y = 0;
			myVector.Normalize();
			MyVector3 axis = MyVector3.Cross(MyVector3.up, myVector);
			myVector = MyQuaternion.AngleAxis(RandomUtility.Range(outPut_4, outPut_5), axis) * myVector;
			myVector.y = MyMath.Abs(myVector.y);
			MyQuaternion myQuaternion = MyQuaternion.LookRotation(new MyVector3(-myVector.x, 0, -myVector.z), MyVector3.up);
			p_executor.entity.data.SetRotation(myQuaternion);
			using KnockTransmitArgs knockTransmitArgs = ClassManager.Get<KnockTransmitArgs>();
			knockTransmitArgs.direction = myVector;
			float num = BattleConfigManager.elementFormulaConfig[baseIntParams[1]].Calculate(this, functionParams, p_attackerData, p_executeData, p_sourceData);
			knockTransmitArgs.force = RandomUtility.Range(num - outPut_2.ToFloat(), num + outPut_2.ToFloat());
			p_executor.entity.Transmit(ETransmitType.KnockUp, knockTransmitArgs);
		}
	}

	private void ExecuteRedirectAnimation()
	{
		EAnimationType eAnimationType = (EAnimationType)outPut_1;
		EAnimationType eAnimationType2 = (EAnimationType)outPut_2;
		if (eAnimationType2 == eAnimationType)
		{
			p_executor.entity.data.animationRedirection.Remove((int)eAnimationType);
		}
		else
		{
			p_executor.entity.data.animationRedirection.Set((int)eAnimationType, eAnimationType2);
		}
	}

	private void ExecuteSwitchSkill()
	{
		_ = outPut_1;
		int id = outPut_2;
		_ = outPut_3.ToFloat() / 1000.ToFloat();
		(p_executor.entity.data as AliveData).skillProperty?.GetSkill(id);
	}
}
