using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.CombatModule;

public abstract class DCombatBuff : IDisposable
{
	protected int _id;

	protected DCombatCore _core;

	protected GameData_Buff _buffData;

	protected float _life;

	protected float _maxLife;

	protected DCombatDefine.CombatContext _instigator;

	protected float _elapse;

	protected int _count = 1;

	protected DCombatBuff _nextBuff;

	private static int _idSeq;

	public int TutorialBuffId;

	public int ID => _id;

	public DCombatCore Core => _core;

	public DCombatDefine.CombatContext Instigator => _instigator;

	public float Cycle
	{
		get
		{
			if (_core?.Self != null)
			{
				return _core.Self.GetBuffCycle(_buffData.ID);
			}
			return _buffData.cycle;
		}
	}

	public GameData_Buff Data => _buffData;

	public int Count => _count;

	public int MaxCount
	{
		get
		{
			if (_core?.Self != null)
			{
				return _core.Self.GetBuffMaxCount(_buffData.ID);
			}
			return _buffData.maxCount;
		}
	}

	public float Life => _life;

	public float MaxLife
	{
		get
		{
			if (!(_buffData.maxLife > 0f))
			{
				return _maxLife;
			}
			return _buffData.maxLife;
		}
	}

	public float Elapse => _elapse;

	public DCombatBuff NextBuff => _nextBuff;

	public float GetCountBonus => (float)((_count <= 1) ? 1 : _count) * _core.Self.GetBuffEnhance(_buffData.buffAlias);

	public static bool CheckFungible(DCombatDefine.BuffType type)
	{
		return type != DCombatDefine.BuffType.ConstFloatHit;
	}

	public void Bind(DCombatCore core, GameData_Buff buff, float life, DCombatDefine.CombatContext instigator)
	{
		_id = ++_idSeq;
		_core = core;
		_buffData = buff;
		_life = life;
		_instigator = instigator ?? DCombatDefine.CombatContext.Default;
		_elapse = 0f;
		if (_life == 0f)
		{
			_life = buff.life;
		}
		if (_life < 0f)
		{
			_life = float.PositiveInfinity;
		}
		LifeExtend();
		_maxLife = _life;
		CommonModel commonModel = _core.BindChar?.ActiveModel;
		if (commonModel == null)
		{
			return;
		}
		for (int i = 0; i < buff.effectName.Length; i++)
		{
			if (string.IsNullOrEmpty(buff.effectName[i]))
			{
				continue;
			}
			List<string> list = buff.bindPoint[i].ParseCommonStrFromStr_cache(':');
			string bindPoint = EnumEffectBindPoint.v_root.ToString();
			bool followPos = true;
			bool followRot = false;
			Transform bindPoint2 = commonModel[bindPoint];
			string param = null;
			if (list.Count > 0)
			{
				bindPoint = list.get_Item(0);
				if (bindPoint == "camera")
				{
					bool flag = false;
					if (list.Count > 1)
					{
						flag = list.get_Item(1).ToBool();
					}
					bool flag2 = false;
					if (list.Count > 2)
					{
						flag2 = list.get_Item(2).ToBool();
					}
					param = $"isKeep={flag}";
					if (_core.Self.IsPlayer | flag2)
					{
						_core.Self.CreateCameraBuffEffect(buff.effectName[i], buff.effectAlias, -1f, param);
					}
					continue;
				}
				if (list.Count > 1)
				{
					followPos = list.get_Item(1) == "true";
				}
				if (list.Count > 2)
				{
					followRot = list.get_Item(2) == "true";
				}
				bindPoint2 = commonModel[bindPoint];
			}
			_core.Self.CreateBuffEffect(buff.effectName[i], buff.effectAlias, bindPoint2, followPos, followRot, DCombatDefine.EffectSource.Buff, -1f, null, 0, param);
		}
		if (!string.IsNullOrEmpty(buff.matMod))
		{
			List<List<string>> list2 = buff.matMod.ParseCommonMultiStrFromStr_cache();
			if (list2.Count > 0)
			{
				List<string> list3 = list2.get_Item(0);
				for (int j = 0; j < list3.Count; j++)
				{
					_core.Self.CreateBuffMatModifier(list3.get_Item(j));
				}
			}
		}
		if (core.InManual)
		{
			Singleton<SignalManager>.Get().Find<Signal_Combat__UpdateBuff>()?.Invoke(_id, buff, _life);
		}
		Start();
		if (_buffData.instant != 0)
		{
			Trigger();
		}
		Singleton<SignalManager>.Get().Find<Signal_Combat__StartBuff>()?.Invoke(_core.Self, _id, _buffData);
	}

