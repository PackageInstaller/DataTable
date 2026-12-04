using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using Main.Client;

namespace CSnap.Client;

public class PVEProgressPanelController : LobbyBasePanelController
{
	private MonoPVEProgressPanelController monoData;

	private float mCurProgress;

	private int mTotalProgress = -1;

	private HudState _hudState = HudState.GameResultHideUI | HudState.PlotHideUI | HudState.TimelineHideUI;

	protected override void OnOpen()
	{
		base.OnOpen();
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() != 3)
		{
			if (!InitOpen())
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.CloseScreen("PVEProgressPanelController");
			}
			else
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
			}
		}
	}

	protected override void OnClose()
	{
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
		mCurProgress = 0f;
		mTotalProgress = -1;
		base.OnClose();
	}

	private bool InitOpen()
	{
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (!LevelUtils.ChecKWorldValid(world))
		{
			return false;
		}
		PVEGameFaceDataComponent singletonComponent = world.GetSingletonComponent<PVEGameFaceDataComponent>(createNew: false);
		if (singletonComponent == null)
		{
			return false;
		}
		TowerStageConfig? curPveTowerStageData = LevelUtils.GetCurPveTowerStageData(world);
		if (!curPveTowerStageData.HasValue)
		{
			return false;
		}
		mCurProgress = singletonComponent.BossProgress;
		mTotalProgress = curPveTowerStageData.Value.StagePOIProgress;
		return true;
	}

	protected override void OnUpdate()
	{
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (LevelUtils.ChecKWorldValid(world))
		{
			PVEGameFaceDataComponent singletonComponent = world.GetSingletonComponent<PVEGameFaceDataComponent>(createNew: false);
			if (singletonComponent != null && -1 != mTotalProgress)
			{
				base.OnUpdate();
				float value = math.clamp(singletonComponent.BossProgress / (float)mTotalProgress, 0f, 1f);
				monoData.sliderprogress.value = value;
			}
		}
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
			monoData = gameObject.GetComponent<MonoPVEProgressPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
