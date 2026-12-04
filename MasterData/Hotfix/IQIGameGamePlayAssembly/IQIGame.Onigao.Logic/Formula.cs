using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class Formula
{
	public enum EFormulaState
	{
		None,
		WaitForCalculate,
		Parsing,
		Calculating
	}

	private static readonly Dictionary<int, Formula> cache = new Dictionary<int, Formula>();

	public string formulaStr;

	public List<object> rePolish = new List<object>();

	public EFormulaState state;

	public List<FormulaOperandAttr> selfAttr = new List<FormulaOperandAttr>();

	public List<FormulaOperandAttr> targetAttr = new List<FormulaOperandAttr>();

	public Stack<IFormulaOperand> tempStack = new Stack<IFormulaOperand>();

	private readonly List<IFormulaOperand> dynamicOperands = new List<IFormulaOperand>();

	public Dictionary<string, IFormulaOperand> dynamicValueOperands = new Dictionary<string, IFormulaOperand>();

	private int dynamicNum;

	private bool inherit;

	public IFormulaSkill bindingSkill { get; private set; }

	public static T Calculate<T>(int nID, IFormulaObject rSelf = null, IFormulaObject rTarget = null, IFormulaSkill rSkill = null)
	{
		if (!cache.TryGetValue(nID, out var value))
		{
			CfgFormula cfgFormula = TableCenter.formula.Get(nID);
			if (cfgFormula == null)
			{
				LogGame.LogError("未找到公式" + nID);
				return default;
			}
			value = new Formula();
			cache.set_Item(nID, value);
			value.Initialize(cfgFormula.Value);
		}
		value.BindingSkill(rSkill);
		value.Calculate<T>(out var rResult, rSelf, rTarget);
		value.ClearBinding();
		return rResult;
	}

	public static T Calculate<T, T1>(int nID, IFormulaObject rSelf, IFormulaObject rTarget, T1 rParam1, IFormulaSkill rSkill)
	{
		if (!cache.TryGetValue(nID, out var value))
		{
			CfgFormula cfgFormula = TableCenter.formula.Get(nID);
			if (cfgFormula == null)
			{
				LogGame.LogError("未找到公式" + nID);
				return default;
			}
			value = new Formula();
			cache.set_Item(nID, value);
			value.Initialize(cfgFormula.Value);
		}
		value.BindingDynamic(rParam1);
		value.BindingSkill(rSkill);
		value.Calculate<T>(out var rResult, rSelf, rTarget);
		value.ClearBinding();
		return rResult;
	}

	public static T Calculate<T, T1>(int nID, IFormulaObject rSelf, IFormulaObject rTarget, T1 rParam1)
	{
		if (!cache.TryGetValue(nID, out var value))
		{
			CfgFormula cfgFormula = TableCenter.formula.Get(nID);
			if (cfgFormula == null)
			{
				LogGame.LogError("未找到公式" + nID);
				return default;
			}
			value = new Formula();
			cache.set_Item(nID, value);
			value.Initialize(cfgFormula.Value);
		}
		value.BindingDynamic(rParam1);
		value.Calculate<T>(out var rResult, rSelf, rTarget);
		value.ClearBinding();
		return rResult;
	}

	public static T Calculate<T, T1, T2>(int nID, IFormulaObject rSelf, IFormulaObject rTarget, T1 rParam1, T2 rParam2)
	{
		if (!cache.TryGetValue(nID, out var value))
		{
			CfgFormula cfgFormula = TableCenter.formula.Get(nID);
			if (cfgFormula == null)
			{
				LogGame.LogError("未找到公式" + nID);
				return default;
			}
			value = new Formula();
			cache.set_Item(nID, value);
			value.Initialize(cfgFormula.Value);
		}
		value.BindingDynamic(rParam1, rParam2);
		value.Calculate<T>(out var rResult, rSelf, rTarget);
		value.ClearBinding();
		return rResult;
	}

	public static T Calculate<T, T1, T2>(int nID, IFormulaObject rSelf, IFormulaObject rTarget, IFormulaSkill rSkill, T1 rParam1, T2 rParam2)
	{
		if (!cache.TryGetValue(nID, out var value))
		{
			CfgFormula cfgFormula = TableCenter.formula.Get(nID);
			if (cfgFormula == null)
			{
				LogGame.LogError("未找到公式" + nID);
				return default;
			}
			value = new Formula();
			cache.set_Item(nID, value);
			value.Initialize(cfgFormula.Value);
		}
		value.BindingDynamic(rParam1, rParam2);
		value.BindingSkill(rSkill);
		value.Calculate<T>(out var rResult, rSelf, rTarget);
		value.ClearBinding();
		return rResult;
	}

	public static T Calculate<T, T1, T2, T3>(int nID, IFormulaObject rSelf, IFormulaObject rTarget, T1 rParam1, T2 rParam2, T3 rParam3)
	{
		if (!cache.TryGetValue(nID, out var value))
		{
			CfgFormula cfgFormula = TableCenter.formula.Get(nID);
			if (cfgFormula == null)
			{
				LogGame.LogError("未找到公式" + nID);
				return default;
			}
			value = new Formula();
			cache.set_Item(nID, value);
			value.Initialize(cfgFormula.Value);
		}
		value.BindingDynamic(rParam1, rParam2, rParam3);
		value.Calculate<T>(out var rResult, rSelf, rTarget);
		value.ClearBinding();
		return rResult;
	}

	public static T Calculate<T, T1, T2, T3>(int id, IFormulaObject self, IFormulaObject target, IFormulaSkill skill, T1 param1, T2 param2, T3 param3)
	{
		if (!cache.TryGetValue(id, out var value))
		{
			CfgFormula cfgFormula = TableCenter.formula.Get(id);
			if (cfgFormula == null)
			{
				LogGame.LogError("未找到公式" + id);
				return default;
			}
			value = new Formula();
			cache.set_Item(id, value);
			value.Initialize(cfgFormula.Value);
		}
		value.BindingDynamic(param1, param2, param3);
		value.BindingSkill(skill);
		value.Calculate<T>(out var rResult, self, target);
		value.ClearBinding();
		return rResult;
	}

	public static T Calculate<T, T1, T2, T3, T4>(int nID, IFormulaObject rSelf, IFormulaObject rTarget, IFormulaSkill rSkill, T1 rParam1, T2 rParam2, T3 rParam3, T4 rParam4)
	{
		if (!cache.TryGetValue(nID, out var value))
		{
			CfgFormula cfgFormula = TableCenter.formula.Get(nID);
			if (cfgFormula == null)
			{
				LogGame.LogError("未找到公式" + nID);
				return default;
			}
			value = new Formula();
			cache.set_Item(nID, value);
			value.Initialize(cfgFormula.Value);
		}
		value.BindingDynamic(rParam1, rParam2, rParam3, rParam4);
		value.BindingSkill(rSkill);
		value.Calculate<T>(out var rResult, rSelf, rTarget);
		value.ClearBinding();
		return rResult;
	}

	public static T CalculateDamage<T>(int nID, IFormulaObject rSelf, IFormulaObject rTarget, IFormulaSkill rSkill, int damageAddition, int damageReduction)
	{
		if (!cache.TryGetValue(nID, out var value))
		{
			CfgFormula cfgFormula = TableCenter.formula.Get(nID);
			if (cfgFormula == null)
			{
				LogGame.LogError("未找到公式" + nID);
				return default;
			}
			value = new Formula();
			cache.set_Item(nID, value);
			value.Initialize(cfgFormula.Value);
		}
		value.BindingSkill(rSkill);
		value.BindingDamageDynamic(new DamageDynamicInfo
		{
			damageAddition = damageAddition,
			damageReduction = damageReduction
		});
		value.Calculate<T>(out var rResult, rSelf, rTarget);
		value.ClearBinding();
		return rResult;
	}

	public static T CalculateDamage<T>(int nID, IFormulaObject rSelf, IFormulaObject rTarget, IFormulaSkill rSkill, DamageDynamicInfo info)
	{
		if (!cache.TryGetValue(nID, out var value))
		{
			CfgFormula cfgFormula = TableCenter.formula.Get(nID);
			if (cfgFormula == null)
			{
				LogGame.LogError("未找到公式" + nID);
				return default;
			}
			value = new Formula();
			cache.set_Item(nID, value);
			value.Initialize(cfgFormula.Value);
		}
		value.BindingSkill(rSkill);
		value.BindingDamageDynamic(info);
		value.Calculate<T>(out var rResult, rSelf, rTarget);
		value.ClearBinding();
		return rResult;
	}

	public static T CalculateDamage<T, T1, T2>(int nID, IFormulaObject rSelf, IFormulaObject rTarget, IFormulaSkill rSkill, DamageDynamicInfo info, T1 rParam1, T2 rParam2)
	{
		if (!cache.TryGetValue(nID, out var value))
		{
			CfgFormula cfgFormula = TableCenter.formula.Get(nID);
			if (cfgFormula == null)
			{
				LogGame.LogError("未找到公式" + nID);
				return default;
			}
			value = new Formula();
			cache.set_Item(nID, value);
			value.Initialize(cfgFormula.Value);
		}
		value.BindingDynamic(rParam1, rParam2);
		value.BindingSkill(rSkill);
		value.BindingDamageDynamic(info);
		value.Calculate<T>(out var rResult, rSelf, rTarget);
		value.ClearBinding();
		return rResult;
	}

	public static T CalculateDamage<T, T1, T2, T3, T4>(int nID, IFormulaObject rSelf, IFormulaObject rTarget, IFormulaSkill rSkill, DamageDynamicInfo info, T1 param1, T2 param2, T3 param3, T4 param4)
	{
		if (!cache.TryGetValue(nID, out var value))
		{
			CfgFormula cfgFormula = TableCenter.formula.Get(nID);
			if (cfgFormula == null)
			{
				LogGame.LogError("未找到公式" + nID);
				return default;
			}
			value = new Formula();
			cache.set_Item(nID, value);
			value.Initialize(cfgFormula.Value);
		}
		value.BindingDynamic(param1, param2, param3, param4);
		value.BindingSkill(rSkill);
		value.BindingDamageDynamic(info);
		value.Calculate<T>(out var rResult, rSelf, rTarget);
		value.ClearBinding();
		return rResult;
	}

	public static T CalculateWithInherit<T>(int nID, Formula rOldFormula, IFormulaObject rSelf = null, IFormulaObject rTarget = null)
	{
		if (rOldFormula != null)
		{
			if (!cache.TryGetValue(nID, out var value))
			{
				value = new Formula();
				cache.set_Item(nID, value);
				value.Initialize(TableCenter.formula.Get(nID).Value);
			}
			value.InheritDynamic(rOldFormula);
			value.Calculate<T>(out var rResult, rSelf, rTarget);
			value.ClearBinding();
			return rResult;
		}
		return default;
	}

	public Formula Initialize(string formulaStr)
	{
		if (state == EFormulaState.Parsing)
		{
			throw new Exception("公式嵌套不允许嵌套自身");
		}
		state = EFormulaState.Parsing;
		this.formulaStr = formulaStr;
		if (FormulaHelper.TryParse(this.formulaStr, this))
		{
			state = EFormulaState.WaitForCalculate;
			return this;
		}
		throw new Exception("公式" + formulaStr + "初始化失败");
	}

	private void BindingSkill(IFormulaSkill rSkill)
	{
		bindingSkill = rSkill;
	}

	private void BindingDamageDynamic(DamageDynamicInfo info)
	{
		dynamicValueOperands.set_Item("ADA", CreateDynamicOperand(info.attributeDamageAddition));
		dynamicValueOperands.set_Item("ADR", CreateDynamicOperand(info.attributeDamageReduction));
		dynamicValueOperands.set_Item("DA", CreateDynamicOperand(info.damageAddition));
		dynamicValueOperands.set_Item("DR", CreateDynamicOperand(info.damageReduction));
	}

	private void BindingDynamic<T>(T param1)
	{
		dynamicNum = 1;
		if (dynamicOperands.Count < dynamicNum)
		{
			for (int i = dynamicOperands.Count; i < dynamicNum; i++)
			{
				dynamicOperands.Add(null);
			}
		}
		dynamicOperands.set_Item(0, CreateDynamicOperand(param1));
	}

	private void BindingDynamic<T1, T2>(T1 param1, T2 param2)
	{
		dynamicNum = 2;
		if (dynamicOperands.Count < dynamicNum)
		{
			for (int i = dynamicOperands.Count; i < dynamicNum; i++)
			{
				dynamicOperands.Add(null);
			}
		}
		dynamicOperands.set_Item(0, CreateDynamicOperand(param1));
		dynamicOperands.set_Item(1, CreateDynamicOperand(param2));
	}

	private void BindingDynamic<T1, T2, T3>(T1 param1, T2 param2, T3 param3)
	{
		dynamicNum = 3;
		if (dynamicOperands.Count < dynamicNum)
		{
			for (int i = dynamicOperands.Count; i < dynamicNum; i++)
			{
				dynamicOperands.Add(null);
			}
		}
		dynamicOperands.set_Item(0, CreateDynamicOperand(param1));
		dynamicOperands.set_Item(1, CreateDynamicOperand(param2));
		dynamicOperands.set_Item(2, CreateDynamicOperand(param3));
	}

	private void BindingDynamic<T1, T2, T3, T4>(T1 param1, T2 param2, T3 param3, T4 param4)
	{
		dynamicNum = 4;
		if (dynamicOperands.Count < dynamicNum)
		{
			for (int i = dynamicOperands.Count; i < dynamicNum; i++)
			{
				dynamicOperands.Add(null);
			}
		}
		dynamicOperands.set_Item(0, CreateDynamicOperand(param1));
		dynamicOperands.set_Item(1, CreateDynamicOperand(param2));
		dynamicOperands.set_Item(2, CreateDynamicOperand(param3));
		dynamicOperands.set_Item(3, CreateDynamicOperand(param4));
	}

	private void InheritDynamic(Formula rOld)
	{
		inherit = true;
		dynamicNum = rOld.dynamicNum;
		dynamicOperands.Clear();
		dynamicOperands.AddRange(rOld.dynamicOperands);
		dynamicValueOperands.Clear();
		dynamicValueOperands.AddRange(rOld.dynamicValueOperands);
		bindingSkill = rOld.bindingSkill;
	}

	public bool TryGetDynamic<T>(int nIndex, out T value, IFormulaObject rSelf, IFormulaObject rTarget)
	{
		if (nIndex >= 0 && nIndex < dynamicNum)
		{
			return dynamicOperands.get_Item(nIndex).TryGet<T>(out value, rSelf, rTarget, this);
		}
		LogGame.LogError($"公式[{formulaStr}]动态参数索引[{nIndex}]超出范围");
		value = default;
		return false;
	}

	public bool TryGetDynamicValue<T>(string key, out T value, IFormulaObject self, IFormulaObject target)
	{
		if (!string.IsNullOrEmpty(key) && dynamicValueOperands.TryGetValue(key, out var value2))
		{
			return value2.TryGet<T>(out value, self, target, this);
		}
		LogGame.LogWarning("公式[" + formulaStr + "]动态参数[" + key + "]不存在,使用默认值");
		value = default;
		return true;
	}

	private void ClearBinding()
	{
		for (int i = 0; i < dynamicNum; i++)
		{
			IFormulaOperand formulaOperand = dynamicOperands.get_Item(i);
			if (!inherit)
			{
				formulaOperand?.TryFree(bForce: true);
			}
			dynamicOperands.set_Item(i, (IFormulaOperand)null);
		}
		if (!inherit)
		{
			foreach (KeyValuePair<string, IFormulaOperand> dynamicValueOperand in dynamicValueOperands)
			{
				dynamicValueOperand.Value.TryFree(bForce: true);
			}
		}
		dynamicValueOperands.Clear();
		for (int j = 0; j < selfAttr.Count; j++)
		{
			selfAttr.get_Item(j).ClearProperty();
		}
		for (int k = 0; k < targetAttr.Count; k++)
		{
			targetAttr.get_Item(k).ClearProperty();
		}
		inherit = false;
		dynamicNum = 0;
		bindingSkill = null;
	}

	private IFormulaOperand CreateDynamicOperand<T>(T param)
	{
		IFormulaOperand formulaOperand = null;
		if (!(param is bool))
		{
			if (!(param is LFloat))
			{
				if (!(param is int val))
				{
					if (!(param is string value))
					{
						throw new Exception("不支持的动态参数类型，需要拓展" + typeof(T));
					}
					formulaOperand = FormulaHelper.FetchOperand(EFormulaOperandType.String, bByFormula: true);
					formulaOperand.Set(value);
				}
				else
				{
					formulaOperand = FormulaHelper.FetchOperand(EFormulaOperandType.Num, bByFormula: true);
					formulaOperand.Set(new LFloat(val));
				}
			}
			else
			{
				formulaOperand = FormulaHelper.FetchOperand(EFormulaOperandType.Num, bByFormula: true);
				formulaOperand.Set(param);
			}
		}
		else
		{
			formulaOperand = FormulaHelper.FetchOperand(EFormulaOperandType.Bool, bByFormula: true);
			formulaOperand.Set(param);
		}
		return formulaOperand;
	}

	private void Calculate<T>(out T rResult, IFormulaObject rSelf = null, IFormulaObject rTarget = null)
	{
		if (state == EFormulaState.Calculating)
		{
			throw new Exception("公式嵌套不允许嵌套自身 : [" + formulaStr + "]");
		}
		try
		{
			state = EFormulaState.Calculating;
			if (selfAttr.Count > 0)
			{
				AttributeProperty param = rSelf?.GetAttr();
				for (int i = 0; i < selfAttr.Count; i++)
				{
					selfAttr.get_Item(i).SetParam(param);
				}
			}
			if (targetAttr.Count > 0)
			{
				AttributeProperty param2 = rTarget?.GetAttr();
				for (int j = 0; j < targetAttr.Count; j++)
				{
					targetAttr.get_Item(j).SetParam(param2);
				}
			}
			FormulaHelper.Calculate<T>(this, out rResult, rSelf, rTarget);
		}
		catch (Exception arg)
		{
			LogGame.LogError($"公式[{formulaStr}]计算报错:{arg}");
			rResult = default;
		}
		finally
		{
			state = EFormulaState.WaitForCalculate;
		}
	}

	public void Dispose()
	{
		for (int i = 0; i < rePolish.Count; i++)
		{
			if (rePolish.get_Item(i) is IFormulaOperand rSelf)
			{
				rSelf.TryFree(bForce: true);
			}
			else if (rePolish.get_Item(i) is FormulaOperator self)
			{
				self.Free();
			}
		}
		rePolish.Clear();
		selfAttr.Clear();
		targetAttr.Clear();
		state = EFormulaState.None;
	}
}
