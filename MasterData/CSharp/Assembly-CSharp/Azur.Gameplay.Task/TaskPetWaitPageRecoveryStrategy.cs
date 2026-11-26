using System;
using Azur.Gameplay.ActWait;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.Task;

internal sealed class TaskPetWaitPageRecoveryStrategy : ITaskWaitPageRecoveryStrategy
{
	private sealed class PetPageRecoverySession : IDisposable
	{
		private readonly TaskWaitPageRecoveryContext m_context;

		private bool m_isRequested;

		private bool m_isListeningPetStore;

		public PetPageRecoverySession(TaskWaitPageRecoveryContext context)
		{
			m_context = context;
		}

		public void TryRequest()
		{
			if (!m_isRequested)
			{
				if (IsPetPageOpenOrWaiting())
				{
					m_isRequested = true;
					StopListenPetStore();
				}
				else if (TryRequestTaskPetPage())
				{
					StopListenPetStore();
				}
				else
				{
					StartListenPetStore();
				}
			}
		}

		private bool IsPetPageOpenOrWaiting()
		{
			string openPageName = m_context.data.openPageName;
			if (ActWaitHelper.CheckPageWaitOpen(openPageName))
			{
				return true;
			}
			EUIStatus pageStatus = UIManager.GetPageStatus(openPageName);
			if (pageStatus != EUIStatus.None)
			{
				return pageStatus != EUIStatus.Closed;
			}
			return false;
		}

		public void Dispose()
		{
			StopListenPetStore();
			m_isRequested = false;
		}

		private bool TryRequestTaskPetPage()
		{
			if (!TaskPetConditionHelper.TryGetTaskPetGuid(m_context.taskDataHandler, m_context.taskId, m_context.nodeId, out var petGuid))
			{
				return false;
			}
			if (AzurWorld.RewardManager == null || !AzurWorld.RewardManager.RequestTaskPetPage(petGuid))
			{
				return false;
			}
			m_isRequested = true;
			return true;
		}

		private void StartListenPetStore()
		{
			if (!m_isListeningPetStore)
			{
				EventAdapter<EPetStoreEvent>.instance.RegisterEvent(EPetStoreEvent.refreshPet, OnEventRefreshPet);
				m_isListeningPetStore = true;
			}
		}

		private void StopListenPetStore()
		{
			if (m_isListeningPetStore)
			{
				EventAdapter<EPetStoreEvent>.instance.UnregisterEvent(EPetStoreEvent.refreshPet, OnEventRefreshPet);
				m_isListeningPetStore = false;
			}
		}

		private void OnEventRefreshPet(EPetStoreEvent id, VarList args)
		{
			TryRequest();
		}
	}

	public bool TryStart(TaskWaitPageRecoveryContext context, out IDisposable session)
	{
		session = null;
		if (!TaskPetConditionHelper.IsTaskPetPageTarget(context.data, context.taskDataHandler, context.taskId, context.nodeId))
		{
			return false;
		}
		PetPageRecoverySession petPageRecoverySession = new PetPageRecoverySession(context);
		petPageRecoverySession.TryRequest();
		session = petPageRecoverySession;
		return true;
	}
}
