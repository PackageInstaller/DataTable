using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_FormationQuickPick : UIBaseData
{
	public FormationData formation { get; private set; }

	public static UD_FormationQuickPick Create(FormationData formationData)
	{
		UD_FormationQuickPick uD_FormationQuickPick = ClassPool<UD_FormationQuickPick>.Get();
		uD_FormationQuickPick.formation = formationData;
		return uD_FormationQuickPick;
	}

	public override void OnPoolReset()
	{
		formation = null;
	}
}
