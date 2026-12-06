using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ALNLMMKGLIL : FNJFJGIKAEC, IMessage<ALNLMMKGLIL>, IMessage, IEquatable<ALNLMMKGLIL>, IDeepCloneable<ALNLMMKGLIL>
{
	private static readonly MessageParser<ALNLMMKGLIL> MMNJJHHIGGP = new MessageParser<ALNLMMKGLIL>(() => new ALNLMMKGLIL());

	public const int JEMEHILIADL = 1;

	private uint HBLGHHKJIFE;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int CGPJOIAPOEA = 3;

	private JPKBLHJDOAI HOGMBHJDGJK;

	public const int JOCGPEKHBEF = 4;

	private JPKBLHJDOAI BFGNDABPELE;

	public const int HCLLKDMIALL = 5;

	private string LGFKGBCOFNK = "";

	public const int GCICJFGFJJN = 6;

	private string PGOICDFFOBF = "";

	public const int EANNANKFGBC = 7;

	private static readonly FieldCodec<uint> NIPIIPFODAA = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> KAKIPKKNCKC = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<ALNLMMKGLIL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AmoActivityMainReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint GPNFDGAOIBF
	{
		get
		{
			return HBLGHHKJIFE;
		}
		set
		{
			HBLGHHKJIFE = value;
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
	public JPKBLHJDOAI EOFCCDHFCNK
	{
		get
		{
			return HOGMBHJDGJK;
		}
		set
		{
			HOGMBHJDGJK = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI NMIDHLLMJFK
	{
		get
		{
			return BFGNDABPELE;
		}
		set
		{
			BFGNDABPELE = value;
		}
	}

	[DebuggerNonUserCode]
	public string DCKHJEPAPOG
	{
		get
		{
			return LGFKGBCOFNK;
		}
		set
		{
			LGFKGBCOFNK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string JPAOADCNIAN
	{
		get
		{
			return PGOICDFFOBF;
		}
		set
		{
			PGOICDFFOBF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> NEFEJDJNENA => KAKIPKKNCKC;

	public uint AMDJDDPDGED => GPNFDGAOIBF;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI JFIBCKJJKDM => EOFCCDHFCNK;

	public JPKBLHJDOAI PPMOHGFIHAC => NMIDHLLMJFK;

	public string BJCLDOAMCNB => DCKHJEPAPOG;

	public string AFBMMJHAAPH => JPAOADCNIAN;

	public RepeatedField<uint> HLCMLKBLLOM => NEFEJDJNENA;

	[DebuggerNonUserCode]
	public void MergeFrom(ALNLMMKGLIL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.GPNFDGAOIBF != 0)
		{
			GPNFDGAOIBF = FAGMGGJEEDO.GPNFDGAOIBF;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.HOGMBHJDGJK != null)
		{
			if (HOGMBHJDGJK == null)
			{
				HOGMBHJDGJK = new JPKBLHJDOAI();
			}
			EOFCCDHFCNK.MergeFrom(FAGMGGJEEDO.EOFCCDHFCNK);
		}
		if (FAGMGGJEEDO.BFGNDABPELE != null)
		{
			if (BFGNDABPELE == null)
			{
				BFGNDABPELE = new JPKBLHJDOAI();
			}
			NMIDHLLMJFK.MergeFrom(FAGMGGJEEDO.NMIDHLLMJFK);
		}
		if (FAGMGGJEEDO.DCKHJEPAPOG.Length != 0)
		{
			DCKHJEPAPOG = FAGMGGJEEDO.DCKHJEPAPOG;
		}
		if (FAGMGGJEEDO.JPAOADCNIAN.Length != 0)
		{
			JPAOADCNIAN = FAGMGGJEEDO.JPAOADCNIAN;
		}
		KAKIPKKNCKC.Add(FAGMGGJEEDO.KAKIPKKNCKC);
	}

	[DebuggerNonUserCode]
	public bool Equals(ALNLMMKGLIL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GPNFDGAOIBF != FAGMGGJEEDO.GPNFDGAOIBF)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (!object.Equals(EOFCCDHFCNK, FAGMGGJEEDO.EOFCCDHFCNK))
		{
			return false;
		}
		if (!object.Equals(NMIDHLLMJFK, FAGMGGJEEDO.NMIDHLLMJFK))
		{
			return false;
		}
		if (DCKHJEPAPOG != FAGMGGJEEDO.DCKHJEPAPOG)
		{
			return false;
		}
		if (JPAOADCNIAN != FAGMGGJEEDO.JPAOADCNIAN)
		{
			return false;
		}
		if (!KAKIPKKNCKC.Equals(FAGMGGJEEDO.KAKIPKKNCKC))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ALNLMMKGLIL);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GPNFDGAOIBF != 0)
		{
			num ^= GPNFDGAOIBF.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (HOGMBHJDGJK != null)
		{
			num ^= EOFCCDHFCNK.GetHashCode();
		}
		if (BFGNDABPELE != null)
		{
			num ^= NMIDHLLMJFK.GetHashCode();
		}
		if (DCKHJEPAPOG.Length != 0)
		{
			num ^= DCKHJEPAPOG.GetHashCode();
		}
		if (JPAOADCNIAN.Length != 0)
		{
			num ^= JPAOADCNIAN.GetHashCode();
		}
		return num ^ KAKIPKKNCKC.GetHashCode();
	}

	public override long GetID()
	{
		return GPNFDGAOIBF;
	}

	[DebuggerNonUserCode]
	public ALNLMMKGLIL Clone()
	{
		return new ALNLMMKGLIL(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (GPNFDGAOIBF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GPNFDGAOIBF);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (HOGMBHJDGJK != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(EOFCCDHFCNK);
		}
		if (BFGNDABPELE != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(NMIDHLLMJFK);
		}
		if (DCKHJEPAPOG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(DCKHJEPAPOG);
		}
		if (JPAOADCNIAN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(JPAOADCNIAN);
		}
		KAKIPKKNCKC.WriteTo(PIDKCNDGKEF, NIPIIPFODAA);
	}

	[DebuggerNonUserCode]
	public ALNLMMKGLIL(ALNLMMKGLIL FAGMGGJEEDO)
		: this()
	{
		HBLGHHKJIFE = FAGMGGJEEDO.HBLGHHKJIFE;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		EOFCCDHFCNK = ((FAGMGGJEEDO.HOGMBHJDGJK != null) ? FAGMGGJEEDO.EOFCCDHFCNK.Clone() : null);
		NMIDHLLMJFK = ((FAGMGGJEEDO.BFGNDABPELE != null) ? FAGMGGJEEDO.NMIDHLLMJFK.Clone() : null);
		LGFKGBCOFNK = FAGMGGJEEDO.LGFKGBCOFNK;
		PGOICDFFOBF = FAGMGGJEEDO.PGOICDFFOBF;
		KAKIPKKNCKC = FAGMGGJEEDO.KAKIPKKNCKC.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public ALNLMMKGLIL()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GPNFDGAOIBF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GPNFDGAOIBF);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (HOGMBHJDGJK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EOFCCDHFCNK);
		}
		if (BFGNDABPELE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NMIDHLLMJFK);
		}
		if (DCKHJEPAPOG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DCKHJEPAPOG);
		}
		if (JPAOADCNIAN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JPAOADCNIAN);
		}
		return num + KAKIPKKNCKC.CalculateSize(NIPIIPFODAA);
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
				GPNFDGAOIBF = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 26u:
				if (HOGMBHJDGJK == null)
				{
					HOGMBHJDGJK = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(HOGMBHJDGJK);
				break;
			case 34u:
				if (BFGNDABPELE == null)
				{
					BFGNDABPELE = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BFGNDABPELE);
				break;
			case 42u:
				DCKHJEPAPOG = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				JPAOADCNIAN = NJLELAOLJLP.ReadString();
				break;
			case 56u:
			case 58u:
				KAKIPKKNCKC.AddEntriesFrom(NJLELAOLJLP, NIPIIPFODAA);
				break;
			}
		}
	}
}
