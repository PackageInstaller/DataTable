using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Scenario;

public class TrainingData
{
	private class TrainValue
	{
		public int baseValue;

		public int modify;

		public int addition;

		public int statusModify;

		public int ComputeResult()
		{
			return (int)((long)(baseValue + addition) * (long)modify / 10000);
		}

		public int ComputeAttributeResult(int perfectModify, int moodModify, int assistModify, int bondTrainModify)
		{
			return (int)((long)((baseValue + addition) * 10000) * (long)perfectModify / 10000 * statusModify / 10000 * moodModify / 10000 * assistModify / 10000 * bondTrainModify / 10000 / 10000);
		}

		public TrainValue()
		{
			Reset();
		}

		public void Reset()
		{
			baseValue = 0;
			modify = 10000;
			addition = 0;
			statusModify = 10000;
		}
	}

	private bool _isDirty;

	private int trainID;

	private TrainValue stamina;

	private TrainValue exp;

	private TrainValue bond;

	private TrainValue currencyCost;

	private TrainValue failure;

	private Dictionary<int, TrainValue> attributes;

	private Dictionary<int, int> resultChangeValue;

	private int perfectModify;

	private int moodModify;

	private int assistModify;

	private int bondTrainModify;

	public int TrainID => trainID;

	public Dictionary<int, int> Result
	{
		get
		{
			if (_isDirty)
			{
				_isDirty = false;
				resultChangeValue.Clear();
				foreach (KeyValuePair<int, TrainValue> attribute in attributes)
				{
					resultChangeValue.set_Item(attribute.Key, attribute.Value.ComputeAttributeResult(perfectModify, moodModify, assistModify, bondTrainModify));
				}
			}
			return resultChangeValue;
		}
	}

	public void SetBaseValue(int id, int value)
	{
		if (attributes.TryGetValue(id, out var value2))
		{
			value2.baseValue = value;
			_isDirty = true;
		}
	}

	public void AddStatusModify(int id, int value)
	{
		if (attributes.TryGetValue(id, out var value2))
		{
			value2.statusModify += value;
			_isDirty = true;
		}
	}

	public void AddAllStatusModify(int value)
	{
		foreach (KeyValuePair<int, TrainValue> attribute in attributes)
		{
			attribute.Value.statusModify += value;
		}
		_isDirty = true;
	}

	public void AddAssistModify(int value)
	{
		assistModify += value;
		_isDirty = true;
	}

	public void SetPerfectModify(int value)
	{
		perfectModify = value;
		_isDirty = true;
	}

	public void SetMoodModify(int value)
	{
		moodModify = value;
		_isDirty = true;
	}

	public void AddBondTrainModify(int value)
	{
		bondTrainModify = (int)((long)bondTrainModify * (long)value / 10000);
		_isDirty = true;
	}

	public void AddAddition(int id, int value)
	{
		if (attributes.TryGetValue(id, out var value2))
		{
			value2.addition += value;
			_isDirty = true;
		}
		_isDirty = true;
	}

	public int GetModifyPercent()
	{
		int num = 0;
		int num2 = 0;
		foreach (KeyValuePair<int, TrainValue> attribute in attributes)
		{
			num2 += attribute.Value.baseValue;
		}
		foreach (KeyValuePair<int, int> item in Result)
		{
			num += item.Value;
		}
		return num * 100 / num2;
	}

	public bool IsBondTrain()
	{
		RuntimeData runtimeData = AzurWorld.scenarioManager.RuntimeData;
		if (!runtimeData.trainOptionAssits.TryGetValue(TrainID, out var value))
		{
			return false;
		}
		uint[] array = value;
		foreach (uint key in array)
		{
			if (runtimeData.assistCharData.TryGetValue((int)key, out var value2) && value2.isBondTrain)
			{
				return true;
			}
		}
		return false;
	}

	public void ModifyFailure(int value)
	{
		failure.modify += value;
	}

	public int GetFailureResult()
	{
		int num = AzurWorld.scenarioManager.RuntimeData.Stamina + GetStaminaResult();
		if (num <= 0)
		{
			return 10000;
		}
		float num2 = MathF.Sqrt((float)num / 50f) * MathF.Pow(MathF.Min((float)num / 20f, 1f), 2f);
		failure.baseValue = 10000 - Math.Min(10000, (int)(10500f * num2));
		return failure.ComputeResult();
	}

	public void SetStaminaBase(int value)
	{
		stamina.baseValue = value;
	}

	public void AddStamina(int value)
	{
		stamina.addition += value;
	}

	public void ModifyStamina(int value)
	{
		stamina.modify += value;
	}

	public void ModifyStaminaMul(int value)
	{
		stamina.modify = (int)((long)(stamina.modify * value) / 10000L);
	}

	public int GetStaminaResult()
	{
		return stamina.ComputeResult();
	}

	public void SetExpBase(int value)
	{
		exp.baseValue = value;
	}

	public int GetExpResult()
	{
		return exp.ComputeResult();
	}

	public void SetCurrencyCost(int value)
	{
		currencyCost.baseValue = value;
	}

	public int GetCurrencyCost()
	{
		return currencyCost.ComputeResult();
	}

	public void ModifyCurrencyCost(int value)
	{
		currencyCost.modify = (int)((long)currencyCost.modify * (long)value / 10000);
	}

	public void SetBondBase(int value)
	{
		bond.baseValue = value;
	}

	public void ModifyBond(int value)
	{
		bond.modify += value;
	}

	public int GetBondResult()
	{
		return bond.ComputeResult();
	}

	public TrainingData()
	{
		stamina = new TrainValue();
		exp = new TrainValue();
		bond = new TrainValue();
		currencyCost = new TrainValue();
		failure = new TrainValue();
		attributes = new Dictionary<int, TrainValue>();
		resultChangeValue = new Dictionary<int, int>();
		int[] attributeKeys = AzurWorld.scenarioManager.RuntimeData.attributeKeys;
		foreach (int key in attributeKeys)
		{
			attributes.set_Item(key, new TrainValue());
		}
	}

	public void Reset(int trainID)
	{
		this.trainID = trainID;
		stamina.Reset();
		exp.Reset();
		bond.Reset();
		currencyCost.Reset();
		failure.Reset();
		perfectModify = 10000;
		moodModify = 10000;
		assistModify = 10000;
		bondTrainModify = 10000;
		resultChangeValue.Clear();
		foreach (KeyValuePair<int, TrainValue> attribute in attributes)
		{
			attribute.Value.Reset();
		}
	}
}
