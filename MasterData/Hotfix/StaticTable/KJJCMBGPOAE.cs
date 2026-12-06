using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KJJCMBGPOAE : FNJFJGIKAEC, IMessage<KJJCMBGPOAE>, IMessage, IEquatable<KJJCMBGPOAE>, IDeepCloneable<KJJCMBGPOAE>
{
	private static readonly MessageParser<KJJCMBGPOAE> MMNJJHHIGGP = new MessageParser<KJJCMBGPOAE>(() => new KJJCMBGPOAE());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int NLGKJBIJLJC = 3;

	private string ENFPKAHOOKK = "";

	public const int LAJALFJENKH = 4;

	private uint PIHDDFKBLJN;

	public const int AGIDCGAPHIM = 5;

	private uint BEGBBPFDLJP;

	public const int BKFNOCGDAPF = 6;

	private uint EHBJMNMHDDF;

	public const int HHHOEBOOEJO = 7;

	private uint PLLABNGAEHC;

	public const int BIJDJKAMOAE = 8;

	private string DEGJNPOFGMA = "";

	public const int HOJDDKNAEFK = 9;

	private static readonly FieldCodec<uint> LIEOEAAIMIB = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> EHICAPBJEAD = new RepeatedField<uint>();

	public const int MEGDKAHJMCL = 10;

	private static readonly MapField<uint, uint>.Codec KNLKAFEHJEN = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 82u);

	private readonly MapField<uint, uint> PHGOIPCELJJ = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<KJJCMBGPOAE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SupportChipBaseChipReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string MJPLMKDHKEB
	{
		get
		{
			return ENFPKAHOOKK;
		}
		set
		{
			ENFPKAHOOKK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint IILPPJKCLIO
	{
		get
		{
			return PIHDDFKBLJN;
		}
		set
		{
			PIHDDFKBLJN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ILFGOGHHKPC
	{
		get
		{
			return BEGBBPFDLJP;
		}
		set
		{
			BEGBBPFDLJP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IBLMIIKGGJM
	{
		get
		{
			return EHBJMNMHDDF;
		}
		set
		{
			EHBJMNMHDDF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KKNENBJPHGB
	{
		get
		{
			return PLLABNGAEHC;
		}
		set
		{
			PLLABNGAEHC = value;
		}
	}

	[DebuggerNonUserCode]
	public string BDEKNLGICBC
	{
		get
		{
			return DEGJNPOFGMA;
		}
		set
		{
			DEGJNPOFGMA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> MPPLBCBPKJB => EHICAPBJEAD;

	[DebuggerNonUserCode]
	public MapField<uint, uint> KELCKCNKEKC => PHGOIPCELJJ;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public string AIFNMLOLAGL => MJPLMKDHKEB;

	public uint LLHOLOLDGHL => IILPPJKCLIO;

	public uint HOGLEHGEDLB => ILFGOGHHKPC;

	public uint JHAOFFICMBK => IBLMIIKGGJM;

	public uint IBAIDCDFGIA => KKNENBJPHGB;

	public string IHJDLBJLDAP => BDEKNLGICBC;

	public RepeatedField<uint> COFKAKPKBHM => MPPLBCBPKJB;

	public MapField<uint, uint> GFDCPKOEEAL => KELCKCNKEKC;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KJJCMBGPOAE);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (MJPLMKDHKEB.Length != 0)
		{
			num ^= MJPLMKDHKEB.GetHashCode();
		}
		if (IILPPJKCLIO != 0)
		{
			num ^= IILPPJKCLIO.GetHashCode();
		}
		if (ILFGOGHHKPC != 0)
		{
			num ^= ILFGOGHHKPC.GetHashCode();
		}
		if (IBLMIIKGGJM != 0)
		{
			num ^= IBLMIIKGGJM.GetHashCode();
		}
		if (KKNENBJPHGB != 0)
		{
			num ^= KKNENBJPHGB.GetHashCode();
		}
		if (BDEKNLGICBC.Length != 0)
		{
			num ^= BDEKNLGICBC.GetHashCode();
		}
		num ^= EHICAPBJEAD.GetHashCode();
		return num ^ KELCKCNKEKC.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (MJPLMKDHKEB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MJPLMKDHKEB);
		}
		if (IILPPJKCLIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IILPPJKCLIO);
		}
		if (ILFGOGHHKPC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ILFGOGHHKPC);
		}
		if (IBLMIIKGGJM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IBLMIIKGGJM);
		}
		if (KKNENBJPHGB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KKNENBJPHGB);
		}
		if (BDEKNLGICBC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BDEKNLGICBC);
		}
		num += EHICAPBJEAD.CalculateSize(LIEOEAAIMIB);
		return num + PHGOIPCELJJ.CalculateSize(KNLKAFEHJEN);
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
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 26u:
				MJPLMKDHKEB = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				IILPPJKCLIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				ILFGOGHHKPC = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				IBLMIIKGGJM = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				KKNENBJPHGB = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				BDEKNLGICBC = NJLELAOLJLP.ReadString();
				break;
			case 72u:
			case 74u:
				EHICAPBJEAD.AddEntriesFrom(NJLELAOLJLP, LIEOEAAIMIB);
				break;
			case 82u:
				PHGOIPCELJJ.AddEntriesFrom(NJLELAOLJLP, KNLKAFEHJEN);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public KJJCMBGPOAE(KJJCMBGPOAE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		ENFPKAHOOKK = FAGMGGJEEDO.ENFPKAHOOKK;
		PIHDDFKBLJN = FAGMGGJEEDO.PIHDDFKBLJN;
		BEGBBPFDLJP = FAGMGGJEEDO.BEGBBPFDLJP;
		EHBJMNMHDDF = FAGMGGJEEDO.EHBJMNMHDDF;
		PLLABNGAEHC = FAGMGGJEEDO.PLLABNGAEHC;
		DEGJNPOFGMA = FAGMGGJEEDO.DEGJNPOFGMA;
		EHICAPBJEAD = FAGMGGJEEDO.EHICAPBJEAD.Clone();
		PHGOIPCELJJ = FAGMGGJEEDO.PHGOIPCELJJ.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(KJJCMBGPOAE FAGMGGJEEDO)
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
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (MJPLMKDHKEB != FAGMGGJEEDO.MJPLMKDHKEB)
		{
			return false;
		}
		if (IILPPJKCLIO != FAGMGGJEEDO.IILPPJKCLIO)
		{
			return false;
		}
		if (ILFGOGHHKPC != FAGMGGJEEDO.ILFGOGHHKPC)
		{
			return false;
		}
		if (IBLMIIKGGJM != FAGMGGJEEDO.IBLMIIKGGJM)
		{
			return false;
		}
		if (KKNENBJPHGB != FAGMGGJEEDO.KKNENBJPHGB)
		{
			return false;
		}
		if (BDEKNLGICBC != FAGMGGJEEDO.BDEKNLGICBC)
		{
			return false;
		}
		if (!EHICAPBJEAD.Equals(FAGMGGJEEDO.EHICAPBJEAD))
		{
			return false;
		}
		if (!KELCKCNKEKC.Equals(FAGMGGJEEDO.KELCKCNKEKC))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (MJPLMKDHKEB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(MJPLMKDHKEB);
		}
		if (IILPPJKCLIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(IILPPJKCLIO);
		}
		if (ILFGOGHHKPC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(ILFGOGHHKPC);
		}
		if (IBLMIIKGGJM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(IBLMIIKGGJM);
		}
		if (KKNENBJPHGB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(KKNENBJPHGB);
		}
		if (BDEKNLGICBC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(BDEKNLGICBC);
		}
		EHICAPBJEAD.WriteTo(PIDKCNDGKEF, LIEOEAAIMIB);
		PHGOIPCELJJ.WriteTo(PIDKCNDGKEF, KNLKAFEHJEN);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public KJJCMBGPOAE()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KJJCMBGPOAE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.MJPLMKDHKEB.Length != 0)
		{
			MJPLMKDHKEB = FAGMGGJEEDO.MJPLMKDHKEB;
		}
		if (FAGMGGJEEDO.IILPPJKCLIO != 0)
		{
			IILPPJKCLIO = FAGMGGJEEDO.IILPPJKCLIO;
		}
		if (FAGMGGJEEDO.ILFGOGHHKPC != 0)
		{
			ILFGOGHHKPC = FAGMGGJEEDO.ILFGOGHHKPC;
		}
		if (FAGMGGJEEDO.IBLMIIKGGJM != 0)
		{
			IBLMIIKGGJM = FAGMGGJEEDO.IBLMIIKGGJM;
		}
		if (FAGMGGJEEDO.KKNENBJPHGB != 0)
		{
			KKNENBJPHGB = FAGMGGJEEDO.KKNENBJPHGB;
		}
		if (FAGMGGJEEDO.BDEKNLGICBC.Length != 0)
		{
			BDEKNLGICBC = FAGMGGJEEDO.BDEKNLGICBC;
		}
		EHICAPBJEAD.Add(FAGMGGJEEDO.EHICAPBJEAD);
		PHGOIPCELJJ.Add(FAGMGGJEEDO.PHGOIPCELJJ);
	}

	[DebuggerNonUserCode]
	public KJJCMBGPOAE Clone()
	{
		return new KJJCMBGPOAE(this);
	}
}
