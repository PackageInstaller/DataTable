using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PBBGADFCONH : FNJFJGIKAEC, IMessage<PBBGADFCONH>, IMessage, IEquatable<PBBGADFCONH>, IDeepCloneable<PBBGADFCONH>
{
	private static readonly MessageParser<PBBGADFCONH> MMNJJHHIGGP = new MessageParser<PBBGADFCONH>(() => new PBBGADFCONH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HFNEDOLDPOE = 2;

	private uint JCJCNHJNLHA;

	public const int AHIIGKAKOEP = 3;

	private uint ICJFMKKBMCI;

	public const int EHNCHFHHLOA = 4;

	private JPKBLHJDOAI CNIPJGDNKCI;

	public const int MHMKHLLBLAG = 5;

	private uint BBFMEGMPIEK;

	public const int IMMFONAPNND = 6;

	private static readonly FieldCodec<uint> JBPABMOLGBB = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> AJCIMNFLBOJ = new RepeatedField<uint>();

	public const int KHJLDEGMBPK = 7;

	private uint NONADLJIBJH;

	public const int GGKFBHKANLA = 8;

	private uint ANIGEPFCIAD;

	public const int ENKEAJJFBOI = 9;

	private static readonly FieldCodec<uint> NAOJECFCDPO = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> LMEHGECIPPP = new RepeatedField<uint>();

	public const int KOABFHKDIBJ = 10;

	private static readonly FieldCodec<uint> OMFOOHJNBNL = FieldCodec.ForUInt32(82u);

	private readonly RepeatedField<uint> PBINDHDFHEN = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<PBBGADFCONH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Rouge2ExtraChallengeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BJHCINKIEBB
	{
		get
		{
			return JCJCNHJNLHA;
		}
		set
		{
			JCJCNHJNLHA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JFDCJHCLCCB
	{
		get
		{
			return ICJFMKKBMCI;
		}
		set
		{
			ICJFMKKBMCI = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI PKODEHJJAIN
	{
		get
		{
			return CNIPJGDNKCI;
		}
		set
		{
			CNIPJGDNKCI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KKGEHCPMFDC
	{
		get
		{
			return BBFMEGMPIEK;
		}
		set
		{
			BBFMEGMPIEK = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> KPHGCMCDADK => AJCIMNFLBOJ;

	[DebuggerNonUserCode]
	public uint IEHIOEDNFAH
	{
		get
		{
			return NONADLJIBJH;
		}
		set
		{
			NONADLJIBJH = value;
		}
	}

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
	public RepeatedField<uint> LFGKLDPELDJ => LMEHGECIPPP;

	[DebuggerNonUserCode]
	public RepeatedField<uint> DCBHIHAFNEF => PBINDHDFHEN;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public uint LKKDKMMMOKM => JFDCJHCLCCB;

	public JPKBLHJDOAI LOLMNEAPMIO => PKODEHJJAIN;

	public uint IEELGIJIDAL => KKGEHCPMFDC;

	public RepeatedField<uint> GOGMGFOODGG => KPHGCMCDADK;

	public uint HDLBLNMJEIF => IEHIOEDNFAH;

	public uint JJDBINEHHEK => CBLHHMLLKCE;

	public RepeatedField<uint> BFMLOLHOLPC => LFGKLDPELDJ;

	public RepeatedField<uint> HNOAIAGGOGA => DCBHIHAFNEF;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public PBBGADFCONH(PBBGADFCONH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		ICJFMKKBMCI = FAGMGGJEEDO.ICJFMKKBMCI;
		PKODEHJJAIN = ((FAGMGGJEEDO.CNIPJGDNKCI != null) ? FAGMGGJEEDO.PKODEHJJAIN.Clone() : null);
		BBFMEGMPIEK = FAGMGGJEEDO.BBFMEGMPIEK;
		AJCIMNFLBOJ = FAGMGGJEEDO.AJCIMNFLBOJ.Clone();
		NONADLJIBJH = FAGMGGJEEDO.NONADLJIBJH;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		LMEHGECIPPP = FAGMGGJEEDO.LMEHGECIPPP.Clone();
		PBINDHDFHEN = FAGMGGJEEDO.PBINDHDFHEN.Clone();
	}

	[DebuggerNonUserCode]
	public PBBGADFCONH Clone()
	{
		return new PBBGADFCONH(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PBBGADFCONH);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
		}
		if (JFDCJHCLCCB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JFDCJHCLCCB);
		}
		if (CNIPJGDNKCI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PKODEHJJAIN);
		}
		if (KKGEHCPMFDC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KKGEHCPMFDC);
		}
		num += AJCIMNFLBOJ.CalculateSize(JBPABMOLGBB);
		if (IEHIOEDNFAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEHIOEDNFAH);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		num += LMEHGECIPPP.CalculateSize(NAOJECFCDPO);
		return num + PBINDHDFHEN.CalculateSize(OMFOOHJNBNL);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PBBGADFCONH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BJHCINKIEBB != 0)
		{
			BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
		}
		if (FAGMGGJEEDO.JFDCJHCLCCB != 0)
		{
			JFDCJHCLCCB = FAGMGGJEEDO.JFDCJHCLCCB;
		}
		if (FAGMGGJEEDO.CNIPJGDNKCI != null)
		{
			if (CNIPJGDNKCI == null)
			{
				CNIPJGDNKCI = new JPKBLHJDOAI();
			}
			PKODEHJJAIN.MergeFrom(FAGMGGJEEDO.PKODEHJJAIN);
		}
		if (FAGMGGJEEDO.KKGEHCPMFDC != 0)
		{
			KKGEHCPMFDC = FAGMGGJEEDO.KKGEHCPMFDC;
		}
		AJCIMNFLBOJ.Add(FAGMGGJEEDO.AJCIMNFLBOJ);
		if (FAGMGGJEEDO.IEHIOEDNFAH != 0)
		{
			IEHIOEDNFAH = FAGMGGJEEDO.IEHIOEDNFAH;
		}
		if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
		{
			CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
		}
		LMEHGECIPPP.Add(FAGMGGJEEDO.LMEHGECIPPP);
		PBINDHDFHEN.Add(FAGMGGJEEDO.PBINDHDFHEN);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		if (JFDCJHCLCCB != 0)
		{
			num ^= JFDCJHCLCCB.GetHashCode();
		}
		if (CNIPJGDNKCI != null)
		{
			num ^= PKODEHJJAIN.GetHashCode();
		}
		if (KKGEHCPMFDC != 0)
		{
			num ^= KKGEHCPMFDC.GetHashCode();
		}
		num ^= AJCIMNFLBOJ.GetHashCode();
		if (IEHIOEDNFAH != 0)
		{
			num ^= IEHIOEDNFAH.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		num ^= LMEHGECIPPP.GetHashCode();
		return num ^ PBINDHDFHEN.GetHashCode();
	}

	[DebuggerNonUserCode]
	public PBBGADFCONH()
	{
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
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BJHCINKIEBB);
		}
		if (JFDCJHCLCCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(JFDCJHCLCCB);
		}
		if (CNIPJGDNKCI != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(PKODEHJJAIN);
		}
		if (KKGEHCPMFDC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(KKGEHCPMFDC);
		}
		AJCIMNFLBOJ.WriteTo(PIDKCNDGKEF, JBPABMOLGBB);
		if (IEHIOEDNFAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(IEHIOEDNFAH);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		LMEHGECIPPP.WriteTo(PIDKCNDGKEF, NAOJECFCDPO);
		PBINDHDFHEN.WriteTo(PIDKCNDGKEF, OMFOOHJNBNL);
	}

	[DebuggerNonUserCode]
	public bool Equals(PBBGADFCONH FAGMGGJEEDO)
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
		if (BJHCINKIEBB != FAGMGGJEEDO.BJHCINKIEBB)
		{
			return false;
		}
		if (JFDCJHCLCCB != FAGMGGJEEDO.JFDCJHCLCCB)
		{
			return false;
		}
		if (!object.Equals(PKODEHJJAIN, FAGMGGJEEDO.PKODEHJJAIN))
		{
			return false;
		}
		if (KKGEHCPMFDC != FAGMGGJEEDO.KKGEHCPMFDC)
		{
			return false;
		}
		if (!AJCIMNFLBOJ.Equals(FAGMGGJEEDO.AJCIMNFLBOJ))
		{
			return false;
		}
		if (IEHIOEDNFAH != FAGMGGJEEDO.IEHIOEDNFAH)
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (!LMEHGECIPPP.Equals(FAGMGGJEEDO.LMEHGECIPPP))
		{
			return false;
		}
		if (!PBINDHDFHEN.Equals(FAGMGGJEEDO.PBINDHDFHEN))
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
				BJHCINKIEBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				JFDCJHCLCCB = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				if (CNIPJGDNKCI == null)
				{
					CNIPJGDNKCI = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(CNIPJGDNKCI);
				break;
			case 40u:
				KKGEHCPMFDC = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
			case 50u:
				AJCIMNFLBOJ.AddEntriesFrom(NJLELAOLJLP, JBPABMOLGBB);
				break;
			case 56u:
				IEHIOEDNFAH = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
			case 74u:
				LMEHGECIPPP.AddEntriesFrom(NJLELAOLJLP, NAOJECFCDPO);
				break;
			case 80u:
			case 82u:
				PBINDHDFHEN.AddEntriesFrom(NJLELAOLJLP, OMFOOHJNBNL);
				break;
			}
		}
	}
}
