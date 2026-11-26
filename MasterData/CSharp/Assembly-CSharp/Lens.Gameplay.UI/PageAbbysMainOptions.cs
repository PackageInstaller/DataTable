using Azur.Gameplay.UI;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class PageAbbysMainOptions : UIOptions
{
	public AbyssModeType abbysMode { get; set; }

	public bool ShowRotationResetNotice { get; set; }

	public bool playStar1Anim { get; set; }

	public override void OnReset()
	{
		base.OnReset();
		abbysMode = AbyssModeType.AbyssModeNull;
		ShowRotationResetNotice = false;
		playStar1Anim = false;
	}
}
