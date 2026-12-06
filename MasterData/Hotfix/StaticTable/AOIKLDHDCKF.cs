using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class AOIKLDHDCKF : FNJFJGIKAEC, IMessage<AOIKLDHDCKF>, IMessage, IEquatable<AOIKLDHDCKF>, IDeepCloneable<AOIKLDHDCKF>
{
	private static readonly MessageParser<AOIKLDHDCKF> MMNJJHHIGGP = new MessageParser<AOIKLDHDCKF>(() => new AOIKLDHDCKF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HBGOFNHFGNK = 2;

	private string IJLNFFBALJC = "";

	public const int GGOECJMOCLC = 3;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int KCHNFDLDJAF = 4;

	private JPKBLHJDOAI DJEHIPGJLML;

	public const int KBOHCGODFDP = 5;

	private JPKBLHJDOAI DLKBCHGOIIL;

	public const int LCOBEFDAKAN = 6;

	private uint KODMJOBGLHD;

	public const int LPCKKEKKAGK = 7;

	private uint MEKEJGJDFKF;

	public const int KHJLDEGMBPK = 8;

	private uint NONADLJIBJH;

	public const int EJBNJJJBCNN = 9;

	private uint CEBGBEEJJOD;

	[DebuggerNonUserCode]
	public static MessageParser<AOIKLDHDCKF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => IdcardMedalReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI JNJCENMFHNK
	{
		get
		{
			return DJEHIPGJLML;
		}
		set
		{
			DJEHIPGJLML = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI LONCPBJMEOH
	{
		get
		{
			return DLKBCHGOIIL;
		}
		set
		{
			DLKBCHGOIIL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EABNHIIBLEE
	{
		get
		{
			return KODMJOBGLHD;
		}
		set
		{
			KODMJOBGLHD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KKGLEBGLMLO
	{
		get
		{
			return MEKEJGJDFKF;
		}
		set
		{
			MEKEJGJDFKF = value;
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
	public uint FEPGDNOECMM
	{
		get
		{
			return CEBGBEEJJOD;
		}
		set
		{
			CEBGBEEJJOD = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string HJANMMINPGN => GPCAEFFCAME;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI DJOJONLPDIG => JNJCENMFHNK;

	public JPKBLHJDOAI EFGBCBBAMGO => LONCPBJMEOH;

	public uint LCCNOAHKELO => EABNHIIBLEE;

	public uint HJKPCMBFLKK => KKGLEBGLMLO;

	public uint HDLBLNMJEIF => IEHIOEDNFAH;

	public uint DJKLINDEHIN => FEPGDNOECMM;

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
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 34u:
				if (DJEHIPGJLML == null)
				{
					DJEHIPGJLML = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(DJEHIPGJLML);
				break;
			case 42u:
				if (DLKBCHGOIIL == null)
				{
					DLKBCHGOIIL = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(DLKBCHGOIIL);
				break;
			case 48u:
				EABNHIIBLEE = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				KKGLEBGLMLO = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				IEHIOEDNFAH = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				FEPGDNOECMM = NJLELAOLJLP.ReadUInt32();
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (DJEHIPGJLML != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(JNJCENMFHNK);
		}
		if (DLKBCHGOIIL != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(LONCPBJMEOH);
		}
		if (EABNHIIBLEE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(EABNHIIBLEE);
		}
		if (KKGLEBGLMLO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(KKGLEBGLMLO);
		}
		if (IEHIOEDNFAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(IEHIOEDNFAH);
		}
		if (FEPGDNOECMM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(FEPGDNOECMM);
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
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (DJEHIPGJLML != null)
		{
			num ^= JNJCENMFHNK.GetHashCode();
		}
		if (DLKBCHGOIIL != null)
		{
			num ^= LONCPBJMEOH.GetHashCode();
		}
		if (EABNHIIBLEE != 0)
		{
			num ^= EABNHIIBLEE.GetHashCode();
		}
		if (KKGLEBGLMLO != 0)
		{
			num ^= KKGLEBGLMLO.GetHashCode();
		}
		if (IEHIOEDNFAH != 0)
		{
			num ^= IEHIOEDNFAH.GetHashCode();
		}
		if (FEPGDNOECMM != 0)
		{
			num ^= FEPGDNOECMM.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public AOIKLDHDCKF()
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
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (DJEHIPGJLML != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JNJCENMFHNK);
		}
		if (DLKBCHGOIIL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LONCPBJMEOH);
		}
		if (EABNHIIBLEE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EABNHIIBLEE);
		}
		if (KKGLEBGLMLO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KKGLEBGLMLO);
		}
		if (IEHIOEDNFAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEHIOEDNFAH);
		}
		if (FEPGDNOECMM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FEPGDNOECMM);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(AOIKLDHDCKF FAGMGGJEEDO)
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
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (!object.Equals(JNJCENMFHNK, FAGMGGJEEDO.JNJCENMFHNK))
		{
			return false;
		}
		if (!object.Equals(LONCPBJMEOH, FAGMGGJEEDO.LONCPBJMEOH))
		{
			return false;
		}
		if (EABNHIIBLEE != FAGMGGJEEDO.EABNHIIBLEE)
		{
			return false;
		}
		if (KKGLEBGLMLO != FAGMGGJEEDO.KKGLEBGLMLO)
		{
			return false;
		}
		if (IEHIOEDNFAH != FAGMGGJEEDO.IEHIOEDNFAH)
		{
			return false;
		}
		if (FEPGDNOECMM != FAGMGGJEEDO.FEPGDNOECMM)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public AOIKLDHDCKF(AOIKLDHDCKF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		JNJCENMFHNK = ((FAGMGGJEEDO.DJEHIPGJLML != null) ? FAGMGGJEEDO.JNJCENMFHNK.Clone() : null);
		LONCPBJMEOH = ((FAGMGGJEEDO.DLKBCHGOIIL != null) ? FAGMGGJEEDO.LONCPBJMEOH.Clone() : null);
		KODMJOBGLHD = FAGMGGJEEDO.KODMJOBGLHD;
		MEKEJGJDFKF = FAGMGGJEEDO.MEKEJGJDFKF;
		NONADLJIBJH = FAGMGGJEEDO.NONADLJIBJH;
		CEBGBEEJJOD = FAGMGGJEEDO.CEBGBEEJJOD;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AOIKLDHDCKF);
	}

	[DebuggerNonUserCode]
	public AOIKLDHDCKF Clone()
	{
		return new AOIKLDHDCKF(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AOIKLDHDCKF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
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
		if (FAGMGGJEEDO.DJEHIPGJLML != null)
		{
			if (DJEHIPGJLML == null)
			{
				DJEHIPGJLML = new JPKBLHJDOAI();
			}
			JNJCENMFHNK.MergeFrom(FAGMGGJEEDO.JNJCENMFHNK);
		}
		if (FAGMGGJEEDO.DLKBCHGOIIL != null)
		{
			if (DLKBCHGOIIL == null)
			{
				DLKBCHGOIIL = new JPKBLHJDOAI();
			}
			LONCPBJMEOH.MergeFrom(FAGMGGJEEDO.LONCPBJMEOH);
		}
		if (FAGMGGJEEDO.EABNHIIBLEE != 0)
		{
			EABNHIIBLEE = FAGMGGJEEDO.EABNHIIBLEE;
		}
		if (FAGMGGJEEDO.KKGLEBGLMLO != 0)
		{
			KKGLEBGLMLO = FAGMGGJEEDO.KKGLEBGLMLO;
		}
		if (FAGMGGJEEDO.IEHIOEDNFAH != 0)
		{
			IEHIOEDNFAH = FAGMGGJEEDO.IEHIOEDNFAH;
		}
		if (FAGMGGJEEDO.FEPGDNOECMM != 0)
		{
			FEPGDNOECMM = FAGMGGJEEDO.FEPGDNOECMM;
		}
	}
}
