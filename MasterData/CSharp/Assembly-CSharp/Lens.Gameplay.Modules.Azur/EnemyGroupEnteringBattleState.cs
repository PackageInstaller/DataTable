using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core.Pool;
using Lens.Framework;

namespace Lens.Gameplay.Modules.Azur;

public class EnemyGroupEnteringBattleState : EnemyGroupBaseState
{
	private BaseProcess m_EnterBattleProcess;

	private float m_StateEscapeTime;

	protected override void OnEnter()
	{
		List<string> bgmEvents = AzurCollectionPool<List<string>, string>.Get();
		BelongGroup.Config.GetBattleCutInBgmEvents(ref bgmEvents);
		foreach (string item in bgmEvents)
		{
			AudioManager.Play(item);
		}
		AzurCollectionPool<List<string>, string>.Release(bgmEvents);
		CutAllEnemyUnitToBattle();
		CreateProcess();
		base.OnEnter();
		BelongGroup.Lock(EEnemyGroupLockSource.Battle);
		m_StateEscapeTime = 10f;
	}

	protected override void OnLeave(bool force)
	{
		base.OnLeave(force);
		RecycleProcess();
	}

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		if (m_EnterBattleProcess != null)
		{
			if (m_EnterBattleProcess.State == EProcessState.Running)
			{
				m_EnterBattleProcess.Update(deltaTime);
			}
			if (m_EnterBattleProcess.State == EProcessState.End)
			{
				RecycleProcess();
			}
		}
		m_StateEscapeTime -= deltaTime;
		if (m_StateEscapeTime < 0f)
		{
			RecycleProcess();
		}
	}

	public override bool NeedUpdate()
	{
		return true;
	}

	public override void OnReset()
	{
		base.OnReset();
		RecycleProcess();
	}

	public override bool CanLeave()
	{
		return m_EnterBattleProcess == null;
	}

	private void CreateProcess()
	{
		SerialProcess process = SerialProcess.GetProcess(null);
		process.AddProcess(EnterBattleFindPointProcess.GetProcess(BelongGroup));
		process.AddProcess(EnterBattleCreateEnemyProcess.GetProcess(BelongGroup));
		m_EnterBattleProcess = process;
		m_EnterBattleProcess.Start();
	}

	private void RecycleProcess()
	{
		if (m_EnterBattleProcess != null)
		{
			ClassManager.Free(m_EnterBattleProcess);
			m_EnterBattleProcess = null;
		}
	}

	private void CutAllEnemyUnitToBattle()
	{
		for (int i = 0; i < BelongGroup.MaxEnemyCount; i++)
		{
			BelongGroup.GetEnemyUnitByEnemyIndex(i).SetInBattle(isInBattle: true);
		}
	}
}
