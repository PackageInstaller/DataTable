using CSnap.UIFramework;

namespace CSnap.Client;

public class LotteryOpenAnimationPanelController : APanelController
{
	private MonoLotteryOpenAnimationPanelController monoData;

	protected override void OnOpen()
	{
	}

	protected override void OnClose()
	{
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoLotteryOpenAnimationPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
