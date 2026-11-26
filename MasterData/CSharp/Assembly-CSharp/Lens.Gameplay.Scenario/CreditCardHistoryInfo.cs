namespace Lens.Gameplay.Scenario;

public readonly struct CreditCardHistoryInfo(int day, int stage, int money, int type, int cardType)
{
	public readonly int day = day;

	public readonly int stage = stage;

	public readonly int money = money;

	public readonly int type = type;

	public readonly int cardType = cardType;
}
