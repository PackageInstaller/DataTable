using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class NumerCappedRange : IReusableClass
{
	private float diffRange;

	public float min { get; private set; }

	public float max { get; private set; }

	public float current { get; private set; }

	public bool isHasRange => diffRange > 0f;

	public float ratio
	{
		get
		{
			if (!isHasRange)
			{
				return 0f;
			}
			return current / diffRange;
		}
	}

	public int maxIntValue => (int)max;

	public int currentIntValue => (int)current;

	public uint MaxStore => 1u;

	public NumerCappedRange Sync(float current, float max, float min = 0f)
	{
		Set(current, max, min);
		return this;
	}

	private void Set(float current, float max, float min = 0f)
	{
		float num = Mathf.Min(min, max);
		float num2 = Mathf.Max(min, max);
		this.min = num;
		this.max = num2;
		diffRange = num2 - num;
		SetCurrent(current);
	}

	public void SetCurrent(float current)
	{
		SetCurrentReturnIsChanged(current);
	}

	public bool SetCurrentReturnIsChanged(float current)
	{
		float num = Mathf.Clamp(current, min, max);
		bool result = num != this.current;
		this.current = num;
		return result;
	}

	public bool AddCurrentReturnIsChanged(float addNum)
	{
		float currentReturnIsChanged = current + addNum;
		return SetCurrentReturnIsChanged(currentReturnIsChanged);
	}

	public void Clear()
	{
		max = 0f;
		min = 0f;
		current = 0f;
		diffRange = 0f;
	}

	public void OnReset()
	{
		Clear();
	}

	public void Put2Pool()
	{
		ClassPool.PutAutoType(this);
	}

	public static NumerCappedRange NewFromPool()
	{
		return ClassPool<NumerCappedRange>.Get();
	}
}
