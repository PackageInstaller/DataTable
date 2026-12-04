using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class BattleSkillPOD : IPOD
{
	public static readonly Func<BattleSkillPOD> FACTORY = () => new BattleSkillPOD();

	public static Func<BattleSkillPOD> DynamicFactory = FACTORY;

	public int unitId;

	public int skillId;

	public Vector2POD pos;

	public Vector2POD forward;

	public int targetId;

	public Vector2POD targetPos;

	public Vector2POD targetAspect;

	public BattleSkillPOD()
	{
	}

	public BattleSkillPOD(int unitId, int skillId, Vector2POD pos, Vector2POD forward, int targetId, Vector2POD targetPos, Vector2POD targetAspect)
	{
		this.unitId = unitId;
		this.skillId = skillId;
		this.pos = pos;
		this.forward = forward;
		this.targetId = targetId;
		this.targetPos = targetPos;
		this.targetAspect = targetAspect;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_int(unitId);
		_out.Write_int(skillId);
		_out.Write_pod(pos);
		_out.Write_pod(forward);
		_out.Write_int(targetId);
		_out.Write_pod(targetPos);
		_out.Write_pod(targetAspect);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		unitId = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		skillId = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		pos = _in.Read_pod(Vector2POD.DynamicFactory);
		if (!_in.HasRemaining())
		{
			return;
		}
		forward = _in.Read_pod(Vector2POD.DynamicFactory);
		if (!_in.HasRemaining())
		{
			return;
		}
		targetId = _in.Read_int();
		if (_in.HasRemaining())
		{
			targetPos = _in.Read_pod(Vector2POD.DynamicFactory);
			if (_in.HasRemaining())
			{
				targetAspect = _in.Read_pod(Vector2POD.DynamicFactory);
			}
		}
	}

	public BattleSkillPOD Clone()
	{
		BattleSkillPOD battleSkillPOD = DynamicFactory();
		battleSkillPOD.unitId = unitId;
		battleSkillPOD.skillId = skillId;
		if (pos != null)
		{
			battleSkillPOD.pos = pos.Clone();
		}
		if (forward != null)
		{
			battleSkillPOD.forward = forward.Clone();
		}
		battleSkillPOD.targetId = targetId;
		if (targetPos != null)
		{
			battleSkillPOD.targetPos = targetPos.Clone();
		}
		if (targetAspect != null)
		{
			battleSkillPOD.targetAspect = targetAspect.Clone();
		}
		return battleSkillPOD;
	}

	public void Clear()
	{
		unitId = 0;
		skillId = 0;
		pos = null;
		forward = null;
		targetId = 0;
		targetPos = null;
		targetAspect = null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("BattleSkillPOD [");
		stringBuilder.Append("unitId=");
		stringBuilder.Append(unitId);
		stringBuilder.Append(", skillId=");
		stringBuilder.Append(skillId);
		stringBuilder.Append(", pos=");
		stringBuilder.Append(pos);
		stringBuilder.Append(", forward=");
		stringBuilder.Append(forward);
		stringBuilder.Append(", targetId=");
		stringBuilder.Append(targetId);
		stringBuilder.Append(", targetPos=");
		stringBuilder.Append(targetPos);
		stringBuilder.Append(", targetAspect=");
		stringBuilder.Append(targetAspect);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
