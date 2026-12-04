using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;
using LFloatMath.Math;

namespace IQIGame.Onigao.GamePlay;

public class DamageResponse : IReusableClassWithFree, IReusableClass, ISerializeCustomPOD
{
	public int attacker;

	public int defender;

	public int configID;

	public bool dodge;

	public bool crit;

	public bool forbid;

	public LFloat baseDamage;

	public int finalDamage;

	public int realDamage;

	public bool noHit;

	public bool isSkill;

	public EDamageFrom damageFrom;

	public EDamageType damageType = EDamageType.Default;

	public EBackstabType backstab;

	public uint MaxStore => 10u;

	public void OnReset()
	{
		finalDamage = 0;
		configID = 0;
		isSkill = false;
		attacker = 0;
		defender = 0;
		dodge = false;
		crit = false;
		baseDamage = LFloat.zero;
		finalDamage = 0;
		damageFrom = EDamageFrom.None;
		damageType = EDamageType.Default;
		backstab = EBackstabType.Front;
		realDamage = 0;
		forbid = false;
		noHit = false;
	}

	public void Free()
	{
		ClassPool.Put(this);
	}

	public void Serialize(SOutputStream _buf)
	{
		_buf.Write_int(attacker);
		_buf.Write_int(defender);
		_buf.Write_int(configID);
		_buf.Write_boolean(isSkill);
		_buf.Write_boolean(dodge);
		_buf.Write_boolean(crit);
		_buf.Write_long(baseDamage._val);
		_buf.Write_int(finalDamage);
		_buf.Write_int((int)damageFrom);
		_buf.Write_int((int)damageType);
		_buf.Write_int((int)backstab);
		_buf.Write_int(realDamage);
		_buf.Write_boolean(noHit);
		_buf.Write_boolean(forbid);
	}

	public void DeSerialize(SInputStream _buf)
	{
		attacker = _buf.Read_int();
		defender = _buf.Read_int();
		configID = _buf.Read_int();
		isSkill = _buf.Read_boolean();
		dodge = _buf.Read_boolean();
		crit = _buf.Read_boolean();
		baseDamage = new LFloat(isUseRawVal: true, _buf.Read_long());
		finalDamage = _buf.Read_int();
		damageFrom = (EDamageFrom)_buf.Read_int();
		damageType = (EDamageType)_buf.Read_int();
		backstab = (EBackstabType)_buf.Read_int();
		realDamage = _buf.Read_int();
		noHit = _buf.Read_boolean();
		forbid = _buf.Read_boolean();
	}

	public DamageResponse Clone()
	{
		DamageResponse damageResponse = ClassPool.Get<DamageResponse>();
		damageResponse.attacker = attacker;
		damageResponse.defender = defender;
		damageResponse.configID = configID;
		damageResponse.isSkill = isSkill;
		damageResponse.dodge = dodge;
		damageResponse.crit = crit;
		damageResponse.baseDamage = baseDamage;
		damageResponse.finalDamage = finalDamage;
		damageResponse.damageFrom = damageFrom;
		damageResponse.damageType = damageType;
		damageResponse.backstab = backstab;
		damageResponse.realDamage = realDamage;
		damageResponse.noHit = noHit;
		damageResponse.forbid = forbid;
		return damageResponse;
	}
}
