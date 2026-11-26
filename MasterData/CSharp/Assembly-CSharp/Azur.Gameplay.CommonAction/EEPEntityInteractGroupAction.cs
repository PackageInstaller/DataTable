using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.CommonAction;

public class EEPEntityInteractGroupAction : EEPEntityDoubleGroupAction
{
	private bool m_IsCorrectTargets;

	private ICommonAction m_CorrectAction;

	private ICommonAction m_WrongAction;

	private ICommonAction selectedAction
	{
		get
		{
			if (!m_IsCorrectTargets)
			{
				return m_WrongAction;
			}
			return m_CorrectAction;
		}
	}

	protected override void OnCreate()
	{
		base.OnCreate();
		EEPEntityInteractGroupActionData configEEPData = GetConfigEEPData<EEPEntityInteractGroupActionData>();
		TryCreateSubActions(configEEPData);
	}

	private void TryCreateSubActions(EEPEntityInteractGroupActionData actionData)
	{
		if (actionData != null)
		{
			EEPSubActionData correctSubAction = actionData.correctSubAction;
			AzurWorld.CommonActionFactory.CreateAction(correctSubAction?.PackageSubActionData(), out m_CorrectAction, m_CommonBlackBoard, entityGroupIndex, limitedIndicesInGroup, wholeGroupSize, wholeGroupRandomSeed);
			EEPSubActionData wrongSubAction = actionData.wrongSubAction;
			AzurWorld.CommonActionFactory.CreateAction(wrongSubAction?.PackageSubActionData(), out m_WrongAction, m_CommonBlackBoard, entityGroupIndex, limitedIndicesInGroup, wholeGroupSize, wholeGroupRandomSeed);
		}
	}

	protected override void OnExecute()
	{
		base.OnExecute();
		EEPEntityInteractGroupActionData configEEPData = GetConfigEEPData<EEPEntityInteractGroupActionData>();
		if (configEEPData == null)
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		List<int> list = AzurCollectionPool<List<int>, int>.Get();
		bool flag = InitActionSndEntities(configEEPData, list);
		AzurCollectionPool<List<int>, int>.Release(list);
		if (!flag)
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		m_IsCorrectTargets = true;
		foreach (int sndEntityId in m_SndEntityIdList)
		{
			EntityHandle aliveEntity = EntityManager.GetAliveEntity(sndEntityId);
			if (aliveEntity != null)
			{
				WorldEntity entity = aliveEntity.GetEntity<WorldEntity>();
				if (entity != null && entity.isAlive && entity.worldData.worldType != EWorldObjectType.BreakableItem)
				{
					m_IsCorrectTargets = false;
					break;
				}
			}
		}
		if (selectedAction == null)
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		SetStatus(ECommonActionStatus.Running);
		ExecuteSelected();
		CheckForStatus();
	}

	private void ExecuteSelected()
	{
		if (selectedAction.IsInInitializedState())
		{
			selectedAction.Execute();
		}
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (!IsFinished())
		{
			if (selectedAction == null)
			{
				SetStatus(ECommonActionStatus.Fail);
				return;
			}
			UpdateSelected(deltaTime);
			CheckForStatus();
		}
	}

	private void UpdateSelected(float deltaTime)
	{
		if (selectedAction.IsRunning())
		{
			selectedAction.Update(deltaTime);
		}
	}

	private void CheckForStatus()
	{
		if (!CheckSubActionNeedFailOuterHelper(selectedAction) && selectedAction.IsFinished())
		{
			SetStatus(ECommonActionStatus.Success);
		}
	}

	protected override void OnStop()
	{
		if (selectedAction != null)
		{
			selectedAction.Stop();
		}
		base.OnStop();
	}

	protected override void OnDispose()
	{
		if (m_CorrectAction != null)
		{
			AzurWorld.CommonActionFactory.Free(m_CorrectAction);
			m_CorrectAction = null;
		}
		if (m_WrongAction != null)
		{
			AzurWorld.CommonActionFactory.Free(m_WrongAction);
			m_WrongAction = null;
		}
		base.OnDispose();
	}
}
