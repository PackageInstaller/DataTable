using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class INDHBHKGEOK : FNJFJGIKAEC, IMessage<INDHBHKGEOK>, IMessage, IEquatable<INDHBHKGEOK>, IDeepCloneable<INDHBHKGEOK>
{
	private static readonly MessageParser<INDHBHKGEOK> MMNJJHHIGGP = new MessageParser<INDHBHKGEOK>(() => new INDHBHKGEOK());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HKHMBGLMDGE = 2;

	private uint HFFPFCCNKJH;

	public const int GGOECJMOCLC = 3;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int ENKEAJJFBOI = 4;

	private JPKBLHJDOAI LMEHGECIPPP;

	public const int HBGOFNHFGNK = 5;

	private string IJLNFFBALJC = "";

	public const int GMKCCBEGCMA = 6;

	private static readonly MapField<uint, uint>.Codec MMLFDLDNIHA = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 50u);

	private readonly MapField<uint, uint> IKMEJJDOGPA = new MapField<uint, uint>();

	public const int GMPLMIDGIND = 7;

	private uint APCOJHHCFIN;

	public const int DDAPJNNNDIH = 8;

	private JHCFGJPMEPJ HJOBAFNBIND;

	[DebuggerNonUserCode]
	public static MessageParser<INDHBHKGEOK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SandboxRaidReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint AKPJPCPAPMN
	{
		get
		{
			return HFFPFCCNKJH;
		}
		set
		{
			HFFPFCCNKJH = value;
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
	public MapField<uint, uint> LBPEOPBODJM => IKMEJJDOGPA;

	[DebuggerNonUserCode]
	public uint IPEMINGOHPF
	{
		get
		{
			return APCOJHHCFIN;
		}
		set
		{
			APCOJHHCFIN = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ GFCKDNDLHJK
	{
		get
		{
			return HJOBAFNBIND;
		}
		set
		{
			HJOBAFNBIND = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint AOILNOHCNJL => AKPJPCPAPMN;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	public string HJANMMINPGN => GPCAEFFCAME;

	public MapField<uint, uint> GKABBAAAMFB => LBPEOPBODJM;

	public uint BOBFPKBAIOJ => IPEMINGOHPF;

	public JHCFGJPMEPJ PAEAJAGBDIF => GFCKDNDLHJK;

	[DebuggerNonUserCode]
	public INDHBHKGEOK()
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
		if (AKPJPCPAPMN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AKPJPCPAPMN);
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
		num += IKMEJJDOGPA.CalculateSize(MMLFDLDNIHA);
		if (IPEMINGOHPF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IPEMINGOHPF);
		}
		if (HJOBAFNBIND != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GFCKDNDLHJK);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public INDHBHKGEOK(INDHBHKGEOK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HFFPFCCNKJH = FAGMGGJEEDO.HFFPFCCNKJH;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		IKMEJJDOGPA = FAGMGGJEEDO.IKMEJJDOGPA.Clone();
		APCOJHHCFIN = FAGMGGJEEDO.APCOJHHCFIN;
		GFCKDNDLHJK = ((FAGMGGJEEDO.HJOBAFNBIND != null) ? FAGMGGJEEDO.GFCKDNDLHJK.Clone() : null);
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
				AKPJPCPAPMN = NJLELAOLJLP.ReadUInt32();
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
			case 50u:
				IKMEJJDOGPA.AddEntriesFrom(NJLELAOLJLP, MMLFDLDNIHA);
				break;
			case 56u:
				IPEMINGOHPF = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				if (HJOBAFNBIND == null)
				{
					HJOBAFNBIND = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(HJOBAFNBIND);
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
		if (AKPJPCPAPMN != 0)
		{
			num ^= AKPJPCPAPMN.GetHashCode();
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
		num ^= LBPEOPBODJM.GetHashCode();
		if (IPEMINGOHPF != 0)
		{
			num ^= IPEMINGOHPF.GetHashCode();
		}
		if (HJOBAFNBIND != null)
		{
			num ^= GFCKDNDLHJK.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(INDHBHKGEOK FAGMGGJEEDO)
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
		if (AKPJPCPAPMN != FAGMGGJEEDO.AKPJPCPAPMN)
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
		if (!LBPEOPBODJM.Equals(FAGMGGJEEDO.LBPEOPBODJM))
		{
			return false;
		}
		if (IPEMINGOHPF != FAGMGGJEEDO.IPEMINGOHPF)
		{
			return false;
		}
		if (!object.Equals(GFCKDNDLHJK, FAGMGGJEEDO.GFCKDNDLHJK))
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(INDHBHKGEOK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.AKPJPCPAPMN != 0)
		{
			AKPJPCPAPMN = FAGMGGJEEDO.AKPJPCPAPMN;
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
		IKMEJJDOGPA.Add(FAGMGGJEEDO.IKMEJJDOGPA);
		if (FAGMGGJEEDO.IPEMINGOHPF != 0)
		{
			IPEMINGOHPF = FAGMGGJEEDO.IPEMINGOHPF;
		}
		if (FAGMGGJEEDO.HJOBAFNBIND != null)
		{
			if (HJOBAFNBIND == null)
			{
				HJOBAFNBIND = new JHCFGJPMEPJ();
			}
			GFCKDNDLHJK.MergeFrom(FAGMGGJEEDO.GFCKDNDLHJK);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as INDHBHKGEOK);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (AKPJPCPAPMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(AKPJPCPAPMN);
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
		IKMEJJDOGPA.WriteTo(PIDKCNDGKEF, MMLFDLDNIHA);
		if (IPEMINGOHPF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(IPEMINGOHPF);
		}
		if (HJOBAFNBIND != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(GFCKDNDLHJK);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public INDHBHKGEOK Clone()
	{
		return new INDHBHKGEOK(this);
	}
}
