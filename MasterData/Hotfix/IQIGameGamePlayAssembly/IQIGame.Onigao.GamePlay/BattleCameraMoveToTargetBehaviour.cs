using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Pool;

namespace IQIGame.Onigao.GamePlay;

public class BattleCameraMoveToTargetBehaviour : PlayableBehaviour
{
	public int effectiveIndex;

	private double startTime = -1.0;

	private bool _startLoading;

	public static ScriptPlayable<BattleCameraMoveToTargetBehaviour> Create(PlayableGraph graph, GameObject gameObject)
	{
		if (gameObject == null)
		{
			return ScriptPlayable<BattleCameraMoveToTargetBehaviour>.Null;
		}
		return ScriptPlayable<BattleCameraMoveToTargetBehaviour>.Create(graph);
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (startTime < 0.0)
		{
			return;
		}
		if (playable.GetDuration() - playable.GetTime() < 0.009999999776482582)
		{
			EndMove();
		}
		if (!(playerData is EntityDriver selfEntity))
		{
			return;
		}
		List<UnitView> list = CollectionPool<List<UnitView>, UnitView>.Get();
		GetTargets(selfEntity, list);
		if (list.Count > 0)
		{
			Vector3 zero = Vector3.zero;
			for (int i = 0; i < list.Count; i++)
			{
				Transform transform = list.get_Item(i).GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent).transform;
				if ((bool)transform)
				{
					zero += transform.position;
				}
			}
			zero /= (float)list.Count;
			Singleton<BattleManager>.Instance.ctrl.cameraCtrl.SetCameraTargetMainPos(zero, -1f);
		}
		CollectionPool<List<UnitView>, UnitView>.Release(list);
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		base.OnBehaviourPlay(playable, info);
		startTime = playable.GetTime();
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		base.OnBehaviourPause(playable, info);
		EndMove();
	}

	private void EndMove()
	{
		if (Singleton<BattleManager>.Instance.ctrl != null)
		{
			Singleton<BattleManager>.Instance.ctrl.cameraCtrl.ResetTargetMain();
		}
	}

	private void GetTargets(EntityDriver selfEntity, List<UnitView> list)
	{
		if (!(selfEntity != null))
		{
			return;
		}
		List<int> curTarget = BattleClientUtil.GetUnitViewByEntityDriver(selfEntity).GetComponent<BattleTimelineComponent>(ETComponentType.BattleTimelineComponent).GetCurTarget(effectiveIndex);
		if (curTarget != null && curTarget.Count > 0)
		{
			for (int i = 0; i < curTarget.Count; i++)
			{
				UnitView unit = Singleton<BattleManager>.Instance.ctrl.data.GetUnit(curTarget.get_Item(i));
				list.Add(unit);
			}
		}
	}
}
