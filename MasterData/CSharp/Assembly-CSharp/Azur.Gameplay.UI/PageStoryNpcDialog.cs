using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.UI;

[CSPage("dialogNpcWindow_NewStory")]
public class PageStoryNpcDialog : PageStory
{
	public new const string NAME = "dialogNpcWindow_NewStory";

	protected override void DoPlayNextDialog()
	{
		AzurWorld.NpcDialogMgr.PlayNextDialog();
	}

	protected override void OnDialogWriterPlayComplete()
	{
		base.OnDialogWriterPlayComplete();
		bind.SetBool("nextToggle", val: true);
	}

	public override void CheckAuto()
	{
		if (AzurWorld.StoryMgr.IsAutoPlay())
		{
			float duration = (float)TDGameTable.GetDataByDefaultInt("PLOT_AUTOPLAY_TIME", 1000) / 1000f;
			SetCountdown(duration, () =>
			{
				AzurWorld.NpcDialogMgr.TryPlayNextDialog();
			});
		}
		else
		{
			ClearCountdown();
		}
	}

	protected override void OnSkipOnClick()
	{
		if (canSkip)
		{
			OpenSkipPage();
		}
	}

	protected override void DoSkipStory()
	{
		AzurWorld.NpcDialogMgr.SkipNpcDialog();
	}
}
