using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DJINAHNHCPP : FNJFJGIKAEC, IMessage<DJINAHNHCPP>, IMessage, IEquatable<DJINAHNHCPP>, IDeepCloneable<DJINAHNHCPP>
{
	private static readonly MessageParser<DJINAHNHCPP> MMNJJHHIGGP = new MessageParser<DJINAHNHCPP>(() => new DJINAHNHCPP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int JOBODJOAEJP = 2;

	private uint PFPBCOIHEPC;

	public const int CDJDGFICLKB = 3;

	private uint DODDBMOHJEM;

	public const int DCNKPNMMNFE = 4;

	private static readonly FieldCodec<uint> KEHCLIGOJKI = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> HJNAFFBFFLN = new RepeatedField<uint>();

	public const int HENJAFOHCIP = 5;

	private uint ONFJNAEINCD;

	public const int GGOECJMOCLC = 6;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int ENKEAJJFBOI = 7;

	private JPKBLHJDOAI LMEHGECIPPP;

	public const int KDNDIOKOEIB = 8;

	private static readonly MapField<uint, uint>.Codec LEGBHHEPBIF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 66u);

	private readonly MapField<uint, uint> CCBJIGCMCBH = new MapField<uint, uint>();

	public const int BDPEAKBNMOC = 9;

	private uint KCAECFNNKDK;

	public const int PIFOHCLBJGF = 10;

	private uint MHJJIDKKMGD;

	public const int KHJLDEGMBPK = 11;

	private uint NONADLJIBJH;

	public const int PFHMMMMHOHD = 12;

	private bool EIIJJHKHLCM;

	[DebuggerNonUserCode]
	public static MessageParser<DJINAHNHCPP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AchievementChallengeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint OHDDPAMPMGJ
	{
		get
		{
			return PFPBCOIHEPC;
		}
		set
		{
			PFPBCOIHEPC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LKOFFGEAJNJ
	{
		get
		{
			return DODDBMOHJEM;
		}
		set
		{
			DODDBMOHJEM = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> PNHBNHHPGEF => HJNAFFBFFLN;

	[DebuggerNonUserCode]
	public uint FAKLGFMHKMI
	{
		get
		{
			return ONFJNAEINCD;
		}
		set
		{
			ONFJNAEINCD = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI LFGKLDPELDJ
	{
		get
		{
			return LMEHGECIPPP;
		}
		set
		{
			LMEHGECIPPP = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> NLDIEBOKMDP => CCBJIGCMCBH;

	[DebuggerNonUserCode]
	public uint GNFIKCFEJBJ
	{
		get
		{
			return KCAECFNNKDK;
		}
		set
		{
			KCAECFNNKDK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AOJLKMGGJCD
	{
		get
		{
			return MHJJIDKKMGD;
		}
		set
		{
			MHJJIDKKMGD = value;
		}
	}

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
	public bool EJDNGDNKGOK
	{
		get
		{
			return EIIJJHKHLCM;
		}
		set
		{
			EIIJJHKHLCM = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint MBLOAALJMJH => OHDDPAMPMGJ;

	public uint GOKKOCDHCGC => LKOFFGEAJNJ;

	public RepeatedField<uint> BNJJJIDNMLM => PNHBNHHPGEF;

	public uint FHGHOBHELNK => FAKLGFMHKMI;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	public MapField<uint, uint> AGIAEBKPEIM => NLDIEBOKMDP;

	public uint LAKJHALFLBJ => GNFIKCFEJBJ;

	public uint KKPPGNAGBME => AOJLKMGGJCD;

	public uint HDLBLNMJEIF => IEHIOEDNFAH;

	public bool DNMACKBJFKH => EJDNGDNKGOK;

	[DebuggerNonUserCode]
	public DJINAHNHCPP(DJINAHNHCPP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PFPBCOIHEPC = FAGMGGJEEDO.PFPBCOIHEPC;
		DODDBMOHJEM = FAGMGGJEEDO.DODDBMOHJEM;
		HJNAFFBFFLN = FAGMGGJEEDO.HJNAFFBFFLN.Clone();
		ONFJNAEINCD = FAGMGGJEEDO.ONFJNAEINCD;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
		CCBJIGCMCBH = FAGMGGJEEDO.CCBJIGCMCBH.Clone();
		KCAECFNNKDK = FAGMGGJEEDO.KCAECFNNKDK;
		MHJJIDKKMGD = FAGMGGJEEDO.MHJJIDKKMGD;
		NONADLJIBJH = FAGMGGJEEDO.NONADLJIBJH;
		EIIJJHKHLCM = FAGMGGJEEDO.EIIJJHKHLCM;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (OHDDPAMPMGJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OHDDPAMPMGJ);
		}
		if (LKOFFGEAJNJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(LKOFFGEAJNJ);
		}
		HJNAFFBFFLN.WriteTo(PIDKCNDGKEF, KEHCLIGOJKI);
		if (FAKLGFMHKMI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(FAKLGFMHKMI);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (LMEHGECIPPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(LFGKLDPELDJ);
		}
		CCBJIGCMCBH.WriteTo(PIDKCNDGKEF, LEGBHHEPBIF);
		if (GNFIKCFEJBJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(GNFIKCFEJBJ);
		}
		if (AOJLKMGGJCD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(AOJLKMGGJCD);
		}
		if (IEHIOEDNFAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(IEHIOEDNFAH);
		}
		if (EJDNGDNKGOK)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteBool(EJDNGDNKGOK);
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
			case 16u:
				OHDDPAMPMGJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				LKOFFGEAJNJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				HJNAFFBFFLN.AddEntriesFrom(NJLELAOLJLP, KEHCLIGOJKI);
				break;
			case 40u:
				FAKLGFMHKMI = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 58u:
				if (LMEHGECIPPP == null)
				{
					LMEHGECIPPP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LMEHGECIPPP);
				break;
			case 66u:
				CCBJIGCMCBH.AddEntriesFrom(NJLELAOLJLP, LEGBHHEPBIF);
				break;
			case 72u:
				GNFIKCFEJBJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				AOJLKMGGJCD = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				IEHIOEDNFAH = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				EJDNGDNKGOK = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (OHDDPAMPMGJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OHDDPAMPMGJ);
		}
		if (LKOFFGEAJNJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LKOFFGEAJNJ);
		}
		num += HJNAFFBFFLN.CalculateSize(KEHCLIGOJKI);
		if (FAKLGFMHKMI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FAKLGFMHKMI);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (LMEHGECIPPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFGKLDPELDJ);
		}
		num += CCBJIGCMCBH.CalculateSize(LEGBHHEPBIF);
		if (GNFIKCFEJBJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GNFIKCFEJBJ);
		}
		if (AOJLKMGGJCD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AOJLKMGGJCD);
		}
		if (IEHIOEDNFAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEHIOEDNFAH);
		}
		if (EJDNGDNKGOK)
		{
			num += 2;
		}
		return num;
	}

	[DebuggerNonUserCode]
	public DJINAHNHCPP()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (OHDDPAMPMGJ != 0)
		{
			num ^= OHDDPAMPMGJ.GetHashCode();
		}
		if (LKOFFGEAJNJ != 0)
		{
			num ^= LKOFFGEAJNJ.GetHashCode();
		}
		num ^= HJNAFFBFFLN.GetHashCode();
		if (FAKLGFMHKMI != 0)
		{
			num ^= FAKLGFMHKMI.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (LMEHGECIPPP != null)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		num ^= NLDIEBOKMDP.GetHashCode();
		if (GNFIKCFEJBJ != 0)
		{
			num ^= GNFIKCFEJBJ.GetHashCode();
		}
		if (AOJLKMGGJCD != 0)
		{
			num ^= AOJLKMGGJCD.GetHashCode();
		}
		if (IEHIOEDNFAH != 0)
		{
			num ^= IEHIOEDNFAH.GetHashCode();
		}
		if (EJDNGDNKGOK)
		{
			num ^= EJDNGDNKGOK.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DJINAHNHCPP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.OHDDPAMPMGJ != 0)
		{
			OHDDPAMPMGJ = FAGMGGJEEDO.OHDDPAMPMGJ;
		}
		if (FAGMGGJEEDO.LKOFFGEAJNJ != 0)
		{
			LKOFFGEAJNJ = FAGMGGJEEDO.LKOFFGEAJNJ;
		}
		HJNAFFBFFLN.Add(FAGMGGJEEDO.HJNAFFBFFLN);
		if (FAGMGGJEEDO.FAKLGFMHKMI != 0)
		{
			FAKLGFMHKMI = FAGMGGJEEDO.FAKLGFMHKMI;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.LMEHGECIPPP != null)
		{
			if (LMEHGECIPPP == null)
			{
				LMEHGECIPPP = new JPKBLHJDOAI();
			}
			LFGKLDPELDJ.MergeFrom(FAGMGGJEEDO.LFGKLDPELDJ);
		}
		CCBJIGCMCBH.Add(FAGMGGJEEDO.CCBJIGCMCBH);
		if (FAGMGGJEEDO.GNFIKCFEJBJ != 0)
		{
			GNFIKCFEJBJ = FAGMGGJEEDO.GNFIKCFEJBJ;
		}
		if (FAGMGGJEEDO.AOJLKMGGJCD != 0)
		{
			AOJLKMGGJCD = FAGMGGJEEDO.AOJLKMGGJCD;
		}
		if (FAGMGGJEEDO.IEHIOEDNFAH != 0)
		{
			IEHIOEDNFAH = FAGMGGJEEDO.IEHIOEDNFAH;
		}
		if (FAGMGGJEEDO.EJDNGDNKGOK)
		{
			EJDNGDNKGOK = FAGMGGJEEDO.EJDNGDNKGOK;
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DJINAHNHCPP);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public DJINAHNHCPP Clone()
	{
		return new DJINAHNHCPP(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(DJINAHNHCPP FAGMGGJEEDO)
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
		if (OHDDPAMPMGJ != FAGMGGJEEDO.OHDDPAMPMGJ)
		{
			return false;
		}
		if (LKOFFGEAJNJ != FAGMGGJEEDO.LKOFFGEAJNJ)
		{
			return false;
		}
		if (!HJNAFFBFFLN.Equals(FAGMGGJEEDO.HJNAFFBFFLN))
		{
			return false;
		}
		if (FAKLGFMHKMI != FAGMGGJEEDO.FAKLGFMHKMI)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (!object.Equals(LFGKLDPELDJ, FAGMGGJEEDO.LFGKLDPELDJ))
		{
			return false;
		}
		if (!NLDIEBOKMDP.Equals(FAGMGGJEEDO.NLDIEBOKMDP))
		{
			return false;
		}
		if (GNFIKCFEJBJ != FAGMGGJEEDO.GNFIKCFEJBJ)
		{
			return false;
		}
		if (AOJLKMGGJCD != FAGMGGJEEDO.AOJLKMGGJCD)
		{
			return false;
		}
		if (IEHIOEDNFAH != FAGMGGJEEDO.IEHIOEDNFAH)
		{
			return false;
		}
		if (EJDNGDNKGOK != FAGMGGJEEDO.EJDNGDNKGOK)
		{
			return false;
		}
		return true;
	}
}
