using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NCGHANHNNMI : FNJFJGIKAEC, IMessage<NCGHANHNNMI>, IMessage, IEquatable<NCGHANHNNMI>, IDeepCloneable<NCGHANHNNMI>
{
	private static readonly MessageParser<NCGHANHNNMI> MMNJJHHIGGP = new MessageParser<NCGHANHNNMI>(() => new NCGHANHNNMI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int JGBAAJDJIOI = 3;

	private static readonly FieldCodec<uint> GOFGDKGDMNP = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> HEBEBFMDEHO = new RepeatedField<uint>();

	public const int EMMLKCHMCCO = 4;

	private static readonly FieldCodec<uint> NIKPKPNBPOH = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> FJOGJGODAFJ = new RepeatedField<uint>();

	public const int KDHNMEAAAAD = 5;

	private string LMAJIOFDFPE = "";

	[DebuggerNonUserCode]
	public static MessageParser<NCGHANHNNMI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovSummonConfigReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> OKGDADKEBFL => HEBEBFMDEHO;

	[DebuggerNonUserCode]
	public RepeatedField<uint> LILPAONBNFH => FJOGJGODAFJ;

	[DebuggerNonUserCode]
	public string BJPHPFFLPPA
	{
		get
		{
			return LMAJIOFDFPE;
		}
		set
		{
			LMAJIOFDFPE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public RepeatedField<uint> OHONBAIHFMB => OKGDADKEBFL;

	public RepeatedField<uint> AAJKFPIHOLH => LILPAONBNFH;

	public string JOKHGFMKLHL => BJPHPFFLPPA;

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
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				HEBEBFMDEHO.AddEntriesFrom(NJLELAOLJLP, GOFGDKGDMNP);
				break;
			case 32u:
			case 34u:
				FJOGJGODAFJ.AddEntriesFrom(NJLELAOLJLP, NIKPKPNBPOH);
				break;
			case 42u:
				BJPHPFFLPPA = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		num += HEBEBFMDEHO.CalculateSize(GOFGDKGDMNP);
		num += FJOGJGODAFJ.CalculateSize(NIKPKPNBPOH);
		if (BJPHPFFLPPA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BJPHPFFLPPA);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NCGHANHNNMI);
	}

	[DebuggerNonUserCode]
	public bool Equals(NCGHANHNNMI FAGMGGJEEDO)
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
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (!HEBEBFMDEHO.Equals(FAGMGGJEEDO.HEBEBFMDEHO))
		{
			return false;
		}
		if (!FJOGJGODAFJ.Equals(FAGMGGJEEDO.FJOGJGODAFJ))
		{
			return false;
		}
		if (BJPHPFFLPPA != FAGMGGJEEDO.BJPHPFFLPPA)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public NCGHANHNNMI(NCGHANHNNMI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		HEBEBFMDEHO = FAGMGGJEEDO.HEBEBFMDEHO.Clone();
		FJOGJGODAFJ = FAGMGGJEEDO.FJOGJGODAFJ.Clone();
		LMAJIOFDFPE = FAGMGGJEEDO.LMAJIOFDFPE;
	}

	[DebuggerNonUserCode]
	public NCGHANHNNMI Clone()
	{
		return new NCGHANHNNMI(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NCGHANHNNMI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			HEBEBFMDEHO.Add(FAGMGGJEEDO.HEBEBFMDEHO);
			FJOGJGODAFJ.Add(FAGMGGJEEDO.FJOGJGODAFJ);
			if (FAGMGGJEEDO.BJPHPFFLPPA.Length != 0)
			{
				BJPHPFFLPPA = FAGMGGJEEDO.BJPHPFFLPPA;
			}
		}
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
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		HEBEBFMDEHO.WriteTo(PIDKCNDGKEF, GOFGDKGDMNP);
		FJOGJGODAFJ.WriteTo(PIDKCNDGKEF, NIKPKPNBPOH);
		if (BJPHPFFLPPA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(BJPHPFFLPPA);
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
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		num ^= HEBEBFMDEHO.GetHashCode();
		num ^= FJOGJGODAFJ.GetHashCode();
		if (BJPHPFFLPPA.Length != 0)
		{
			num ^= BJPHPFFLPPA.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public NCGHANHNNMI()
	{
	}
}
