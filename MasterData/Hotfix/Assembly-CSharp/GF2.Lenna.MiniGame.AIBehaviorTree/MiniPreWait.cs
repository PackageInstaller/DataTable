using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using CommonFrameWork;
using FireLineOut.Logic;
using UnityEngine;

namespace GF2.Lenna.MiniGame.AIBehaviorTree;

[TaskCategory("MiniShootOnly")]
public class MiniPreWait : MiniAction
{
	private float waitDuration;

	private float startTime;

	private MonsterBaseNew monsterBase;

	public SharedGameObject effectPreObj;

	public string effectPrePath;

	public override void OnStart()
	{
		base.OnStart();
		monsterBase = transform.GetComponent<MonsterBaseNew>();
		List<int> list = monsterBase.MIMGBIGBMCI();
		PJICBOBHMCJ dataById = LKPKEOCIFAI.KFJCNBPKANN.GetDataById(list.get_Item(0));
		waitDuration = (float)dataById.IFHKFLDFIFH;
		startTime = 0f;
		effectPreObj = GetSharedValue<SharedGameObject>("BehaviorTreeEffect");
	}

	public override TaskStatus OnUpdate()
	{
		startTime += Time.deltaTime;
		monsterBase.rigidbody.velocity = UnityEngine.Vector2.zero;
		if (startTime < waitDuration)
		{
			return TaskStatus.Running;
		}
		if (effectPreObj != null && effectPreObj.Value != null)
		{
			Singleton<LLDABKLNGOM>.Instance.PPBOFMPEBEC().HKFGPOFGBAB(effectPrePath, effectPreObj.Value.transform);
		}
		return TaskStatus.Success;
	}

	public override void OnBehaviorRestart()
	{
		base.OnBehaviorRestart();
		startTime = 0f;
	}

	public override void OnReset()
	{
		base.OnReset();
		startTime = 0f;
	}
}
