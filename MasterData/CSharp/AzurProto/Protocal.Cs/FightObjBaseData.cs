using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class FightObjBaseData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__hp;

	private uint? __pbn__sp;

	[ProtoMember(1, Name = "shield")]
	public List<ShieldInfo> shields { get; } = new List<ShieldInfo>();

	[ProtoMember(2, Name = "hp")]
	public uint hp
	{
		get
		{
			return __pbn__hp.GetValueOrDefault();
		}
		set
		{
			__pbn__hp = value;
		}
	}

	[ProtoMember(3, Name = "sp")]
	public uint sp
	{
		get
		{
			return __pbn__sp.GetValueOrDefault();
		}
		set
		{
			__pbn__sp = value;
		}
	}

	[ProtoMember(4, Name = "move_info")]
	public MoveInfo moveInfo { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetHp(uint hp)
	{
		if (!ProtoPoolBase.CheckDefault(hp))
		{
			this.hp = hp;
		}
	}

	public bool ShouldSerializeHp()
	{
		return __pbn__hp.HasValue;
	}

	public void ResetHp()
	{
		__pbn__hp = null;
	}

	public void SetSp(uint sp)
	{
		if (!ProtoPoolBase.CheckDefault(sp))
		{
			this.sp = sp;
		}
	}

	public bool ShouldSerializeSp()
	{
		return __pbn__sp.HasValue;
	}

	public void ResetSp()
	{
		__pbn__sp = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (ShieldInfo shield in shields)
		{
			if (shield != null)
			{
				ProtoFactory.Recycle(shield);
			}
		}
		shields.Clear();
		ResetHp();
		ResetSp();
		if (moveInfo != null)
		{
			ProtoFactory.Recycle(moveInfo);
			moveInfo = null;
		}
	}
}
