using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LGNKGDLFGDI : FNJFJGIKAEC, IMessage<LGNKGDLFGDI>, IMessage, IEquatable<LGNKGDLFGDI>, IDeepCloneable<LGNKGDLFGDI>
{
	private static readonly MessageParser<LGNKGDLFGDI> MMNJJHHIGGP = new MessageParser<LGNKGDLFGDI>(() => new LGNKGDLFGDI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GADOFKMMHBD = 2;

	private uint NALBFGDBMIN;

	public const int GJHOEAIHMIP = 3;

	private uint HMAPLHHOAJL;

	public const int CGDFELANMHL = 4;

	private uint CGNHPHLMHFE;

	[DebuggerNonUserCode]
	public static MessageParser<LGNKGDLFGDI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MapTurnRewardReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AIINPCCBPIA
	{
		get
		{
			return NALBFGDBMIN;
		}
		set
		{
			NALBFGDBMIN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ABFOPNOMIKG
	{
		get
		{
			return HMAPLHHOAJL;
		}
		set
		{
			HMAPLHHOAJL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MICDLMMBHPN
	{
		get
		{
			return CGNHPHLMHFE;
		}
		set
		{
			CGNHPHLMHFE = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint OKLNMIIEMLP => AIINPCCBPIA;

	public uint CIKOGMBNGNB => ABFOPNOMIKG;

	public uint IBKCAEOHHKP => MICDLMMBHPN;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LGNKGDLFGDI);
	}

	[DebuggerNonUserCode]
	public LGNKGDLFGDI Clone()
	{
		return new LGNKGDLFGDI(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(LGNKGDLFGDI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (AIINPCCBPIA != FAGMGGJEEDO.AIINPCCBPIA)
		{
			return false;
		}
		if (ABFOPNOMIKG != FAGMGGJEEDO.ABFOPNOMIKG)
		{
			return false;
		}
		if (MICDLMMBHPN != FAGMGGJEEDO.MICDLMMBHPN)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LGNKGDLFGDI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.AIINPCCBPIA != 0)
			{
				AIINPCCBPIA = FAGMGGJEEDO.AIINPCCBPIA;
			}
			if (FAGMGGJEEDO.ABFOPNOMIKG != 0)
			{
				ABFOPNOMIKG = FAGMGGJEEDO.ABFOPNOMIKG;
			}
			if (FAGMGGJEEDO.MICDLMMBHPN != 0)
			{
				MICDLMMBHPN = FAGMGGJEEDO.MICDLMMBHPN;
			}
		}
	}

	[DebuggerNonUserCode]
	public LGNKGDLFGDI(LGNKGDLFGDI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		NALBFGDBMIN = FAGMGGJEEDO.NALBFGDBMIN;
		HMAPLHHOAJL = FAGMGGJEEDO.HMAPLHHOAJL;
		CGNHPHLMHFE = FAGMGGJEEDO.CGNHPHLMHFE;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (AIINPCCBPIA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(AIINPCCBPIA);
		}
		if (ABFOPNOMIKG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(ABFOPNOMIKG);
		}
		if (MICDLMMBHPN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(MICDLMMBHPN);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (AIINPCCBPIA != 0)
		{
			num ^= AIINPCCBPIA.GetHashCode();
		}
		if (ABFOPNOMIKG != 0)
		{
			num ^= ABFOPNOMIKG.GetHashCode();
		}
		if (MICDLMMBHPN != 0)
		{
			num ^= MICDLMMBHPN.GetHashCode();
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				AIINPCCBPIA = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				ABFOPNOMIKG = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				MICDLMMBHPN = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public LGNKGDLFGDI()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (AIINPCCBPIA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AIINPCCBPIA);
		}
		if (ABFOPNOMIKG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ABFOPNOMIKG);
		}
		if (MICDLMMBHPN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MICDLMMBHPN);
		}
		return num;
	}
}
