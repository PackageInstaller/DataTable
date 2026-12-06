using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LLCNGNOEMOF : FNJFJGIKAEC, IMessage<LLCNGNOEMOF>, IMessage, IEquatable<LLCNGNOEMOF>, IDeepCloneable<LLCNGNOEMOF>
{
	private static readonly MessageParser<LLCNGNOEMOF> MMNJJHHIGGP = new MessageParser<LLCNGNOEMOF>(() => new LLCNGNOEMOF());

	public const int JHBFEFMHPED = 1;

	private uint HENJPPGODNL;

	public const int EPGEJBMPCEN = 2;

	private uint MIADNEMCNDF;

	public const int HLJJMKANJLE = 3;

	private uint CIEFPBKPEFO;

	public const int FGAIILIIILA = 4;

	private uint FBBCLANLFGN;

	[DebuggerNonUserCode]
	public static MessageParser<LLCNGNOEMOF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Slg2DzBuffConvertReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint POIKHGGFCEL
	{
		get
		{
			return HENJPPGODNL;
		}
		set
		{
			HENJPPGODNL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LNPNHIJCHEG
	{
		get
		{
			return MIADNEMCNDF;
		}
		set
		{
			MIADNEMCNDF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GJIOAGGGBPM
	{
		get
		{
			return CIEFPBKPEFO;
		}
		set
		{
			CIEFPBKPEFO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IDLMCPFMLDK
	{
		get
		{
			return FBBCLANLFGN;
		}
		set
		{
			FBBCLANLFGN = value;
		}
	}

	public uint EKOFEAINKPP => POIKHGGFCEL;

	public uint NANBJAJPDCN => LNPNHIJCHEG;

	public uint DJCAJEMJFNP => GJIOAGGGBPM;

	public uint DOFNBNGCOIL => IDLMCPFMLDK;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (POIKHGGFCEL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(POIKHGGFCEL);
		}
		if (LNPNHIJCHEG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LNPNHIJCHEG);
		}
		if (GJIOAGGGBPM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GJIOAGGGBPM);
		}
		if (IDLMCPFMLDK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDLMCPFMLDK);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (POIKHGGFCEL != 0)
		{
			num ^= POIKHGGFCEL.GetHashCode();
		}
		if (LNPNHIJCHEG != 0)
		{
			num ^= LNPNHIJCHEG.GetHashCode();
		}
		if (GJIOAGGGBPM != 0)
		{
			num ^= GJIOAGGGBPM.GetHashCode();
		}
		if (IDLMCPFMLDK != 0)
		{
			num ^= IDLMCPFMLDK.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LLCNGNOEMOF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.POIKHGGFCEL != 0)
			{
				POIKHGGFCEL = FAGMGGJEEDO.POIKHGGFCEL;
			}
			if (FAGMGGJEEDO.LNPNHIJCHEG != 0)
			{
				LNPNHIJCHEG = FAGMGGJEEDO.LNPNHIJCHEG;
			}
			if (FAGMGGJEEDO.GJIOAGGGBPM != 0)
			{
				GJIOAGGGBPM = FAGMGGJEEDO.GJIOAGGGBPM;
			}
			if (FAGMGGJEEDO.IDLMCPFMLDK != 0)
			{
				IDLMCPFMLDK = FAGMGGJEEDO.IDLMCPFMLDK;
			}
		}
	}

	[DebuggerNonUserCode]
	public LLCNGNOEMOF(LLCNGNOEMOF FAGMGGJEEDO)
		: this()
	{
		HENJPPGODNL = FAGMGGJEEDO.HENJPPGODNL;
		MIADNEMCNDF = FAGMGGJEEDO.MIADNEMCNDF;
		CIEFPBKPEFO = FAGMGGJEEDO.CIEFPBKPEFO;
		FBBCLANLFGN = FAGMGGJEEDO.FBBCLANLFGN;
	}

	public override long GetID()
	{
		return POIKHGGFCEL;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public LLCNGNOEMOF Clone()
	{
		return new LLCNGNOEMOF(this);
	}

	[DebuggerNonUserCode]
	public LLCNGNOEMOF()
	{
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
				POIKHGGFCEL = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				LNPNHIJCHEG = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				GJIOAGGGBPM = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				IDLMCPFMLDK = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (POIKHGGFCEL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(POIKHGGFCEL);
		}
		if (LNPNHIJCHEG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(LNPNHIJCHEG);
		}
		if (GJIOAGGGBPM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(GJIOAGGGBPM);
		}
		if (IDLMCPFMLDK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(IDLMCPFMLDK);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(LLCNGNOEMOF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (POIKHGGFCEL != FAGMGGJEEDO.POIKHGGFCEL)
		{
			return false;
		}
		if (LNPNHIJCHEG != FAGMGGJEEDO.LNPNHIJCHEG)
		{
			return false;
		}
		if (GJIOAGGGBPM != FAGMGGJEEDO.GJIOAGGGBPM)
		{
			return false;
		}
		if (IDLMCPFMLDK != FAGMGGJEEDO.IDLMCPFMLDK)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LLCNGNOEMOF);
	}
}
