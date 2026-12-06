using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BHLOEMOPIOJ : FNJFJGIKAEC, IMessage<BHLOEMOPIOJ>, IMessage, IEquatable<BHLOEMOPIOJ>, IDeepCloneable<BHLOEMOPIOJ>
{
	private static readonly MessageParser<BHLOEMOPIOJ> MMNJJHHIGGP = new MessageParser<BHLOEMOPIOJ>(() => new BHLOEMOPIOJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HAHJCKNALJB = 2;

	private JPKBLHJDOAI MLDGNPGHBOP;

	public const int IFGMDDMHFMJ = 3;

	private uint AHCGDGMEKII;

	public const int MPNKCMFKADA = 4;

	private string EOFMBLHEDJO = "";

	public const int NBPMCOELNOL = 5;

	private static readonly FieldCodec<uint> LHDGKLINNPL = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> FFNJIJODKJB = new RepeatedField<uint>();

	public const int JHNFLJGMLJN = 6;

	private uint OCCELBOOKHD;

	public const int HFCLMABCHHB = 7;

	private static readonly FieldCodec<uint> BADDBDBMAHG = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> GLFCJHNHMDG = new RepeatedField<uint>();

	public const int PJFKLNEFGGI = 8;

	private uint GHBLNNPKJIB;

	public const int IFLAIJMBCOE = 9;

	private string DJNNLILANDA = "";

	public const int EAOCPIOAAIL = 10;

	private uint BOMOCDMIHJH;

	public const int OMCECJLKAKA = 11;

	private static readonly FieldCodec<uint> APEPOACOIOE = FieldCodec.ForUInt32(90u);

	private readonly RepeatedField<uint> AOJEBELKCGG = new RepeatedField<uint>();

	public const int NKKHBODHICI = 12;

	private uint LGOFCBLDHPC;

	public const int HHAMEOHDAJF = 13;

	private string PHDFIEFAIKO = "";

	[DebuggerNonUserCode]
	public static MessageParser<BHLOEMOPIOJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovPoiEventReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI ABLCKAODLNM
	{
		get
		{
			return MLDGNPGHBOP;
		}
		set
		{
			MLDGNPGHBOP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AMDCKFGLGJF
	{
		get
		{
			return AHCGDGMEKII;
		}
		set
		{
			AHCGDGMEKII = value;
		}
	}

	[DebuggerNonUserCode]
	public string EACPIODOGJB
	{
		get
		{
			return EOFMBLHEDJO;
		}
		set
		{
			EOFMBLHEDJO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJCGPMOFDMI => FFNJIJODKJB;

	[DebuggerNonUserCode]
	public uint FHGFCABIMMN
	{
		get
		{
			return OCCELBOOKHD;
		}
		set
		{
			OCCELBOOKHD = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> DFDGMMHKHGI => GLFCJHNHMDG;

	[DebuggerNonUserCode]
	public uint KJEOKHODGJG
	{
		get
		{
			return GHBLNNPKJIB;
		}
		set
		{
			GHBLNNPKJIB = value;
		}
	}

	[DebuggerNonUserCode]
	public string ICBMOLFPHOF
	{
		get
		{
			return DJNNLILANDA;
		}
		set
		{
			DJNNLILANDA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint ECFJNJHLJDG
	{
		get
		{
			return BOMOCDMIHJH;
		}
		set
		{
			BOMOCDMIHJH = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> KLOAHFAOKCP => AOJEBELKCGG;

	[DebuggerNonUserCode]
	public uint BCODDKCPLHH
	{
		get
		{
			return LGOFCBLDHPC;
		}
		set
		{
			LGOFCBLDHPC = value;
		}
	}

	[DebuggerNonUserCode]
	public string CMNFNBBGKIG
	{
		get
		{
			return PHDFIEFAIKO;
		}
		set
		{
			PHDFIEFAIKO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI OBDIMOACNBE => ABLCKAODLNM;

	public uint OJBCICLPBKE => AMDCKFGLGJF;

	public string HMNKCKFMFCH => EACPIODOGJB;

	public RepeatedField<uint> LHHJHCLCGNC => BJCGPMOFDMI;

	public uint MKLGCENPBKL => FHGFCABIMMN;

	public RepeatedField<uint> BGKLMAGPOJP => DFDGMMHKHGI;

	public uint DJBFJOBJEHN => KJEOKHODGJG;

	public string MLIFPOFBLAD => ICBMOLFPHOF;

	public uint HIDMHKCBMGC => ECFJNJHLJDG;

	public RepeatedField<uint> ALIEKLKFKJL => KLOAHFAOKCP;

	public uint NPGBDLEIDIM => BCODDKCPLHH;

	public string KAOHNIEIBPF => CMNFNBBGKIG;

	[DebuggerNonUserCode]
	public BHLOEMOPIOJ Clone()
	{
		return new BHLOEMOPIOJ(this);
	}

	[DebuggerNonUserCode]
	public BHLOEMOPIOJ(BHLOEMOPIOJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ABLCKAODLNM = ((FAGMGGJEEDO.MLDGNPGHBOP != null) ? FAGMGGJEEDO.ABLCKAODLNM.Clone() : null);
		AHCGDGMEKII = FAGMGGJEEDO.AHCGDGMEKII;
		EOFMBLHEDJO = FAGMGGJEEDO.EOFMBLHEDJO;
		FFNJIJODKJB = FAGMGGJEEDO.FFNJIJODKJB.Clone();
		OCCELBOOKHD = FAGMGGJEEDO.OCCELBOOKHD;
		GLFCJHNHMDG = FAGMGGJEEDO.GLFCJHNHMDG.Clone();
		GHBLNNPKJIB = FAGMGGJEEDO.GHBLNNPKJIB;
		DJNNLILANDA = FAGMGGJEEDO.DJNNLILANDA;
		BOMOCDMIHJH = FAGMGGJEEDO.BOMOCDMIHJH;
		AOJEBELKCGG = FAGMGGJEEDO.AOJEBELKCGG.Clone();
		LGOFCBLDHPC = FAGMGGJEEDO.LGOFCBLDHPC;
		PHDFIEFAIKO = FAGMGGJEEDO.PHDFIEFAIKO;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
				if (MLDGNPGHBOP == null)
				{
					MLDGNPGHBOP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(MLDGNPGHBOP);
				break;
			case 24u:
				AMDCKFGLGJF = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				EACPIODOGJB = NJLELAOLJLP.ReadString();
				break;
			case 40u:
			case 42u:
				FFNJIJODKJB.AddEntriesFrom(NJLELAOLJLP, LHDGKLINNPL);
				break;
			case 48u:
				FHGFCABIMMN = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
			case 58u:
				GLFCJHNHMDG.AddEntriesFrom(NJLELAOLJLP, BADDBDBMAHG);
				break;
			case 64u:
				KJEOKHODGJG = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				ICBMOLFPHOF = NJLELAOLJLP.ReadString();
				break;
			case 80u:
				ECFJNJHLJDG = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
			case 90u:
				AOJEBELKCGG.AddEntriesFrom(NJLELAOLJLP, APEPOACOIOE);
				break;
			case 96u:
				BCODDKCPLHH = NJLELAOLJLP.ReadUInt32();
				break;
			case 106u:
				CMNFNBBGKIG = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public BHLOEMOPIOJ()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BHLOEMOPIOJ);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (MLDGNPGHBOP != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(ABLCKAODLNM);
		}
		if (AMDCKFGLGJF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(AMDCKFGLGJF);
		}
		if (EACPIODOGJB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(EACPIODOGJB);
		}
		FFNJIJODKJB.WriteTo(PIDKCNDGKEF, LHDGKLINNPL);
		if (FHGFCABIMMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(FHGFCABIMMN);
		}
		GLFCJHNHMDG.WriteTo(PIDKCNDGKEF, BADDBDBMAHG);
		if (KJEOKHODGJG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(KJEOKHODGJG);
		}
		if (ICBMOLFPHOF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(ICBMOLFPHOF);
		}
		if (ECFJNJHLJDG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(ECFJNJHLJDG);
		}
		AOJEBELKCGG.WriteTo(PIDKCNDGKEF, APEPOACOIOE);
		if (BCODDKCPLHH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(BCODDKCPLHH);
		}
		if (CMNFNBBGKIG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteString(CMNFNBBGKIG);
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
		if (MLDGNPGHBOP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ABLCKAODLNM);
		}
		if (AMDCKFGLGJF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AMDCKFGLGJF);
		}
		if (EACPIODOGJB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EACPIODOGJB);
		}
		num += FFNJIJODKJB.CalculateSize(LHDGKLINNPL);
		if (FHGFCABIMMN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHGFCABIMMN);
		}
		num += GLFCJHNHMDG.CalculateSize(BADDBDBMAHG);
		if (KJEOKHODGJG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KJEOKHODGJG);
		}
		if (ICBMOLFPHOF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ICBMOLFPHOF);
		}
		if (ECFJNJHLJDG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ECFJNJHLJDG);
		}
		num += AOJEBELKCGG.CalculateSize(APEPOACOIOE);
		if (BCODDKCPLHH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BCODDKCPLHH);
		}
		if (CMNFNBBGKIG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CMNFNBBGKIG);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MLDGNPGHBOP != null)
		{
			num ^= ABLCKAODLNM.GetHashCode();
		}
		if (AMDCKFGLGJF != 0)
		{
			num ^= AMDCKFGLGJF.GetHashCode();
		}
		if (EACPIODOGJB.Length != 0)
		{
			num ^= EACPIODOGJB.GetHashCode();
		}
		num ^= FFNJIJODKJB.GetHashCode();
		if (FHGFCABIMMN != 0)
		{
			num ^= FHGFCABIMMN.GetHashCode();
		}
		num ^= GLFCJHNHMDG.GetHashCode();
		if (KJEOKHODGJG != 0)
		{
			num ^= KJEOKHODGJG.GetHashCode();
		}
		if (ICBMOLFPHOF.Length != 0)
		{
			num ^= ICBMOLFPHOF.GetHashCode();
		}
		if (ECFJNJHLJDG != 0)
		{
			num ^= ECFJNJHLJDG.GetHashCode();
		}
		num ^= AOJEBELKCGG.GetHashCode();
		if (BCODDKCPLHH != 0)
		{
			num ^= BCODDKCPLHH.GetHashCode();
		}
		if (CMNFNBBGKIG.Length != 0)
		{
			num ^= CMNFNBBGKIG.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(BHLOEMOPIOJ FAGMGGJEEDO)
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
		if (!object.Equals(ABLCKAODLNM, FAGMGGJEEDO.ABLCKAODLNM))
		{
			return false;
		}
		if (AMDCKFGLGJF != FAGMGGJEEDO.AMDCKFGLGJF)
		{
			return false;
		}
		if (EACPIODOGJB != FAGMGGJEEDO.EACPIODOGJB)
		{
			return false;
		}
		if (!FFNJIJODKJB.Equals(FAGMGGJEEDO.FFNJIJODKJB))
		{
			return false;
		}
		if (FHGFCABIMMN != FAGMGGJEEDO.FHGFCABIMMN)
		{
			return false;
		}
		if (!GLFCJHNHMDG.Equals(FAGMGGJEEDO.GLFCJHNHMDG))
		{
			return false;
		}
		if (KJEOKHODGJG != FAGMGGJEEDO.KJEOKHODGJG)
		{
			return false;
		}
		if (ICBMOLFPHOF != FAGMGGJEEDO.ICBMOLFPHOF)
		{
			return false;
		}
		if (ECFJNJHLJDG != FAGMGGJEEDO.ECFJNJHLJDG)
		{
			return false;
		}
		if (!AOJEBELKCGG.Equals(FAGMGGJEEDO.AOJEBELKCGG))
		{
			return false;
		}
		if (BCODDKCPLHH != FAGMGGJEEDO.BCODDKCPLHH)
		{
			return false;
		}
		if (CMNFNBBGKIG != FAGMGGJEEDO.CMNFNBBGKIG)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BHLOEMOPIOJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.MLDGNPGHBOP != null)
		{
			if (MLDGNPGHBOP == null)
			{
				MLDGNPGHBOP = new JPKBLHJDOAI();
			}
			ABLCKAODLNM.MergeFrom(FAGMGGJEEDO.ABLCKAODLNM);
		}
		if (FAGMGGJEEDO.AMDCKFGLGJF != 0)
		{
			AMDCKFGLGJF = FAGMGGJEEDO.AMDCKFGLGJF;
		}
		if (FAGMGGJEEDO.EACPIODOGJB.Length != 0)
		{
			EACPIODOGJB = FAGMGGJEEDO.EACPIODOGJB;
		}
		FFNJIJODKJB.Add(FAGMGGJEEDO.FFNJIJODKJB);
		if (FAGMGGJEEDO.FHGFCABIMMN != 0)
		{
			FHGFCABIMMN = FAGMGGJEEDO.FHGFCABIMMN;
		}
		GLFCJHNHMDG.Add(FAGMGGJEEDO.GLFCJHNHMDG);
		if (FAGMGGJEEDO.KJEOKHODGJG != 0)
		{
			KJEOKHODGJG = FAGMGGJEEDO.KJEOKHODGJG;
		}
		if (FAGMGGJEEDO.ICBMOLFPHOF.Length != 0)
		{
			ICBMOLFPHOF = FAGMGGJEEDO.ICBMOLFPHOF;
		}
		if (FAGMGGJEEDO.ECFJNJHLJDG != 0)
		{
			ECFJNJHLJDG = FAGMGGJEEDO.ECFJNJHLJDG;
		}
		AOJEBELKCGG.Add(FAGMGGJEEDO.AOJEBELKCGG);
		if (FAGMGGJEEDO.BCODDKCPLHH != 0)
		{
			BCODDKCPLHH = FAGMGGJEEDO.BCODDKCPLHH;
		}
		if (FAGMGGJEEDO.CMNFNBBGKIG.Length != 0)
		{
			CMNFNBBGKIG = FAGMGGJEEDO.CMNFNBBGKIG;
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
