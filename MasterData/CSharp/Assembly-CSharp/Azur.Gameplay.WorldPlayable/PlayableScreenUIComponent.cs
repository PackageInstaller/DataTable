using Azur.Gameplay.World.ScreenUI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.WorldPlayable;

public class PlayableScreenUIComponent : PlayableUnitComponent
{
	private int m_FailIconObjectIdx;

	private float m_FailIconShowDuration;

	private bool m_HasPlayableReset;

	private int m_FailIconRegisteredObjId = -1;

	protected override void OnCreate()
	{
	}

	protected override void OnDispose()
	{
		ResetFailIconInfo();
		UnregisterPlayableObjectCreateCb();
	}

	public override void OnPlayableStop()
	{
		if (m_HasPlayableReset)
		{
			ResetFailIconInfo();
			UnregisterPlayableObjectCreateCb();
		}
	}

	public override void OnPlayableReset()
	{
		m_HasPlayableReset = true;
	}

	public override void OnPlayableNodeInitialized()
	{
		CheckPlayableObjectAndShowFailIcon();
	}

	public void SetPlayableFailIconInfo(int playableObjectId, float duration)
	{
		if (playableObjectId >= 0 && !(duration <= 0f))
		{
			m_FailIconObjectIdx = playableObjectId;
			m_FailIconShowDuration = duration;
		}
	}

	private void ResetFailIconInfo()
	{
		m_HasPlayableReset = false;
		m_FailIconObjectIdx = -1;
		m_FailIconShowDuration = 0f;
	}

	private void CheckPlayableObjectAndShowFailIcon()
	{
		if (!m_HasPlayableReset || m_FailIconShowDuration <= 0f || m_FailIconObjectIdx < 0)
		{
			return;
		}
		if (playableUnit.useNewPlayableFramework)
		{
			if (!playableUnit.TryGetPlayableObject(m_FailIconObjectIdx, out var target) || !(target is PlayableObjectSpawner playableObjectSpawner) || playableObjectSpawner.IsEnemyGroup())
			{
				return;
			}
			WorldUnitInstanceComponent worldUnitInstanceComponent = playableObjectSpawner.sealedUnit?.GetComponent<WorldUnitInstanceComponent>();
			if (worldUnitInstanceComponent != null)
			{
				WorldEntity entity = worldUnitInstanceComponent.entity;
				if (entity != null && entity.IsValid())
				{
					ShowFailIcon(worldUnitInstanceComponent.entityHandle);
					return;
				}
				m_FailIconRegisteredObjId = playableObjectSpawner.id;
				worldUnitInstanceComponent.EventOnInstanceCreated -= OnPlayableObjectBaseEntityCreated;
				worldUnitInstanceComponent.EventOnInstanceCreated += OnPlayableObjectBaseEntityCreated;
			}
			return;
		}
		PlayableObject playableObject = playableUnit.FindPlayableObject(m_FailIconObjectIdx);
		if (playableObject != null)
		{
			WorldEntity entity2 = playableObject.entity;
			if (entity2 != null && entity2.IsValid())
			{
				ShowFailIcon(playableObject.entityHandle);
				return;
			}
			m_FailIconRegisteredObjId = playableObject.id;
			playableObject.OnEntityCreated -= OnPlayableObjectEntityCreated;
			playableObject.OnEntityCreated += OnPlayableObjectEntityCreated;
		}
	}

	private void UnregisterPlayableObjectCreateCb()
	{
		if (m_FailIconRegisteredObjId == -1)
		{
			return;
		}
		if (playableUnit.useNewPlayableFramework)
		{
			if (!playableUnit.TryGetPlayableObject(m_FailIconRegisteredObjId, out var target) || !(target is PlayableObjectSpawner { sealedUnit: var sealedUnit }))
			{
				return;
			}
			AzurUnitInstanceComponentBase azurUnitInstanceComponentBase = sealedUnit?.GetComponent<AzurUnitInstanceComponentBase>();
			if (azurUnitInstanceComponentBase == null)
			{
				return;
			}
			azurUnitInstanceComponentBase.EventOnInstanceCreated -= OnPlayableObjectBaseEntityCreated;
		}
		else
		{
			PlayableObject playableObject = playableUnit.FindPlayableObject(m_FailIconRegisteredObjId);
			if (playableObject == null)
			{
				return;
			}
			playableObject.OnEntityCreated -= OnPlayableObjectEntityCreated;
		}
		m_FailIconRegisteredObjId = -1;
	}

	private void OnPlayableObjectBaseEntityCreated(AzurUnitInstanceComponentBase instanceComponentBase)
	{
		instanceComponentBase.EventOnInstanceCreated -= OnPlayableObjectBaseEntityCreated;
		m_FailIconRegisteredObjId = -1;
		if (instanceComponentBase is WorldUnitInstanceComponent worldUnitInstanceComponent)
		{
			ShowFailIcon(worldUnitInstanceComponent.entityHandle);
		}
	}

	private void OnPlayableObjectEntityCreated(PlayableObject playableObject)
	{
		playableObject.OnEntityCreated -= OnPlayableObjectEntityCreated;
		m_FailIconRegisteredObjId = -1;
		ShowFailIcon(playableObject.entityHandle);
	}

	private void ShowFailIcon(EntityHandle entityHandle)
	{
		if (entityHandle != null && entityHandle.IsValid() && !AzurWorld.ScreenUIMgr.IsEntityHasScreenUI(entityHandle.entity.data.entityId))
		{
			AzurWorld.ScreenUIMgr.CreateScreenUI(entityHandle, ScreenUIDefine.EHideType.Time, m_FailIconShowDuration);
			ResetFailIconInfo();
		}
	}
}
