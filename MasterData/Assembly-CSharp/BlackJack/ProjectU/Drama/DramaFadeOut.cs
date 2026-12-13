using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Drama;

public class DramaFadeOut : DramaBase
{
	private float m_fadeOutTime;

	private int m_actorId;

	private float m_duration;

	public override bool TryGet(string _1, ref int _1)
	{
		if (_1 != null && _1 == "actorId")
		{
			_1 = m_actorId;
			return true;
		}
		return base.TryGet(_1, ref _1);
	}

	public override bool TryGet(string _1, ref float _1)
	{
		if (_1 != null && _1 == "fadeOutTime")
		{
			_1 = m_fadeOutTime;
			return true;
		}
		return base.TryGet(_1, ref _1);
	}

	public override void Set(string _1, int _1)
	{
		if (_1 != null && _1 == "actorId")
		{
			m_actorId = _1;
		}
		base.Set(_1, _1);
	}

	public override void Set(string _1, float _1)
	{
		if (_1 != null && _1 == "fadeOutTime")
		{
			m_fadeOutTime = _1;
		}
		base.Set(_1, _1);
	}

	public override bool ParseData()
	{
		return base.ParseData();
	}

	protected override void OnStart()
	{
		base.OnStart();
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(m_actorId);
		m_duration = m_fadeOutTime;
		if (sceneActor != null)
		{
			sceneActor.SceneActorMaterialHandle.Transparent = ((m_duration <= 0.02f) ? SceneActorMaterialHandle.TransparentStruct.ImmediatelyHide : SceneActorMaterialHandle.TransparentStruct.GraduallyHide);
			return;
		}
		mbCheckEnd = true;
		Debug.LogErrorFormat("{0} Actor Not Exist!", m_actorId);
	}

	protected override void OnTick(float _1)
	{
		if (!mbCheckEnd)
		{
			m_duration -= _1;
			if (m_duration <= 0f)
			{
				mbCheckEnd = true;
			}
		}
	}
}
