using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FOPAPPOIDCO : FNJFJGIKAEC, IMessage<FOPAPPOIDCO>, IMessage, IEquatable<FOPAPPOIDCO>, IDeepCloneable<FOPAPPOIDCO>
{
	private static readonly MessageParser<FOPAPPOIDCO> MMNJJHHIGGP = new MessageParser<FOPAPPOIDCO>(() => new FOPAPPOIDCO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int BIDPJDLEPGD = 2;

	private int NGFFPLMCNAA;

	public const int CAJDDAOCIDC = 3;

	private static readonly FieldCodec<string> NDNMOJPCHEA = FieldCodec.ForString(26u);

	private readonly RepeatedField<string> JCHABNJLJCA = new RepeatedField<string>();

	public const int OMNPFFPMBBI = 4;

	private int GBGJLECFKKN;

	public const int LBCKMHHEACF = 5;

	private int JMMPDBIAMBJ;

	public const int MLGGJLNGCBE = 6;

	private int MHAOJEJGENI;

	public const int PNKDKDKMFOI = 7;

	private int KDIMNJLIOKB;

	public const int LDMBDOALAKC = 8;

	private int EFMPFLIJEIJ;

	public const int MAAFCEFLKCK = 9;

	private int BOLBODLLIMA;

	public const int DCFAAJMCIIC = 10;

	private int HMIBKCCFGEC;

	public const int MBHNPBDNPPB = 11;

	private int HGODNKLFPHO;

	public const int BIADAHDPEOP = 12;

	private int KKOKFBEBBEP;

	public const int FLJDDHKEAOM = 13;

	private int LGNNPDHOIFD;

	public const int JHGJFEEHAOF = 14;

	private int CIGDOBHICIG;

	public const int HLAJNCJOIIK = 15;

	private int LJPCGNMHMNP;

	[DebuggerNonUserCode]
	public static MessageParser<FOPAPPOIDCO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneBaseReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int IPPIIGEJLDF
	{
		get
		{
			return NGFFPLMCNAA;
		}
		set
		{
			NGFFPLMCNAA = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<string> IIMIDAEJGMN => JCHABNJLJCA;

	[DebuggerNonUserCode]
	public int IOHIHCAABHM
	{
		get
		{
			return GBGJLECFKKN;
		}
		set
		{
			GBGJLECFKKN = value;
		}
	}

	[DebuggerNonUserCode]
	public int EAHMIGEKNFP
	{
		get
		{
			return JMMPDBIAMBJ;
		}
		set
		{
			JMMPDBIAMBJ = value;
		}
	}

	[DebuggerNonUserCode]
	public int KBHMMAECKOB
	{
		get
		{
			return MHAOJEJGENI;
		}
		set
		{
			MHAOJEJGENI = value;
		}
	}

	[DebuggerNonUserCode]
	public int MEEPIOIBDAP
	{
		get
		{
			return KDIMNJLIOKB;
		}
		set
		{
			KDIMNJLIOKB = value;
		}
	}

	[DebuggerNonUserCode]
	public int BFCAOJCLJAN
	{
		get
		{
			return EFMPFLIJEIJ;
		}
		set
		{
			EFMPFLIJEIJ = value;
		}
	}

	[DebuggerNonUserCode]
	public int KIDOEDFPHFC
	{
		get
		{
			return BOLBODLLIMA;
		}
		set
		{
			BOLBODLLIMA = value;
		}
	}

	[DebuggerNonUserCode]
	public int IHKFCEGKHCB
	{
		get
		{
			return HMIBKCCFGEC;
		}
		set
		{
			HMIBKCCFGEC = value;
		}
	}

	[DebuggerNonUserCode]
	public int JNNLFGBEIMJ
	{
		get
		{
			return HGODNKLFPHO;
		}
		set
		{
			HGODNKLFPHO = value;
		}
	}

	[DebuggerNonUserCode]
	public int FDJHMGOBDMN
	{
		get
		{
			return KKOKFBEBBEP;
		}
		set
		{
			KKOKFBEBBEP = value;
		}
	}

	[DebuggerNonUserCode]
	public int BBAJNPBEGGE
	{
		get
		{
			return LGNNPDHOIFD;
		}
		set
		{
			LGNNPDHOIFD = value;
		}
	}

	[DebuggerNonUserCode]
	public int ECDOLNBCHNB
	{
		get
		{
			return CIGDOBHICIG;
		}
		set
		{
			CIGDOBHICIG = value;
		}
	}

	[DebuggerNonUserCode]
	public int PADLNKHPHFD
	{
		get
		{
			return LJPCGNMHMNP;
		}
		set
		{
			LJPCGNMHMNP = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public int JCODJNJMIHL => IPPIIGEJLDF;

	public RepeatedField<string> IJNIFDJLPHD => IIMIDAEJGMN;

	public int OEHGMONBCAJ => IOHIHCAABHM;

	public int GOAIEBGGBOM => EAHMIGEKNFP;

	public int OMDAJJBFJHM => KBHMMAECKOB;

	public int EGAJIHICLON => MEEPIOIBDAP;

	public int DCHAOIJLODE => BFCAOJCLJAN;

	public int BAILLFMCBKN => KIDOEDFPHFC;

	public int HCKCGGPJNIP => IHKFCEGKHCB;

	public int PCEDMHGOPAO => JNNLFGBEIMJ;

	public int PIMMNPKMBDG => FDJHMGOBDMN;

	public int PPFNIKIIHGM => BBAJNPBEGGE;

	public int CIBAHGJBAJM => ECDOLNBCHNB;

	public int KBNNENFDLBP => PADLNKHPHFD;

	[DebuggerNonUserCode]
	public FOPAPPOIDCO()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(FOPAPPOIDCO FAGMGGJEEDO)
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
		if (IPPIIGEJLDF != FAGMGGJEEDO.IPPIIGEJLDF)
		{
			return false;
		}
		if (!JCHABNJLJCA.Equals(FAGMGGJEEDO.JCHABNJLJCA))
		{
			return false;
		}
		if (IOHIHCAABHM != FAGMGGJEEDO.IOHIHCAABHM)
		{
			return false;
		}
		if (EAHMIGEKNFP != FAGMGGJEEDO.EAHMIGEKNFP)
		{
			return false;
		}
		if (KBHMMAECKOB != FAGMGGJEEDO.KBHMMAECKOB)
		{
			return false;
		}
		if (MEEPIOIBDAP != FAGMGGJEEDO.MEEPIOIBDAP)
		{
			return false;
		}
		if (BFCAOJCLJAN != FAGMGGJEEDO.BFCAOJCLJAN)
		{
			return false;
		}
		if (KIDOEDFPHFC != FAGMGGJEEDO.KIDOEDFPHFC)
		{
			return false;
		}
		if (IHKFCEGKHCB != FAGMGGJEEDO.IHKFCEGKHCB)
		{
			return false;
		}
		if (JNNLFGBEIMJ != FAGMGGJEEDO.JNNLFGBEIMJ)
		{
			return false;
		}
		if (FDJHMGOBDMN != FAGMGGJEEDO.FDJHMGOBDMN)
		{
			return false;
		}
		if (BBAJNPBEGGE != FAGMGGJEEDO.BBAJNPBEGGE)
		{
			return false;
		}
		if (ECDOLNBCHNB != FAGMGGJEEDO.ECDOLNBCHNB)
		{
			return false;
		}
		if (PADLNKHPHFD != FAGMGGJEEDO.PADLNKHPHFD)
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
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (IPPIIGEJLDF != 0)
		{
			num ^= IPPIIGEJLDF.GetHashCode();
		}
		num ^= JCHABNJLJCA.GetHashCode();
		if (IOHIHCAABHM != 0)
		{
			num ^= IOHIHCAABHM.GetHashCode();
		}
		if (EAHMIGEKNFP != 0)
		{
			num ^= EAHMIGEKNFP.GetHashCode();
		}
		if (KBHMMAECKOB != 0)
		{
			num ^= KBHMMAECKOB.GetHashCode();
		}
		if (MEEPIOIBDAP != 0)
		{
			num ^= MEEPIOIBDAP.GetHashCode();
		}
		if (BFCAOJCLJAN != 0)
		{
			num ^= BFCAOJCLJAN.GetHashCode();
		}
		if (KIDOEDFPHFC != 0)
		{
			num ^= KIDOEDFPHFC.GetHashCode();
		}
		if (IHKFCEGKHCB != 0)
		{
			num ^= IHKFCEGKHCB.GetHashCode();
		}
		if (JNNLFGBEIMJ != 0)
		{
			num ^= JNNLFGBEIMJ.GetHashCode();
		}
		if (FDJHMGOBDMN != 0)
		{
			num ^= FDJHMGOBDMN.GetHashCode();
		}
		if (BBAJNPBEGGE != 0)
		{
			num ^= BBAJNPBEGGE.GetHashCode();
		}
		if (ECDOLNBCHNB != 0)
		{
			num ^= ECDOLNBCHNB.GetHashCode();
		}
		if (PADLNKHPHFD != 0)
		{
			num ^= PADLNKHPHFD.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FOPAPPOIDCO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.IPPIIGEJLDF != 0)
			{
				IPPIIGEJLDF = FAGMGGJEEDO.IPPIIGEJLDF;
			}
			JCHABNJLJCA.Add(FAGMGGJEEDO.JCHABNJLJCA);
			if (FAGMGGJEEDO.IOHIHCAABHM != 0)
			{
				IOHIHCAABHM = FAGMGGJEEDO.IOHIHCAABHM;
			}
			if (FAGMGGJEEDO.EAHMIGEKNFP != 0)
			{
				EAHMIGEKNFP = FAGMGGJEEDO.EAHMIGEKNFP;
			}
			if (FAGMGGJEEDO.KBHMMAECKOB != 0)
			{
				KBHMMAECKOB = FAGMGGJEEDO.KBHMMAECKOB;
			}
			if (FAGMGGJEEDO.MEEPIOIBDAP != 0)
			{
				MEEPIOIBDAP = FAGMGGJEEDO.MEEPIOIBDAP;
			}
			if (FAGMGGJEEDO.BFCAOJCLJAN != 0)
			{
				BFCAOJCLJAN = FAGMGGJEEDO.BFCAOJCLJAN;
			}
			if (FAGMGGJEEDO.KIDOEDFPHFC != 0)
			{
				KIDOEDFPHFC = FAGMGGJEEDO.KIDOEDFPHFC;
			}
			if (FAGMGGJEEDO.IHKFCEGKHCB != 0)
			{
				IHKFCEGKHCB = FAGMGGJEEDO.IHKFCEGKHCB;
			}
			if (FAGMGGJEEDO.JNNLFGBEIMJ != 0)
			{
				JNNLFGBEIMJ = FAGMGGJEEDO.JNNLFGBEIMJ;
			}
			if (FAGMGGJEEDO.FDJHMGOBDMN != 0)
			{
				FDJHMGOBDMN = FAGMGGJEEDO.FDJHMGOBDMN;
			}
			if (FAGMGGJEEDO.BBAJNPBEGGE != 0)
			{
				BBAJNPBEGGE = FAGMGGJEEDO.BBAJNPBEGGE;
			}
			if (FAGMGGJEEDO.ECDOLNBCHNB != 0)
			{
				ECDOLNBCHNB = FAGMGGJEEDO.ECDOLNBCHNB;
			}
			if (FAGMGGJEEDO.PADLNKHPHFD != 0)
			{
				PADLNKHPHFD = FAGMGGJEEDO.PADLNKHPHFD;
			}
		}
	}

	[DebuggerNonUserCode]
	public FOPAPPOIDCO Clone()
	{
		return new FOPAPPOIDCO(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (IPPIIGEJLDF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(IPPIIGEJLDF);
		}
		JCHABNJLJCA.WriteTo(PIDKCNDGKEF, NDNMOJPCHEA);
		if (IOHIHCAABHM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(IOHIHCAABHM);
		}
		if (EAHMIGEKNFP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(EAHMIGEKNFP);
		}
		if (KBHMMAECKOB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(KBHMMAECKOB);
		}
		if (MEEPIOIBDAP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt32(MEEPIOIBDAP);
		}
		if (BFCAOJCLJAN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteInt32(BFCAOJCLJAN);
		}
		if (KIDOEDFPHFC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteInt32(KIDOEDFPHFC);
		}
		if (IHKFCEGKHCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteInt32(IHKFCEGKHCB);
		}
		if (JNNLFGBEIMJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteInt32(JNNLFGBEIMJ);
		}
		if (FDJHMGOBDMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteInt32(FDJHMGOBDMN);
		}
		if (BBAJNPBEGGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteInt32(BBAJNPBEGGE);
		}
		if (ECDOLNBCHNB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteInt32(ECDOLNBCHNB);
		}
		if (PADLNKHPHFD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteInt32(PADLNKHPHFD);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FOPAPPOIDCO);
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
			case 16u:
				IPPIIGEJLDF = NJLELAOLJLP.ReadInt32();
				break;
			case 26u:
				JCHABNJLJCA.AddEntriesFrom(NJLELAOLJLP, NDNMOJPCHEA);
				break;
			case 32u:
				IOHIHCAABHM = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				EAHMIGEKNFP = NJLELAOLJLP.ReadInt32();
				break;
			case 48u:
				KBHMMAECKOB = NJLELAOLJLP.ReadInt32();
				break;
			case 56u:
				MEEPIOIBDAP = NJLELAOLJLP.ReadInt32();
				break;
			case 64u:
				BFCAOJCLJAN = NJLELAOLJLP.ReadInt32();
				break;
			case 72u:
				KIDOEDFPHFC = NJLELAOLJLP.ReadInt32();
				break;
			case 80u:
				IHKFCEGKHCB = NJLELAOLJLP.ReadInt32();
				break;
			case 88u:
				JNNLFGBEIMJ = NJLELAOLJLP.ReadInt32();
				break;
			case 96u:
				FDJHMGOBDMN = NJLELAOLJLP.ReadInt32();
				break;
			case 104u:
				BBAJNPBEGGE = NJLELAOLJLP.ReadInt32();
				break;
			case 112u:
				ECDOLNBCHNB = NJLELAOLJLP.ReadInt32();
				break;
			case 120u:
				PADLNKHPHFD = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public FOPAPPOIDCO(FOPAPPOIDCO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		NGFFPLMCNAA = FAGMGGJEEDO.NGFFPLMCNAA;
		JCHABNJLJCA = FAGMGGJEEDO.JCHABNJLJCA.Clone();
		GBGJLECFKKN = FAGMGGJEEDO.GBGJLECFKKN;
		JMMPDBIAMBJ = FAGMGGJEEDO.JMMPDBIAMBJ;
		MHAOJEJGENI = FAGMGGJEEDO.MHAOJEJGENI;
		KDIMNJLIOKB = FAGMGGJEEDO.KDIMNJLIOKB;
		EFMPFLIJEIJ = FAGMGGJEEDO.EFMPFLIJEIJ;
		BOLBODLLIMA = FAGMGGJEEDO.BOLBODLLIMA;
		HMIBKCCFGEC = FAGMGGJEEDO.HMIBKCCFGEC;
		HGODNKLFPHO = FAGMGGJEEDO.HGODNKLFPHO;
		KKOKFBEBBEP = FAGMGGJEEDO.KKOKFBEBBEP;
		LGNNPDHOIFD = FAGMGGJEEDO.LGNNPDHOIFD;
		CIGDOBHICIG = FAGMGGJEEDO.CIGDOBHICIG;
		LJPCGNMHMNP = FAGMGGJEEDO.LJPCGNMHMNP;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (IPPIIGEJLDF != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IPPIIGEJLDF);
		}
		num += JCHABNJLJCA.CalculateSize(NDNMOJPCHEA);
		if (IOHIHCAABHM != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IOHIHCAABHM);
		}
		if (EAHMIGEKNFP != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EAHMIGEKNFP);
		}
		if (KBHMMAECKOB != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KBHMMAECKOB);
		}
		if (MEEPIOIBDAP != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MEEPIOIBDAP);
		}
		if (BFCAOJCLJAN != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BFCAOJCLJAN);
		}
		if (KIDOEDFPHFC != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KIDOEDFPHFC);
		}
		if (IHKFCEGKHCB != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IHKFCEGKHCB);
		}
		if (JNNLFGBEIMJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JNNLFGBEIMJ);
		}
		if (FDJHMGOBDMN != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FDJHMGOBDMN);
		}
		if (BBAJNPBEGGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BBAJNPBEGGE);
		}
		if (ECDOLNBCHNB != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ECDOLNBCHNB);
		}
		if (PADLNKHPHFD != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PADLNKHPHFD);
		}
		return num;
	}
}
