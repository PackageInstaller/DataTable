namespace Lens.Gameplay.Scenario;

public readonly struct CreditCardBillInfo(int day, int stage, int money, int type)
{
	public readonly int day = day;

	public readonly int stage = stage;

	public readonly int money = money;

	public readonly int type = type;
}
