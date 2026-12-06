using System;
using BProto.V;
using BProto.V.Combat;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.CombatModule;

public abstract class DCombatCmd : IDisposable
{
	protected DCombatCore _core;

	public DCombatCore Core
	{
		get
		{
			return _core;
		}
		set
		{
			_core = value;
		}
	}

	public uint FrameNumber { get; set; }

	public bool CanSync { get; set; }

	public DCombatDefine.CmdState State { get; set; }

	public abstract DCombatDefine.Cmd Type { get; }

	protected abstract int Priority { get; }

	public abstract void Parse(CombatAction protoAction);

	public abstract CombatAction Produce();

	public abstract void Exec();

	public virtual void Dispose()
	{
		ObjectCache<DCombatCmd>.Recycle(this);
	}

	public virtual bool ComparePriority(DCombatCmd cmd)
	{
		return Priority > cmd.Priority;
	}

	protected BProto.V.Vector3 Vector3ToProto(UnityEngine.Vector3 src)
	{
		return new BProto.V.Vector3
		{
			X = src.x,
			Y = src.y,
			Z = src.z
		};
	}

	protected UnityEngine.Vector3 ProtoToVector3(BProto.V.Vector3 src)
	{
		return new UnityEngine.Vector3(src.X, src.Y, src.Z);
	}
}
