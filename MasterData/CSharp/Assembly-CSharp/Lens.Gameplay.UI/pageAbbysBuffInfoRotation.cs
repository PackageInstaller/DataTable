using Azur.Gameplay;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

[CSPage("pageAbbysBuffInfoRotation")]
public class pageAbbysBuffInfoRotation : pageAbbysBuffInfo
{
	protected override AbyssModeType modeType => AbyssModeType.AbyssModeRotation;
}
