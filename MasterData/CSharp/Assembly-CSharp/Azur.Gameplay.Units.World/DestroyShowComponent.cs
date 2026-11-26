using Gameplay.World.Units.World.DestroyShow;
using Lens.Framework;

namespace Azur.Gameplay.Units.World;

public class DestroyShowComponent : AzurUnitComponent, IUnitComponentWorldUpdate, IUnitBaseUpdate<IUnitComponentWorldUpdate>, IWorldUnitUpdateOwner
{
	private IWorldDestroyShowExecute m_CurrentExecute;

	private int m_Uid;

	private WorldUnit m_WorldUnit;

	private int GetUID => m_Uid++;

	bool IUnitComponentWorldUpdate.FollowOwnerUpdateLod => true;

	bool IUnitBaseUpdate<IUnitComponentWorldUpdate>.IsDirty => m_CurrentExecute != null;

	protected override void OnCreate()
	{
		m_WorldUnit = m_Target as WorldUnit;
	}

	protected override void OnDispose()
	{
		m_CurrentExecute?.Stop();
		m_CurrentExecute = null;
		m_Uid = 0;
		m_WorldUnit = null;
	}

	private bool GetExecute(DestroyShowExecuteType type, out IWorldDestroyShowExecute execute)
	{
		execute = null;
		if (type == DestroyShowExecuteType.Treasure)
		{
			execute = new TreasureExecute();
			return true;
		}
		return false;
	}

	public void OnDelayDestroyUpdate(float deltaTime)
	{
		m_CurrentExecute?.Update(deltaTime);
	}

	protected override void OnWorldUpdate(float deltaTime)
	{
		m_CurrentExecute?.Update(deltaTime);
	}

	private void ExecuteEnd(int uid, bool isForce)
	{
		m_CurrentExecute = null;
	}

	public void Play(DestroyShowExecuteType type)
	{
		if (m_CurrentExecute != null)
		{
			m_CurrentExecute.Stop();
			m_CurrentExecute = null;
		}
		if (GetExecute(type, out m_CurrentExecute))
		{
			TreasureExecuteData treasureExecuteData = ClassManager.Get<TreasureExecuteData>();
			treasureExecuteData.worldUnit = m_WorldUnit;
			treasureExecuteData.finishCallback = ExecuteEnd;
			treasureExecuteData.uid = GetUID;
			m_CurrentExecute.Play(treasureExecuteData);
			ClassManager.Free(treasureExecuteData);
		}
	}

	UnitUpdateBucketConfig IUnitBaseUpdate<IUnitComponentWorldUpdate>.GetUpdateBucketConfig()
	{
		return UnitUpdateBucketConfig.CreateEveryFrame(shouldCheckDirty: true, accumulateDeltaTimeWhenLodSkipped: true);
	}

	void IUnitBaseUpdate<IUnitComponentWorldUpdate>.Update(in UpdateContext context)
	{
		OnWorldUpdate(context.deltaTime);
	}
}
