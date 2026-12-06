using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OAOJAPKLNJB : FNJFJGIKAEC, IMessage<OAOJAPKLNJB>, IMessage, IEquatable<OAOJAPKLNJB>, IDeepCloneable<OAOJAPKLNJB>
{
	private static readonly MessageParser<OAOJAPKLNJB> MMNJJHHIGGP = new MessageParser<OAOJAPKLNJB>(() => new OAOJAPKLNJB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int KPCKCCIPLIE = 2;

	private string BIOFILOKAOK = "";

	public const int LMHNLMHAHHB = 3;

	private JPKBLHJDOAI NIBOOPNKIJH;

	public const int PFPFNJAGPJC = 4;

	private string HOEDEAGGAOJ = "";

	public const int NIIONJHDINK = 5;

	private uint PAKHBKBAFBN;

	public const int FIFFEDJLKCH = 6;

	private JPKBLHJDOAI CJLKEJNJOEN;

	public const int OEDHECIKDGG = 7;

	private JPKBLHJDOAI OPBIJIPMCGH;

	public const int HNPGJLBJCIO = 8;

	private uint FDFLNENFINM;

	public const int MJPGEMPCCAA = 9;

	private uint KCFFKHJONII;

	public const int DGBJCKNLIOG = 10;

	private uint EDBFMHIHMHK;

	public const int BAIGOHBMJEP = 11;

	private static readonly FieldCodec<uint> LDLJBDLBMAF = FieldCodec.ForUInt32(90u);

	private readonly RepeatedField<uint> KCKJNBPJNHA = new RepeatedField<uint>();

	public const int DJBJALJEPNJ = 12;

	private uint FLMJLKCEMHH;

	public const int MACAGKIJPPE = 13;

	private uint KKAKOLIJPBK;

	[DebuggerNonUserCode]
	public static MessageParser<OAOJAPKLNJB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RichmanBuildingReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string FKPNFOHJAIB
	{
		get
		{
			return BIOFILOKAOK;
		}
		set
		{
			BIOFILOKAOK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI ELIEFCODFFK
	{
		get
		{
			return NIBOOPNKIJH;
		}
		set
		{
			NIBOOPNKIJH = value;
		}
	}

	[DebuggerNonUserCode]
	public string FENDFJGBLLN
	{
		get
		{
			return HOEDEAGGAOJ;
		}
		set
		{
			HOEDEAGGAOJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint HLENHFPIGJE
	{
		get
		{
			return PAKHBKBAFBN;
		}
		set
		{
			PAKHBKBAFBN = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI ANGMJPJBGKN
	{
		get
		{
			return CJLKEJNJOEN;
		}
		set
		{
			CJLKEJNJOEN = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI OJPLAALJIID
	{
		get
		{
			return OPBIJIPMCGH;
		}
		set
		{
			OPBIJIPMCGH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FDGIKCFGPLB
	{
		get
		{
			return FDFLNENFINM;
		}
		set
		{
			FDFLNENFINM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GPGEALOCCCE
	{
		get
		{
			return KCFFKHJONII;
		}
		set
		{
			KCFFKHJONII = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KFLCADJPEOB
	{
		get
		{
			return EDBFMHIHMHK;
		}
		set
		{
			EDBFMHIHMHK = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> LNNNEIOHIBE => KCKJNBPJNHA;

	[DebuggerNonUserCode]
	public uint POONMCGHBBA
	{
		get
		{
			return FLMJLKCEMHH;
		}
		set
		{
			FLMJLKCEMHH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DMBMJJOKMKM
	{
		get
		{
			return KKAKOLIJPBK;
		}
		set
		{
			KKAKOLIJPBK = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string HAKKCELCLLH => FKPNFOHJAIB;

	public JPKBLHJDOAI NKDHEEHKKIH => ELIEFCODFFK;

	public string ALFOJDBONCM => FENDFJGBLLN;

	public uint LMCOACNPLMM => HLENHFPIGJE;

	public JPKBLHJDOAI GDPKCKNNJFG => ANGMJPJBGKN;

	public JPKBLHJDOAI JOPNIPOBECA => OJPLAALJIID;

	public uint LJIKGLFJAPD => FDGIKCFGPLB;

	public uint IEIBCDIDACA => GPGEALOCCCE;

	public uint JBHJFEFEEBL => KFLCADJPEOB;

	public RepeatedField<uint> PJNJOMKAHLA => LNNNEIOHIBE;

	public uint JMJCOCKOCEA => POONMCGHBBA;

	public uint JDHEHHHNOIJ => DMBMJJOKMKM;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (FKPNFOHJAIB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(FKPNFOHJAIB);
		}
		if (NIBOOPNKIJH != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(ELIEFCODFFK);
		}
		if (FENDFJGBLLN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(FENDFJGBLLN);
		}
		if (HLENHFPIGJE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(HLENHFPIGJE);
		}
		if (CJLKEJNJOEN != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(ANGMJPJBGKN);
		}
		if (OPBIJIPMCGH != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(OJPLAALJIID);
		}
		if (FDGIKCFGPLB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(FDGIKCFGPLB);
		}
		if (GPGEALOCCCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(GPGEALOCCCE);
		}
		if (KFLCADJPEOB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(KFLCADJPEOB);
		}
		KCKJNBPJNHA.WriteTo(PIDKCNDGKEF, LDLJBDLBMAF);
		if (POONMCGHBBA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(POONMCGHBBA);
		}
		if (DMBMJJOKMKM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(DMBMJJOKMKM);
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
		if (FKPNFOHJAIB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FKPNFOHJAIB);
		}
		if (NIBOOPNKIJH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ELIEFCODFFK);
		}
		if (FENDFJGBLLN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FENDFJGBLLN);
		}
		if (HLENHFPIGJE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HLENHFPIGJE);
		}
		if (CJLKEJNJOEN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ANGMJPJBGKN);
		}
		if (OPBIJIPMCGH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OJPLAALJIID);
		}
		if (FDGIKCFGPLB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FDGIKCFGPLB);
		}
		if (GPGEALOCCCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GPGEALOCCCE);
		}
		if (KFLCADJPEOB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KFLCADJPEOB);
		}
		num += KCKJNBPJNHA.CalculateSize(LDLJBDLBMAF);
		if (POONMCGHBBA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(POONMCGHBBA);
		}
		if (DMBMJJOKMKM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DMBMJJOKMKM);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OAOJAPKLNJB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.FKPNFOHJAIB.Length != 0)
		{
			FKPNFOHJAIB = FAGMGGJEEDO.FKPNFOHJAIB;
		}
		if (FAGMGGJEEDO.NIBOOPNKIJH != null)
		{
			if (NIBOOPNKIJH == null)
			{
				NIBOOPNKIJH = new JPKBLHJDOAI();
			}
			ELIEFCODFFK.MergeFrom(FAGMGGJEEDO.ELIEFCODFFK);
		}
		if (FAGMGGJEEDO.FENDFJGBLLN.Length != 0)
		{
			FENDFJGBLLN = FAGMGGJEEDO.FENDFJGBLLN;
		}
		if (FAGMGGJEEDO.HLENHFPIGJE != 0)
		{
			HLENHFPIGJE = FAGMGGJEEDO.HLENHFPIGJE;
		}
		if (FAGMGGJEEDO.CJLKEJNJOEN != null)
		{
			if (CJLKEJNJOEN == null)
			{
				CJLKEJNJOEN = new JPKBLHJDOAI();
			}
			ANGMJPJBGKN.MergeFrom(FAGMGGJEEDO.ANGMJPJBGKN);
		}
		if (FAGMGGJEEDO.OPBIJIPMCGH != null)
		{
			if (OPBIJIPMCGH == null)
			{
				OPBIJIPMCGH = new JPKBLHJDOAI();
			}
			OJPLAALJIID.MergeFrom(FAGMGGJEEDO.OJPLAALJIID);
		}
		if (FAGMGGJEEDO.FDGIKCFGPLB != 0)
		{
			FDGIKCFGPLB = FAGMGGJEEDO.FDGIKCFGPLB;
		}
		if (FAGMGGJEEDO.GPGEALOCCCE != 0)
		{
			GPGEALOCCCE = FAGMGGJEEDO.GPGEALOCCCE;
		}
		if (FAGMGGJEEDO.KFLCADJPEOB != 0)
		{
			KFLCADJPEOB = FAGMGGJEEDO.KFLCADJPEOB;
		}
		KCKJNBPJNHA.Add(FAGMGGJEEDO.KCKJNBPJNHA);
		if (FAGMGGJEEDO.POONMCGHBBA != 0)
		{
			POONMCGHBBA = FAGMGGJEEDO.POONMCGHBBA;
		}
		if (FAGMGGJEEDO.DMBMJJOKMKM != 0)
		{
			DMBMJJOKMKM = FAGMGGJEEDO.DMBMJJOKMKM;
		}
	}

	[DebuggerNonUserCode]
	public OAOJAPKLNJB Clone()
	{
		return new OAOJAPKLNJB(this);
	}

	[DebuggerNonUserCode]
	public OAOJAPKLNJB()
	{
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
				FKPNFOHJAIB = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				if (NIBOOPNKIJH == null)
				{
					NIBOOPNKIJH = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(NIBOOPNKIJH);
				break;
			case 34u:
				FENDFJGBLLN = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				HLENHFPIGJE = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				if (CJLKEJNJOEN == null)
				{
					CJLKEJNJOEN = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(CJLKEJNJOEN);
				break;
			case 58u:
				if (OPBIJIPMCGH == null)
				{
					OPBIJIPMCGH = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(OPBIJIPMCGH);
				break;
			case 64u:
				FDGIKCFGPLB = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				GPGEALOCCCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				KFLCADJPEOB = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
			case 90u:
				KCKJNBPJNHA.AddEntriesFrom(NJLELAOLJLP, LDLJBDLBMAF);
				break;
			case 96u:
				POONMCGHBBA = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				DMBMJJOKMKM = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(OAOJAPKLNJB FAGMGGJEEDO)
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
		if (FKPNFOHJAIB != FAGMGGJEEDO.FKPNFOHJAIB)
		{
			return false;
		}
		if (!object.Equals(ELIEFCODFFK, FAGMGGJEEDO.ELIEFCODFFK))
		{
			return false;
		}
		if (FENDFJGBLLN != FAGMGGJEEDO.FENDFJGBLLN)
		{
			return false;
		}
		if (HLENHFPIGJE != FAGMGGJEEDO.HLENHFPIGJE)
		{
			return false;
		}
		if (!object.Equals(ANGMJPJBGKN, FAGMGGJEEDO.ANGMJPJBGKN))
		{
			return false;
		}
		if (!object.Equals(OJPLAALJIID, FAGMGGJEEDO.OJPLAALJIID))
		{
			return false;
		}
		if (FDGIKCFGPLB != FAGMGGJEEDO.FDGIKCFGPLB)
		{
			return false;
		}
		if (GPGEALOCCCE != FAGMGGJEEDO.GPGEALOCCCE)
		{
			return false;
		}
		if (KFLCADJPEOB != FAGMGGJEEDO.KFLCADJPEOB)
		{
			return false;
		}
		if (!KCKJNBPJNHA.Equals(FAGMGGJEEDO.KCKJNBPJNHA))
		{
			return false;
		}
		if (POONMCGHBBA != FAGMGGJEEDO.POONMCGHBBA)
		{
			return false;
		}
		if (DMBMJJOKMKM != FAGMGGJEEDO.DMBMJJOKMKM)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public OAOJAPKLNJB(OAOJAPKLNJB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BIOFILOKAOK = FAGMGGJEEDO.BIOFILOKAOK;
		ELIEFCODFFK = ((FAGMGGJEEDO.NIBOOPNKIJH != null) ? FAGMGGJEEDO.ELIEFCODFFK.Clone() : null);
		HOEDEAGGAOJ = FAGMGGJEEDO.HOEDEAGGAOJ;
		PAKHBKBAFBN = FAGMGGJEEDO.PAKHBKBAFBN;
		ANGMJPJBGKN = ((FAGMGGJEEDO.CJLKEJNJOEN != null) ? FAGMGGJEEDO.ANGMJPJBGKN.Clone() : null);
		OJPLAALJIID = ((FAGMGGJEEDO.OPBIJIPMCGH != null) ? FAGMGGJEEDO.OJPLAALJIID.Clone() : null);
		FDFLNENFINM = FAGMGGJEEDO.FDFLNENFINM;
		KCFFKHJONII = FAGMGGJEEDO.KCFFKHJONII;
		EDBFMHIHMHK = FAGMGGJEEDO.EDBFMHIHMHK;
		KCKJNBPJNHA = FAGMGGJEEDO.KCKJNBPJNHA.Clone();
		FLMJLKCEMHH = FAGMGGJEEDO.FLMJLKCEMHH;
		KKAKOLIJPBK = FAGMGGJEEDO.KKAKOLIJPBK;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (FKPNFOHJAIB.Length != 0)
		{
			num ^= FKPNFOHJAIB.GetHashCode();
		}
		if (NIBOOPNKIJH != null)
		{
			num ^= ELIEFCODFFK.GetHashCode();
		}
		if (FENDFJGBLLN.Length != 0)
		{
			num ^= FENDFJGBLLN.GetHashCode();
		}
		if (HLENHFPIGJE != 0)
		{
			num ^= HLENHFPIGJE.GetHashCode();
		}
		if (CJLKEJNJOEN != null)
		{
			num ^= ANGMJPJBGKN.GetHashCode();
		}
		if (OPBIJIPMCGH != null)
		{
			num ^= OJPLAALJIID.GetHashCode();
		}
		if (FDGIKCFGPLB != 0)
		{
			num ^= FDGIKCFGPLB.GetHashCode();
		}
		if (GPGEALOCCCE != 0)
		{
			num ^= GPGEALOCCCE.GetHashCode();
		}
		if (KFLCADJPEOB != 0)
		{
			num ^= KFLCADJPEOB.GetHashCode();
		}
		num ^= KCKJNBPJNHA.GetHashCode();
		if (POONMCGHBBA != 0)
		{
			num ^= POONMCGHBBA.GetHashCode();
		}
		if (DMBMJJOKMKM != 0)
		{
			num ^= DMBMJJOKMKM.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OAOJAPKLNJB);
	}
}
