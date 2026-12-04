using IQIGame.Onigao.Framework;
using LFloatMath.Math;

namespace IQIGame.Onigao.GamePlay;

public class ChargeItem : IReusableClassWithFree, IReusableClass
{
	public int chargeDuration;

	public int chargeStartRound;

	public int castSkill;

	public LVector2 pos;

	public LVector2 aspect;

	public uint MaxStore => 2u;

	public void OnReset()
	{
		chargeDuration = 0;
		chargeStartRound = 0;
		castSkill = 0;
		pos = default;
		aspect = default;
	}

	public void Free()
	{
		ClassPool.Put(this);
	}
}
