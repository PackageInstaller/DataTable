using System.Collections.Generic;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class BattleEffectManager : Singleton<BattleEffectManager>
{
	private List<Effect> _effects = new List<Effect>();

	private Dictionary<uint, Effect> mEffectDict = new Dictionary<uint, Effect>();

	private bool enable { get; set; }

	private BattleEffectManager()
	{
	}

	public void Enable()
	{
		enable = true;
	}

	public void Disable()
	{
		enable = false;
	}

	public void Update(float deltaTime, float unScaledDeltaTime)
	{
		if (enable)
		{
			OnUpdate(deltaTime, unScaledDeltaTime);
		}
	}

	private void OnUpdate(float deltaTime, float unScaledDeltaTime)
	{
		int count = _effects.Count;
		for (int i = 0; i < count; i++)
		{
			int index = count - 1 - i;
			Effect effect = _effects.get_Item(index);
			effect.OnUpdate(deltaTime, unScaledDeltaTime);
			if (effect.isEnd)
			{
				_effects.RemoveAt(index);
				mEffectDict.Remove(effect.GUID);
				ClassPool.Put(effect);
			}
		}
	}

	public Effect PlayEffect(EffectInitParam rParam, uint nGUID = 0u)
	{
		Effect effect = CreateEffect(nGUID);
		effect.LoadAndPlay(rParam).Forget();
		return effect;
	}

	private Effect CreateEffect(uint nGUID = 0u)
	{
		Effect effect = ClassPool.Get<Effect>();
		effect.Initialize(nGUID);
		_effects.Add(effect);
		mEffectDict.Add(effect.GUID, effect);
		return effect;
	}

	public Effect GetEffect(uint nGUID)
	{
		mEffectDict.TryGetValue(nGUID, out var value);
		return value;
	}

	public void EnterEndStage(uint guid)
	{
		if (mEffectDict.TryGetValue(guid, out var value))
		{
			EnterEndStage(value);
		}
	}

	public void EnterEndStage(Effect effect)
	{
		effect.EnterEndStage();
	}

	public void StopAll()
	{
		for (int i = 0; i < _effects.Count; i++)
		{
			ClassPool.Put(_effects.get_Item(i));
		}
		_effects.Clear();
		mEffectDict.Clear();
	}
}
