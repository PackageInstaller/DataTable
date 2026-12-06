using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OKIMLLFDIBM : FNJFJGIKAEC, IMessage<OKIMLLFDIBM>, IMessage, IEquatable<OKIMLLFDIBM>, IDeepCloneable<OKIMLLFDIBM>
{
	private static readonly MessageParser<OKIMLLFDIBM> MMNJJHHIGGP = new MessageParser<OKIMLLFDIBM>(() => new OKIMLLFDIBM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HFNEDOLDPOE = 2;

	private uint JCJCNHJNLHA;

	public const int GGOECJMOCLC = 3;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int ENKEAJJFBOI = 4;

	private JPKBLHJDOAI LMEHGECIPPP;

	public const int LOPHDPGKELC = 5;

	private JPKBLHJDOAI NEOAFFKAGNG;

	public const int OAGMJJIGLHF = 6;

	private static readonly FieldCodec<uint> HCEKGPLPKOF = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> EMPOALIKOMG = new RepeatedField<uint>();

	public const int KKJHBHBHHGC = 7;

	private uint EJANLFAKBLK;

	public const int OIOIAIJKDPD = 8;

	private uint PBIAOLFIJOP;

	public const int LHFJMKNABAP = 9;

	private static readonly MapField<uint, uint>.Codec BCCMPIMPGHM = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 74u);

	private readonly MapField<uint, uint> MOLLDCCBAMP = new MapField<uint, uint>();

	public const int BNLPGHPKGNK = 10;

	private int DHLLNGCENPA;

	[DebuggerNonUserCode]
	public static MessageParser<OKIMLLFDIBM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Rouge2PreciousReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI GNFCOGGNDKE
	{
		get
		{
			return NEOAFFKAGNG;
		}
		set
		{
			NEOAFFKAGNG = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> MCECGOJNAPA => EMPOALIKOMG;

	[DebuggerNonUserCode]
	public uint OBMPCABEPHF
	{
		get
		{
			return EJANLFAKBLK;
		}
		set
		{
			EJANLFAKBLK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HFECNFHCGGM
	{
		get
		{
			return PBIAOLFIJOP;
		}
		set
		{
			PBIAOLFIJOP = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> AHOHCDJACGG => MOLLDCCBAMP;

	[DebuggerNonUserCode]
	public int LIJEAPOHEDI
	{
		get
		{
			return DHLLNGCENPA;
		}
		set
		{
			DHLLNGCENPA = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	public JPKBLHJDOAI CBJNHMPKKCN => GNFCOGGNDKE;

	public RepeatedField<uint> MOELFJNGPDD => MCECGOJNAPA;

	public uint LCHEENAAGGA => OBMPCABEPHF;

	public uint CICBJAGANKJ => HFECNFHCGGM;

	public MapField<uint, uint> KGLGPCKECDN => AHOHCDJACGG;

	public int PFJFGDCPAAK => LIJEAPOHEDI;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BJHCINKIEBB);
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
		if (NEOAFFKAGNG != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(GNFCOGGNDKE);
		}
		EMPOALIKOMG.WriteTo(PIDKCNDGKEF, HCEKGPLPKOF);
		if (OBMPCABEPHF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(OBMPCABEPHF);
		}
		if (HFECNFHCGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(HFECNFHCGGM);
		}
		MOLLDCCBAMP.WriteTo(PIDKCNDGKEF, BCCMPIMPGHM);
		if (LIJEAPOHEDI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteInt32(LIJEAPOHEDI);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(OKIMLLFDIBM FAGMGGJEEDO)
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
		if (BJHCINKIEBB != FAGMGGJEEDO.BJHCINKIEBB)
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
		if (!object.Equals(GNFCOGGNDKE, FAGMGGJEEDO.GNFCOGGNDKE))
		{
			return false;
		}
		if (!EMPOALIKOMG.Equals(FAGMGGJEEDO.EMPOALIKOMG))
		{
			return false;
		}
		if (OBMPCABEPHF != FAGMGGJEEDO.OBMPCABEPHF)
		{
			return false;
		}
		if (HFECNFHCGGM != FAGMGGJEEDO.HFECNFHCGGM)
		{
			return false;
		}
		if (!AHOHCDJACGG.Equals(FAGMGGJEEDO.AHOHCDJACGG))
		{
			return false;
		}
		if (LIJEAPOHEDI != FAGMGGJEEDO.LIJEAPOHEDI)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public OKIMLLFDIBM(OKIMLLFDIBM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
		GNFCOGGNDKE = ((FAGMGGJEEDO.NEOAFFKAGNG != null) ? FAGMGGJEEDO.GNFCOGGNDKE.Clone() : null);
		EMPOALIKOMG = FAGMGGJEEDO.EMPOALIKOMG.Clone();
		EJANLFAKBLK = FAGMGGJEEDO.EJANLFAKBLK;
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
		MOLLDCCBAMP = FAGMGGJEEDO.MOLLDCCBAMP.Clone();
		DHLLNGCENPA = FAGMGGJEEDO.DHLLNGCENPA;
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
				BJHCINKIEBB = NJLELAOLJLP.ReadUInt32();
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
				if (NEOAFFKAGNG == null)
				{
					NEOAFFKAGNG = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(NEOAFFKAGNG);
				break;
			case 48u:
			case 50u:
				EMPOALIKOMG.AddEntriesFrom(NJLELAOLJLP, HCEKGPLPKOF);
				break;
			case 56u:
				OBMPCABEPHF = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				HFECNFHCGGM = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				MOLLDCCBAMP.AddEntriesFrom(NJLELAOLJLP, BCCMPIMPGHM);
				break;
			case 80u:
				LIJEAPOHEDI = NJLELAOLJLP.ReadInt32();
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
	public OKIMLLFDIBM Clone()
	{
		return new OKIMLLFDIBM(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OKIMLLFDIBM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BJHCINKIEBB != 0)
		{
			BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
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
		if (FAGMGGJEEDO.NEOAFFKAGNG != null)
		{
			if (NEOAFFKAGNG == null)
			{
				NEOAFFKAGNG = new JPKBLHJDOAI();
			}
			GNFCOGGNDKE.MergeFrom(FAGMGGJEEDO.GNFCOGGNDKE);
		}
		EMPOALIKOMG.Add(FAGMGGJEEDO.EMPOALIKOMG);
		if (FAGMGGJEEDO.OBMPCABEPHF != 0)
		{
			OBMPCABEPHF = FAGMGGJEEDO.OBMPCABEPHF;
		}
		if (FAGMGGJEEDO.HFECNFHCGGM != 0)
		{
			HFECNFHCGGM = FAGMGGJEEDO.HFECNFHCGGM;
		}
		MOLLDCCBAMP.Add(FAGMGGJEEDO.MOLLDCCBAMP);
		if (FAGMGGJEEDO.LIJEAPOHEDI != 0)
		{
			LIJEAPOHEDI = FAGMGGJEEDO.LIJEAPOHEDI;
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
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (LMEHGECIPPP != null)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (NEOAFFKAGNG != null)
		{
			num ^= GNFCOGGNDKE.GetHashCode();
		}
		num ^= EMPOALIKOMG.GetHashCode();
		if (OBMPCABEPHF != 0)
		{
			num ^= OBMPCABEPHF.GetHashCode();
		}
		if (HFECNFHCGGM != 0)
		{
			num ^= HFECNFHCGGM.GetHashCode();
		}
		num ^= AHOHCDJACGG.GetHashCode();
		if (LIJEAPOHEDI != 0)
		{
			num ^= LIJEAPOHEDI.GetHashCode();
		}
		return num;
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
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (LMEHGECIPPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFGKLDPELDJ);
		}
		if (NEOAFFKAGNG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GNFCOGGNDKE);
		}
		num += EMPOALIKOMG.CalculateSize(HCEKGPLPKOF);
		if (OBMPCABEPHF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBMPCABEPHF);
		}
		if (HFECNFHCGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFECNFHCGGM);
		}
		num += MOLLDCCBAMP.CalculateSize(BCCMPIMPGHM);
		if (LIJEAPOHEDI != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LIJEAPOHEDI);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OKIMLLFDIBM);
	}

	[DebuggerNonUserCode]
	public OKIMLLFDIBM()
	{
	}
}
