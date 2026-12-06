using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EEBBCFGHCNF : FNJFJGIKAEC, IMessage<EEBBCFGHCNF>, IMessage, IEquatable<EEBBCFGHCNF>, IDeepCloneable<EEBBCFGHCNF>
{
	private static readonly MessageParser<EEBBCFGHCNF> MMNJJHHIGGP = new MessageParser<EEBBCFGHCNF>(() => new EEBBCFGHCNF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DHHAMKFBHKK = 2;

	private uint CCCLGEICKHN;

	public const int OCHELAGGAOI = 3;

	private uint JJJJMNAKHEH;

	public const int JCPFIHABGJF = 4;

	private static readonly FieldCodec<uint> LDIEOAGKIOO = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> EBCFFIJJPBG = new RepeatedField<uint>();

	public const int IEGCJKPKBPM = 5;

	private JHCFGJPMEPJ MCOPFLIIEEN;

	public const int JEODCLOGIJI = 6;

	private uint BPONOGHFDHD;

	public const int OCMNDEFGNMB = 7;

	private JPKBLHJDOAI INLJDIALJCE;

	public const int BLBHDDJIAFE = 8;

	private string LKPDIHJLDED = "";

	[DebuggerNonUserCode]
	public static MessageParser<EEBBCFGHCNF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivitySweepRewardReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint DADEBLGAHLN
	{
		get
		{
			return CCCLGEICKHN;
		}
		set
		{
			CCCLGEICKHN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PEHKPHFOKJO
	{
		get
		{
			return JJJJMNAKHEH;
		}
		set
		{
			JJJJMNAKHEH = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> FMGBEOFMIDM => EBCFFIJJPBG;

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ ANFGANFCOLA
	{
		get
		{
			return MCOPFLIIEEN;
		}
		set
		{
			MCOPFLIIEEN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KKAIPJLKINJ
	{
		get
		{
			return BPONOGHFDHD;
		}
		set
		{
			BPONOGHFDHD = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI HAEBDCMMHJJ
	{
		get
		{
			return INLJDIALJCE;
		}
		set
		{
			INLJDIALJCE = value;
		}
	}

	[DebuggerNonUserCode]
	public string CIOJCMFLJBN
	{
		get
		{
			return LKPDIHJLDED;
		}
		set
		{
			LKPDIHJLDED = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint OLDJBOELFOL => DADEBLGAHLN;

	public uint KACPLGFLOGG => PEHKPHFOKJO;

	public RepeatedField<uint> PLBJLNMMDCI => FMGBEOFMIDM;

	public JHCFGJPMEPJ FGIBCLFPMIN => ANFGANFCOLA;

	public uint KMLBJLMMOKK => KKAIPJLKINJ;

	public JPKBLHJDOAI IONGOPEIAKF => HAEBDCMMHJJ;

	public string FMGKJBICLDG => CIOJCMFLJBN;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (DADEBLGAHLN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(DADEBLGAHLN);
		}
		if (PEHKPHFOKJO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(PEHKPHFOKJO);
		}
		EBCFFIJJPBG.WriteTo(PIDKCNDGKEF, LDIEOAGKIOO);
		if (MCOPFLIIEEN != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(ANFGANFCOLA);
		}
		if (KKAIPJLKINJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(KKAIPJLKINJ);
		}
		if (INLJDIALJCE != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(HAEBDCMMHJJ);
		}
		if (CIOJCMFLJBN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(CIOJCMFLJBN);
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
		if (DADEBLGAHLN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DADEBLGAHLN);
		}
		if (PEHKPHFOKJO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PEHKPHFOKJO);
		}
		num += EBCFFIJJPBG.CalculateSize(LDIEOAGKIOO);
		if (MCOPFLIIEEN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ANFGANFCOLA);
		}
		if (KKAIPJLKINJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KKAIPJLKINJ);
		}
		if (INLJDIALJCE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HAEBDCMMHJJ);
		}
		if (CIOJCMFLJBN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CIOJCMFLJBN);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EEBBCFGHCNF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.DADEBLGAHLN != 0)
		{
			DADEBLGAHLN = FAGMGGJEEDO.DADEBLGAHLN;
		}
		if (FAGMGGJEEDO.PEHKPHFOKJO != 0)
		{
			PEHKPHFOKJO = FAGMGGJEEDO.PEHKPHFOKJO;
		}
		EBCFFIJJPBG.Add(FAGMGGJEEDO.EBCFFIJJPBG);
		if (FAGMGGJEEDO.MCOPFLIIEEN != null)
		{
			if (MCOPFLIIEEN == null)
			{
				MCOPFLIIEEN = new JHCFGJPMEPJ();
			}
			ANFGANFCOLA.MergeFrom(FAGMGGJEEDO.ANFGANFCOLA);
		}
		if (FAGMGGJEEDO.KKAIPJLKINJ != 0)
		{
			KKAIPJLKINJ = FAGMGGJEEDO.KKAIPJLKINJ;
		}
		if (FAGMGGJEEDO.INLJDIALJCE != null)
		{
			if (INLJDIALJCE == null)
			{
				INLJDIALJCE = new JPKBLHJDOAI();
			}
			HAEBDCMMHJJ.MergeFrom(FAGMGGJEEDO.HAEBDCMMHJJ);
		}
		if (FAGMGGJEEDO.CIOJCMFLJBN.Length != 0)
		{
			CIOJCMFLJBN = FAGMGGJEEDO.CIOJCMFLJBN;
		}
	}

	[DebuggerNonUserCode]
	public EEBBCFGHCNF(EEBBCFGHCNF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		CCCLGEICKHN = FAGMGGJEEDO.CCCLGEICKHN;
		JJJJMNAKHEH = FAGMGGJEEDO.JJJJMNAKHEH;
		EBCFFIJJPBG = FAGMGGJEEDO.EBCFFIJJPBG.Clone();
		ANFGANFCOLA = ((FAGMGGJEEDO.MCOPFLIIEEN != null) ? FAGMGGJEEDO.ANFGANFCOLA.Clone() : null);
		BPONOGHFDHD = FAGMGGJEEDO.BPONOGHFDHD;
		HAEBDCMMHJJ = ((FAGMGGJEEDO.INLJDIALJCE != null) ? FAGMGGJEEDO.HAEBDCMMHJJ.Clone() : null);
		LKPDIHJLDED = FAGMGGJEEDO.LKPDIHJLDED;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EEBBCFGHCNF);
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
				DADEBLGAHLN = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				PEHKPHFOKJO = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				EBCFFIJJPBG.AddEntriesFrom(NJLELAOLJLP, LDIEOAGKIOO);
				break;
			case 42u:
				if (MCOPFLIIEEN == null)
				{
					MCOPFLIIEEN = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(MCOPFLIIEEN);
				break;
			case 48u:
				KKAIPJLKINJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				if (INLJDIALJCE == null)
				{
					INLJDIALJCE = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(INLJDIALJCE);
				break;
			case 66u:
				CIOJCMFLJBN = NJLELAOLJLP.ReadString();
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
		if (DADEBLGAHLN != 0)
		{
			num ^= DADEBLGAHLN.GetHashCode();
		}
		if (PEHKPHFOKJO != 0)
		{
			num ^= PEHKPHFOKJO.GetHashCode();
		}
		num ^= EBCFFIJJPBG.GetHashCode();
		if (MCOPFLIIEEN != null)
		{
			num ^= ANFGANFCOLA.GetHashCode();
		}
		if (KKAIPJLKINJ != 0)
		{
			num ^= KKAIPJLKINJ.GetHashCode();
		}
		if (INLJDIALJCE != null)
		{
			num ^= HAEBDCMMHJJ.GetHashCode();
		}
		if (CIOJCMFLJBN.Length != 0)
		{
			num ^= CIOJCMFLJBN.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public EEBBCFGHCNF()
	{
	}

	[DebuggerNonUserCode]
	public EEBBCFGHCNF Clone()
	{
		return new EEBBCFGHCNF(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(EEBBCFGHCNF FAGMGGJEEDO)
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
		if (DADEBLGAHLN != FAGMGGJEEDO.DADEBLGAHLN)
		{
			return false;
		}
		if (PEHKPHFOKJO != FAGMGGJEEDO.PEHKPHFOKJO)
		{
			return false;
		}
		if (!EBCFFIJJPBG.Equals(FAGMGGJEEDO.EBCFFIJJPBG))
		{
			return false;
		}
		if (!object.Equals(ANFGANFCOLA, FAGMGGJEEDO.ANFGANFCOLA))
		{
			return false;
		}
		if (KKAIPJLKINJ != FAGMGGJEEDO.KKAIPJLKINJ)
		{
			return false;
		}
		if (!object.Equals(HAEBDCMMHJJ, FAGMGGJEEDO.HAEBDCMMHJJ))
		{
			return false;
		}
		if (CIOJCMFLJBN != FAGMGGJEEDO.CIOJCMFLJBN)
		{
			return false;
		}
		return true;
	}
}
