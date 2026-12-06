using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OAHPCCIACKP : FNJFJGIKAEC, IMessage<OAHPCCIACKP>, IMessage, IEquatable<OAHPCCIACKP>, IDeepCloneable<OAHPCCIACKP>
{
	private static readonly MessageParser<OAHPCCIACKP> MMNJJHHIGGP = new MessageParser<OAHPCCIACKP>(() => new OAHPCCIACKP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int ENKEAJJFBOI = 3;

	private JPKBLHJDOAI LMEHGECIPPP;

	public const int JFDKDJEDCEM = 4;

	private JPKBLHJDOAI AEIJLIKEOKL;

	public const int PMAPBGKDGDD = 5;

	private uint EFJKKHPCFAA;

	public const int NOBLLCDGCDH = 6;

	private uint CJLJDMPBFFJ;

	public const int CCIDBNGJFIC = 7;

	private static readonly FieldCodec<uint> FFJFIMOFLKI = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> CIGOIHLCKOA = new RepeatedField<uint>();

	public const int GNLBJHCFOJK = 8;

	private static readonly FieldCodec<uint> AFKPMNHPCOI = FieldCodec.ForUInt32(66u);

	private readonly RepeatedField<uint> JOLCLOPONNN = new RepeatedField<uint>();

	public const int IDHJCIFLIBJ = 9;

	private uint LAAGOADLEMH;

	public const int NBOABIIJFBG = 10;

	private uint OPABAIKOHIF;

	[DebuggerNonUserCode]
	public static MessageParser<OAHPCCIACKP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarSuppressionReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI MJPDCLOOJNJ
	{
		get
		{
			return AEIJLIKEOKL;
		}
		set
		{
			AEIJLIKEOKL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MHOIHHEGJAC
	{
		get
		{
			return EFJKKHPCFAA;
		}
		set
		{
			EFJKKHPCFAA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PDBAGEINHFI
	{
		get
		{
			return CJLJDMPBFFJ;
		}
		set
		{
			CJLJDMPBFFJ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> PHLCLFCOIHM => CIGOIHLCKOA;

	[DebuggerNonUserCode]
	public RepeatedField<uint> HOIGBNIHGBI => JOLCLOPONNN;

	[DebuggerNonUserCode]
	public uint HDPFOCOIHKO
	{
		get
		{
			return LAAGOADLEMH;
		}
		set
		{
			LAAGOADLEMH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HINBGCOBJFL
	{
		get
		{
			return OPABAIKOHIF;
		}
		set
		{
			OPABAIKOHIF = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	public JPKBLHJDOAI DDAGFEBDEMP => MJPDCLOOJNJ;

	public uint FJPHINJAGBC => MHOIHHEGJAC;

	public uint FFMIJDJFCOA => PDBAGEINHFI;

	public RepeatedField<uint> KPFGLKKMDGB => PHLCLFCOIHM;

	public RepeatedField<uint> CJHOABNIOMN => HOIGBNIHGBI;

	public uint GDNCJEDPLIB => HDPFOCOIHKO;

	public uint EBOEBJKCMOL => HINBGCOBJFL;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OAHPCCIACKP);
	}

	[DebuggerNonUserCode]
	public OAHPCCIACKP()
	{
	}

	[DebuggerNonUserCode]
	public OAHPCCIACKP(OAHPCCIACKP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
		MJPDCLOOJNJ = ((FAGMGGJEEDO.AEIJLIKEOKL != null) ? FAGMGGJEEDO.MJPDCLOOJNJ.Clone() : null);
		EFJKKHPCFAA = FAGMGGJEEDO.EFJKKHPCFAA;
		CJLJDMPBFFJ = FAGMGGJEEDO.CJLJDMPBFFJ;
		CIGOIHLCKOA = FAGMGGJEEDO.CIGOIHLCKOA.Clone();
		JOLCLOPONNN = FAGMGGJEEDO.JOLCLOPONNN.Clone();
		LAAGOADLEMH = FAGMGGJEEDO.LAAGOADLEMH;
		OPABAIKOHIF = FAGMGGJEEDO.OPABAIKOHIF;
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
				if (LMEHGECIPPP == null)
				{
					LMEHGECIPPP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LMEHGECIPPP);
				break;
			case 34u:
				if (AEIJLIKEOKL == null)
				{
					AEIJLIKEOKL = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(AEIJLIKEOKL);
				break;
			case 40u:
				MHOIHHEGJAC = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				PDBAGEINHFI = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
			case 58u:
				CIGOIHLCKOA.AddEntriesFrom(NJLELAOLJLP, FFJFIMOFLKI);
				break;
			case 64u:
			case 66u:
				JOLCLOPONNN.AddEntriesFrom(NJLELAOLJLP, AFKPMNHPCOI);
				break;
			case 72u:
				HDPFOCOIHKO = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				HINBGCOBJFL = NJLELAOLJLP.ReadUInt32();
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
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (LMEHGECIPPP != null)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (AEIJLIKEOKL != null)
		{
			num ^= MJPDCLOOJNJ.GetHashCode();
		}
		if (MHOIHHEGJAC != 0)
		{
			num ^= MHOIHHEGJAC.GetHashCode();
		}
		if (PDBAGEINHFI != 0)
		{
			num ^= PDBAGEINHFI.GetHashCode();
		}
		num ^= CIGOIHLCKOA.GetHashCode();
		num ^= JOLCLOPONNN.GetHashCode();
		if (HDPFOCOIHKO != 0)
		{
			num ^= HDPFOCOIHKO.GetHashCode();
		}
		if (HINBGCOBJFL != 0)
		{
			num ^= HINBGCOBJFL.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public OAHPCCIACKP Clone()
	{
		return new OAHPCCIACKP(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OAHPCCIACKP FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.LMEHGECIPPP != null)
		{
			if (LMEHGECIPPP == null)
			{
				LMEHGECIPPP = new JPKBLHJDOAI();
			}
			LFGKLDPELDJ.MergeFrom(FAGMGGJEEDO.LFGKLDPELDJ);
		}
		if (FAGMGGJEEDO.AEIJLIKEOKL != null)
		{
			if (AEIJLIKEOKL == null)
			{
				AEIJLIKEOKL = new JPKBLHJDOAI();
			}
			MJPDCLOOJNJ.MergeFrom(FAGMGGJEEDO.MJPDCLOOJNJ);
		}
		if (FAGMGGJEEDO.MHOIHHEGJAC != 0)
		{
			MHOIHHEGJAC = FAGMGGJEEDO.MHOIHHEGJAC;
		}
		if (FAGMGGJEEDO.PDBAGEINHFI != 0)
		{
			PDBAGEINHFI = FAGMGGJEEDO.PDBAGEINHFI;
		}
		CIGOIHLCKOA.Add(FAGMGGJEEDO.CIGOIHLCKOA);
		JOLCLOPONNN.Add(FAGMGGJEEDO.JOLCLOPONNN);
		if (FAGMGGJEEDO.HDPFOCOIHKO != 0)
		{
			HDPFOCOIHKO = FAGMGGJEEDO.HDPFOCOIHKO;
		}
		if (FAGMGGJEEDO.HINBGCOBJFL != 0)
		{
			HINBGCOBJFL = FAGMGGJEEDO.HINBGCOBJFL;
		}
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
		if (LMEHGECIPPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFGKLDPELDJ);
		}
		if (AEIJLIKEOKL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MJPDCLOOJNJ);
		}
		if (MHOIHHEGJAC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MHOIHHEGJAC);
		}
		if (PDBAGEINHFI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PDBAGEINHFI);
		}
		num += CIGOIHLCKOA.CalculateSize(FFJFIMOFLKI);
		num += JOLCLOPONNN.CalculateSize(AFKPMNHPCOI);
		if (HDPFOCOIHKO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HDPFOCOIHKO);
		}
		if (HINBGCOBJFL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HINBGCOBJFL);
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(OAHPCCIACKP FAGMGGJEEDO)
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
		if (!object.Equals(LFGKLDPELDJ, FAGMGGJEEDO.LFGKLDPELDJ))
		{
			return false;
		}
		if (!object.Equals(MJPDCLOOJNJ, FAGMGGJEEDO.MJPDCLOOJNJ))
		{
			return false;
		}
		if (MHOIHHEGJAC != FAGMGGJEEDO.MHOIHHEGJAC)
		{
			return false;
		}
		if (PDBAGEINHFI != FAGMGGJEEDO.PDBAGEINHFI)
		{
			return false;
		}
		if (!CIGOIHLCKOA.Equals(FAGMGGJEEDO.CIGOIHLCKOA))
		{
			return false;
		}
		if (!JOLCLOPONNN.Equals(FAGMGGJEEDO.JOLCLOPONNN))
		{
			return false;
		}
		if (HDPFOCOIHKO != FAGMGGJEEDO.HDPFOCOIHKO)
		{
			return false;
		}
		if (HINBGCOBJFL != FAGMGGJEEDO.HINBGCOBJFL)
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
		if (LMEHGECIPPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(LFGKLDPELDJ);
		}
		if (AEIJLIKEOKL != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(MJPDCLOOJNJ);
		}
		if (MHOIHHEGJAC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(MHOIHHEGJAC);
		}
		if (PDBAGEINHFI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(PDBAGEINHFI);
		}
		CIGOIHLCKOA.WriteTo(PIDKCNDGKEF, FFJFIMOFLKI);
		JOLCLOPONNN.WriteTo(PIDKCNDGKEF, AFKPMNHPCOI);
		if (HDPFOCOIHKO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(HDPFOCOIHKO);
		}
		if (HINBGCOBJFL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(HINBGCOBJFL);
		}
	}
}
