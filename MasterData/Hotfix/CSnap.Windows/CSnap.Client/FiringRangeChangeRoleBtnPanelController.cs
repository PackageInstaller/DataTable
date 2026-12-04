using CSnap.Core;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class FiringRangeChangeRoleBtnPanelController : LobbyBasePanelController
{
	private MonoFiringRangeChangeRoleBtnPanelController monoData;

	private float mCoundDown = 1f;

	private float mLastClickTime = -1f;

	private void OnBtnOpenClick()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world == null)
		{
			return;
		}
		Entity entity = PawnUtil.LocalPlayerEntity(world);
		if (entity != null && !(world.CommandFrameTime - mLastClickTime < mCoundDown))
		{
			mLastClickTime = world.CommandFrameTime;
			if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("FiringRangeSwitchRolePanelController"))
			{
				MonoSingleton<UIViewManager>.Instance.OpenScreen("FiringRangeSwitchRolePanelController");
			}
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoFiringRangeChangeRoleBtnPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnOpen.onClick.AddListener(OnBtnOpenClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnOpen.onClick.RemoveListener(OnBtnOpenClick);
	}
}
