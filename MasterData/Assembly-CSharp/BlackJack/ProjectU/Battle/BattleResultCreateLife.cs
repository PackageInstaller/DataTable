using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Battle;

public class BattleResultCreateLife : BattleResultSecret
{
	protected override SecretsCopyType secretsType => SecretsCopyType.SecretsCopyType_CreateLife;

	protected new virtual bool canRetry => true;
}
