using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class FlopDamageClientInfo
{
	public bool IsMultiple;

	public int Efxld;

	public ActorSign Sign;

	public SkillFormType DamageType;

	public FlopDamageClientInfo()
	{
		IsMultiple = false;
		Efxld = 0;
		Sign = ActorSign.ActorSign_None;
		DamageType = SkillFormType.SkillFormType_All;
	}
}
