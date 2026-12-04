#define LOG_PUBLISH
using CSnap.Core;
using CSnap.Math;
using CSnap.UIFramework;
using CustomGamePlay;
using cfg.common;

namespace CSnap.Client;

public class MatchPhaseTimePanelController : APanelController
{
	private MonoMatchPhaseTimePanelController monoData;

	private World mWorld;

	private PVEGameFaceDataComponent mPveGamefaceDataCom;

	private ModeSceneConfig mModeXls;

	protected override void OnOpen()
	{
		base.OnOpen();
		mWorld = MonoSingleton<UIViewManager>.Instance.GetWorld();
		mPveGamefaceDataCom = mWorld.GetSingletonComponent<PVEGameFaceDataComponent>(createNew: false);
		mModeXls = mWorld.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbModeSceneConfig.Get(LevelUtils.GetModeId(mWorld));
		UpdateShow();
		AddUpdate();
	}

	protected override void OnClose()
	{
		RemoveUpdate();
		mModeXls = null;
		mPveGamefaceDataCom = null;
		mWorld = null;
		base.OnClose();
	}

	private void CloseSelf()
	{
		MonoSingleton<UIViewManager>.Instance.CloseScreen("MatchPhaseTimePanelController");
	}

	private void UpdateShow()
	{
		if (mWorld != null && mPveGamefaceDataCom != null && mModeXls != null)
		{
			bool flag = false;
			if (LevelUtils.CheckLevelState(mWorld, LevelState.POI_NormalWaitSwitch))
			{
				flag = UpdateShow_NormalWaitSwitch();
			}
			else if (LevelUtils.CheckLevelState(mWorld, LevelState.POI_BossWaitVote))
			{
				flag = UpdateShow_BossWaitVote();
			}
			else if (LevelUtils.CheckLevelState(mWorld, LevelState.POI_BossVoteEnd))
			{
				flag = UpdateShow_NormalWaitSwitch();
			}
			if (!flag)
			{
				CloseSelf();
			}
		}
	}

	private bool UpdateShow_NormalWaitSwitch()
	{
		if (!mModeXls.PoiWaitTimeDesc.HasValue)
		{
			Log.Error("[LevelState]MatchPhaseTimePanelController UpdateShow_NormalWaitSwitch Error!!! ModeXls.PoiWaitTimeDesc is Null!!!");
			return false;
		}
		if (!LocalizationManager.Instance.TryGetLanguage((ulong)mModeXls.PoiWaitTimeDesc.Value, out var value))
		{
			Log.Error($"[LevelState]MatchPhaseTimePanelController UpdateShow_NormalWaitSwitch Error!!! Not Find Language mModeXls.PoiWaitTimeDesc : {mModeXls.PoiWaitTimeDesc}");
			return false;
		}
		float num = (float)(mWorld.CommandFrame - mPveGamefaceDataCom.LevelStageEnterFrame) * mWorld.ConstantCommandFrameInterval;
		float num2 = mPveGamefaceDataCom.LevelStageTotalTime + mPveGamefaceDataCom.LevelStageTotalTimeExtend;
		float num3 = num2 - num;
		if (num3 < 0f)
		{
			return false;
		}
		monoData.txtTime.SetText(value, (int)num3);
		monoData.sliderPOICD.Value = num3 / num2;
		return true;
	}

	private bool UpdateShow_BossWaitVote()
	{
		if (!mModeXls.BossVoteTimeDesc.HasValue)
		{
			Log.Publish("[LevelState]MatchPhaseTimePanelController UpdateShow_BossWaitVote Error!!!  ModeXls.BossVoteTimeDesc is Null!!!");
			return false;
		}
		if (!LocalizationManager.Instance.TryGetLanguage((ulong)mModeXls.BossVoteTimeDesc.Value, out var value))
		{
			Log.Error($"[LevelState]MatchPhaseTimePanelController UpdateShow_BossWaitVote Error!!! Not Find Language mModeXls.BossVoteTimeDesc : {mModeXls.BossVoteTimeDesc}");
			return false;
		}
		MatchPhaseBaseComponent singletonComponent = mWorld.GetSingletonComponent<MatchPhaseBaseComponent>(createNew: false);
		if (singletonComponent == null)
		{
			Log.Error("[LevelState]MatchPhaseTimePanelController UpdateShow_BossWaitVote Error!!! MatchPhaseBaseComponent is Null!!!");
			return false;
		}
		float num = (float)singletonComponent.LeaveMatchPhaseFrame * mWorld.ConstantCommandFrameInterval - mWorld.CommandFrameTime;
		if (num < 0f)
		{
			return false;
		}
		float num2 = (float)(singletonComponent.LeaveMatchPhaseFrame - singletonComponent.EnterMatchPhaseFrame) * mWorld.ConstantCommandFrameInterval;
		monoData.txtTime.SetText(value, math.ceil(num));
		monoData.sliderPOICD.Value = num / num2;
		return true;
	}

	private bool UpdateShow_BossVoteEnd()
	{
		if (!mModeXls.BossWaitTimeDesc.HasValue)
		{
			Log.Publish("[LevelState]MatchPhaseTimePanelController UpdateShow_BossVoteEnd Error!!!  ModeXls.BossWaitTimeDesc is Null!!!");
			return false;
		}
		if (!LocalizationManager.Instance.TryGetLanguage((ulong)mModeXls.BossWaitTimeDesc.Value, out var value))
		{
			Log.Error($"[LevelState]MatchPhaseTimePanelController UpdateShow_BossVoteEnd Error!!! Not Find Language mModeXls.BossWaitTimeDesc : {mModeXls.BossWaitTimeDesc}");
			return false;
		}
		MatchPhaseBaseComponent singletonComponent = mWorld.GetSingletonComponent<MatchPhaseBaseComponent>(createNew: false);
		if (singletonComponent == null)
		{
			Log.Error("[LevelState]MatchPhaseTimePanelController UpdateShow_BossVoteEnd Error!!! MatchPhaseBaseComponent is Null!!!");
			return false;
		}
		float num = (float)singletonComponent.LeaveMatchPhaseFrame * mWorld.ConstantCommandFrameInterval - mWorld.CommandFrameTime;
		if (num < 0f)
		{
			return false;
		}
		float num2 = (float)(singletonComponent.LeaveMatchPhaseFrame - singletonComponent.EnterMatchPhaseFrame) * mWorld.ConstantCommandFrameInterval;
		monoData.txtTime.SetText(value, math.ceil(num));
		monoData.sliderPOICD.Value = num / num2;
		return true;
	}

	protected override void OnUpdate()
	{
		UpdateShow();
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoMatchPhaseTimePanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
