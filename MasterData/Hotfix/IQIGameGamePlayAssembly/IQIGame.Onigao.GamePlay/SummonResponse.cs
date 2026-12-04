using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class SummonResponse : ISerializeCustomPOD, IReusableClassWithFree, IReusableClass
{
	public BattleUnitViewPOD unit { get; protected set; }

	public int summonerGuid { get; protected set; }

	public bool isTotem { get; set; }

	public uint MaxStore => 3u;

	public void SetUnit(Unit self, Unit summoner)
	{
		unit = self.GeneratePOD() as BattleUnitViewPOD;
		summonerGuid = summoner.guid;
	}

	public virtual void Serialize(SOutputStream _buf)
	{
		_buf.Write_int(unit.guid);
		_buf.Write_long(unit.pid);
		_buf.Write_int(unit.configID);
		_buf.Write_int(unit.unitType);
		_buf.Write_int(unit.level);
		_buf.Write_int(unit.radius);
		_buf.Write_float(unit.pos.x);
		_buf.Write_float(unit.pos.y);
		_buf.Write_float(unit.forward.x);
		_buf.Write_float(unit.forward.y);
		_buf.Write_int(unit.weaknessPoint);
		_buf.Write_int(unit.weaknessType);
		SerializeCustomPODUtil.SerializeListInt(_buf, unit.attr);
		_buf.Write_map_int_int(unit.skills);
		_buf.Write_int(summonerGuid);
		_buf.Write_boolean(isTotem);
		_buf.Write_list_int(unit.unsafe_flankAngle);
		_buf.Write_list_int(unit.unsafe_backAngle);
	}

	public virtual void DeSerialize(SInputStream _buf)
	{
		unit = new BattleUnitViewPOD
		{
			formationIndex = -1
		};
		unit.guid = _buf.Read_int();
		unit.pid = _buf.Read_long();
		unit.configID = _buf.Read_int();
		unit.unitType = _buf.Read_int();
		unit.level = _buf.Read_int();
		unit.radius = _buf.Read_int();
		unit.pos = new Vector2POD(_buf.Read_float(), _buf.Read_float());
		unit.forward = new Vector2POD(_buf.Read_float(), _buf.Read_float());
		unit.weaknessPoint = _buf.Read_int();
		unit.weaknessType = _buf.Read_int();
		List<int> rList = new List<int>();
		SerializeCustomPODUtil.DeSerializeListInt(_buf, ref rList);
		unit.unsafe_attr = rList;
		unit.unsafe_skills = _buf.Read_map_int_int();
		summonerGuid = _buf.Read_int();
		isTotem = _buf.Read_boolean();
		unit.unsafe_flankAngle = _buf.Read_list_int();
		unit.unsafe_backAngle = _buf.Read_list_int();
	}

	public virtual void OnReset()
	{
		unit = null;
		summonerGuid = 0;
		isTotem = false;
	}

	public virtual void Free()
	{
		ClassPool.Put(this);
	}
}
