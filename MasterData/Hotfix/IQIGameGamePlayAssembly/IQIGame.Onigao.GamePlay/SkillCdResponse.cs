using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

public class SkillCdResponse : IReusableClassWithFree, IReusableClass, ISerializeCustomPOD
{
	public int target;

	public int skillID;

	public int cd;

	public uint MaxStore { get; }

	public void OnReset()
	{
		target = 0;
		skillID = 0;
		cd = 0;
	}

	public void Free()
	{
		ClassPool.Put(this);
	}

	public void Serialize(SOutputStream _buf)
	{
		_buf.Write_int(target);
		_buf.Write_int(skillID);
		_buf.Write_int(cd);
	}

	public void DeSerialize(SInputStream _buf)
	{
		target = _buf.Read_int();
		skillID = _buf.Read_int();
		cd = _buf.Read_int();
	}
}
