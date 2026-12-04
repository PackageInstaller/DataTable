using CSnap.Core;
using Entitas;
using GamePlay;

namespace CustomGamePlay;

public class LaserManagerSystem : ExecuteSystemBase<Game>, IInitializeSystem, ISystem
{
	public LaserManagerSystem(IMatcher matcher)
		: base((IMatcher)Matcher.AllOf(ComponentIndex<Game, LaserDataComponent>.value))
	{
	}

	public LaserManagerSystem()
		: base((IMatcher)null)
	{
		m_Matcher = Matcher.AllOf(ComponentIndex<Game, LaserDataComponent>.value);
	}

	public void Initialize()
	{
		LaserBehaviorLibrary.InitLaserBehaviorLibrary();
		if (GetWorld().IsRunningDedicatedServer())
		{
			m_Matcher = Matcher.AllOf(ComponentIndex<Game, LaserDataComponent>.value, ComponentIndex<Game, LaserReplicatedMarkComponent>.value);
		}
		else if (GetWorld().IsRunningDedicatedServer())
		{
			m_Matcher = Matcher.AllOf(ComponentIndex<Game, LaserDataComponent>.value, ComponentIndex<Game, LaserClientOnlyMarkComponent>.value);
		}
	}

	public override void Execute()
	{
		Entity[] entities = m_Context.GetEntities(m_Matcher);
		World world = GetWorld();
		for (int num = entities.Length - 1; num >= 0; num--)
		{
			Entity entity = entities[num];
			LaserDataComponent component = entity.GetComponent<LaserDataComponent, Game>();
			LaserNetDataComponent component2 = entity.GetComponent<LaserNetDataComponent, Game>();
			HandleSingleLaser(entity, component);
			HandleNetData(entity, component2, component);
			if (component.bIsNeedRemove)
			{
				world.DestroyEntity(entity);
			}
		}
	}

	private void HandleSingleLaser(Entity entity, LaserDataComponent laserData)
	{
		laserData.ExistTime += GetWorld().CurrentFrameCommandFrameInterval;
		if (laserData.LifeTimeType == 1 && laserData.LifeTime <= laserData.ExistTime)
		{
			laserData.bIsNeedRemove = true;
		}
		if (laserData.LaserCheckList != null)
		{
			for (int i = 0; i < laserData.LaserCheckList.Count; i++)
			{
				laserData.LaserCheckList[i].DoCheck();
			}
		}
		if (!((float)laserData.AlreadyTicked * GetWorld().ConstantCommandFrameInterval <= laserData.ExistTime))
		{
			return;
		}
		laserData.AlreadyTicked++;
		if (laserData.LaserTickList != null)
		{
			for (int j = 0; j < laserData.LaserTickList.Count; j++)
			{
				laserData.LaserTickList[j].DoTick();
			}
		}
	}

	private void HandleNetData(Entity entity, LaserNetDataComponent netDataComp, LaserDataComponent laserDataComp)
	{
		if (GetWorld().IsRunningDedicatedServer())
		{
			netDataComp.LaserId = laserDataComp.LaserId;
			netDataComp.StartPosition = laserDataComp.StartPosition;
			netDataComp.EndPosition = laserDataComp.EndPosition;
			netDataComp.Width = laserDataComp.Width;
		}
	}
}
