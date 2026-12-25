using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class SoulAbyssNewHardSceneController : UIControllerBase
{
	private int m_charId;

	private NormalSceneActor m_actor;

	[AutoBind("./MainCamera", AutoBindAttribute.InitState.NotInit, false)]
	private BattleSceneOverlay m_sceneOverlay;

	[AutoBind("./Chatacter", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_characterRoot;

	public void SetActor(AbyssChallengeRoundInfo p1, int p2)
	{
		ConfigDataAbysslChallengeHalfPartInfo configDataAbysslChallengeHalfPartInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeHalfPartInfo(p2);
		ConfigDataAbysslChallengeBattleSceneInfo configDataAbysslChallengeBattleSceneInfo = null;
		if (configDataAbysslChallengeHalfPartInfo.IsFirstHalf)
		{
			ConfigDataAbysslChallengeBattlePoolInfo configDataAbysslChallengeBattlePoolInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeBattlePoolInfo(p1.FirstBattlePoolId);
			configDataAbysslChallengeBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeBattleSceneInfo(configDataAbysslChallengeBattlePoolInfo.BattleSceneId);
		}
		else
		{
			configDataAbysslChallengeBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeBattleSceneInfo(p1.SecondBattleSceneId);
		}
		if (configDataAbysslChallengeBattleSceneInfo != null && (!(m_actor != null) || m_charId != configDataAbysslChallengeBattleSceneInfo.CharId))
		{
			if (m_actor != null)
			{
				ClearSceneActor();
			}
			m_charId = configDataAbysslChallengeBattleSceneInfo.CharId;
			Transform transform = m_characterRoot.transform.Find(configDataAbysslChallengeBattleSceneInfo.MonsterPos);
			m_actor = AddActor(m_charId, 0, 0, (transform != null) ? transform : m_characterRoot.transform.GetChild(0));
		}
	}

	public void ClearSceneActor()
	{
		m_actor.UnInitialize();
		SceneActorUtility.DespawnTransform(m_actor.transform);
		m_actor = null;
		m_charId = 0;
	}

	private NormalSceneActor AddActor(int p1, int p2, int p3, Transform p4)
	{
		NormalSceneActor normalSceneActor = SceneActorUtility.CreateNormalSceneActor(p1, p3, p2, p4);
		normalSceneActor.transform.localPosition = Vector3.zero;
		normalSceneActor.transform.localRotation = Quaternion.Euler(Vector3.zero);
		return normalSceneActor;
	}

	public void UpdateSceneOverlay()
	{
		if ((bool)m_sceneOverlay)
		{
			m_sceneOverlay.UpdateSceneGlobalParam();
		}
	}
}
