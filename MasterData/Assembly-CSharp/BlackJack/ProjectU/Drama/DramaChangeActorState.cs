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

	public override bool TryGet(string p1, ref int p2)
	{
		switch (p1)
		{
		case "characterId":
			p2 = m_characterId;
			return true;
		case "characterType":
			p2 = (int)m_characterType;
			return true;
		case "stateType":
			p2 = (int)m_stateType;
			return true;
		default:
			return base.TryGet(p1, ref p2);
		}
	}

	public override void Set(string p1, int p2)
	{
		switch (p1)
		{
		case "characterId":
			m_characterId = p2;
			break;
		case "characterType":
			m_characterType = (ECharType)p2;
			break;
		case "stateType":
			m_stateType = (EStateType)p2;
			break;
		}
		base.Set(p1, p2);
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
		ActorType p = ActorType.Actor;
		switch (m_characterType)
		{
		case ECharType.Actor:
			p = ActorType.Actor;
			break;
		case ECharType.Facilitie:
			p = ActorType.Facilitie;
			break;
		case ECharType.GroundBuf:
			p = ActorType.GroundBuf;
			break;
		}
		BattleSceneActorManager.Instance.GetSceneActors(gridPos, p, m_actorList);
		foreach (SceneActorBase actor in m_actorList)
		{
			if (!actor.IsDead && actor.CharacterId == m_characterId)
			{
				switch (m_stateType)
				{
				case EStateType.Show:
					actor.SetActiveSafely(p2: true);
					break;
				case EStateType.Hide:
					actor.SetActiveSafely(p2: false);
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
