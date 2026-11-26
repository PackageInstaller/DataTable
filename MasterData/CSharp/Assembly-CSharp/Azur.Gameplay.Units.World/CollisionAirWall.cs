using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Units.World;

public class CollisionAirWall : WorldUnit
{
	public override string ClassName => "CollisionAirWall";

	public WorldInstance worldInstance
	{
		get
		{
			if (m_SceneComponent.GetInstance<WorldInstance>(out var instance))
			{
				return instance;
			}
			return null;
		}
	}

	protected override void OnCreate(VarList varlist)
	{
		base.OnCreate(varlist);
		AddComponent<AirWallRepatriateComponent>();
	}

	protected override void OnWorldInstanceCreated(IWorldInstance worldInstance)
	{
		WorldInstance worldInstance2 = worldInstance as WorldInstance;
		if (worldInstance2 != null)
		{
			m_SceneComponent.Init(ESceneViewType.WorldInstance, worldInstance2.worldInstanceId);
			AzurWorld.Instance.SetWorldInstanceAttachToNode(worldInstance2, "[Node-AirWall]");
			worldInstance2.gameObject.layer = 10;
		}
		if (AppConfigManager.IsMobilePlatform)
		{
			AddComponent<AirWallRendererComponent>().Init();
		}
		EventAdapter<EWorldObjectEvent>.instance.Dispatch(EWorldObjectEvent.WorldUnitGameObjectChange, VarList.Get() < id < WorldMapId < value: true);
		RefreshLogicActive();
		RefreshViewActive();
	}
}
