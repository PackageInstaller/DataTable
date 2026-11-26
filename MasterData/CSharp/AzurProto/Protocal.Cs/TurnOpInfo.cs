using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class TurnOpInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__turn;

	[ProtoMember(1, Name = "turn")]
	public uint turn
	{
		get
		{
			return __pbn__turn.GetValueOrDefault();
		}
		set
		{
			__pbn__turn = value;
		}
	}

	[ProtoMember(2, Name = "ops")]
	public List<PlayerOp> ops { get; } = new List<PlayerOp>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetTurn(uint turn)
	{
		if (!ProtoPoolBase.CheckDefault(turn))
		{
			this.turn = turn;
		}
	}

	public bool ShouldSerializeTurn()
	{
		return __pbn__turn.HasValue;
	}

	public void ResetTurn()
	{
		__pbn__turn = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTurn();
		foreach (PlayerOp op in ops)
		{
			if (op != null)
			{
				ProtoFactory.Recycle(op);
			}
		}
		ops.Clear();
	}
}
