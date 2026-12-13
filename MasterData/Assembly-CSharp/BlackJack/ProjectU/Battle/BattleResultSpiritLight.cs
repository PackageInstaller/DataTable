using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Battle;

public class BattleResultSpiritLight : BattleResultSecret
{
	protected override SecretsCopyType secretsType => SecretsCopyType.SecretsCopyType_SpiritLight;

	protected new virtual bool canRetry => true;
}