	public void UnBind()
	{
		if (_buffData == null)
		{
			return;
		}
		for (int i = 0; i < _buffData.effectName.Length; i++)
		{
			_core.Self.RemoveBuffEffect(_buffData.effectName[i]);
		}
		if (string.IsNullOrEmpty(_buffData.matMod))
		{
			return;
		}
		string[] array = _buffData.matMod.Split('|');
		string[] array2 = array[0].Split(';');
		for (int j = 0; j < array2.Length; j++)
		{
			_core.Self.RemoveBuffMatModifier(array2[j]);
		}
		if (array.Length == 2)
		{
			array2 = array[1].Split(';');
			for (int k = 0; k < array2.Length; k++)
			{
				_core.Self.CreateBuffMatModifier(array2[k]);
			}
		}
	}

	public virtual float GetValue(DCombatDefine.BuffAttributeKey key)
	{
		return key switch
		{
			DCombatDefine.BuffAttributeKey.Count => Count, 
			DCombatDefine.BuffAttributeKey.Life => Life, 
			_ => 0f, 
		};
	}

	public virtual DCombatBuffData ToData()
	{
		return new DCombatBuffData
		{
			id = ((Data != null) ? Data.ID : 0),
			count = _count,
			life = _life
		};
	}

	public virtual void FromData(DCombatBuffData data)
	{
		_count = data.count;
	}

	public void Dispose()
	{
		if (_core.InManual)
		{
			Singleton<SignalManager>.Get().Find<Signal_Combat__UpdateBuff>()?.Invoke(_id, _buffData, 0f);
		}
		Finish();
		UnBind();
		_count = 1;
		_nextBuff = null;
		ObjectCache<DCombatBuff>.Recycle(this);
	}

	public virtual bool Tick(float deltaTime)
	{
		if (isNeedUpdate())
		{
			if (_life <= 0f)
			{
				return false;
			}
			Update();
			float cycle = Cycle;
			if (cycle != 0f)
			{
				_elapse += deltaTime;
				if (_elapse >= cycle)
				{
					Trigger();
					_elapse = 0f;
				}
			}
			_life -= deltaTime;
		}
		return _life > 0f;
	}

	public virtual void AddBuff(DCombatBuff buff)
	{
		DCombatBuff dCombatBuff = this;
		while (dCombatBuff._nextBuff != null)
		{
			dCombatBuff = dCombatBuff._nextBuff;
		}
		dCombatBuff._nextBuff = buff;
	}

	public virtual DCombatBuff GetBuff(DCombater attacker)
	{
		if (attacker == null)
		{
			return null;
		}
		DCombatBuff dCombatBuff = this;
		while (dCombatBuff != null && dCombatBuff._instigator?.combater != attacker)
		{
			dCombatBuff = dCombatBuff._nextBuff;
		}
		return dCombatBuff;
	}

	public virtual (bool, DCombatBuff) RemoveBuff(DCombatBuff buff)
	{
		DCombatBuff dCombatBuff = this;
		DCombatBuff dCombatBuff2 = null;
		while (dCombatBuff != null && dCombatBuff != buff)
		{
			dCombatBuff2 = dCombatBuff;
			dCombatBuff = dCombatBuff._nextBuff;
		}
		if (dCombatBuff == null)
		{
			return (false, null);
		}
		if (dCombatBuff2 == null)
		{
			return (true, dCombatBuff._nextBuff);
		}
		dCombatBuff2._nextBuff = dCombatBuff._nextBuff;
		return (true, this);
	}

	public void MeAndAllNextBuff_dispose()
	{
		DCombatBuff dCombatBuff = this;
		do
		{
			DCombatBuff nextBuff = dCombatBuff._nextBuff;
			dCombatBuff.Dispose();
			dCombatBuff = nextBuff;
		}
		while (dCombatBuff != null);
	}

	public void MeAndAllNextBuff_setLife(float in_life)
	{
		DCombatBuff dCombatBuff = this;
		do
		{
			dCombatBuff.SetLife(in_life);
			dCombatBuff = dCombatBuff._nextBuff;
		}
		while (dCombatBuff != null);
	}

