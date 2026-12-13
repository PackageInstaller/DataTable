using BlackJack.ProjectU.Drama;

namespace BlackJack.ProjectU.Battle;

public class ManualEndProcessClip : ProcessClip
{
	public bool disable;

	public DramaBase diagnosticDrama;

	public string diagnosticWaitEvent;

	public override bool canStart
	{
		get
		{
			if (!disable)
			{
				return base.canStart;
			}
			return false;
		}
	}

	public override void OnRelease()
	{
		base.OnRelease();
		disable = false;
		diagnosticDrama = null;
		diagnosticWaitEvent = null;
	}

	protected override void OnStartClip()
	{
		base.OnStartClip();
		if (isInstant)
		{
			End();
		}
	}
}
