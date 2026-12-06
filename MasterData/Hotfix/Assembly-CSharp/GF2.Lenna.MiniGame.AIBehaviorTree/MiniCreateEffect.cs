using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using CommonFrameWork;
using FireLineOut.Logic;
using UnityEngine;

namespace GF2.Lenna.MiniGame.AIBehaviorTree;

[TaskCategory("MiniShootOnly")]
public class MiniCreateEffect : MiniAction
{
	private MonsterBaseNew monsterBase;

	public SharedGameObject effectObj;

	public string effectPath;

	private Transform effect;

	public override void OnStart()
	{
		base.OnStart();
		monsterBase = transform.GetComponent<MonsterBaseNew>();
		List<int> list = monsterBase.MIMGBIGBMCI();
		LKPKEOCIFAI.KFJCNBPKANN.GetDataById(list.get_Item(0));
		effect = Singleton<LLDABKLNGOM>.Instance.PPBOFMPEBEC().GNKNFDENNNK(effectPath).OEHBJHOIKDN;
		effect.transform.SetParent(monsterBase.transform);
		effect.localPosition = Vector3.zero;
		effectObj.Value = effect.gameObject;
		EffectFade component = effect.GetComponent<EffectFade>();
		component.FFCMNMGOOHN(OMMJIBKJKGE.MAJOPFONAAI);
		component.LPGHBBNLIFA();
		component.IHNPDDCHHHN();
		Owner.SetVariableValue("BehaviorTreeEffect", effect.gameObject);
	}
}
