using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class ProcedureReset : ProcedureBase
{
	public override void OnEnter()
	{
		LogGame.LogWarning("ProcedureReset OnEnter");
		Singleton<NetManager>.Instance.DestoryAllSession();
		MsgAsyncAwaiterAll.ClearAllMsgAwait();
		Singleton<NetTipController>.Instance.Clear();
		Singleton<NetLockModule>.Instance.ClearAll();
		Singleton<CreateRoleModule>.Instance.Clear();
		Singleton<GetFirstHeroModule>.Instance.Shutdown();
		NoticeModule.ClearAll();
		ManagerCenter.UI.CloseAllWindow();
		GameDataCenter.Clear();
		Singleton<RedDotManager>.Instance.CleanAll();
		Singleton<UIEffectManager>.Instance.HideAll();
		Singleton<IndividualSceneEffectManager>.Instance.HideAll();
		ManagerCenter.Timeline.HideAll();
		ManagerCenter.Entity.HideAll();
		FrameworkEntry.Instance.GlobalTimeScale = 1f;
		GC.Collect();
		Resources.UnloadUnusedAssets();
		ChangeState<ProcedureLogin>();
	}

	public override void OnLeave()
	{
	}

	public override void OnUpdate(float deltaTime, float unscaledDeltaTime)
	{
	}
}
