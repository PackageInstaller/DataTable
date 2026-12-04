using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;
using LFloatMath.Math;

namespace IQIGame.Onigao.GamePlay;

public class CureResponse : IReusableClassWithFree, IReusableClass, ISerializeCustomPOD
{
	public int attacker;

	public int defender;

	public LFloat baseCure;

	public int finalCure;

	public int realCure;

	public bool crit;

	public int configId;

	public uint MaxStore => 10u;

	public void OnReset()
	{
		attacker = 0;
		defender = 0;
		baseCure = LFloat.zero;
		finalCure = 0;
		realCure = 0;
		crit = false;
		configId = 0;
	}

	public void Serialize(SOutputStream _buf)
	{
		_buf.Write_int(attacker);
		_buf.Write_int(defender);
		_buf.Write_long(baseCure._val);
		_buf.Write_int(finalCure);
		_buf.Write_int(realCure);
		_buf.Write_boolean(crit);
		_buf.Write_int(configId);
	}

	public void DeSerialize(SInputStream _buf)
	{
		attacker = _buf.Read_int();
		defender = _buf.Read_int();
		baseCure = new LFloat(isUseRawVal: true, _buf.Read_long());
		finalCure = _buf.Read_int();
		realCure = _buf.Read_int();
		crit = _buf.Read_boolean();
		configId = _buf.Read_int();
	}

	public void Free()
	{
		ClassPool.Put(this);
	}
}
