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

	public void SetActorSign(ActorSign _1)
	{
		mActorSign = _1;
	}

	public override bool TryGet(string _1, ref int _1)
	{
		if (_1 != null && _1 == "changeType")
		{
			_1 = (int)meType;
			return true;
		}
		return base.TryGet(_1, ref _1);
	}

	public override bool TryGet(string _1, ref float _1)
	{
		if (_1 != null && _1 == "duration")
		{
			_1 = mfDuration;
			return true;
		}
		return base.TryGet(_1, ref _1);
	}

	public override void Set(string _1, int _1)
	{
		if (_1 != null && _1 == "changeType")
		{
			meType = (E_STATE)_1;
		}
		base.Set(_1, _1);
	}

	public override void Set(string _1, float _1)
	{
		if (_1 != null && _1 == "duration")
		{
			mfDuration = _1;
		}
		base.Set(_1, _1);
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
