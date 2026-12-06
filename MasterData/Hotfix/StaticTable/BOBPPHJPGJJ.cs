using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class BOBPPHJPGJJ : FNJFJGIKAEC, IMessage<BOBPPHJPGJJ>, IMessage, IEquatable<BOBPPHJPGJJ>, IDeepCloneable<BOBPPHJPGJJ>
{
	private static readonly MessageParser<BOBPPHJPGJJ> MMNJJHHIGGP = new MessageParser<BOBPPHJPGJJ>(() => new BOBPPHJPGJJ());

	public const int BHCKJLILJOH = 1;

	private uint LCEPNBKHNNL;

	public const int HBGOFNHFGNK = 2;

	private string IJLNFFBALJC = "";

	[DebuggerNonUserCode]
	public static MessageParser<BOBPPHJPGJJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DialogTagTypeReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint KAGLPGPKCOF
	{
		get
		{
			return LCEPNBKHNNL;
		}
		set
		{
			LCEPNBKHNNL = value;
		}
	}

	[DebuggerNonUserCode]
	public string GPCAEFFCAME
	{
		get
		{
			return IJLNFFBALJC;
		}
		set
		{
			IJLNFFBALJC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint NDAFGFIJEDL => KAGLPGPKCOF;

	public string HJANMMINPGN => GPCAEFFCAME;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (KAGLPGPKCOF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KAGLPGPKCOF);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BOBPPHJPGJJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.KAGLPGPKCOF != 0)
			{
				KAGLPGPKCOF = FAGMGGJEEDO.KAGLPGPKCOF;
			}
			if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
			{
				GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (KAGLPGPKCOF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KAGLPGPKCOF);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				NJLELAOLJLP.SkipLastField();
				break;
			case 8u:
				KAGLPGPKCOF = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public BOBPPHJPGJJ()
	{
	}

	[DebuggerNonUserCode]
	public BOBPPHJPGJJ Clone()
	{
		return new BOBPPHJPGJJ(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(BOBPPHJPGJJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KAGLPGPKCOF != FAGMGGJEEDO.KAGLPGPKCOF)
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return KAGLPGPKCOF;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (KAGLPGPKCOF != 0)
		{
			num ^= KAGLPGPKCOF.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BOBPPHJPGJJ);
	}

	[DebuggerNonUserCode]
	public BOBPPHJPGJJ(BOBPPHJPGJJ FAGMGGJEEDO)
		: this()
	{
		LCEPNBKHNNL = FAGMGGJEEDO.LCEPNBKHNNL;
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
	}
}
