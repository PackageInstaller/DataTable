using BlackJack.ConfigData;
using BlackJack.ProjectU.Scene;
using UnityEngine;

namespace BlackJack.ProjectU.Drama;

public class DramaCharacterChangeMaterial : DramaBase
{
	public enum E_STATE
	{
		E_BIG_HIT,
		E_STONE
	}

	private float mfDuration = 1f;

	private E_STATE meType;

	private GameObject mActor;

	private ActorSign mActorSign;

	public void SetActorSign(ActorSign p1)
	{
		mActorSign = p1;
	}

	public override bool TryGet(string p1, ref int p2)
	{
		if (p1 != null && p1 == "changeType")
		{
			p2 = (int)meType;
			return true;
		}
		return base.TryGet(p1, ref p2);
	}

	public override bool TryGet(string p1, ref float p2)
	{
		if (p1 != null && p1 == "duration")
		{
			p2 = mfDuration;
			return true;
		}
		return base.TryGet(p1, ref p2);
	}

	public override void Set(string p1, int p2)
	{
		if (p1 != null && p1 == "changeType")
		{
			meType = (E_STATE)p2;
		}
		base.Set(p1, p2);
	}

	public override void Set(string p1, float p2)
	{
		if (p1 != null && p1 == "duration")
		{
			mfDuration = p2;
		}
		base.Set(p1, p2);
	}

	public override bool ParseData()
	{
		bool result = TryGet("actorRoot", ref mActor);
		base.ParseData();
		return result;
	}

	protected override void OnStart()
	{
		if (mActor != null)
		{
			BattleSceneActor component = mActor.GetComponent<BattleSceneActor>();
			if (component != null && meType == E_STATE.E_BIG_HIT)
			{
				component.SceneActorMaterialHandle.OnHitInfo = mActorSign;
			}
		}
		mbCheckEnd = true;
		base.OnStart();
	}
}
