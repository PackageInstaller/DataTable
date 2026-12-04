using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

namespace IQIGame.Onigao.GamePlay;

public class DummyHideBehaviour : PlayableBehaviour
{
	public int dummy;

	public bool onlyChild = true;

	private Transform dummyTrans;

	private List<GameObject> hideGo = new List<GameObject>();

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (playable.GetDuration() - playable.GetTime() < 0.009999999776482582)
		{
			Stop();
		}
		else
		{
			if (dummy == 0 || !(dummyTrans == null) || !(playerData is EntityDriver rDriver))
			{
				return;
			}
			BattleViewBindPointComponent component = BattleClientUtil.GetUnitViewByEntityDriver(rDriver).GetComponent<BattleViewBindPointComponent>(ETComponentType.BattleViewBindPointComponent);
			dummyTrans = component.GetBindPoint(dummy);
			hideGo.Clear();
			if (!dummyTrans)
			{
				return;
			}
			if (onlyChild)
			{
				foreach (Transform dummyTran in dummyTrans)
				{
					GameObject gameObject = dummyTran.gameObject;
					if (gameObject.activeInHierarchy)
					{
						hideGo.Add(gameObject);
						gameObject.SetActive(value: false);
					}
				}
				return;
			}
			GameObject gameObject2 = dummyTrans.gameObject;
			hideGo.Add(gameObject2);
			gameObject2.SetActive(value: false);
		}
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		Stop();
	}

	private void Stop()
	{
		if (!dummyTrans)
		{
			return;
		}
		for (int i = 0; i < hideGo.Count; i++)
		{
			if ((bool)hideGo.get_Item(i))
			{
				hideGo.get_Item(i).SetActive(value: true);
			}
		}
		hideGo.Clear();
		dummyTrans = null;
	}
}
