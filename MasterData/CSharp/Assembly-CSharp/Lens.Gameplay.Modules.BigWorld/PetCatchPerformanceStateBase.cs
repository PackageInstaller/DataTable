using System;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Managers;

namespace Lens.Gameplay.Modules.BigWorld;

public abstract class PetCatchPerformanceStateBase : IClass, IDisposable
{
	protected PetCatchStateContext context;

	public EPetCatchPerformState performState => context.state;

	public int monsterEntityId => context.monsterEntityId;

	public int ballType => context.ballType;

	protected abstract EPetCatchPerformState StateType { get; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public virtual void OnEnter(PetCatchStateContext ctx)
	{
		context = ctx;
	}

	public void SetServerState(EServerCatchResult state)
	{
		context.serverResult = state;
	}

	public virtual void OnExit(out PetCatchStateContext ctx)
	{
		ctx = context;
		Dispose();
	}

	public abstract void Update(float deltaTime);

	protected bool GetMediaPack(int ballType, EPetCatchEffect effect, out TDMediaPack mediaPack)
	{
		mediaPack = default;
		if (context == null)
		{
			return false;
		}
		TDPetCatchitem data = TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetData(ballType);
		if (data == null)
		{
			return false;
		}
		mediaPack = TDMediaPackTable.GetMediaPack(effect switch
		{
			EPetCatchEffect.Hit => data.catchBulletEffectMediaPackNameVStr.value, 
			EPetCatchEffect.Duration => data.catchStarlinkCatchMediaPackNameVStr.value, 
			EPetCatchEffect.Burst => data.catchStarlinkBurstMediaPackNameVStr.value, 
			EPetCatchEffect.Card => data.catchStarlinkWaitingMediaPackNameVStr.value, 
			EPetCatchEffect.Success => data.catchStarlinkVictoryMediaPackNameVStr.value, 
			EPetCatchEffect.SuccessFade => data.catchStarlinkVictoryFadeMediaPackNameVStr.value, 
			EPetCatchEffect.Fail => data.catchStarlinkDefeatMediaPackNameVStr.value, 
			_ => throw new ArgumentOutOfRangeException("effect", effect, null), 
		});
		if (mediaPack == default(TDMediaPack))
		{
			return false;
		}
		return true;
	}

	protected string LoadEffect(int ballType, EPetCatchEffect effect)
	{
		if (context == null)
		{
			return null;
		}
		if (!GetMediaPack(ballType, effect, out var mediaPack))
		{
			return null;
		}
		return mediaPack.GetVfxPrefab(0);
	}

	protected string GetSoundEvent(int ballType, EPetCatchEffect effect)
	{
		if (context == null)
		{
			return null;
		}
		if (!GetMediaPack(ballType, effect, out var mediaPack))
		{
			return null;
		}
		return mediaPack.GetSfxName(isMainControl: true);
	}

	protected void ApplyIceEffect(bool isOn)
	{
		if (context.monsterEntity?.entity is AliveEntity { model: ModelControl model })
		{
			model.renderBev.BitmapIceOn(isOn, ERenderLayer.RenderSystem);
		}
	}

	protected void UnloadEffect(EffectPool.EffectHandleRef handleRef)
	{
		context.UnloadEffect(handleRef);
	}

	protected void PlayCardEffect()
	{
		string text = LoadEffect(context.ballType, EPetCatchEffect.Card);
		if (text != null)
		{
			context.PlayEffect(text, EPetCatchEffect.Card);
		}
	}

	protected void PlayBurstEffect()
	{
		string text = LoadEffect(context.ballType, EPetCatchEffect.Burst);
		if (text != null)
		{
			context.PlayEffect(text, EPetCatchEffect.Burst);
		}
	}

	public void OnReset()
	{
		context = null;
	}

	public void Dispose()
	{
		OnReset();
	}
}
