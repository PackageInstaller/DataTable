using CSnap.Core;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class WeaponAnimationController : MonoBehaviour
{
	private bool _isAutonomous;

	public WeaponAnimationDataSocket OwnerDataSocket;

	private bool isTick;

	[SerializeField]
	private Animator _animator;

	public Entity OwnerEntity { get; set; }

	public World OwnerWorld { get; set; }

	protected bool _paused { get; set; }

	public void InitBySocket(World world, Entity entity, WeaponAnimationDataSocket socket)
	{
		OwnerWorld = world;
		OwnerEntity = entity;
		if (entity != null)
		{
			_isAutonomous = entity.IsAutonomousEntity(world);
		}
		OwnerDataSocket = socket;
	}

	public void OnStart()
	{
		isTick = true;
		if (_animator == null)
		{
			_animator = GetComponent<Animator>();
		}
		(OwnerWorld?.GetService<IMessageSystem>("MessageService"))?.AddListenerCB<FBattleOnDeath>(9002u, OnEntityDeathCheckKill);
	}

	public void OnMonoUpdate(float deltaTime)
	{
		if (isTick && !_paused)
		{
			UpdateAnimationTable();
		}
	}

	public virtual void PauseAnimation()
	{
		if (isTick)
		{
			_paused = true;
		}
	}

	public virtual void ResumeAnimation()
	{
		if (isTick)
		{
			_paused = false;
		}
	}

	public void OnStop()
	{
		isTick = false;
		Clear();
	}

	private void Clear()
	{
		ShutDown();
	}

	public void ShutDown()
	{
		OwnerWorld = null;
		OwnerEntity = null;
		OwnerDataSocket = null;
		(OwnerWorld?.GetService<IMessageSystem>("MessageService"))?.AddListenerCB<FBattleOnDeath>(9002u, OnEntityDeathCheckKill);
	}

	protected void OnEntityDeathCheckKill(FBattleOnDeath battleOnDeath)
	{
		WeaponCurrentStateComponent weaponCurrentStateComponent = OwnerEntity?.GetComponent<WeaponCurrentStateComponent, Game>();
		if (weaponCurrentStateComponent != null)
		{
			Entity entity = OwnerWorld?.GetEntity(weaponCurrentStateComponent.OwnerEntityID);
			if (entity != null && battleOnDeath.CasterID == entity.ID)
			{
				SetTrigger(WeaponAnimationConst.Kill);
			}
		}
	}

	private void UpdateAnimationTable()
	{
		if ((object)_animator != null)
		{
			bool isFireState = OwnerDataSocket.GetIsFireState();
			bool isOverheatState = OwnerDataSocket.GetIsOverheatState();
			int curKillStreak = OwnerDataSocket.GetCurKillStreak();
			SetBoolParam(WeaponAnimationConst.Fire, isFireState);
			SetBoolParam(WeaponAnimationConst.Overheat, isOverheatState);
			SetIntParam(WeaponAnimationConst.KillStreakCount, curKillStreak);
		}
	}

	public void SetBoolParam(int paraName, bool value)
	{
		_animator?.SetBool(paraName, value);
	}

	public void SetFloatParam(int paraName, float value)
	{
		_animator?.SetFloat(paraName, value);
	}

	public void SetIntParam(int paraName, int value)
	{
		_animator?.SetInteger(paraName, value);
	}

	public void SetTrigger(int paraName)
	{
		_animator?.SetTrigger(paraName);
	}

	public void ResetTrigger(string paraName)
	{
		_animator?.ResetTrigger(paraName);
	}
}
