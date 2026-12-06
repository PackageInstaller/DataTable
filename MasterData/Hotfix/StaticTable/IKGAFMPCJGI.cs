using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IKGAFMPCJGI : FNJFJGIKAEC, IMessage<IKGAFMPCJGI>, IMessage, IEquatable<IKGAFMPCJGI>, IDeepCloneable<IKGAFMPCJGI>
{
	private static readonly MessageParser<IKGAFMPCJGI> MMNJJHHIGGP = new MessageParser<IKGAFMPCJGI>(() => new IKGAFMPCJGI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int MAGKOJKDJPC = 3;

	private string HKEJAKFEBGO = "";

	public const int LAJALFJENKH = 4;

	private uint PIHDDFKBLJN;

	public const int MBKDANLEPDK = 5;

	private uint GCMIOPOCHGH;

	public const int LMCKPKHFNHA = 6;

	private static readonly FieldCodec<uint> FAIGHFBOAME = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> OCPCBPOGIEK = new RepeatedField<uint>();

	public const int EOOLIFLINGB = 7;

	private static readonly FieldCodec<uint> BICEPGILPLB = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> PGOGALALKDB = new RepeatedField<uint>();

	public const int NEFNFDJALIN = 8;

	private string KJPNKEBDNPE = "";

	public const int IIKELDLOOFM = 9;

	private uint IHHBEMMENOH;

	public const int KJHBGDILBAP = 10;

	private uint ECNGOEAFOEC;

	public const int MINENHPEAEA = 11;

	private static readonly FieldCodec<uint> GIAAOOHFBMB = FieldCodec.ForUInt32(90u);

	private readonly RepeatedField<uint> CBJCEKMGAIJ = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<IKGAFMPCJGI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageIndexReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string CAICKIIIIHG
	{
		get
		{
			return HKEJAKFEBGO;
		}
		set
		{
			HKEJAKFEBGO = ProtoPreconditions.CheckNotNull(value, "value");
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
	public RepeatedField<uint> GMEBEJJFBAI => OCPCBPOGIEK;

	[DebuggerNonUserCode]
	public RepeatedField<uint> BLFPMHBOHLE => PGOGALALKDB;

	[DebuggerNonUserCode]
	public string IENFAKKIPEM
	{
		get
		{
			return KJPNKEBDNPE;
		}
		set
		{
			KJPNKEBDNPE = ProtoPreconditions.CheckNotNull(value, "value");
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
	public uint JBALMEAODIK
	{
		get
		{
			return ECNGOEAFOEC;
		}
		set
		{
			ECNGOEAFOEC = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> HADLJHNHFNC => CBJCEKMGAIJ;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public string EDGBAJNOBNO => CAICKIIIIHG;

	public uint LLHOLOLDGHL => IILPPJKCLIO;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public RepeatedField<uint> GILKJABBCCK => GMEBEJJFBAI;

	public RepeatedField<uint> NNBEOFLIMPC => BLFPMHBOHLE;

	public string GMMOMGEMNBG => IENFAKKIPEM;

	public uint AKJFLNJEBCF => IDHNKHMOEHN;

	public uint CCPAKCDCOGK => JBALMEAODIK;

	public RepeatedField<uint> FCOKPLKDGLF => HADLJHNHFNC;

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
				CAICKIIIIHG = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				IILPPJKCLIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
			case 50u:
				OCPCBPOGIEK.AddEntriesFrom(NJLELAOLJLP, FAIGHFBOAME);
				break;
			case 56u:
			case 58u:
				PGOGALALKDB.AddEntriesFrom(NJLELAOLJLP, BICEPGILPLB);
				break;
			case 66u:
				IENFAKKIPEM = NJLELAOLJLP.ReadString();
				break;
			case 72u:
				IDHNKHMOEHN = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				JBALMEAODIK = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
			case 90u:
				CBJCEKMGAIJ.AddEntriesFrom(NJLELAOLJLP, GIAAOOHFBMB);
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
		if (CAICKIIIIHG.Length != 0)
		{
			num ^= CAICKIIIIHG.GetHashCode();
		}
		if (IILPPJKCLIO != 0)
		{
			num ^= IILPPJKCLIO.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		num ^= OCPCBPOGIEK.GetHashCode();
		num ^= PGOGALALKDB.GetHashCode();
		if (IENFAKKIPEM.Length != 0)
		{
			num ^= IENFAKKIPEM.GetHashCode();
		}
		if (IDHNKHMOEHN != 0)
		{
			num ^= IDHNKHMOEHN.GetHashCode();
		}
		if (JBALMEAODIK != 0)
		{
			num ^= JBALMEAODIK.GetHashCode();
		}
		return num ^ CBJCEKMGAIJ.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IKGAFMPCJGI FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.CAICKIIIIHG.Length != 0)
		{
			CAICKIIIIHG = FAGMGGJEEDO.CAICKIIIIHG;
		}
		if (FAGMGGJEEDO.IILPPJKCLIO != 0)
		{
			IILPPJKCLIO = FAGMGGJEEDO.IILPPJKCLIO;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		OCPCBPOGIEK.Add(FAGMGGJEEDO.OCPCBPOGIEK);
		PGOGALALKDB.Add(FAGMGGJEEDO.PGOGALALKDB);
		if (FAGMGGJEEDO.IENFAKKIPEM.Length != 0)
		{
			IENFAKKIPEM = FAGMGGJEEDO.IENFAKKIPEM;
		}
		if (FAGMGGJEEDO.IDHNKHMOEHN != 0)
		{
			IDHNKHMOEHN = FAGMGGJEEDO.IDHNKHMOEHN;
		}
		if (FAGMGGJEEDO.JBALMEAODIK != 0)
		{
			JBALMEAODIK = FAGMGGJEEDO.JBALMEAODIK;
		}
		CBJCEKMGAIJ.Add(FAGMGGJEEDO.CBJCEKMGAIJ);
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
		if (CAICKIIIIHG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(CAICKIIIIHG);
		}
		if (IILPPJKCLIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(IILPPJKCLIO);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		OCPCBPOGIEK.WriteTo(PIDKCNDGKEF, FAIGHFBOAME);
		PGOGALALKDB.WriteTo(PIDKCNDGKEF, BICEPGILPLB);
		if (IENFAKKIPEM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(IENFAKKIPEM);
		}
		if (IDHNKHMOEHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(IDHNKHMOEHN);
		}
		if (JBALMEAODIK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(JBALMEAODIK);
		}
		CBJCEKMGAIJ.WriteTo(PIDKCNDGKEF, GIAAOOHFBMB);
	}

	[DebuggerNonUserCode]
	public IKGAFMPCJGI Clone()
	{
		return new IKGAFMPCJGI(this);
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
		if (CAICKIIIIHG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CAICKIIIIHG);
		}
		if (IILPPJKCLIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IILPPJKCLIO);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		num += OCPCBPOGIEK.CalculateSize(FAIGHFBOAME);
		num += PGOGALALKDB.CalculateSize(BICEPGILPLB);
		if (IENFAKKIPEM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IENFAKKIPEM);
		}
		if (IDHNKHMOEHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDHNKHMOEHN);
		}
		if (JBALMEAODIK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JBALMEAODIK);
		}
		return num + CBJCEKMGAIJ.CalculateSize(GIAAOOHFBMB);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IKGAFMPCJGI);
	}

	[DebuggerNonUserCode]
	public bool Equals(IKGAFMPCJGI FAGMGGJEEDO)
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
		if (CAICKIIIIHG != FAGMGGJEEDO.CAICKIIIIHG)
		{
			return false;
		}
		if (IILPPJKCLIO != FAGMGGJEEDO.IILPPJKCLIO)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (!OCPCBPOGIEK.Equals(FAGMGGJEEDO.OCPCBPOGIEK))
		{
			return false;
		}
		if (!PGOGALALKDB.Equals(FAGMGGJEEDO.PGOGALALKDB))
		{
			return false;
		}
		if (IENFAKKIPEM != FAGMGGJEEDO.IENFAKKIPEM)
		{
			return false;
		}
		if (IDHNKHMOEHN != FAGMGGJEEDO.IDHNKHMOEHN)
		{
			return false;
		}
		if (JBALMEAODIK != FAGMGGJEEDO.JBALMEAODIK)
		{
			return false;
		}
		if (!CBJCEKMGAIJ.Equals(FAGMGGJEEDO.CBJCEKMGAIJ))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public IKGAFMPCJGI()
	{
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
	public IKGAFMPCJGI(IKGAFMPCJGI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		HKEJAKFEBGO = FAGMGGJEEDO.HKEJAKFEBGO;
		PIHDDFKBLJN = FAGMGGJEEDO.PIHDDFKBLJN;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		OCPCBPOGIEK = FAGMGGJEEDO.OCPCBPOGIEK.Clone();
		PGOGALALKDB = FAGMGGJEEDO.PGOGALALKDB.Clone();
		KJPNKEBDNPE = FAGMGGJEEDO.KJPNKEBDNPE;
		IHHBEMMENOH = FAGMGGJEEDO.IHHBEMMENOH;
		ECNGOEAFOEC = FAGMGGJEEDO.ECNGOEAFOEC;
		CBJCEKMGAIJ = FAGMGGJEEDO.CBJCEKMGAIJ.Clone();
	}
}
