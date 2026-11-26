using Azur.Gameplay.Core;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Story;

namespace Lens.Gameplay.DormProcess;

public class DormProcessStartMaskProcess : DormProcessProcess
{
	public override void OnReset()
	{
		base.OnReset();
	}

	protected override void OnStart(VarList args = null)
	{
		int num = 0;
		if (num > 0)
		{
			if (UIManager.IsPageShowed("pageMask"))
			{
				state = EDormProcessProcessState.Ready;
				return;
			}
			WorldAdapter.StoryOpenPageMask(new StoryPageMaskParam
			{
				coverdTime = (float)num / 1000f,
				fadeOut = true,
				fadeIn = true,
				isNewStory = true,
				isCompleteClose = true,
				isChangeColor = false,
				fadeInCallBack = OnFadeInCallback,
				loadCompleteCallBack = OnLoadCompleteCallBack
			}, killAll: true);
		}
		else
		{
			UIManager.Close("pageMask");
			state = EDormProcessProcessState.Ready;
			state = EDormProcessProcessState.Complete;
		}
	}

	private void OnFadeInCallback(int reason)
	{
		if (controller != null && state != EDormProcessProcessState.None && !isComplete)
		{
			state = EDormProcessProcessState.Ready;
		}
	}

	private void OnLoadCompleteCallBack(int reason)
	{
	}

	public void FadeOut()
	{
		if (state == EDormProcessProcessState.Ready)
		{
			WorldAdapter.StoryFadeOutPageMask();
		}
		state = EDormProcessProcessState.Complete;
	}
}
