using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Battle;

public class BattleResultExpInstance : BattleResultSecret
{
	protected override SecretsCopyType secretsType => SecretsCopyType.SecretsCopyType_ExpInstance;

	protected new virtual bool canRetry => true;
}
