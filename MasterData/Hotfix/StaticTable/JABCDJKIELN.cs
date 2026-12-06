using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JABCDJKIELN : FNJFJGIKAEC, IMessage<JABCDJKIELN>, IMessage, IEquatable<JABCDJKIELN>, IDeepCloneable<JABCDJKIELN>
{
	private static readonly MessageParser<JABCDJKIELN> MMNJJHHIGGP = new MessageParser<JABCDJKIELN>(() => new JABCDJKIELN());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LAJALFJENKH = 2;

	private uint PIHDDFKBLJN;

	public const int HPFJDBMKMJL = 3;

	private uint HAOLLHCHLLG;

	public const int OCGHPKAEPFL = 4;

	private static readonly MapField<uint, uint>.Codec GGDGHMHKKDC = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 34u);

	private readonly MapField<uint, uint> AADOIBGMNHK = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<JABCDJKIELN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PolarityAffixDecomposeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint IILPPJKCLIO
	{
		get
		{
			return PIHDDFKBLJN;
		}
		set
		{
			PIHDDFKBLJN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HDCHGNJBKCA
	{
		get
		{
			return HAOLLHCHLLG;
		}
		set
		{
			HAOLLHCHLLG = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> DNKINNAGKKE => AADOIBGMNHK;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint LLHOLOLDGHL => IILPPJKCLIO;

	public uint IBMBLHCKKJI => HDCHGNJBKCA;

	public MapField<uint, uint> IMBDBDFDNLH => DNKINNAGKKE;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (IILPPJKCLIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IILPPJKCLIO);
		}
		if (HDCHGNJBKCA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HDCHGNJBKCA);
		}
		return num + AADOIBGMNHK.CalculateSize(GGDGHMHKKDC);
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
				IILPPJKCLIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				HDCHGNJBKCA = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				AADOIBGMNHK.AddEntriesFrom(NJLELAOLJLP, GGDGHMHKKDC);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public JABCDJKIELN Clone()
	{
		return new JABCDJKIELN(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (IILPPJKCLIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IILPPJKCLIO);
		}
		if (HDCHGNJBKCA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(HDCHGNJBKCA);
		}
		AADOIBGMNHK.WriteTo(PIDKCNDGKEF, GGDGHMHKKDC);
	}

	[DebuggerNonUserCode]
	public bool Equals(JABCDJKIELN FAGMGGJEEDO)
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
		if (IILPPJKCLIO != FAGMGGJEEDO.IILPPJKCLIO)
		{
			return false;
		}
		if (HDCHGNJBKCA != FAGMGGJEEDO.HDCHGNJBKCA)
		{
			return false;
		}
		if (!DNKINNAGKKE.Equals(FAGMGGJEEDO.DNKINNAGKKE))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public JABCDJKIELN(JABCDJKIELN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PIHDDFKBLJN = FAGMGGJEEDO.PIHDDFKBLJN;
		HAOLLHCHLLG = FAGMGGJEEDO.HAOLLHCHLLG;
		AADOIBGMNHK = FAGMGGJEEDO.AADOIBGMNHK.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JABCDJKIELN);
	}

	[DebuggerNonUserCode]
	public JABCDJKIELN()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (IILPPJKCLIO != 0)
		{
			num ^= IILPPJKCLIO.GetHashCode();
		}
		if (HDCHGNJBKCA != 0)
		{
			num ^= HDCHGNJBKCA.GetHashCode();
		}
		return num ^ DNKINNAGKKE.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JABCDJKIELN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.IILPPJKCLIO != 0)
			{
				IILPPJKCLIO = FAGMGGJEEDO.IILPPJKCLIO;
			}
			if (FAGMGGJEEDO.HDCHGNJBKCA != 0)
			{
				HDCHGNJBKCA = FAGMGGJEEDO.HDCHGNJBKCA;
			}
			AADOIBGMNHK.Add(FAGMGGJEEDO.AADOIBGMNHK);
		}
	}
}
