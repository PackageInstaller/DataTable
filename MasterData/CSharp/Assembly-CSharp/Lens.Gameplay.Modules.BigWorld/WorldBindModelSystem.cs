using Azur.Gameplay.Log;
using Cysharp.Threading.Tasks;
using Gameplay.Utility;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class WorldBindModelSystem : ISystem, IClass, ITransmit, IUpdate
{
	private EntityHandle m_EntityHandle;

	public string className { get; set; } = "WorldBindModelSystem";

	public bool isUpdateFrameAble { get; } = true;

	public bool staticLateUpdateCondition => false;

	public bool staticBeforeUpdateCondition => false;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public async UniTask Initialize(EntityHandle handle)
	{
		m_EntityHandle = handle;
		WorldEntity entity = handle.GetEntity<WorldEntity>();
		if (entity == null)
		{
			MJLog.LogError("WorldBindModelSystem Initialize error");
			return;
		}
		if (entity.worldData.BindModelContainer != null)
		{
			MJLog.LogError("WorldBindModelSystem Initialize error");
			return;
		}
		entity.worldData.BindModelContainer = ClassManager.Get<WorldBindModelContainer>();
		entity.worldData.BindModelContainer.Init(handle);
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		WorldEntity entity = m_EntityHandle.GetEntity<WorldEntity>();
		switch (type)
		{
		case ETransmitType.ChangeModelActiveState:
			entity.worldData.BindModelContainer.SetActive(entity.worldData.controlProperty.show);
			break;
		case ETransmitType.Pause:
			entity.worldData.BindModelContainer.Pause();
			break;
		case ETransmitType.Resume:
			entity.worldData.BindModelContainer.Resume();
			break;
		}
	}

	void IUpdate.OnUpdateDeltaTime(float deltaTime)
	{
		using (new ProfilerScopeName("WorldBindModelSystem::OnUpdate"))
		{
			WorldEntity entity = m_EntityHandle.GetEntity<WorldEntity>();
			if (entity.worldData.BindModelContainer != null)
			{
				entity.worldData.BindModelContainer.Update(deltaTime * entity.data.timeScale);
			}
		}
	}

	public void OnLateUpdate()
	{
	}

	public void OnBeforeUpdate()
	{
	}

	public void OnReset()
	{
		WorldEntity entity = m_EntityHandle.GetEntity<WorldEntity>();
		if (entity.worldData.BindModelContainer != null)
		{
			ClassManager.Free(entity.worldData.BindModelContainer);
			entity.worldData.BindModelContainer = null;
		}
		m_EntityHandle = null;
	}
}
