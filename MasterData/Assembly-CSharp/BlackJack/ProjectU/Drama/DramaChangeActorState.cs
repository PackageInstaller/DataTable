using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Drama;

public class DramaChangeActorState : DramaBase
{
	public enum ECharType
	{
		Actor,
		Facilitie,
		GroundBuf
	}

	public enum EStateType
	{
		Show,
		Hide,
		Dead
	}

	private int m_characterId;

	private ECharType m_characterType;

	private EStateType m_stateType;

	public Grid2D gridPos;

	private List<SceneActorBase> m_actorList = new List<SceneActorBase>();

	public override bool TryGet(string _1, ref int _1)
	{
		switch (_1)
		{
		case "characterId":
			_1 = m_characterId;
			return true;
		case "characterType":
			_1 = (int)m_characterType;
			return true;
		case "stateType":
			_1 = (int)m_stateType;
			return true;
		default:
			return base.TryGet(_1, ref _1);
		}
	}

	public override void Set(string _1, int _1)
	{
		switch (_1)
		{
		case "characterId":
			m_characterId = _1;
			break;
		case "characterType":
			m_characterType = (ECharType)_1;
			break;
		case "stateType":
			m_stateType = (EStateType)_1;
			break;
		}
		base.Set(_1, _1);
	}

	public override bool ParseData()
	{
		bool result = TryGet("characterType", ref m_characterType);
		TryGet("stateType", ref m_stateType);
		base.ParseData();
		return result;
	}

	protected override void OnStart()
	{
		ActorType actorType = ActorType.Actor;
		switch (m_characterType)
		{
		case ECharType.Actor:
			actorType = ActorType.Actor;
			break;
		case ECharType.Facilitie:
			actorType = ActorType.Facilitie;
			break;
		case ECharType.GroundBuf:
			actorType = ActorType.GroundBuf;
			break;
		}
		BattleSceneActorManager.Instance.GetSceneActors(gridPos, actorType, m_actorList);
		foreach (SceneActorBase actor in m_actorList)
		{
			if (!actor.IsDead && actor.CharacterId == m_characterId)
			{
				switch (m_stateType)
				{
				case EStateType.Show:
					actor.SetActiveSafely(_1: true);
					break;
				case EStateType.Hide:
					actor.SetActiveSafely(_1: false);
					break;
				case EStateType.Dead:
					actor.IsDead = true;
					break;
				}
			}
		}
		HandleEnd();
	}

	private void HandleEnd()
	{
		mbCheckEnd = true;
	}
}
