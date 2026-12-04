using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class SkillEffectivePackageResponse : IReusableClassWithFree, IReusableClass, ISerializeCustomPOD
{
	public class Response : IReusableClassWithFree, IReusableClass, ISerializeCustomPOD
	{
		public int target;

		public SkillEffectiveResponse resp;

		public uint MaxStore => 5u;

		public void Serialize(SOutputStream _buf)
		{
			_buf.Write_int(target);
			SerializeCustomPODUtil.SerializeObject(_buf, resp);
		}

		public void DeSerialize(SInputStream _buf)
		{
			target = _buf.Read_int();
			SerializeCustomPODUtil.DeSerializeObject(_buf, ref resp);
		}

		public void OnReset()
		{
			resp?.Free();
			resp = null;
			target = 0;
		}

		public void Free()
		{
			ClassPool.Put(this);
		}
	}

	public List<Response> packageResps = new List<Response>();

	public uint MaxStore => 2u;

	public void Add(int nTarget, SkillEffectiveResponse rSkillResp)
	{
		Response response = ClassPool.Get<Response>();
		response.target = nTarget;
		response.resp = rSkillResp;
		packageResps.Add(response);
	}

	public void OnReset()
	{
		foreach (Response packageResp in packageResps)
		{
			packageResp?.Free();
		}
		packageResps.Clear();
	}

	public void Free()
	{
		ClassPool.Put(this);
	}

	public void Serialize(SOutputStream _buf)
	{
		SerializeCustomPODUtil.SerializeList(_buf, packageResps);
	}

	public void DeSerialize(SInputStream _buf)
	{
		SerializeCustomPODUtil.DeSerializeList(_buf, ref packageResps);
	}
}
