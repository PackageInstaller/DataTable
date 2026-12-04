using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_EntityFoodExchange : UIBaseData
{
	public int cid;

	public override void OnPoolReset()
	{
		cid = 0;
	}

	public static UD_EntityFoodExchange Create(int cid)
	{
		UD_EntityFoodExchange uD_EntityFoodExchange = ClassPool<UD_EntityFoodExchange>.Get();
		uD_EntityFoodExchange.cid = cid;
		return uD_EntityFoodExchange;
	}
}
