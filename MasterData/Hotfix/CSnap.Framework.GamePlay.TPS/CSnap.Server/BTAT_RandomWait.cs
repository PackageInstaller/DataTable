using CSnap.Core;
using NodeCanvas.Framework;
using ParadoxNotion;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Server;

[Name("随机等待", 0)]
[Category("行为树/实用节点")]
public class BTAT_RandomWait : BT_ActionTask
{
	[Name("最小随机时间", 0)]
	public BBParameter<float> minWaitTime = 0f;

	[Name("最大随机时间", 0)]
	public BBParameter<float> maxWaitTime = 1f;

	public CompactStatus finishStatus = CompactStatus.Success;

	private float _actualWaitTime;

	protected override string info => $"[AI][Monster]行为树 Wait {_actualWaitTime} sec.";

	protected override void OnExecute()
	{
		base.OnExecute();
		_actualWaitTime = Random.Range(minWaitTime.value, maxWaitTime.value);
	}

	protected override void OnUpdate()
	{
		if (elapsedTime >= _actualWaitTime)
		{
			EndAction(finishStatus == CompactStatus.Success);
		}
	}
}
