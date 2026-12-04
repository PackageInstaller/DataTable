using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class TotemResponse : SummonResponse
{
	public string effectName;

	public List<SkillEffectivePackageResponse> packageResp = new List<SkillEffectivePackageResponse>();

	public override void OnReset()
	{
		base.OnReset();
		foreach (SkillEffectivePackageResponse item in packageResp)
		{
			item?.Free();
		}
		packageResp.Clear();
		effectName = null;
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}

	public override void Serialize(SOutputStream _buf)
	{
		_buf.Write_int(unit.guid);
		_buf.Write_long(unit.pid);
		_buf.Write_int(unit.unitType);
		_buf.Write_int(summonerGuid);
		_buf.Write_float(unit.pos.x);
		_buf.Write_float(unit.pos.y);
		_buf.Write_string(effectName);
		SerializeCustomPODUtil.SerializeList(_buf, packageResp);
	}

	public override void DeSerialize(SInputStream _buf)
	{
		unit = new BattleUnitViewPOD
		{
			formationIndex = -1
		};
		unit.guid = _buf.Read_int();
		unit.pid = _buf.Read_long();
		unit.unitType = _buf.Read_int();
		summonerGuid = _buf.Read_int();
		unit.pos = new Vector2POD(_buf.Read_float(), _buf.Read_float());
		effectName = _buf.Read_string();
		SerializeCustomPODUtil.DeSerializeList(_buf, ref packageResp);
	}
}
