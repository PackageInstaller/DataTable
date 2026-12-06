using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class MCLNAMIJBBI : FNJFJGIKAEC, IMessage<MCLNAMIJBBI>, IMessage, IEquatable<MCLNAMIJBBI>, IDeepCloneable<MCLNAMIJBBI>
{
	private static readonly MessageParser<MCLNAMIJBBI> MMNJJHHIGGP = new MessageParser<MCLNAMIJBBI>(() => new MCLNAMIJBBI());

	public const int GGKFBHKANLA = 1;

	private uint ANIGEPFCIAD;

	public const int KLKPHAFPALG = 2;

	private uint ECPBALEEJBG;

	public const int DJJLKCGFJJG = 3;

	private uint OFPLMGJOMID;

	public const int FMHMCJBHDFE = 4;

	private uint LOCEMOIDIOG;

	[DebuggerNonUserCode]
	public static MessageParser<MCLNAMIJBBI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StoreAffectionReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint CBLHHMLLKCE
	{
		get
		{
			return ANIGEPFCIAD;
		}
		set
		{
			ANIGEPFCIAD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GDDPNOKPFNF
	{
		get
		{
			return ECPBALEEJBG;
		}
		set
		{
			ECPBALEEJBG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FCBOLMJIFFM
	{
		get
		{
			return OFPLMGJOMID;
		}
		set
		{
			OFPLMGJOMID = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PMJOOFNCDFA
	{
		get
		{
			return LOCEMOIDIOG;
		}
		set
		{
			LOCEMOIDIOG = value;
		}
	}

	public uint JJDBINEHHEK => CBLHHMLLKCE;

	public uint CMKDHMDGECO => GDDPNOKPFNF;

	public uint PIOMEGEHCFA => FCBOLMJIFFM;

	public uint CMAEJDFPKHC => PMJOOFNCDFA;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MCLNAMIJBBI);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (GDDPNOKPFNF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GDDPNOKPFNF);
		}
		if (FCBOLMJIFFM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(FCBOLMJIFFM);
		}
		if (PMJOOFNCDFA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(PMJOOFNCDFA);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (GDDPNOKPFNF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GDDPNOKPFNF);
		}
		if (FCBOLMJIFFM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FCBOLMJIFFM);
		}
		if (PMJOOFNCDFA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PMJOOFNCDFA);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public MCLNAMIJBBI()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(MCLNAMIJBBI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (GDDPNOKPFNF != FAGMGGJEEDO.GDDPNOKPFNF)
		{
			return false;
		}
		if (FCBOLMJIFFM != FAGMGGJEEDO.FCBOLMJIFFM)
		{
			return false;
		}
		if (PMJOOFNCDFA != FAGMGGJEEDO.PMJOOFNCDFA)
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return CBLHHMLLKCE;
	}

	[DebuggerNonUserCode]
	public MCLNAMIJBBI Clone()
	{
		return new MCLNAMIJBBI(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public MCLNAMIJBBI(MCLNAMIJBBI FAGMGGJEEDO)
		: this()
	{
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		ECPBALEEJBG = FAGMGGJEEDO.ECPBALEEJBG;
		OFPLMGJOMID = FAGMGGJEEDO.OFPLMGJOMID;
		LOCEMOIDIOG = FAGMGGJEEDO.LOCEMOIDIOG;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (GDDPNOKPFNF != 0)
		{
			num ^= GDDPNOKPFNF.GetHashCode();
		}
		if (FCBOLMJIFFM != 0)
		{
			num ^= FCBOLMJIFFM.GetHashCode();
		}
		if (PMJOOFNCDFA != 0)
		{
			num ^= PMJOOFNCDFA.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MCLNAMIJBBI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
			{
				CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
			}
			if (FAGMGGJEEDO.GDDPNOKPFNF != 0)
			{
				GDDPNOKPFNF = FAGMGGJEEDO.GDDPNOKPFNF;
			}
			if (FAGMGGJEEDO.FCBOLMJIFFM != 0)
			{
				FCBOLMJIFFM = FAGMGGJEEDO.FCBOLMJIFFM;
			}
			if (FAGMGGJEEDO.PMJOOFNCDFA != 0)
			{
				PMJOOFNCDFA = FAGMGGJEEDO.PMJOOFNCDFA;
			}
		}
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
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				GDDPNOKPFNF = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				FCBOLMJIFFM = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				PMJOOFNCDFA = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
