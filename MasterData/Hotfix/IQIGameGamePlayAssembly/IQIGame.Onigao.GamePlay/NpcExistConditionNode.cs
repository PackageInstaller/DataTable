using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class NpcExistConditionNode : BehaviorTreeNode
{
	private int _targetNpcId;

	private int _targetNpcCid;

	private bool _checkCid;

	public NpcExistConditionNode(int targetNpcId)
	{
		_targetNpcId = targetNpcId;
		_checkCid = false;
		nodeName = "NpcExistCondition";
	}

	public NpcExistConditionNode(int targetNpcCid, bool checkByCid)
	{
		_targetNpcCid = targetNpcCid;
		_checkCid = checkByCid;
		nodeName = "NpcExistCondition";
	}

	public override void Init(BehaviorTreeBlackboard blackboard)
	{
		base.Init(blackboard);
	}

	public override NodeState Execute()
	{
		if (Singleton<HomeLandModule>.Instance == null || Singleton<HomeLandModule>.Instance.homeLandController == null)
		{
			return NodeState.Failure;
		}
		HomeLandNpcCtrl npcCtrl = Singleton<HomeLandModule>.Instance.homeLandController.npcCtrl;
		if (npcCtrl == null)
		{
			return NodeState.Failure;
		}
		if (_checkCid)
		{
			foreach (HomeLandNpcEntity allNpc in npcCtrl.GetAllNpcs())
			{
				if (allNpc.npcData.cid == _targetNpcCid)
				{
					return NodeState.Success;
				}
			}
			return NodeState.Failure;
		}
		if (npcCtrl.GetNpcEntityById(_targetNpcId) != null)
		{
			return NodeState.Success;
		}
		return NodeState.Failure;
	}
}
