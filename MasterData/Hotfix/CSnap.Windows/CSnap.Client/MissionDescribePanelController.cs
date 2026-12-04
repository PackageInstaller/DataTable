#define LOG_PUBLISH
using CSnap.Core;
using CustomGamePlay;
using Entitas;
using Main.Client;
using UnityEngine;

namespace CSnap.Client;

public class MissionDescribePanelController : BattleBasePanelController
{
	private MonoMissionDescribePanelController monoData;

	private GameObject mMissionItemObj;

	private MissionDescribe_SingleMissionController mSingleMissionCtrl;

	private uint mMissionIndex;

	private float mLastTime = -1f;

	private HudState _hudState = HudState.GameResultHideUI;

	protected override void OnOpen()
	{
		base.OnOpen();
		if (3 != Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState())
		{
			GetMissionData();
			Signals.Get<FirstLevelMissionDataChangeSignal>().AddListener(OnFirstLevelMissionDataChange);
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
			mLastTime = -1f;
		}
	}

	protected override void OnClose()
	{
		Signals.Get<FirstLevelMissionDataChangeSignal>().RemoveListener(OnFirstLevelMissionDataChange);
		if (mSingleMissionCtrl != null)
		{
			CommonObjectPool.Instance().RecycleToPool(ref mSingleMissionCtrl);
			mSingleMissionCtrl = null;
		}
		monoData?.listMission?.RemoveAll();
		mMissionItemObj = null;
		mMissionIndex = 0u;
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
		base.OnClose();
	}

	private void GetMissionData()
	{
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		Entity entity = PawnUtil.LocalRoleEntity(world);
		if (entity != null)
		{
			LevelMissionComponent singletonComponent = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld().GetSingletonComponent<LevelMissionComponent>();
			LevelMissionData levelMissionData = singletonComponent.PopQueuedLevelMissionData(world, entity);
			LevelMissionData levelMissionData2 = singletonComponent.PopQueuedInsertLevelMissionData(world, entity);
			if (levelMissionData == null && levelMissionData2 == null)
			{
				Log.Publish("[LevelMission]MissionDescribePanelController GetMissionData null, Close MissionDescribePanel!!!");
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.CloseScreen("MissionDescribePanelController");
			}
			else
			{
				bool isFirstOpen = singletonComponent.IsFirstOpen;
				singletonComponent.IsFirstOpen = false;
				OnFirstLevelMissionDataChange(levelMissionData, levelMissionData2, isFirstOpen);
			}
		}
	}

	private bool CheckInUpdateCD()
	{
		float commandFrameTime = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld().CommandFrameTime;
		if (mLastTime < 0f)
		{
			mLastTime = commandFrameTime;
			return false;
		}
		if (commandFrameTime - mLastTime > 0.5f)
		{
			mLastTime = commandFrameTime;
			return false;
		}
		return true;
	}

	protected override void OnBattleUpdate()
	{
		if (CheckInUpdateCD())
		{
			return;
		}
		base.OnBattleUpdate();
		if (mSingleMissionCtrl != null)
		{
			World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
			if (world != null)
			{
				mSingleMissionCtrl.OnUpdate(world);
			}
		}
	}

	private void OnFirstLevelMissionDataChange(LevelMissionData _levelMissionData_normal, LevelMissionData _levelMissionData_insert, bool _isMissionChange)
	{
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		LevelMissionData levelMissionData = CalcUseLeveLMission(_levelMissionData_normal, _levelMissionData_insert);
		if (mSingleMissionCtrl == null)
		{
			mMissionItemObj = monoData.listMission.AddListItem();
			mSingleMissionCtrl = new MissionDescribe_SingleMissionController();
			mSingleMissionCtrl.InitMono(mMissionItemObj.transform);
		}
		mSingleMissionCtrl.InitData(world, levelMissionData, _isMissionChange);
		mMissionIndex = levelMissionData.Index;
	}

	private LevelMissionData CalcUseLeveLMission(LevelMissionData _levelMissionData_normal, LevelMissionData _levelMissionData_insert)
	{
		if (_levelMissionData_insert == null)
		{
			return _levelMissionData_normal;
		}
		if (_levelMissionData_normal == null)
		{
			return _levelMissionData_insert;
		}
		if (_levelMissionData_insert.LevelMissionXls.MissionInsert == 0)
		{
			return _levelMissionData_insert;
		}
		if (mMissionIndex == _levelMissionData_normal.Index)
		{
			return _levelMissionData_normal;
		}
		_ = mMissionIndex;
		_ = _levelMissionData_insert.Index;
		return _levelMissionData_insert;
	}

	public override void OnMonitoredHudStateChange()
	{
		if (!CSnap.Core.MonoSingleton<UIViewManager>.Instance.CheckCanShow(ScreenId))
		{
			Hide();
		}
		else
		{
			Show();
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoMissionDescribePanelController>();
		}
	}
}
