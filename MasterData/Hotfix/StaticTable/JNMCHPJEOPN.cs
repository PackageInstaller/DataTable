using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JNMCHPJEOPN : FNJFJGIKAEC, IMessage<JNMCHPJEOPN>, IMessage, IEquatable<JNMCHPJEOPN>, IDeepCloneable<JNMCHPJEOPN>
{
	private static readonly MessageParser<JNMCHPJEOPN> MMNJJHHIGGP = new MessageParser<JNMCHPJEOPN>(() => new JNMCHPJEOPN());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int BLGOBBOOCPK = 3;

	private uint HPFFJOMDNKM;

	public const int HBGOFNHFGNK = 4;

	private string IJLNFFBALJC = "";

	public const int GGOECJMOCLC = 5;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int NHPFFINMLBE = 6;

	private uint MIADBKOIIGJ;

	public const int EIAFAJBDDDG = 7;

	private JPKBLHJDOAI KCMDDGMHGFL;

	public const int ODOLEDOJCFH = 8;

	private uint BIBPOMPEBJC;

	public const int JGIHPCCIPJC = 9;

	private uint FFDFKHEOHBN;

	public const int IJPJPAMDJNE = 10;

	private uint BCKPJAIENMK;

	[DebuggerNonUserCode]
	public static MessageParser<JNMCHPJEOPN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => WeaponModTypeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint CNBHKKMIJFA
	{
		get
		{
			return HPFFJOMDNKM;
		}
		set
		{
			HPFFJOMDNKM = value;
		}
	}

	[DebuggerNonUserCode]
	public string GPCAEFFCAME
	{
		get
		{
			return IJLNFFBALJC;
		}
		set
		{
			IJLNFFBALJC = ProtoPreconditions.CheckNotNull(value, "value");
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
	public uint HNIAEBOOHEB
	{
		get
		{
			return MIADBKOIIGJ;
		}
		set
		{
			MIADBKOIIGJ = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI FMNFNHKGFBD
	{
		get
		{
			return KCMDDGMHGFL;
		}
		set
		{
			KCMDDGMHGFL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MNDIGCDCGNJ
	{
		get
		{
			return BIBPOMPEBJC;
		}
		set
		{
			BIBPOMPEBJC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LBMBHMBEBAK
	{
		get
		{
			return FFDFKHEOHBN;
		}
		set
		{
			FFDFKHEOHBN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AGOJPOMBPDK
	{
		get
		{
			return BCKPJAIENMK;
		}
		set
		{
			BCKPJAIENMK = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint JELGIDBEOBM => CNBHKKMIJFA;

	public string HJANMMINPGN => GPCAEFFCAME;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public uint KPNMHPMMINF => HNIAEBOOHEB;

	public JPKBLHJDOAI PDAKGFMLDIG => FMNFNHKGFBD;

	public uint MPOLPMCFDMD => MNDIGCDCGNJ;

	public uint PBBPAJAPJJL => LBMBHMBEBAK;

	public uint CFMHCDOJPNJ => AGOJPOMBPDK;

	[DebuggerNonUserCode]
	public bool Equals(JNMCHPJEOPN FAGMGGJEEDO)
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
		if (CNBHKKMIJFA != FAGMGGJEEDO.CNBHKKMIJFA)
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (HNIAEBOOHEB != FAGMGGJEEDO.HNIAEBOOHEB)
		{
			return false;
		}
		if (!object.Equals(FMNFNHKGFBD, FAGMGGJEEDO.FMNFNHKGFBD))
		{
			return false;
		}
		if (MNDIGCDCGNJ != FAGMGGJEEDO.MNDIGCDCGNJ)
		{
			return false;
		}
		if (LBMBHMBEBAK != FAGMGGJEEDO.LBMBHMBEBAK)
		{
			return false;
		}
		if (AGOJPOMBPDK != FAGMGGJEEDO.AGOJPOMBPDK)
		{
			return false;
		}
		return true;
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
		if (CNBHKKMIJFA != 0)
		{
			num ^= CNBHKKMIJFA.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (HNIAEBOOHEB != 0)
		{
			num ^= HNIAEBOOHEB.GetHashCode();
		}
		if (KCMDDGMHGFL != null)
		{
			num ^= FMNFNHKGFBD.GetHashCode();
		}
		if (MNDIGCDCGNJ != 0)
		{
			num ^= MNDIGCDCGNJ.GetHashCode();
		}
		if (LBMBHMBEBAK != 0)
		{
			num ^= LBMBHMBEBAK.GetHashCode();
		}
		if (AGOJPOMBPDK != 0)
		{
			num ^= AGOJPOMBPDK.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public JNMCHPJEOPN()
	{
	}

	[DebuggerNonUserCode]
	public JNMCHPJEOPN Clone()
	{
		return new JNMCHPJEOPN(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				CNBHKKMIJFA = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 48u:
				HNIAEBOOHEB = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				if (KCMDDGMHGFL == null)
				{
					KCMDDGMHGFL = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KCMDDGMHGFL);
				break;
			case 64u:
				MNDIGCDCGNJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				LBMBHMBEBAK = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				AGOJPOMBPDK = NJLELAOLJLP.ReadUInt32();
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
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (CNBHKKMIJFA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CNBHKKMIJFA);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (HNIAEBOOHEB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(HNIAEBOOHEB);
		}
		if (KCMDDGMHGFL != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(FMNFNHKGFBD);
		}
		if (MNDIGCDCGNJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(MNDIGCDCGNJ);
		}
		if (LBMBHMBEBAK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(LBMBHMBEBAK);
		}
		if (AGOJPOMBPDK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(AGOJPOMBPDK);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JNMCHPJEOPN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.CNBHKKMIJFA != 0)
		{
			CNBHKKMIJFA = FAGMGGJEEDO.CNBHKKMIJFA;
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.HNIAEBOOHEB != 0)
		{
			HNIAEBOOHEB = FAGMGGJEEDO.HNIAEBOOHEB;
		}
		if (FAGMGGJEEDO.KCMDDGMHGFL != null)
		{
			if (KCMDDGMHGFL == null)
			{
				KCMDDGMHGFL = new JPKBLHJDOAI();
			}
			FMNFNHKGFBD.MergeFrom(FAGMGGJEEDO.FMNFNHKGFBD);
		}
		if (FAGMGGJEEDO.MNDIGCDCGNJ != 0)
		{
			MNDIGCDCGNJ = FAGMGGJEEDO.MNDIGCDCGNJ;
		}
		if (FAGMGGJEEDO.LBMBHMBEBAK != 0)
		{
			LBMBHMBEBAK = FAGMGGJEEDO.LBMBHMBEBAK;
		}
		if (FAGMGGJEEDO.AGOJPOMBPDK != 0)
		{
			AGOJPOMBPDK = FAGMGGJEEDO.AGOJPOMBPDK;
		}
	}

	[DebuggerNonUserCode]
	public JNMCHPJEOPN(JNMCHPJEOPN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		HPFFJOMDNKM = FAGMGGJEEDO.HPFFJOMDNKM;
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		MIADBKOIIGJ = FAGMGGJEEDO.MIADBKOIIGJ;
		FMNFNHKGFBD = ((FAGMGGJEEDO.KCMDDGMHGFL != null) ? FAGMGGJEEDO.FMNFNHKGFBD.Clone() : null);
		BIBPOMPEBJC = FAGMGGJEEDO.BIBPOMPEBJC;
		FFDFKHEOHBN = FAGMGGJEEDO.FFDFKHEOHBN;
		BCKPJAIENMK = FAGMGGJEEDO.BCKPJAIENMK;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
		if (CNBHKKMIJFA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CNBHKKMIJFA);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (HNIAEBOOHEB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HNIAEBOOHEB);
		}
		if (KCMDDGMHGFL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FMNFNHKGFBD);
		}
		if (MNDIGCDCGNJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MNDIGCDCGNJ);
		}
		if (LBMBHMBEBAK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LBMBHMBEBAK);
		}
		if (AGOJPOMBPDK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AGOJPOMBPDK);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JNMCHPJEOPN);
	}
}
