using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Battle;

public class AttackProcessAdapter : WrapProcessAdapter
{
	public override ProcessType closeType => ProcessType.ProcessType_AttackEnd;
}
