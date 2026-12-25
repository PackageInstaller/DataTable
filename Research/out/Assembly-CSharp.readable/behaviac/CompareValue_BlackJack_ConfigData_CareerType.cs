using BlackJack.ConfigData;

namespace behaviac;

public class CompareValue_BlackJack_ConfigData_CareerType : ICompareValue<CareerType>
{
	public override bool _0024YYc(CareerType p1, CareerType p2)
	{
		return p1 == p2;
	}

	public override bool _0024zYc(CareerType p1, CareerType p2)
	{
		return p1 != p2;
	}

	public override bool _0024ZYc(CareerType p1, CareerType p2)
	{
		return p1 > p2;
	}

	public override bool _0024azc(CareerType p1, CareerType p2)
	{
		return p1 >= p2;
	}

	public override bool _0024Azc(CareerType p1, CareerType p2)
	{
		return p1 < p2;
	}

	public override bool _0024bzc(CareerType p1, CareerType p2)
	{
		return p1 <= p2;
	}
}
