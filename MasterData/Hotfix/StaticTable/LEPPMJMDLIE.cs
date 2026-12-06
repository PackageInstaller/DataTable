using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LEPPMJMDLIE : FNJFJGIKAEC, IMessage<LEPPMJMDLIE>, IMessage, IEquatable<LEPPMJMDLIE>, IDeepCloneable<LEPPMJMDLIE>
{
	private static readonly MessageParser<LEPPMJMDLIE> MMNJJHHIGGP = new MessageParser<LEPPMJMDLIE>(() => new LEPPMJMDLIE());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int EGNGEMHCMBB = 2;

	private uint PLFCLLKMDDB;

	public const int KHLIHJLCFEA = 3;

	private static readonly FieldCodec<double> KBEDPBEEAOB = FieldCodec.ForDouble(26u);

	private readonly RepeatedField<double> NPMJBKOMNBO = new RepeatedField<double>();

	public const int PKBLKPDJGBO = 4;

	private static readonly FieldCodec<double> FPBDFJMJKLE = FieldCodec.ForDouble(34u);

	private readonly RepeatedField<double> CHOFPOJFEED = new RepeatedField<double>();

	public const int JJIINJBMMIG = 5;

	private static readonly FieldCodec<double> PNKJCFEDNKF = FieldCodec.ForDouble(42u);

	private readonly RepeatedField<double> KABADDEFOEH = new RepeatedField<double>();

	public const int FFADALLOPFH = 6;

	private static readonly FieldCodec<double> FDHMKMJCNNG = FieldCodec.ForDouble(50u);

	private readonly RepeatedField<double> BFKIJFPFLLB = new RepeatedField<double>();

	[DebuggerNonUserCode]
	public static MessageParser<LEPPMJMDLIE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyPlantDecoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint LJDCDLNDFIP
	{
		get
		{
			return PLFCLLKMDDB;
		}
		set
		{
			PLFCLLKMDDB = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<double> OMOEJCDELDP => NPMJBKOMNBO;

	[DebuggerNonUserCode]
	public RepeatedField<double> EKCPIGOCDAK => CHOFPOJFEED;

	[DebuggerNonUserCode]
	public RepeatedField<double> NFKDCJBKGPI => KABADDEFOEH;

	[DebuggerNonUserCode]
	public RepeatedField<double> FKDFJLILEJC => BFKIJFPFLLB;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint DKCCCEBJICB => LJDCDLNDFIP;

	public RepeatedField<double> OLFDGJNMBBB => OMOEJCDELDP;

	public RepeatedField<double> MBENOFMFPCL => EKCPIGOCDAK;

	public RepeatedField<double> NBGEMHEBIJO => NFKDCJBKGPI;

	public RepeatedField<double> AFIFDOPFHNK => FKDFJLILEJC;

	[DebuggerNonUserCode]
	public LEPPMJMDLIE Clone()
	{
		return new LEPPMJMDLIE(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(LEPPMJMDLIE FAGMGGJEEDO)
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
		if (LJDCDLNDFIP != FAGMGGJEEDO.LJDCDLNDFIP)
		{
			return false;
		}
		if (!NPMJBKOMNBO.Equals(FAGMGGJEEDO.NPMJBKOMNBO))
		{
			return false;
		}
		if (!CHOFPOJFEED.Equals(FAGMGGJEEDO.CHOFPOJFEED))
		{
			return false;
		}
		if (!KABADDEFOEH.Equals(FAGMGGJEEDO.KABADDEFOEH))
		{
			return false;
		}
		if (!BFKIJFPFLLB.Equals(FAGMGGJEEDO.BFKIJFPFLLB))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LEPPMJMDLIE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.LJDCDLNDFIP != 0)
			{
				LJDCDLNDFIP = FAGMGGJEEDO.LJDCDLNDFIP;
			}
			NPMJBKOMNBO.Add(FAGMGGJEEDO.NPMJBKOMNBO);
			CHOFPOJFEED.Add(FAGMGGJEEDO.CHOFPOJFEED);
			KABADDEFOEH.Add(FAGMGGJEEDO.KABADDEFOEH);
			BFKIJFPFLLB.Add(FAGMGGJEEDO.BFKIJFPFLLB);
		}
	}

	[DebuggerNonUserCode]
	public LEPPMJMDLIE()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (LJDCDLNDFIP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LJDCDLNDFIP);
		}
		num += NPMJBKOMNBO.CalculateSize(KBEDPBEEAOB);
		num += CHOFPOJFEED.CalculateSize(FPBDFJMJKLE);
		num += KABADDEFOEH.CalculateSize(PNKJCFEDNKF);
		return num + BFKIJFPFLLB.CalculateSize(FDHMKMJCNNG);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LEPPMJMDLIE);
	}

	[DebuggerNonUserCode]
	public LEPPMJMDLIE(LEPPMJMDLIE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PLFCLLKMDDB = FAGMGGJEEDO.PLFCLLKMDDB;
		NPMJBKOMNBO = FAGMGGJEEDO.NPMJBKOMNBO.Clone();
		CHOFPOJFEED = FAGMGGJEEDO.CHOFPOJFEED.Clone();
		KABADDEFOEH = FAGMGGJEEDO.KABADDEFOEH.Clone();
		BFKIJFPFLLB = FAGMGGJEEDO.BFKIJFPFLLB.Clone();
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
				LJDCDLNDFIP = NJLELAOLJLP.ReadUInt32();
				break;
			case 25u:
			case 26u:
				NPMJBKOMNBO.AddEntriesFrom(NJLELAOLJLP, KBEDPBEEAOB);
				break;
			case 33u:
			case 34u:
				CHOFPOJFEED.AddEntriesFrom(NJLELAOLJLP, FPBDFJMJKLE);
				break;
			case 41u:
			case 42u:
				KABADDEFOEH.AddEntriesFrom(NJLELAOLJLP, PNKJCFEDNKF);
				break;
			case 49u:
			case 50u:
				BFKIJFPFLLB.AddEntriesFrom(NJLELAOLJLP, FDHMKMJCNNG);
				break;
			}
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
		if (LJDCDLNDFIP != 0)
		{
			num ^= LJDCDLNDFIP.GetHashCode();
		}
		num ^= NPMJBKOMNBO.GetHashCode();
		num ^= CHOFPOJFEED.GetHashCode();
		num ^= KABADDEFOEH.GetHashCode();
		return num ^ BFKIJFPFLLB.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (LJDCDLNDFIP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(LJDCDLNDFIP);
		}
		NPMJBKOMNBO.WriteTo(PIDKCNDGKEF, KBEDPBEEAOB);
		CHOFPOJFEED.WriteTo(PIDKCNDGKEF, FPBDFJMJKLE);
		KABADDEFOEH.WriteTo(PIDKCNDGKEF, PNKJCFEDNKF);
		BFKIJFPFLLB.WriteTo(PIDKCNDGKEF, FDHMKMJCNNG);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
