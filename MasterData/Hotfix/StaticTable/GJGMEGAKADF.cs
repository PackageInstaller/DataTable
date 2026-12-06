using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GJGMEGAKADF : FNJFJGIKAEC, IMessage<GJGMEGAKADF>, IMessage, IEquatable<GJGMEGAKADF>, IDeepCloneable<GJGMEGAKADF>
{
	private static readonly MessageParser<GJGMEGAKADF> MMNJJHHIGGP = new MessageParser<GJGMEGAKADF>(() => new GJGMEGAKADF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FDELAJOIECE = 2;

	private uint BFPNPOCNICF;

	public const int OCOGDPOFJIB = 3;

	private uint OOJLOAJKAPJ;

	public const int DCNFLGJOGEB = 4;

	private uint FEMCJHJNAKG;

	public const int EKIKEFIKCAJ = 5;

	private static readonly FieldCodec<double> HHNCGFKLBBF = FieldCodec.ForDouble(42u);

	private readonly RepeatedField<double> GAFCECJMPLB = new RepeatedField<double>();

	[DebuggerNonUserCode]
	public static MessageParser<GJGMEGAKADF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsMainMapReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint FFAHJOPCPBL
	{
		get
		{
			return BFPNPOCNICF;
		}
		set
		{
			BFPNPOCNICF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KOIMMNKCGEE
	{
		get
		{
			return OOJLOAJKAPJ;
		}
		set
		{
			OOJLOAJKAPJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JACFIKDLOMO
	{
		get
		{
			return FEMCJHJNAKG;
		}
		set
		{
			FEMCJHJNAKG = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<double> NHOIFJNFBBJ => GAFCECJMPLB;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PGBOJOIBNEE => FFAHJOPCPBL;

	public uint DDEBGGPJONC => KOIMMNKCGEE;

	public uint CBJCGNFCNFC => JACFIKDLOMO;

	public RepeatedField<double> CIFGCLAPDHI => NHOIFJNFBBJ;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (FFAHJOPCPBL != 0)
		{
			num ^= FFAHJOPCPBL.GetHashCode();
		}
		if (KOIMMNKCGEE != 0)
		{
			num ^= KOIMMNKCGEE.GetHashCode();
		}
		if (JACFIKDLOMO != 0)
		{
			num ^= JACFIKDLOMO.GetHashCode();
		}
		return num ^ GAFCECJMPLB.GetHashCode();
	}

	[DebuggerNonUserCode]
	public GJGMEGAKADF(GJGMEGAKADF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BFPNPOCNICF = FAGMGGJEEDO.BFPNPOCNICF;
		OOJLOAJKAPJ = FAGMGGJEEDO.OOJLOAJKAPJ;
		FEMCJHJNAKG = FAGMGGJEEDO.FEMCJHJNAKG;
		GAFCECJMPLB = FAGMGGJEEDO.GAFCECJMPLB.Clone();
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GJGMEGAKADF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.FFAHJOPCPBL != 0)
			{
				FFAHJOPCPBL = FAGMGGJEEDO.FFAHJOPCPBL;
			}
			if (FAGMGGJEEDO.KOIMMNKCGEE != 0)
			{
				KOIMMNKCGEE = FAGMGGJEEDO.KOIMMNKCGEE;
			}
			if (FAGMGGJEEDO.JACFIKDLOMO != 0)
			{
				JACFIKDLOMO = FAGMGGJEEDO.JACFIKDLOMO;
			}
			GAFCECJMPLB.Add(FAGMGGJEEDO.GAFCECJMPLB);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(GJGMEGAKADF FAGMGGJEEDO)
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
		if (FFAHJOPCPBL != FAGMGGJEEDO.FFAHJOPCPBL)
		{
			return false;
		}
		if (KOIMMNKCGEE != FAGMGGJEEDO.KOIMMNKCGEE)
		{
			return false;
		}
		if (JACFIKDLOMO != FAGMGGJEEDO.JACFIKDLOMO)
		{
			return false;
		}
		if (!GAFCECJMPLB.Equals(FAGMGGJEEDO.GAFCECJMPLB))
		{
			return false;
		}
		return true;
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
				FFAHJOPCPBL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				KOIMMNKCGEE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				JACFIKDLOMO = NJLELAOLJLP.ReadUInt32();
				break;
			case 41u:
			case 42u:
				GAFCECJMPLB.AddEntriesFrom(NJLELAOLJLP, HHNCGFKLBBF);
				break;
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
		if (FFAHJOPCPBL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FFAHJOPCPBL);
		}
		if (KOIMMNKCGEE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(KOIMMNKCGEE);
		}
		if (JACFIKDLOMO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(JACFIKDLOMO);
		}
		GAFCECJMPLB.WriteTo(PIDKCNDGKEF, HHNCGFKLBBF);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public GJGMEGAKADF Clone()
	{
		return new GJGMEGAKADF(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GJGMEGAKADF);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (FFAHJOPCPBL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FFAHJOPCPBL);
		}
		if (KOIMMNKCGEE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KOIMMNKCGEE);
		}
		if (JACFIKDLOMO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JACFIKDLOMO);
		}
		return num + GAFCECJMPLB.CalculateSize(HHNCGFKLBBF);
	}

	[DebuggerNonUserCode]
	public GJGMEGAKADF()
	{
	}
}
