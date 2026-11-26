namespace Lens.Gameplay.Story;

public class ShowFragment : StoryFragment
{
	public override string FragmentTypeName => "演出";

	public override StoryFragmentType FragmentType => StoryFragmentType.kShow;

	public override void OnStop()
	{
	}

	public override void Play()
	{
		StoryManager.StoryDialogWindowHide();
		base.Play();
		if (!IsPlayAborted)
		{
			StoryManager.StoryOnSkipChanged(IsCanSkip());
		}
	}

	public override void PlayNextDialog()
	{
		if (IsCanSkip())
		{
			base.PlayNextDialog();
		}
	}
}
