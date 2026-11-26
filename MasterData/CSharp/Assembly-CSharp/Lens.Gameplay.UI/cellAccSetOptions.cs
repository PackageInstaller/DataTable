using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class cellAccSetOptions : UIOptions
{
	public string SetName;

	public string SkillDesc;

	public override void OnReset()
	{
		base.OnReset();
		SetName = "";
		SkillDesc = "";
	}
}
