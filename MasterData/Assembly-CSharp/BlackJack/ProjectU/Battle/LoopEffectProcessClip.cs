using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class LoopEffectProcessClip : ActionProcessClip
{
	private static int ChainId = 107300201;

	protected override void OnStartClip()
	{
		if (!(m_actionProcess is ActionProcessLoopEffect actionProcessLoopEffect))
		{
			End();
			return;
		}
		if (actionProcessLoopEffect.m_srcActor == null)
		{
			Debug.LogError("srcActor is null");
			End();
			return;
		}
		int num = actionProcessLoopEffect.m_srcActor._0024EbC();
		if (actionProcessLoopEffect.m_isAdd)
		{
			if (actionProcessLoopEffect.m_tgtActor == null)
			{
				Debug.LogError("srcActor or tgtActor is null");
				End();
				return;
			}
			int num2 = actionProcessLoopEffect.m_tgtActor._0024EbC();
			BattleSceneActor sceneActor = BattleSceneActorManager.Instance.GetSceneActor<BattleSceneActor>(num);
			SceneActorBase sceneActor2 = BattleSceneActorManager.Instance.GetSceneActor<SceneActorBase>(num2);
			if (sceneActor == null || sceneActor2 == null)
			{
				Debug.LogError("srcActor or tgtActor is null");
				End();
				return;
			}
			ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(actionProcessLoopEffect.m_bufId);
			int num3 = ChainId;
			if (configDataActorBufInfo != null && configDataActorBufInfo.ChainEffect > 0)
			{
				num3 = configDataActorBufInfo.ChainEffect;
			}
			ConfigDataCharacterEffectInfo configDataCharacterEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterEffectInfo(num3);
			if (configDataCharacterEffectInfo == null)
			{
				Debug.LogError($"config {num3} is null");
				End();
				return;
			}
			Vector3 to = ((sceneActor2.BoneBinder == null) ? sceneActor2.transform.position : sceneActor2.BoneBinder._0024fub(configDataCharacterEffectInfo.CharacterSocketType).position);
			BattleLineData battleLineData = new BattleLineData
			{
				m_fromId = sceneActor.ActorId,
				m_from = sceneActor.BoneBinder._0024fub(configDataCharacterEffectInfo.CharacterSocketType).position,
				m_toId = sceneActor2.ActorId,
				m_to = to,
				m_effectId = ChainId
			};
			GameObject resource = Singleton<LoaderManager>.Instance.GetResource<GameObject>(configDataCharacterEffectInfo.ResPath);
			Singleton<BattleSceneEffectManager>.Instance.PlayChainEffect(resource.transform, battleLineData, sceneActor.ActorId, MapType.E_MAIN, null, BufInstanceId(num, actionProcessLoopEffect.m_bufInstanceId));
		}
		else
		{
			Singleton<BattleSceneEffectManager>.Instance.RemoveEffect(BufInstanceId(num, actionProcessLoopEffect.m_bufInstanceId));
		}
		End();
	}

	private int BufInstanceId(int _1, int _1)
	{
		return _1 * 10000 + _1;
	}
}