	public void MeAndAllNextBuff_addBuffCount(int in_add)
	{
		DCombatBuff dCombatBuff = this;
		do
		{
			dCombatBuff.AddBuffCount(in_add);
			dCombatBuff = dCombatBuff._nextBuff;
		}
		while (dCombatBuff != null);
	}

	public void MeAndAllNextBuff_expandLife(float in_expandSec)
	{
		DCombatBuff dCombatBuff = this;
		do
		{
			dCombatBuff.ExpandLife(in_expandSec);
			dCombatBuff = dCombatBuff._nextBuff;
		}
		while (dCombatBuff != null);
	}

	public void MeAndAllNextBuff_addRange(List<DCombatBuff> mo_list)
	{
		if (mo_list == null)
		{
			return;
		}
		DCombatBuff dCombatBuff = this;
		do
		{
			if (!mo_list.Contains(dCombatBuff))
			{
				mo_list.Add(dCombatBuff);
			}
			dCombatBuff = dCombatBuff._nextBuff;
		}
		while (dCombatBuff != null);
	}

	public void MeAndAllNextBuff_addRange2<T>(List<T> mo_list) where T : DCombatBuff
	{
		if (mo_list == null)
		{
			return;
		}
		T val = this as T;
		if (val == null)
		{
			return;
		}
		do
		{
			if (!mo_list.Contains(val))
			{
				mo_list.Add(val);
			}
			val = val._nextBuff as T;
		}
		while (val != null);
	}

	protected virtual (string, int) GetAuxParam(string str)
	{
		if (str.IsNullOrEmpty())
		{
			return (null, 0);
		}
		string[] array = str.Split(';');
		if (array.Length != 2)
		{
			return (null, 0);
		}
		DCombater dCombater = ((array[0].ToInt() != 0) ? Instigator?.combater : _core?.Self);
		if (dCombater == null)
		{
			return (null, 0);
		}
		int num = array[1].ToInt();
		return (dCombater.GetAuxParam(num), num);
	}

	protected virtual void LifeExtend()
	{
		if (_instigator != null)
		{
			switch ((int)_buffData.show)
			{
			case 1:
				_life *= 1f + _instigator.attributes.GetCombatValue(CharacterAttribKey.GoodBuffTimeExtend).ToFloat10000();
				break;
			case 2:
				_life *= 1f + _instigator.attributes.GetCombatValue(CharacterAttribKey.BadBuffTimeExtend).ToFloat10000();
				break;
			}
		}
	}

	protected abstract void Start();

	protected abstract void Trigger();

	protected virtual void Update()
	{
	}

	protected virtual void Finish()
	{
		Cancel();
		Singleton<SignalManager>.Get().Find<Signal_Combat__FinishBuff>()?.Invoke(_core.Self, _id, _buffData);
	}

	public virtual void Cancel()
	{
	}

	public void ExpandLife(float in_expandSec, bool changeMaxLife = false)
	{
		_ = _life;
		_life += in_expandSec;
		if (in_expandSec < 0f)
		{
			_life = Mathf.Max(_life, 0f);
			return;
		}
		if (changeMaxLife)
		{
			_maxLife += in_expandSec;
		}
		_life = Mathf.Min(_life, MaxLife);
	}

	public void SetLife(float in_sec)
	{
		if (in_sec < 0f)
		{
			_life = float.PositiveInfinity;
			_maxLife = float.PositiveInfinity;
		}
		else
		{
			_life = in_sec;
			_maxLife = Mathf.Max(_maxLife, _life);
		}
	}

	public void ResetLife()
	{
		_life = MaxLife;
	}

	public virtual int AddBuffCount(int add)
	{
		if (_core?.Self == null)
		{
			return 0;
		}
		int count = _count;
		_count += add;
		_count = Mathf.Max(_count, 0);
		_count = Mathf.Min(_count, MaxCount);
		int count2 = _count;
		if (count2 == 0)
		{
			_core.Self.DestroyBuffByDataId(_buffData.ID);
		}
		add = count2 - count;
		if (add != 0)
		{
			Singleton<SignalManager>.Get().Find<Signal_Combat__BuffCountChange>()?.Invoke(_core.Self, _buffData.ID);
		}
		return add;
	}

	protected bool isNeedUpdate()
	{
		bool flag = _core != null && _core.Self.Valid;
		if (_buffData.tickType != 0 && !((_buffData.tickType == 1) & flag))
		{
			if (_buffData.tickType == 2)
			{
				return !flag;
			}
			return false;
		}
		return true;
	}
}
