using BProto.V;
using BProto.V.Combat;
using UnityEngine;

namespace GameLogic.GameModules.CombatModule;

public class DCombatCmdMove : DCombatCmd
{
	public UnityEngine.Vector3[] dest;

	public float speed;

	public bool withRunAction;

	public int smooth;

	public bool manual;

	public override DCombatDefine.Cmd Type => DCombatDefine.Cmd.Move;

	protected override int Priority => 0;

	public override void Parse(CombatAction protoAction)
	{
		dest = new UnityEngine.Vector3[protoAction.Move.Dest.Count];
		for (int i = 0; i < dest.Length; i++)
		{
			BProto.V.Vector3 vector = protoAction.Move.Dest.get_Item(i);
			dest[i].Set(vector.X, vector.Y, vector.Z);
		}
		speed = protoAction.Move.Speed;
		withRunAction = protoAction.Move.WithRunAction;
		smooth = protoAction.Move.Smooth;
		manual = protoAction.Move.Manual;
	}

	public override CombatAction Produce()
	{
		CombatAction combatAction = new CombatAction
		{
			RemoteSerial = _core.BindChar.RemoteSerial,
			CmdType = CombatCmdType.Move,
			Move = new CombatCmdMove()
		};
		combatAction.Move.Dest.Clear();
		for (int i = 0; i < dest.Length; i++)
		{
			combatAction.Move.Dest.Add(Vector3ToProto(dest[i]));
		}
		combatAction.Move.Speed = speed;
		combatAction.Move.WithRunAction = withRunAction;
		combatAction.Move.Smooth = smooth;
		combatAction.Move.Manual = manual;
		return combatAction;
	}

	public override void Exec()
	{
		DCombater self = Core.Self;
		if (self != null && self.CanMove())
		{
			Core.moveParams.moveDest = RefineDest(dest);
			Core.moveParams.moveSpeed = speed;
			Core.moveParams.withRunAction = withRunAction;
			Core.moveParams.smooth = smooth;
			Core.moveParams.manual = manual;
			self.SetState(DCombatDefine.State.Move);
		}
	}

	private UnityEngine.Vector3[] RefineDest(UnityEngine.Vector3[] rawDest)
	{
		UnityEngine.Vector3 position = Core.BindChar.Position;
		int i;
		for (i = 0; i < rawDest.Length - 1 && !(UnityEngine.Vector3.Dot(rawDest[i] - rawDest[i + 1], rawDest[i] - position) < 0f); i++)
		{
		}
		if (i == 0)
		{
			return rawDest;
		}
		UnityEngine.Vector3[] array = new UnityEngine.Vector3[rawDest.Length - 1 - i];
		for (int j = 0; j < array.Length; j++)
		{
			int num = array.Length - 1 - j;
			array[num] = rawDest[num];
		}
		return array;
	}
}
