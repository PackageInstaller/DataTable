using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class AEANICPOPNF : FNJFJGIKAEC, IMessage<AEANICPOPNF>, IMessage, IEquatable<AEANICPOPNF>, IDeepCloneable<AEANICPOPNF>
{
	private static readonly MessageParser<AEANICPOPNF> MMNJJHHIGGP = new MessageParser<AEANICPOPNF>(() => new AEANICPOPNF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int ILBLCIPANDF = 2;

	private uint HEOCBFAABLF;

	public const int LKMFBFFEDAK = 3;

	private uint JIBLHLBHOCC;

	public const int HGDPAEDOMCG = 4;

	private uint NPLJLMHKGDE;

	[DebuggerNonUserCode]
	public static MessageParser<AEANICPOPNF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeBattleReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint CBEDPHCDLPH
	{
		get
		{
			return HEOCBFAABLF;
		}
		set
		{
			HEOCBFAABLF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OIHOGHDOJED
	{
		get
		{
			return NPLJLMHKGDE;
		}
		set
		{
			NPLJLMHKGDE = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint CBJBIEAHDHL => CBEDPHCDLPH;

	public uint AKLDKDNDKIP => GICFPAGICGE;

	public uint HKBKMKOIBMD => OIHOGHDOJED;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				CBEDPHCDLPH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				OIHOGHDOJED = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(AEANICPOPNF FAGMGGJEEDO)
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
		if (CBEDPHCDLPH != FAGMGGJEEDO.CBEDPHCDLPH)
		{
			return false;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (OIHOGHDOJED != FAGMGGJEEDO.OIHOGHDOJED)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public AEANICPOPNF Clone()
	{
		return new AEANICPOPNF(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (CBEDPHCDLPH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBEDPHCDLPH);
		}
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (OIHOGHDOJED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIHOGHDOJED);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public AEANICPOPNF()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AEANICPOPNF);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AEANICPOPNF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.CBEDPHCDLPH != 0)
			{
				CBEDPHCDLPH = FAGMGGJEEDO.CBEDPHCDLPH;
			}
			if (FAGMGGJEEDO.GICFPAGICGE != 0)
			{
				GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
			}
			if (FAGMGGJEEDO.OIHOGHDOJED != 0)
			{
				OIHOGHDOJED = FAGMGGJEEDO.OIHOGHDOJED;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (CBEDPHCDLPH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(CBEDPHCDLPH);
		}
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (OIHOGHDOJED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(OIHOGHDOJED);
		}
	}

	[DebuggerNonUserCode]
	public AEANICPOPNF(AEANICPOPNF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HEOCBFAABLF = FAGMGGJEEDO.HEOCBFAABLF;
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		NPLJLMHKGDE = FAGMGGJEEDO.NPLJLMHKGDE;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (CBEDPHCDLPH != 0)
		{
			num ^= CBEDPHCDLPH.GetHashCode();
		}
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (OIHOGHDOJED != 0)
		{
			num ^= OIHOGHDOJED.GetHashCode();
		}
		return num;
	}
}
