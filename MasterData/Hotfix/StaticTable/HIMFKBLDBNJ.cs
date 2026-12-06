using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HIMFKBLDBNJ : FNJFJGIKAEC, IMessage<HIMFKBLDBNJ>, IMessage, IEquatable<HIMFKBLDBNJ>, IDeepCloneable<HIMFKBLDBNJ>
{
	private static readonly MessageParser<HIMFKBLDBNJ> MMNJJHHIGGP = new MessageParser<HIMFKBLDBNJ>(() => new HIMFKBLDBNJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int KOFDGMEODAN = 2;

	private uint AJFADCFMLEH;

	public const int GGOECJMOCLC = 3;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int ENKEAJJFBOI = 4;

	private JPKBLHJDOAI LMEHGECIPPP;

	public const int HBGOFNHFGNK = 5;

	private string IJLNFFBALJC = "";

	public const int JIGICPEHBFO = 6;

	private static readonly FieldCodec<uint> IKDGFPJKLDF = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> EBPDGFJPEKG = new RepeatedField<uint>();

	public const int DHJHBIDAJJK = 7;

	private uint DBLALKFKNEK;

	public const int GLHONFEJBBL = 8;

	private JHCFGJPMEPJ NOPFMDLNNMH;

	public const int NAMLFPOBGJI = 9;

	private JHCFGJPMEPJ KAKHODMGIMN;

	public const int CBNHHFFBNAF = 10;

	private JHCFGJPMEPJ FOIPNALGODJ;

	[DebuggerNonUserCode]
	public static MessageParser<HIMFKBLDBNJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SandboxTicketRaidReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint LEIOBOKFGHM
	{
		get
		{
			return AJFADCFMLEH;
		}
		set
		{
			AJFADCFMLEH = value;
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
	public RepeatedField<uint> OJOAMBOOMFK => EBPDGFJPEKG;

	[DebuggerNonUserCode]
	public uint LFHJIGOKNCJ
	{
		get
		{
			return DBLALKFKNEK;
		}
		set
		{
			DBLALKFKNEK = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ AGDPHGOIHJB
	{
		get
		{
			return NOPFMDLNNMH;
		}
		set
		{
			NOPFMDLNNMH = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ HLKMMKKOKMF
	{
		get
		{
			return KAKHODMGIMN;
		}
		set
		{
			KAKHODMGIMN = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ GDAIMHDNFAB
	{
		get
		{
			return FOIPNALGODJ;
		}
		set
		{
			FOIPNALGODJ = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PODHABCAFHD => LEIOBOKFGHM;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	public string HJANMMINPGN => GPCAEFFCAME;

	public RepeatedField<uint> NHEAGBBDIDL => OJOAMBOOMFK;

	public uint OIIKAECDGBC => LFHJIGOKNCJ;

	public JHCFGJPMEPJ FDOIOMELPJK => AGDPHGOIHJB;

	public JHCFGJPMEPJ KNAPPOIOCJC => HLKMMKKOKMF;

	public JHCFGJPMEPJ BEHIDLJNABC => GDAIMHDNFAB;

	[DebuggerNonUserCode]
	public void MergeFrom(HIMFKBLDBNJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.LEIOBOKFGHM != 0)
		{
			LEIOBOKFGHM = FAGMGGJEEDO.LEIOBOKFGHM;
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
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		EBPDGFJPEKG.Add(FAGMGGJEEDO.EBPDGFJPEKG);
		if (FAGMGGJEEDO.LFHJIGOKNCJ != 0)
		{
			LFHJIGOKNCJ = FAGMGGJEEDO.LFHJIGOKNCJ;
		}
		if (FAGMGGJEEDO.NOPFMDLNNMH != null)
		{
			if (NOPFMDLNNMH == null)
			{
				NOPFMDLNNMH = new JHCFGJPMEPJ();
			}
			AGDPHGOIHJB.MergeFrom(FAGMGGJEEDO.AGDPHGOIHJB);
		}
		if (FAGMGGJEEDO.KAKHODMGIMN != null)
		{
			if (KAKHODMGIMN == null)
			{
				KAKHODMGIMN = new JHCFGJPMEPJ();
			}
			HLKMMKKOKMF.MergeFrom(FAGMGGJEEDO.HLKMMKKOKMF);
		}
		if (FAGMGGJEEDO.FOIPNALGODJ != null)
		{
			if (FOIPNALGODJ == null)
			{
				FOIPNALGODJ = new JHCFGJPMEPJ();
			}
			GDAIMHDNFAB.MergeFrom(FAGMGGJEEDO.GDAIMHDNFAB);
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
		if (LEIOBOKFGHM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(LEIOBOKFGHM);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (LMEHGECIPPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(LFGKLDPELDJ);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		EBPDGFJPEKG.WriteTo(PIDKCNDGKEF, IKDGFPJKLDF);
		if (LFHJIGOKNCJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(LFHJIGOKNCJ);
		}
		if (NOPFMDLNNMH != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(AGDPHGOIHJB);
		}
		if (KAKHODMGIMN != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(HLKMMKKOKMF);
		}
		if (FOIPNALGODJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(GDAIMHDNFAB);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(HIMFKBLDBNJ FAGMGGJEEDO)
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
		if (LEIOBOKFGHM != FAGMGGJEEDO.LEIOBOKFGHM)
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
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (!EBPDGFJPEKG.Equals(FAGMGGJEEDO.EBPDGFJPEKG))
		{
			return false;
		}
		if (LFHJIGOKNCJ != FAGMGGJEEDO.LFHJIGOKNCJ)
		{
			return false;
		}
		if (!object.Equals(AGDPHGOIHJB, FAGMGGJEEDO.AGDPHGOIHJB))
		{
			return false;
		}
		if (!object.Equals(HLKMMKKOKMF, FAGMGGJEEDO.HLKMMKKOKMF))
		{
			return false;
		}
		if (!object.Equals(GDAIMHDNFAB, FAGMGGJEEDO.GDAIMHDNFAB))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HIMFKBLDBNJ);
	}

	[DebuggerNonUserCode]
	public HIMFKBLDBNJ()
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
			case 16u:
				LEIOBOKFGHM = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 34u:
				if (LMEHGECIPPP == null)
				{
					LMEHGECIPPP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LMEHGECIPPP);
				break;
			case 42u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 48u:
			case 50u:
				EBPDGFJPEKG.AddEntriesFrom(NJLELAOLJLP, IKDGFPJKLDF);
				break;
			case 56u:
				LFHJIGOKNCJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				if (NOPFMDLNNMH == null)
				{
					NOPFMDLNNMH = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(NOPFMDLNNMH);
				break;
			case 74u:
				if (KAKHODMGIMN == null)
				{
					KAKHODMGIMN = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(KAKHODMGIMN);
				break;
			case 82u:
				if (FOIPNALGODJ == null)
				{
					FOIPNALGODJ = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(FOIPNALGODJ);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public HIMFKBLDBNJ Clone()
	{
		return new HIMFKBLDBNJ(this);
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
		if (LEIOBOKFGHM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LEIOBOKFGHM);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (LMEHGECIPPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFGKLDPELDJ);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		num += EBPDGFJPEKG.CalculateSize(IKDGFPJKLDF);
		if (LFHJIGOKNCJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LFHJIGOKNCJ);
		}
		if (NOPFMDLNNMH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AGDPHGOIHJB);
		}
		if (KAKHODMGIMN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HLKMMKKOKMF);
		}
		if (FOIPNALGODJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GDAIMHDNFAB);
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
		if (LEIOBOKFGHM != 0)
		{
			num ^= LEIOBOKFGHM.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (LMEHGECIPPP != null)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		num ^= EBPDGFJPEKG.GetHashCode();
		if (LFHJIGOKNCJ != 0)
		{
			num ^= LFHJIGOKNCJ.GetHashCode();
		}
		if (NOPFMDLNNMH != null)
		{
			num ^= AGDPHGOIHJB.GetHashCode();
		}
		if (KAKHODMGIMN != null)
		{
			num ^= HLKMMKKOKMF.GetHashCode();
		}
		if (FOIPNALGODJ != null)
		{
			num ^= GDAIMHDNFAB.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public HIMFKBLDBNJ(HIMFKBLDBNJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		AJFADCFMLEH = FAGMGGJEEDO.AJFADCFMLEH;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		EBPDGFJPEKG = FAGMGGJEEDO.EBPDGFJPEKG.Clone();
		DBLALKFKNEK = FAGMGGJEEDO.DBLALKFKNEK;
		AGDPHGOIHJB = ((FAGMGGJEEDO.NOPFMDLNNMH != null) ? FAGMGGJEEDO.AGDPHGOIHJB.Clone() : null);
		HLKMMKKOKMF = ((FAGMGGJEEDO.KAKHODMGIMN != null) ? FAGMGGJEEDO.HLKMMKKOKMF.Clone() : null);
		GDAIMHDNFAB = ((FAGMGGJEEDO.FOIPNALGODJ != null) ? FAGMGGJEEDO.GDAIMHDNFAB.Clone() : null);
	}
}
