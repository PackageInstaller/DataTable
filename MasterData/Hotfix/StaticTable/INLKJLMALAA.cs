using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class INLKJLMALAA : FNJFJGIKAEC, IMessage<INLKJLMALAA>, IMessage, IEquatable<INLKJLMALAA>, IDeepCloneable<INLKJLMALAA>
{
	private static readonly MessageParser<INLKJLMALAA> MMNJJHHIGGP = new MessageParser<INLKJLMALAA>(() => new INLKJLMALAA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FDKHLMIMDFN = 2;

	private uint KNMOEHPGIFE;

	public const int GGOECJMOCLC = 3;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int MJKOOOBKBDP = 4;

	private JPKBLHJDOAI KCBCLDAGKAK;

	public const int IIKELDLOOFM = 5;

	private uint IHHBEMMENOH;

	public const int KLMBHFGGBGL = 6;

	private uint ILMJGEDPJPN;

	public const int GJCLGOEBCFA = 7;

	private static readonly MapField<uint, uint>.Codec PKOCHHBBMJK = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 58u);

	private readonly MapField<uint, uint> BMNAMFEOBME = new MapField<uint, uint>();

	public const int JFKDKJEGCON = 8;

	private static readonly MapField<uint, uint>.Codec EACPJIICBGF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 66u);

	private readonly MapField<uint, uint> IJBCOGJAKAK = new MapField<uint, uint>();

	public const int PLCPGLIFMBL = 9;

	private static readonly FieldCodec<uint> ICFPEPIAPFJ = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> ODEJHBLEJME = new RepeatedField<uint>();

	public const int HLHLLKLGBCG = 10;

	private static readonly MapField<uint, uint>.Codec NFNHEDGDNBN = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 82u);

	private readonly MapField<uint, uint> KGANCIFGLJJ = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<INLKJLMALAA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsSeasonTaskReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NIGNAOPNOIE
	{
		get
		{
			return KNMOEHPGIFE;
		}
		set
		{
			KNMOEHPGIFE = value;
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
	public JPKBLHJDOAI OMIBMHHMEMM
	{
		get
		{
			return KCBCLDAGKAK;
		}
		set
		{
			KCBCLDAGKAK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IDHNKHMOEHN
	{
		get
		{
			return IHHBEMMENOH;
		}
		set
		{
			IHHBEMMENOH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JANBCAGKDBA
	{
		get
		{
			return ILMJGEDPJPN;
		}
		set
		{
			ILMJGEDPJPN = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> OBEEKBKENCN => BMNAMFEOBME;

	[DebuggerNonUserCode]
	public MapField<uint, uint> HOKPFHEHOMO => IJBCOGJAKAK;

	[DebuggerNonUserCode]
	public RepeatedField<uint> DDJNLLEIGNA => ODEJHBLEJME;

	[DebuggerNonUserCode]
	public MapField<uint, uint> CBJKKKMEENH => KGANCIFGLJJ;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KCIPJFKDOHH => NIGNAOPNOIE;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI CKDEHPPKOEB => OMIBMHHMEMM;

	public uint AKJFLNJEBCF => IDHNKHMOEHN;

	public uint HBKAGACFDJP => JANBCAGKDBA;

	public MapField<uint, uint> BLCHODPPAEG => OBEEKBKENCN;

	public MapField<uint, uint> ONBLODDJJLE => HOKPFHEHOMO;

	public RepeatedField<uint> JEKCCGCNJBD => DDJNLLEIGNA;

	public MapField<uint, uint> CDIPBPPNEAA => CBJKKKMEENH;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (KCBCLDAGKAK != null)
		{
			num ^= OMIBMHHMEMM.GetHashCode();
		}
		if (IDHNKHMOEHN != 0)
		{
			num ^= IDHNKHMOEHN.GetHashCode();
		}
		if (JANBCAGKDBA != 0)
		{
			num ^= JANBCAGKDBA.GetHashCode();
		}
		num ^= OBEEKBKENCN.GetHashCode();
		num ^= HOKPFHEHOMO.GetHashCode();
		num ^= ODEJHBLEJME.GetHashCode();
		return num ^ CBJKKKMEENH.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(INLKJLMALAA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
		{
			NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.KCBCLDAGKAK != null)
		{
			if (KCBCLDAGKAK == null)
			{
				KCBCLDAGKAK = new JPKBLHJDOAI();
			}
			OMIBMHHMEMM.MergeFrom(FAGMGGJEEDO.OMIBMHHMEMM);
		}
		if (FAGMGGJEEDO.IDHNKHMOEHN != 0)
		{
			IDHNKHMOEHN = FAGMGGJEEDO.IDHNKHMOEHN;
		}
		if (FAGMGGJEEDO.JANBCAGKDBA != 0)
		{
			JANBCAGKDBA = FAGMGGJEEDO.JANBCAGKDBA;
		}
		BMNAMFEOBME.Add(FAGMGGJEEDO.BMNAMFEOBME);
		IJBCOGJAKAK.Add(FAGMGGJEEDO.IJBCOGJAKAK);
		ODEJHBLEJME.Add(FAGMGGJEEDO.ODEJHBLEJME);
		KGANCIFGLJJ.Add(FAGMGGJEEDO.KGANCIFGLJJ);
	}

	[DebuggerNonUserCode]
	public INLKJLMALAA Clone()
	{
		return new INLKJLMALAA(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NIGNAOPNOIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NIGNAOPNOIE);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (KCBCLDAGKAK != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(OMIBMHHMEMM);
		}
		if (IDHNKHMOEHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(IDHNKHMOEHN);
		}
		if (JANBCAGKDBA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(JANBCAGKDBA);
		}
		BMNAMFEOBME.WriteTo(PIDKCNDGKEF, PKOCHHBBMJK);
		IJBCOGJAKAK.WriteTo(PIDKCNDGKEF, EACPJIICBGF);
		ODEJHBLEJME.WriteTo(PIDKCNDGKEF, ICFPEPIAPFJ);
		KGANCIFGLJJ.WriteTo(PIDKCNDGKEF, NFNHEDGDNBN);
	}

	[DebuggerNonUserCode]
	public INLKJLMALAA()
	{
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
				NIGNAOPNOIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 34u:
				if (KCBCLDAGKAK == null)
				{
					KCBCLDAGKAK = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KCBCLDAGKAK);
				break;
			case 40u:
				IDHNKHMOEHN = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				JANBCAGKDBA = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				BMNAMFEOBME.AddEntriesFrom(NJLELAOLJLP, PKOCHHBBMJK);
				break;
			case 66u:
				IJBCOGJAKAK.AddEntriesFrom(NJLELAOLJLP, EACPJIICBGF);
				break;
			case 72u:
			case 74u:
				ODEJHBLEJME.AddEntriesFrom(NJLELAOLJLP, ICFPEPIAPFJ);
				break;
			case 82u:
				KGANCIFGLJJ.AddEntriesFrom(NJLELAOLJLP, NFNHEDGDNBN);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as INLKJLMALAA);
	}

	[DebuggerNonUserCode]
	public bool Equals(INLKJLMALAA FAGMGGJEEDO)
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
		if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (!object.Equals(OMIBMHHMEMM, FAGMGGJEEDO.OMIBMHHMEMM))
		{
			return false;
		}
		if (IDHNKHMOEHN != FAGMGGJEEDO.IDHNKHMOEHN)
		{
			return false;
		}
		if (JANBCAGKDBA != FAGMGGJEEDO.JANBCAGKDBA)
		{
			return false;
		}
		if (!OBEEKBKENCN.Equals(FAGMGGJEEDO.OBEEKBKENCN))
		{
			return false;
		}
		if (!HOKPFHEHOMO.Equals(FAGMGGJEEDO.HOKPFHEHOMO))
		{
			return false;
		}
		if (!ODEJHBLEJME.Equals(FAGMGGJEEDO.ODEJHBLEJME))
		{
			return false;
		}
		if (!CBJKKKMEENH.Equals(FAGMGGJEEDO.CBJKKKMEENH))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NIGNAOPNOIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIGNAOPNOIE);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (KCBCLDAGKAK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OMIBMHHMEMM);
		}
		if (IDHNKHMOEHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDHNKHMOEHN);
		}
		if (JANBCAGKDBA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JANBCAGKDBA);
		}
		num += BMNAMFEOBME.CalculateSize(PKOCHHBBMJK);
		num += IJBCOGJAKAK.CalculateSize(EACPJIICBGF);
		num += ODEJHBLEJME.CalculateSize(ICFPEPIAPFJ);
		return num + KGANCIFGLJJ.CalculateSize(NFNHEDGDNBN);
	}

	[DebuggerNonUserCode]
	public INLKJLMALAA(INLKJLMALAA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		OMIBMHHMEMM = ((FAGMGGJEEDO.KCBCLDAGKAK != null) ? FAGMGGJEEDO.OMIBMHHMEMM.Clone() : null);
		IHHBEMMENOH = FAGMGGJEEDO.IHHBEMMENOH;
		ILMJGEDPJPN = FAGMGGJEEDO.ILMJGEDPJPN;
		BMNAMFEOBME = FAGMGGJEEDO.BMNAMFEOBME.Clone();
		IJBCOGJAKAK = FAGMGGJEEDO.IJBCOGJAKAK.Clone();
		ODEJHBLEJME = FAGMGGJEEDO.ODEJHBLEJME.Clone();
		KGANCIFGLJJ = FAGMGGJEEDO.KGANCIFGLJJ.Clone();
	}
}
