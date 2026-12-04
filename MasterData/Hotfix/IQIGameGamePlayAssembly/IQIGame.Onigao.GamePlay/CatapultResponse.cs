using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

public class CatapultResponse : IReusableClassWithFree, IReusableClass, ISerializeCustomPOD
{
	private List<int> _targets = new List<int>();

	private List<SkillEffectivePackageResponse> _resp = new List<SkillEffectivePackageResponse>();

	public int respGuid;

	public int count => _resp.Count;

	public uint MaxStore => 1u;

	public void Add(int target, SkillEffectivePackageResponse rResp)
	{
		_targets.Add(target);
		_resp.Add(rResp);
	}

	public (int, SkillEffectivePackageResponse) Get(int index)
	{
		if (index >= 0 && index < _resp.Count)
		{
			return (_targets.get_Item(index), _resp.get_Item(index));
		}
		return (0, null);
	}

	public void OnReset()
	{
		foreach (SkillEffectivePackageResponse item in _resp)
		{
			item.Free();
		}
		_resp.Clear();
		_targets.Clear();
		respGuid = 0;
	}

	public void Free()
	{
		ClassPool.Put(this);
	}

	public void Serialize(SOutputStream _buf)
	{
		SerializeCustomPODUtil.SerializeListInt(_buf, _targets);
		SerializeCustomPODUtil.SerializeList(_buf, _resp);
		_buf.Write_int(respGuid);
	}

	public void DeSerialize(SInputStream _buf)
	{
		SerializeCustomPODUtil.DeSerializeListInt(_buf, ref _targets);
		SerializeCustomPODUtil.DeSerializeList(_buf, ref _resp);
		respGuid = _buf.Read_int();
	}

	public static int GetRespGuid(int respGuid, int index)
	{
		return (respGuid << 4) | index;
	}
}
