using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FOPONLHJAOC : FNJFJGIKAEC, IMessage<FOPONLHJAOC>, IMessage, IEquatable<FOPONLHJAOC>, IDeepCloneable<FOPONLHJAOC>
{
	private static readonly MessageParser<FOPONLHJAOC> MMNJJHHIGGP = new MessageParser<FOPONLHJAOC>(() => new FOPONLHJAOC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int IADDDGIELHJ = 3;

	private uint JLELLHAIHPL;

	public const int GOBJMDBJLFH = 4;

	private uint MLPCAFJGDCJ;

	public const int JLADHCGLJHE = 5;

	private int CHMFPCOPFHH;

	public const int NFGKMJOMBGI = 6;

	private uint CNCLHNCDIID;

	public const int IMKAACDLKKM = 7;

	private int NICIHABOBKL;

	public const int MOIMOCLLOFB = 8;

	private uint OJIMJPGENEP;

	public const int HFDFMNKIIEK = 9;

	private uint MBEEMJBHOPB;

	public const int JPBGOBCNPAN = 10;

	private int ACCMIHNNHNN;

	public const int ACOPDKFEFDL = 11;

	private string OEHKDMFFKLC = "";

	public const int KKEMPEBLAIC = 12;

	private string BLPDHKHMLHF = "";

	public const int DHKDEBGCMLO = 13;

	private string NCINJNEFOND = "";

	public const int MAGOKFADIIP = 14;

	private uint FLJFLIKAKCJ;

	public const int BGBLINNMLDB = 15;

	private string EPNOGGNMCMK = "";

	public const int IMOJGMKLECM = 16;

	private string HJDDLFJOFLL = "";

	[DebuggerNonUserCode]
	public static MessageParser<FOPONLHJAOC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageDisplacementReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint ODGPMDOHMDP
	{
		get
		{
			return JLELLHAIHPL;
		}
		set
		{
			JLELLHAIHPL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CBMMNJHIOLH
	{
		get
		{
			return MLPCAFJGDCJ;
		}
		set
		{
			MLPCAFJGDCJ = value;
		}
	}

	[DebuggerNonUserCode]
	public int OJAKCAPLHAF
	{
		get
		{
			return CHMFPCOPFHH;
		}
		set
		{
			CHMFPCOPFHH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NGEHLFJDLCG
	{
		get
		{
			return CNCLHNCDIID;
		}
		set
		{
			CNCLHNCDIID = value;
		}
	}

	[DebuggerNonUserCode]
	public int OJOACOIIAOJ
	{
		get
		{
			return NICIHABOBKL;
		}
		set
		{
			NICIHABOBKL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NCAMPIEFNGD
	{
		get
		{
			return OJIMJPGENEP;
		}
		set
		{
			OJIMJPGENEP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NDPBHJBGNAH
	{
		get
		{
			return MBEEMJBHOPB;
		}
		set
		{
			MBEEMJBHOPB = value;
		}
	}

	[DebuggerNonUserCode]
	public int ADOKGCOOFCM
	{
		get
		{
			return ACCMIHNNHNN;
		}
		set
		{
			ACCMIHNNHNN = value;
		}
	}

	[DebuggerNonUserCode]
	public string HMDGIPANGEE
	{
		get
		{
			return OEHKDMFFKLC;
		}
		set
		{
			OEHKDMFFKLC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string EMHEEFMKAJA
	{
		get
		{
			return BLPDHKHMLHF;
		}
		set
		{
			BLPDHKHMLHF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string KBLIOPCIKKF
	{
		get
		{
			return NCINJNEFOND;
		}
		set
		{
			NCINJNEFOND = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint HIEIAKBBOAE
	{
		get
		{
			return FLJFLIKAKCJ;
		}
		set
		{
			FLJFLIKAKCJ = value;
		}
	}

	[DebuggerNonUserCode]
	public string NDIPMEDBAFK
	{
		get
		{
			return EPNOGGNMCMK;
		}
		set
		{
			EPNOGGNMCMK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string PGPLMGHLCGH
	{
		get
		{
			return HJDDLFJOFLL;
		}
		set
		{
			HJDDLFJOFLL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint PHMKGFLPJFO => ODGPMDOHMDP;

	public uint MEEPBPJJGMN => CBMMNJHIOLH;

	public int KJJNNBEPGIA => OJAKCAPLHAF;

	public uint IEMMBFLDMMF => NGEHLFJDLCG;

	public int GJKFDABOFKC => OJOACOIIAOJ;

	public uint KDLAMLFOBGJ => NCAMPIEFNGD;

	public uint MAOPCKGMKCK => NDPBHJBGNAH;

	public int NFOMNEOMNBD => ADOKGCOOFCM;

	public string CKBDNAOIHDP => HMDGIPANGEE;

	public string LLKMKKJIADL => EMHEEFMKAJA;

	public string IFMKMGFHALJ => KBLIOPCIKKF;

	public uint NAIGMJBPPJK => HIEIAKBBOAE;

	public string OLKNAHHLHGH => NDIPMEDBAFK;

	public string HLGPLNFFEDJ => PGPLMGHLCGH;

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
				ODGPMDOHMDP = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				CBMMNJHIOLH = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				OJAKCAPLHAF = NJLELAOLJLP.ReadInt32();
				break;
			case 48u:
				NGEHLFJDLCG = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				OJOACOIIAOJ = NJLELAOLJLP.ReadInt32();
				break;
			case 64u:
				NCAMPIEFNGD = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				NDPBHJBGNAH = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				ADOKGCOOFCM = NJLELAOLJLP.ReadInt32();
				break;
			case 90u:
				HMDGIPANGEE = NJLELAOLJLP.ReadString();
				break;
			case 98u:
				EMHEEFMKAJA = NJLELAOLJLP.ReadString();
				break;
			case 106u:
				KBLIOPCIKKF = NJLELAOLJLP.ReadString();
				break;
			case 112u:
				HIEIAKBBOAE = NJLELAOLJLP.ReadUInt32();
				break;
			case 122u:
				NDIPMEDBAFK = NJLELAOLJLP.ReadString();
				break;
			case 130u:
				PGPLMGHLCGH = NJLELAOLJLP.ReadString();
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
	public void MergeFrom(FOPONLHJAOC FAGMGGJEEDO)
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
			if (FAGMGGJEEDO.ODGPMDOHMDP != 0)
			{
				ODGPMDOHMDP = FAGMGGJEEDO.ODGPMDOHMDP;
			}
			if (FAGMGGJEEDO.CBMMNJHIOLH != 0)
			{
				CBMMNJHIOLH = FAGMGGJEEDO.CBMMNJHIOLH;
			}
			if (FAGMGGJEEDO.OJAKCAPLHAF != 0)
			{
				OJAKCAPLHAF = FAGMGGJEEDO.OJAKCAPLHAF;
			}
			if (FAGMGGJEEDO.NGEHLFJDLCG != 0)
			{
				NGEHLFJDLCG = FAGMGGJEEDO.NGEHLFJDLCG;
			}
			if (FAGMGGJEEDO.OJOACOIIAOJ != 0)
			{
				OJOACOIIAOJ = FAGMGGJEEDO.OJOACOIIAOJ;
			}
			if (FAGMGGJEEDO.NCAMPIEFNGD != 0)
			{
				NCAMPIEFNGD = FAGMGGJEEDO.NCAMPIEFNGD;
			}
			if (FAGMGGJEEDO.NDPBHJBGNAH != 0)
			{
				NDPBHJBGNAH = FAGMGGJEEDO.NDPBHJBGNAH;
			}
			if (FAGMGGJEEDO.ADOKGCOOFCM != 0)
			{
				ADOKGCOOFCM = FAGMGGJEEDO.ADOKGCOOFCM;
			}
			if (FAGMGGJEEDO.HMDGIPANGEE.Length != 0)
			{
				HMDGIPANGEE = FAGMGGJEEDO.HMDGIPANGEE;
			}
			if (FAGMGGJEEDO.EMHEEFMKAJA.Length != 0)
			{
				EMHEEFMKAJA = FAGMGGJEEDO.EMHEEFMKAJA;
			}
			if (FAGMGGJEEDO.KBLIOPCIKKF.Length != 0)
			{
				KBLIOPCIKKF = FAGMGGJEEDO.KBLIOPCIKKF;
			}
			if (FAGMGGJEEDO.HIEIAKBBOAE != 0)
			{
				HIEIAKBBOAE = FAGMGGJEEDO.HIEIAKBBOAE;
			}
			if (FAGMGGJEEDO.NDIPMEDBAFK.Length != 0)
			{
				NDIPMEDBAFK = FAGMGGJEEDO.NDIPMEDBAFK;
			}
			if (FAGMGGJEEDO.PGPLMGHLCGH.Length != 0)
			{
				PGPLMGHLCGH = FAGMGGJEEDO.PGPLMGHLCGH;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(FOPONLHJAOC FAGMGGJEEDO)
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
		if (ODGPMDOHMDP != FAGMGGJEEDO.ODGPMDOHMDP)
		{
			return false;
		}
		if (CBMMNJHIOLH != FAGMGGJEEDO.CBMMNJHIOLH)
		{
			return false;
		}
		if (OJAKCAPLHAF != FAGMGGJEEDO.OJAKCAPLHAF)
		{
			return false;
		}
		if (NGEHLFJDLCG != FAGMGGJEEDO.NGEHLFJDLCG)
		{
			return false;
		}
		if (OJOACOIIAOJ != FAGMGGJEEDO.OJOACOIIAOJ)
		{
			return false;
		}
		if (NCAMPIEFNGD != FAGMGGJEEDO.NCAMPIEFNGD)
		{
			return false;
		}
		if (NDPBHJBGNAH != FAGMGGJEEDO.NDPBHJBGNAH)
		{
			return false;
		}
		if (ADOKGCOOFCM != FAGMGGJEEDO.ADOKGCOOFCM)
		{
			return false;
		}
		if (HMDGIPANGEE != FAGMGGJEEDO.HMDGIPANGEE)
		{
			return false;
		}
		if (EMHEEFMKAJA != FAGMGGJEEDO.EMHEEFMKAJA)
		{
			return false;
		}
		if (KBLIOPCIKKF != FAGMGGJEEDO.KBLIOPCIKKF)
		{
			return false;
		}
		if (HIEIAKBBOAE != FAGMGGJEEDO.HIEIAKBBOAE)
		{
			return false;
		}
		if (NDIPMEDBAFK != FAGMGGJEEDO.NDIPMEDBAFK)
		{
			return false;
		}
		if (PGPLMGHLCGH != FAGMGGJEEDO.PGPLMGHLCGH)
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
		if (ODGPMDOHMDP != 0)
		{
			num ^= ODGPMDOHMDP.GetHashCode();
		}
		if (CBMMNJHIOLH != 0)
		{
			num ^= CBMMNJHIOLH.GetHashCode();
		}
		if (OJAKCAPLHAF != 0)
		{
			num ^= OJAKCAPLHAF.GetHashCode();
		}
		if (NGEHLFJDLCG != 0)
		{
			num ^= NGEHLFJDLCG.GetHashCode();
		}
		if (OJOACOIIAOJ != 0)
		{
			num ^= OJOACOIIAOJ.GetHashCode();
		}
		if (NCAMPIEFNGD != 0)
		{
			num ^= NCAMPIEFNGD.GetHashCode();
		}
		if (NDPBHJBGNAH != 0)
		{
			num ^= NDPBHJBGNAH.GetHashCode();
		}
		if (ADOKGCOOFCM != 0)
		{
			num ^= ADOKGCOOFCM.GetHashCode();
		}
		if (HMDGIPANGEE.Length != 0)
		{
			num ^= HMDGIPANGEE.GetHashCode();
		}
		if (EMHEEFMKAJA.Length != 0)
		{
			num ^= EMHEEFMKAJA.GetHashCode();
		}
		if (KBLIOPCIKKF.Length != 0)
		{
			num ^= KBLIOPCIKKF.GetHashCode();
		}
		if (HIEIAKBBOAE != 0)
		{
			num ^= HIEIAKBBOAE.GetHashCode();
		}
		if (NDIPMEDBAFK.Length != 0)
		{
			num ^= NDIPMEDBAFK.GetHashCode();
		}
		if (PGPLMGHLCGH.Length != 0)
		{
			num ^= PGPLMGHLCGH.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public FOPONLHJAOC()
	{
	}

	[DebuggerNonUserCode]
	public FOPONLHJAOC Clone()
	{
		return new FOPONLHJAOC(this);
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
		if (ODGPMDOHMDP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ODGPMDOHMDP);
		}
		if (CBMMNJHIOLH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBMMNJHIOLH);
		}
		if (OJAKCAPLHAF != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OJAKCAPLHAF);
		}
		if (NGEHLFJDLCG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NGEHLFJDLCG);
		}
		if (OJOACOIIAOJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OJOACOIIAOJ);
		}
		if (NCAMPIEFNGD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NCAMPIEFNGD);
		}
		if (NDPBHJBGNAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NDPBHJBGNAH);
		}
		if (ADOKGCOOFCM != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ADOKGCOOFCM);
		}
		if (HMDGIPANGEE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HMDGIPANGEE);
		}
		if (EMHEEFMKAJA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EMHEEFMKAJA);
		}
		if (KBLIOPCIKKF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KBLIOPCIKKF);
		}
		if (HIEIAKBBOAE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HIEIAKBBOAE);
		}
		if (NDIPMEDBAFK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NDIPMEDBAFK);
		}
		if (PGPLMGHLCGH.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(PGPLMGHLCGH);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public FOPONLHJAOC(FOPONLHJAOC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		JLELLHAIHPL = FAGMGGJEEDO.JLELLHAIHPL;
		MLPCAFJGDCJ = FAGMGGJEEDO.MLPCAFJGDCJ;
		CHMFPCOPFHH = FAGMGGJEEDO.CHMFPCOPFHH;
		CNCLHNCDIID = FAGMGGJEEDO.CNCLHNCDIID;
		NICIHABOBKL = FAGMGGJEEDO.NICIHABOBKL;
		OJIMJPGENEP = FAGMGGJEEDO.OJIMJPGENEP;
		MBEEMJBHOPB = FAGMGGJEEDO.MBEEMJBHOPB;
		ACCMIHNNHNN = FAGMGGJEEDO.ACCMIHNNHNN;
		OEHKDMFFKLC = FAGMGGJEEDO.OEHKDMFFKLC;
		BLPDHKHMLHF = FAGMGGJEEDO.BLPDHKHMLHF;
		NCINJNEFOND = FAGMGGJEEDO.NCINJNEFOND;
		FLJFLIKAKCJ = FAGMGGJEEDO.FLJFLIKAKCJ;
		EPNOGGNMCMK = FAGMGGJEEDO.EPNOGGNMCMK;
		HJDDLFJOFLL = FAGMGGJEEDO.HJDDLFJOFLL;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FOPONLHJAOC);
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
		if (ODGPMDOHMDP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(ODGPMDOHMDP);
		}
		if (CBMMNJHIOLH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(CBMMNJHIOLH);
		}
		if (OJAKCAPLHAF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(OJAKCAPLHAF);
		}
		if (NGEHLFJDLCG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(NGEHLFJDLCG);
		}
		if (OJOACOIIAOJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt32(OJOACOIIAOJ);
		}
		if (NCAMPIEFNGD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(NCAMPIEFNGD);
		}
		if (NDPBHJBGNAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(NDPBHJBGNAH);
		}
		if (ADOKGCOOFCM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteInt32(ADOKGCOOFCM);
		}
		if (HMDGIPANGEE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(HMDGIPANGEE);
		}
		if (EMHEEFMKAJA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteString(EMHEEFMKAJA);
		}
		if (KBLIOPCIKKF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteString(KBLIOPCIKKF);
		}
		if (HIEIAKBBOAE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(HIEIAKBBOAE);
		}
		if (NDIPMEDBAFK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(122);
			PIDKCNDGKEF.WriteString(NDIPMEDBAFK);
		}
		if (PGPLMGHLCGH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(130, 1);
			PIDKCNDGKEF.WriteString(PGPLMGHLCGH);
		}
	}
}
