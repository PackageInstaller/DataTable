using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PLNKMEBFFJG : FNJFJGIKAEC, IMessage<PLNKMEBFFJG>, IMessage, IEquatable<PLNKMEBFFJG>, IDeepCloneable<PLNKMEBFFJG>
{
	private static readonly MessageParser<PLNKMEBFFJG> MMNJJHHIGGP = new MessageParser<PLNKMEBFFJG>(() => new PLNKMEBFFJG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FDKHLMIMDFN = 2;

	private uint KNMOEHPGIFE;

	public const int GGOECJMOCLC = 3;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int OBIJNEEFBCA = 4;

	private long JOOMKMPGJND;

	public const int HENJAFOHCIP = 5;

	private uint ONFJNAEINCD;

	public const int CCBNAFCODNB = 6;

	private uint EAGHOAJIIFB;

	public const int GJCLGOEBCFA = 7;

	private uint BMNAMFEOBME;

	public const int AGJDOOLKGCB = 8;

	private static readonly MapField<uint, uint>.Codec CCJMKPHLJPD = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 66u);

	private readonly MapField<uint, uint> LODICAONIHP = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<PLNKMEBFFJG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsSeasonTaskStageReflection.Descriptor.MessageTypes.get_Item(0);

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
	public long EAFGFACGJOP
	{
		get
		{
			return JOOMKMPGJND;
		}
		set
		{
			JOOMKMPGJND = value;
		}
	}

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
	public uint ACHCCCDNPPM
	{
		get
		{
			return EAGHOAJIIFB;
		}
		set
		{
			EAGHOAJIIFB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OBEEKBKENCN
	{
		get
		{
			return BMNAMFEOBME;
		}
		set
		{
			BMNAMFEOBME = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> NFHBMIDOHMF => LODICAONIHP;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KCIPJFKDOHH => NIGNAOPNOIE;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public long AONOBFFFPFK => EAFGFACGJOP;

	public uint FHGHOBHELNK => FAKLGFMHKMI;

	public uint OLJNLKIMMFB => ACHCCCDNPPM;

	public uint BLCHODPPAEG => OBEEKBKENCN;

	public MapField<uint, uint> DNEINOAIOND => NFHBMIDOHMF;

	[DebuggerNonUserCode]
	public PLNKMEBFFJG(PLNKMEBFFJG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		JOOMKMPGJND = FAGMGGJEEDO.JOOMKMPGJND;
		ONFJNAEINCD = FAGMGGJEEDO.ONFJNAEINCD;
		EAGHOAJIIFB = FAGMGGJEEDO.EAGHOAJIIFB;
		BMNAMFEOBME = FAGMGGJEEDO.BMNAMFEOBME;
		LODICAONIHP = FAGMGGJEEDO.LODICAONIHP.Clone();
	}

	[DebuggerNonUserCode]
	public PLNKMEBFFJG()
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
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (EAFGFACGJOP != 0L)
		{
			num ^= EAFGFACGJOP.GetHashCode();
		}
		if (FAKLGFMHKMI != 0)
		{
			num ^= FAKLGFMHKMI.GetHashCode();
		}
		if (ACHCCCDNPPM != 0)
		{
			num ^= ACHCCCDNPPM.GetHashCode();
		}
		if (OBEEKBKENCN != 0)
		{
			num ^= OBEEKBKENCN.GetHashCode();
		}
		return num ^ NFHBMIDOHMF.GetHashCode();
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PLNKMEBFFJG FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.EAFGFACGJOP != 0L)
		{
			EAFGFACGJOP = FAGMGGJEEDO.EAFGFACGJOP;
		}
		if (FAGMGGJEEDO.FAKLGFMHKMI != 0)
		{
			FAKLGFMHKMI = FAGMGGJEEDO.FAKLGFMHKMI;
		}
		if (FAGMGGJEEDO.ACHCCCDNPPM != 0)
		{
			ACHCCCDNPPM = FAGMGGJEEDO.ACHCCCDNPPM;
		}
		if (FAGMGGJEEDO.OBEEKBKENCN != 0)
		{
			OBEEKBKENCN = FAGMGGJEEDO.OBEEKBKENCN;
		}
		LODICAONIHP.Add(FAGMGGJEEDO.LODICAONIHP);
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
		if (EAFGFACGJOP != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt64(EAFGFACGJOP);
		}
		if (FAKLGFMHKMI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(FAKLGFMHKMI);
		}
		if (ACHCCCDNPPM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(ACHCCCDNPPM);
		}
		if (OBEEKBKENCN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(OBEEKBKENCN);
		}
		LODICAONIHP.WriteTo(PIDKCNDGKEF, CCJMKPHLJPD);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PLNKMEBFFJG);
	}

	[DebuggerNonUserCode]
	public PLNKMEBFFJG Clone()
	{
		return new PLNKMEBFFJG(this);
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
		if (EAFGFACGJOP != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EAFGFACGJOP);
		}
		if (FAKLGFMHKMI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FAKLGFMHKMI);
		}
		if (ACHCCCDNPPM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ACHCCCDNPPM);
		}
		if (OBEEKBKENCN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBEEKBKENCN);
		}
		return num + LODICAONIHP.CalculateSize(CCJMKPHLJPD);
	}

	[DebuggerNonUserCode]
	public bool Equals(PLNKMEBFFJG FAGMGGJEEDO)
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
		if (EAFGFACGJOP != FAGMGGJEEDO.EAFGFACGJOP)
		{
			return false;
		}
		if (FAKLGFMHKMI != FAGMGGJEEDO.FAKLGFMHKMI)
		{
			return false;
		}
		if (ACHCCCDNPPM != FAGMGGJEEDO.ACHCCCDNPPM)
		{
			return false;
		}
		if (OBEEKBKENCN != FAGMGGJEEDO.OBEEKBKENCN)
		{
			return false;
		}
		if (!NFHBMIDOHMF.Equals(FAGMGGJEEDO.NFHBMIDOHMF))
		{
			return false;
		}
		return true;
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
			case 32u:
				EAFGFACGJOP = NJLELAOLJLP.ReadInt64();
				break;
			case 40u:
				FAKLGFMHKMI = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				ACHCCCDNPPM = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				OBEEKBKENCN = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				LODICAONIHP.AddEntriesFrom(NJLELAOLJLP, CCJMKPHLJPD);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
