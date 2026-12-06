using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class ANBALABFIBJ : FNJFJGIKAEC, IMessage<ANBALABFIBJ>, IMessage, IEquatable<ANBALABFIBJ>, IDeepCloneable<ANBALABFIBJ>
{
	private static readonly MessageParser<ANBALABFIBJ> MMNJJHHIGGP = new MessageParser<ANBALABFIBJ>(() => new ANBALABFIBJ());

	public const int LBCOHOHLAIF = 1;

	private uint NADGKPJMGLO;

	public const int BADHNPBLCED = 2;

	private uint LJCIAGCAIDH;

	[DebuggerNonUserCode]
	public static MessageParser<ANBALABFIBJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyMessageboardFeatureReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint OIFBAKHPBMN
	{
		get
		{
			return NADGKPJMGLO;
		}
		set
		{
			NADGKPJMGLO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KCLNHFELMPA
	{
		get
		{
			return LJCIAGCAIDH;
		}
		set
		{
			LJCIAGCAIDH = value;
		}
	}

	public uint MOPNJLPPHFE => OIFBAKHPBMN;

	public uint OBMOLPPDAGM => KCLNHFELMPA;

	[DebuggerNonUserCode]
	public void MergeFrom(ANBALABFIBJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OIFBAKHPBMN != 0)
			{
				OIFBAKHPBMN = FAGMGGJEEDO.OIFBAKHPBMN;
			}
			if (FAGMGGJEEDO.KCLNHFELMPA != 0)
			{
				KCLNHFELMPA = FAGMGGJEEDO.KCLNHFELMPA;
			}
		}
	}

	public override long GetID()
	{
		return OIFBAKHPBMN;
	}

	[DebuggerNonUserCode]
	public ANBALABFIBJ Clone()
	{
		return new ANBALABFIBJ(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ANBALABFIBJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public ANBALABFIBJ()
	{
	}

	[DebuggerNonUserCode]
	public ANBALABFIBJ(ANBALABFIBJ FAGMGGJEEDO)
		: this()
	{
		NADGKPJMGLO = FAGMGGJEEDO.NADGKPJMGLO;
		LJCIAGCAIDH = FAGMGGJEEDO.LJCIAGCAIDH;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OIFBAKHPBMN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIFBAKHPBMN);
		}
		if (KCLNHFELMPA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KCLNHFELMPA);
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
				OIFBAKHPBMN = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				KCLNHFELMPA = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (OIFBAKHPBMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OIFBAKHPBMN);
		}
		if (KCLNHFELMPA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KCLNHFELMPA);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OIFBAKHPBMN != 0)
		{
			num ^= OIFBAKHPBMN.GetHashCode();
		}
		if (KCLNHFELMPA != 0)
		{
			num ^= KCLNHFELMPA.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(ANBALABFIBJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OIFBAKHPBMN != FAGMGGJEEDO.OIFBAKHPBMN)
		{
			return false;
		}
		if (KCLNHFELMPA != FAGMGGJEEDO.KCLNHFELMPA)
		{
			return false;
		}
		return true;
	}
}
