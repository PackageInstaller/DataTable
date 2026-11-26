using System;
using System.Collections.Generic;
using Azur.Core.MMap;
using Lens.Framework;
using Lens.Framework.Core;

namespace Lens.Gameplay.Modules.BigWorld;

public class ShieldData : IClass
{
	public int id;

	public List<int> absorbDamageTypes = new List<int>();

	public List<int> absorbDamageElementTypes = new List<int>();

	public int calculateType;

	public bool isShowShieldUI;

	private int _shieldHp;

	public Action onShieldHpChanged;

	public Lens.Framework.Core.Delegate.EventHandler<int> removeShieldHandler;

	public int shieldHp
	{
		get
		{
			return _shieldHp;
		}
		set
		{
			if (_shieldHp != value)
			{
				_shieldHp = value;
				onShieldHpChanged?.Invoke();
			}
		}
	}

	public int shieldMaxHp { get; set; }

	public MyFloat endTime { get; set; }

	public int elementId { get; set; }

	public int maxNum { get; set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public int interruptLevel { get; set; }

	public void OnReset()
	{
		shieldMaxHp = 0;
		_shieldHp = 0;
		onShieldHpChanged = null;
		removeShieldHandler = null;
		id = 0;
		calculateType = 0;
		interruptLevel = 0;
		isShowShieldUI = false;
		absorbDamageTypes.Clear();
		absorbDamageElementTypes.Clear();
	}

	public void Copy(ShieldData target)
	{
		id = target.id;
		shieldMaxHp = target.shieldMaxHp;
		shieldHp = target.shieldHp;
		calculateType = target.calculateType;
		isShowShieldUI = target.isShowShieldUI;
		interruptLevel = target.interruptLevel;
		absorbDamageTypes.Clear();
		absorbDamageElementTypes.Clear();
		foreach (int absorbDamageType in target.absorbDamageTypes)
		{
			absorbDamageTypes.Add(absorbDamageType);
		}
		foreach (int absorbDamageElementType in target.absorbDamageElementTypes)
		{
			absorbDamageElementTypes.Add(absorbDamageElementType);
		}
	}

	public static ShieldData Create(int id, float shieldHp, float lastTime, ConfigTShieldElementParams shieldParam)
	{
		ShieldData shieldData = ClassManager.Get<ShieldData>();
		shieldData.id = id;
		shieldData.absorbDamageTypes.Clear();
		shieldData.absorbDamageElementTypes.Clear();
		if (shieldParam.shieldParams.Count == 1)
		{
			shieldData.absorbDamageTypes.Add(-1);
			shieldData.absorbDamageElementTypes.Add(-1);
		}
		else
		{
			for (int i = 0; i < shieldParam.shieldParams.Count; i += 2)
			{
				shieldData.absorbDamageTypes.Add(shieldParam.shieldParams[i]);
				shieldData.absorbDamageElementTypes.Add(shieldParam.shieldParams[i + 1]);
			}
		}
		shieldData.calculateType = (int)shieldParam.calculateType;
		shieldData.shieldHp = (int)shieldHp;
		shieldData.shieldMaxHp = (int)shieldHp;
		shieldData.isShowShieldUI = shieldParam.showShield;
		shieldData.elementId = shieldParam.elementConfigId;
		shieldData.maxNum = shieldParam.combineNumber;
		shieldData.interruptLevel = shieldParam.interruptionLevel;
		shieldData.endTime = TimeManager.localTime + lastTime;
		return shieldData;
	}
}
