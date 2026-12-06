using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using CommonFrameWork;

namespace GF2.Lenna.MiniGame.AIBehaviorTree;

[TaskCategory("MiniShootOnly")]
public class GetPlayerAction : MiniAction
{
	public SharedGameObject playerObj;

	public SharedTransform playerTrans;

	public SharedVector3 playerPo;

	public SharedVector3 monsterPos;

	public override void OnStart()
	{
		base.OnStart();
		OCGAJBLMNAC oCGAJBLMNAC = Singleton<LLDABKLNGOM>.Instance.CLEIDEGHNLA();
		if (oCGAJBLMNAC != null)
		{
			playerObj.Value = oCGAJBLMNAC.NPOBPNMFFBB.gameObject;
			playerTrans.Value = playerObj.Value.transform;
			playerPo.Value = playerObj.Value.transform.position;
		}
		monsterPos.Value = transform.GetComponent<MonsterCommonBase>().transform.position;
	}

	public override TaskStatus OnUpdate()
	{
		/*Error: Invalid branch target*/;
	}
}
