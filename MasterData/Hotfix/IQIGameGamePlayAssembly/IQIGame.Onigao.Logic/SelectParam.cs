using IQIGame.Onigao.Framework;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class SelectParam : IReusableClass
{
	public IUnit unit;

	public LVector2 pos;

	public LVector2 aspect;

	public uint MaxStore => 20u;

	public void OnReset()
	{
		unit = null;
		pos = LVector2.zero;
		aspect = LVector2.zero;
	}
}
