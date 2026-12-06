using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EKGAEBDFDKJ : FNJFJGIKAEC, IMessage<EKGAEBDFDKJ>, IMessage, IEquatable<EKGAEBDFDKJ>, IDeepCloneable<EKGAEBDFDKJ>
{
	private static readonly MessageParser<EKGAEBDFDKJ> MMNJJHHIGGP = new MessageParser<EKGAEBDFDKJ>(() => new EKGAEBDFDKJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CDHAHFHMKMJ = 2;

	private string KAEDFKPDEKH = "";

	public const int OELKIHECDGL = 3;

	private static readonly FieldCodec<uint> LGLHGDEGEIM = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> PFACPHILMDF = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<EKGAEBDFDKJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LoungeEmotionReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string OJBADDCFKGM
	{
		get
		{
			return KAEDFKPDEKH;
		}
		set
		{
			KAEDFKPDEKH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> JFHEGOJKCFF => PFACPHILMDF;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string OEHBJHOIKDN => OJBADDCFKGM;

	public RepeatedField<uint> PBJCLMNNJMN => JFHEGOJKCFF;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (OJBADDCFKGM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(OJBADDCFKGM);
		}
		PFACPHILMDF.WriteTo(PIDKCNDGKEF, LGLHGDEGEIM);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (OJBADDCFKGM.Length != 0)
		{
			num ^= OJBADDCFKGM.GetHashCode();
		}
		return num ^ PFACPHILMDF.GetHashCode();
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(EKGAEBDFDKJ FAGMGGJEEDO)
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
		if (OJBADDCFKGM != FAGMGGJEEDO.OJBADDCFKGM)
		{
			return false;
		}
		if (!PFACPHILMDF.Equals(FAGMGGJEEDO.PFACPHILMDF))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EKGAEBDFDKJ);
	}

	[DebuggerNonUserCode]
	public EKGAEBDFDKJ(EKGAEBDFDKJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KAEDFKPDEKH = FAGMGGJEEDO.KAEDFKPDEKH;
		PFACPHILMDF = FAGMGGJEEDO.PFACPHILMDF.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (OJBADDCFKGM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OJBADDCFKGM);
		}
		return num + PFACPHILMDF.CalculateSize(LGLHGDEGEIM);
	}

	[DebuggerNonUserCode]
	public EKGAEBDFDKJ Clone()
	{
		return new EKGAEBDFDKJ(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EKGAEBDFDKJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.OJBADDCFKGM.Length != 0)
			{
				OJBADDCFKGM = FAGMGGJEEDO.OJBADDCFKGM;
			}
			PFACPHILMDF.Add(FAGMGGJEEDO.PFACPHILMDF);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				OJBADDCFKGM = NJLELAOLJLP.ReadString();
				break;
			case 24u:
			case 26u:
				PFACPHILMDF.AddEntriesFrom(NJLELAOLJLP, LGLHGDEGEIM);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public EKGAEBDFDKJ()
	{
	}
}
