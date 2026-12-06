using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FNOAMICEFEA : FNJFJGIKAEC, IMessage<FNOAMICEFEA>, IMessage, IEquatable<FNOAMICEFEA>, IDeepCloneable<FNOAMICEFEA>
{
	private static readonly MessageParser<FNOAMICEFEA> MMNJJHHIGGP = new MessageParser<FNOAMICEFEA>(() => new FNOAMICEFEA());

	public const int HFKIDKMCJMG = 1;

	private uint LIMACCIAOCK;

	public const int LJLEIFHOOJE = 2;

	private uint ICAEBIGDDCP;

	[DebuggerNonUserCode]
	public static MessageParser<FNOAMICEFEA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyInterLimitedByInterTypeReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint OOHGMMINDGJ
	{
		get
		{
			return LIMACCIAOCK;
		}
		set
		{
			LIMACCIAOCK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MBFMPGDLIKN
	{
		get
		{
			return ICAEBIGDDCP;
		}
		set
		{
			ICAEBIGDDCP = value;
		}
	}

	public uint LKAOHFHADIF => OOHGMMINDGJ;

	public uint JDPLBAMGNAN => MBFMPGDLIKN;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FNOAMICEFEA);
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
				OOHGMMINDGJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				MBFMPGDLIKN = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OOHGMMINDGJ != 0)
		{
			num ^= OOHGMMINDGJ.GetHashCode();
		}
		if (MBFMPGDLIKN != 0)
		{
			num ^= MBFMPGDLIKN.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return OOHGMMINDGJ;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FNOAMICEFEA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OOHGMMINDGJ != 0)
			{
				OOHGMMINDGJ = FAGMGGJEEDO.OOHGMMINDGJ;
			}
			if (FAGMGGJEEDO.MBFMPGDLIKN != 0)
			{
				MBFMPGDLIKN = FAGMGGJEEDO.MBFMPGDLIKN;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OOHGMMINDGJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OOHGMMINDGJ);
		}
		if (MBFMPGDLIKN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MBFMPGDLIKN);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public FNOAMICEFEA()
	{
	}

	[DebuggerNonUserCode]
	public FNOAMICEFEA(FNOAMICEFEA FAGMGGJEEDO)
		: this()
	{
		LIMACCIAOCK = FAGMGGJEEDO.LIMACCIAOCK;
		ICAEBIGDDCP = FAGMGGJEEDO.ICAEBIGDDCP;
	}

	[DebuggerNonUserCode]
	public bool Equals(FNOAMICEFEA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OOHGMMINDGJ != FAGMGGJEEDO.OOHGMMINDGJ)
		{
			return false;
		}
		if (MBFMPGDLIKN != FAGMGGJEEDO.MBFMPGDLIKN)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (OOHGMMINDGJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OOHGMMINDGJ);
		}
		if (MBFMPGDLIKN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MBFMPGDLIKN);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public FNOAMICEFEA Clone()
	{
		return new FNOAMICEFEA(this);
	}
}
