using BProto.V;
using BProto.V.Combat;
using UnityEngine;

namespace GameLogic.GameModules.CombatModule;

public class DCombatCmdShift : DCombatCmd
{
	public UnityEngine.Vector3[] dest;

	public float speed;

	public SmoothType smooth;

	public int bindStateNum;

	public override DCombatDefine.Cmd Type => DCombatDefine.Cmd.Shift;

	protected override int Priority => 0;

	public override void Parse(CombatAction protoAction)
	{
		dest = new UnityEngine.Vector3[protoAction.Shift.Dest.Count];
		for (int i = 0; i < dest.Length; i++)
		{
			BProto.V.Vector3 vector = protoAction.Shift.Dest.get_Item(i);
			dest[i].Set(vector.X, vector.Y, vector.Z);
		}
		speed = protoAction.Shift.Speed;
		smooth = (SmoothType)protoAction.Shift.Smooth;
		bindStateNum = protoAction.Shift.BindStateNum;
	}

	public override CombatAction Produce()
	{
		CombatAction combatAction = new CombatAction
		{
			RemoteSerial = _core.BindChar.RemoteSerial,
			CmdType = CombatCmdType.Shift,
			Shift = new CombatCmdShift()
		};
		combatAction.Shift.Dest.Clear();
		for (int i = 0; i < dest.Length; i++)
		{
			combatAction.Shift.Dest.Add(Vector3ToProto(dest[i]));
		}
		combatAction.Shift.Speed = speed;
		combatAction.Shift.Smooth = (int)smooth;
		combatAction.Shift.BindStateNum = bindStateNum;
		return combatAction;
	}

	public override void Exec()
	{
		DCombater self = Core.Self;
		if (self != null && CanShift(self) && speed != 0f)
		{
			self.BindChar.ActiveModel.Move(dest, speed, MotionBody.MoveAction.None, (int)smooth);
		}
	}

	private bool CanShift(DCombater combater)
	{
		if (bindStateNum == 0 || combater.StateNum != bindStateNum)
		{
			return combater.CanMove();
		}
		return true;
	}
}
