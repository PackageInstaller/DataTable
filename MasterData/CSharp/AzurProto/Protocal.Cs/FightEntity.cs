using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class FightEntity : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__pid;

	private uint? __pbn__control;

	[ProtoMember(1, Name = "pid")]
	public uint pid
	{
		get
		{
			return __pbn__pid.GetValueOrDefault();
		}
		set
		{
			__pbn__pid = value;
		}
	}

	[ProtoMember(2, Name = "heros")]
	public List<FightHeroInfo> heros { get; } = new List<FightHeroInfo>();

	[ProtoMember(3, Name = "control")]
	public uint control
	{
		get
		{
			return __pbn__control.GetValueOrDefault();
		}
		set
		{
			__pbn__control = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetPid(uint pid)
	{
		if (!ProtoPoolBase.CheckDefault(pid))
		{
			this.pid = pid;
		}
	}

	public bool ShouldSerializePid()
	{
		return __pbn__pid.HasValue;
	}

	public void ResetPid()
	{
		__pbn__pid = null;
	}

	public void SetControl(uint control)
	{
		if (!ProtoPoolBase.CheckDefault(control))
		{
			this.control = control;
		}
	}

	public bool ShouldSerializeControl()
	{
		return __pbn__control.HasValue;
	}

	public void ResetControl()
	{
		__pbn__control = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPid();
		foreach (FightHeroInfo hero in heros)
		{
			if (hero != null)
			{
				ProtoFactory.Recycle(hero);
			}
		}
		heros.Clear();
		ResetControl();
	}
}
