using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;
using LFloatMath.Math;

namespace IQIGame.Onigao.GamePlay;

public class ImpactResponse : IReusableClassWithFree, IReusableClass, ISerializeCustomPOD
{
	public LFloat speed;

	public LVector2 aspect;

	public LVector2 targetPos;

	public SkillEffectivePackageResponse packageResp;

	public uint MaxStore { get; }

	public void OnReset()
	{
		if (packageResp != null)
		{
			packageResp.Free();
		}
		packageResp = null;
		speed = default;
		aspect = default;
		targetPos = default;
	}

	public void Free()
	{
		ClassPool.Put(this);
	}

	public void Serialize(SOutputStream _buf)
	{
		_buf.Write_long(speed._val);
		_buf.Write_long(aspect.x._val);
		_buf.Write_long(aspect.y._val);
		_buf.Write_long(targetPos.x._val);
		_buf.Write_long(targetPos.y._val);
		SerializeCustomPODUtil.SerializeObject(_buf, packageResp);
	}

	public void DeSerialize(SInputStream _buf)
	{
		speed = new LFloat(isUseRawVal: true, _buf.Read_long());
		aspect = new LVector2(new LFloat(isUseRawVal: true, _buf.Read_long()), new LFloat(isUseRawVal: true, _buf.Read_long()));
		targetPos = new LVector2(new LFloat(isUseRawVal: true, _buf.Read_long()), new LFloat(isUseRawVal: true, _buf.Read_long()));
		SerializeCustomPODUtil.DeSerializeObject(_buf, ref packageResp);
	}
}
