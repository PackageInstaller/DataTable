using System.Collections;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class PvpBattleAgainState : MapBaseState
{
	public PvpBattleAgainState()
	{
		m_state = WorldMapOrEnterBattleState.PvpBattleAgain;
	}

	public override void OnEnter()
	{
		m_corutineHelper.StartCorutine(CoroutineEntry);
		base.OnEnter();
	}

	protected virtual IEnumerator CoroutineEntry()
	{
		Debug.Log("[CommonUITask]PvpBattleAgainState isStateLoading = true");
		Singleton<BattleManager>.DestroyInstance();
		AudioPlayUtility.ClearMusicStack();
		yield return null;
		Debug.Log("[PvpBattleAgainState]start waiting unloading res");
		yield return ResourceManager.Instance.UnloadUnusedAssetDirectWithoutBundle();
		float timestarttowait = Time.realtimeSinceStartup;
		while (ResourceManager.Instance.WaitingUnloading())
		{
			if (Time.realtimeSinceStartup - timestarttowait > 5f)
			{
				Debug.LogError("[PvpBattleAgainState]WaitUnLoading expired");
				ResourceManager.Instance.LogUnLoadingState();
				break;
			}
			yield return null;
		}
		yield return null;
		Debug.Log("[CommonUITask]PvpBattleAgainState isStateLoading = false");
		CoroutineEnd();
	}

	protected virtual void CoroutineEnd()
	{
		Singleton<BattleManager>.Instance.StartBattleByGameSession();
	}
}
