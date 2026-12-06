using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EGAJENCNBJL : FNJFJGIKAEC, IMessage<EGAJENCNBJL>, IMessage, IEquatable<EGAJENCNBJL>, IDeepCloneable<EGAJENCNBJL>
{
	private static readonly MessageParser<EGAJENCNBJL> MMNJJHHIGGP = new MessageParser<EGAJENCNBJL>(() => new EGAJENCNBJL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int NLGKJBIJLJC = 2;

	private string ENFPKAHOOKK = "";

	public const int HFNEDOLDPOE = 3;

	private uint JCJCNHJNLHA;

	public const int KHEMIOKOCDO = 4;

	private uint DKDBIFLIGAH;

	public const int GGOECJMOCLC = 5;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int LAJALFJENKH = 6;

	private uint PIHDDFKBLJN;

	public const int JEBNGAEGGHK = 7;

	private uint CNAIGCJBENB;

	public const int MEGDKAHJMCL = 8;

	private static readonly MapField<uint, uint>.Codec KNLKAFEHJEN = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 66u);

	private readonly MapField<uint, uint> PHGOIPCELJJ = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<EGAJENCNBJL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SupportChipCoreChipReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint EFAPDNEDEAF
	{
		get
		{
			return DKDBIFLIGAH;
		}
		set
		{
			DKDBIFLIGAH = value;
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
	public uint BIKAHDKDGHE
	{
		get
		{
			return CNAIGCJBENB;
		}
		set
		{
			CNAIGCJBENB = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> KELCKCNKEKC => PHGOIPCELJJ;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string AIFNMLOLAGL => MJPLMKDHKEB;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public uint ICKKJHKKLPF => EFAPDNEDEAF;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public uint LLHOLOLDGHL => IILPPJKCLIO;

	public uint CGHMFKGGGCB => BIKAHDKDGHE;

	public MapField<uint, uint> GFDCPKOEEAL => KELCKCNKEKC;

	[DebuggerNonUserCode]
	public EGAJENCNBJL Clone()
	{
		return new EGAJENCNBJL(this);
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
			case 18u:
				MJPLMKDHKEB = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				BJHCINKIEBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				EFAPDNEDEAF = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 48u:
				IILPPJKCLIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				BIKAHDKDGHE = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				PHGOIPCELJJ.AddEntriesFrom(NJLELAOLJLP, KNLKAFEHJEN);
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
		if (MJPLMKDHKEB.Length != 0)
		{
			num ^= MJPLMKDHKEB.GetHashCode();
		}
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		if (EFAPDNEDEAF != 0)
		{
			num ^= EFAPDNEDEAF.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (IILPPJKCLIO != 0)
		{
			num ^= IILPPJKCLIO.GetHashCode();
		}
		if (BIKAHDKDGHE != 0)
		{
			num ^= BIKAHDKDGHE.GetHashCode();
		}
		return num ^ KELCKCNKEKC.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EGAJENCNBJL);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EGAJENCNBJL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.MJPLMKDHKEB.Length != 0)
		{
			MJPLMKDHKEB = FAGMGGJEEDO.MJPLMKDHKEB;
		}
		if (FAGMGGJEEDO.BJHCINKIEBB != 0)
		{
			BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
		}
		if (FAGMGGJEEDO.EFAPDNEDEAF != 0)
		{
			EFAPDNEDEAF = FAGMGGJEEDO.EFAPDNEDEAF;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.IILPPJKCLIO != 0)
		{
			IILPPJKCLIO = FAGMGGJEEDO.IILPPJKCLIO;
		}
		if (FAGMGGJEEDO.BIKAHDKDGHE != 0)
		{
			BIKAHDKDGHE = FAGMGGJEEDO.BIKAHDKDGHE;
		}
		PHGOIPCELJJ.Add(FAGMGGJEEDO.PHGOIPCELJJ);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (MJPLMKDHKEB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(MJPLMKDHKEB);
		}
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BJHCINKIEBB);
		}
		if (EFAPDNEDEAF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(EFAPDNEDEAF);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (IILPPJKCLIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(IILPPJKCLIO);
		}
		if (BIKAHDKDGHE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(BIKAHDKDGHE);
		}
		PHGOIPCELJJ.WriteTo(PIDKCNDGKEF, KNLKAFEHJEN);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MJPLMKDHKEB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MJPLMKDHKEB);
		}
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
		}
		if (EFAPDNEDEAF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EFAPDNEDEAF);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (IILPPJKCLIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IILPPJKCLIO);
		}
		if (BIKAHDKDGHE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BIKAHDKDGHE);
		}
		return num + PHGOIPCELJJ.CalculateSize(KNLKAFEHJEN);
	}

	[DebuggerNonUserCode]
	public EGAJENCNBJL()
	{
	}

	[DebuggerNonUserCode]
	public EGAJENCNBJL(EGAJENCNBJL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ENFPKAHOOKK = FAGMGGJEEDO.ENFPKAHOOKK;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		DKDBIFLIGAH = FAGMGGJEEDO.DKDBIFLIGAH;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		PIHDDFKBLJN = FAGMGGJEEDO.PIHDDFKBLJN;
		CNAIGCJBENB = FAGMGGJEEDO.CNAIGCJBENB;
		PHGOIPCELJJ = FAGMGGJEEDO.PHGOIPCELJJ.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(EGAJENCNBJL FAGMGGJEEDO)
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
		if (MJPLMKDHKEB != FAGMGGJEEDO.MJPLMKDHKEB)
		{
			return false;
		}
		if (BJHCINKIEBB != FAGMGGJEEDO.BJHCINKIEBB)
		{
			return false;
		}
		if (EFAPDNEDEAF != FAGMGGJEEDO.EFAPDNEDEAF)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (IILPPJKCLIO != FAGMGGJEEDO.IILPPJKCLIO)
		{
			return false;
		}
		if (BIKAHDKDGHE != FAGMGGJEEDO.BIKAHDKDGHE)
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
	public override string ToString()
	{
		return string.Empty;
	}
}
