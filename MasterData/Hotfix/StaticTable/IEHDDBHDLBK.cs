using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IEHDDBHDLBK : FNJFJGIKAEC, IMessage<IEHDDBHDLBK>, IMessage, IEquatable<IEHDDBHDLBK>, IDeepCloneable<IEHDDBHDLBK>
{
	private static readonly MessageParser<IEHDDBHDLBK> MMNJJHHIGGP = new MessageParser<IEHDDBHDLBK>(() => new IEHDDBHDLBK());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GNMEJIGGEFN = 2;

	private int EDMFEOOEDEI;

	public const int AGEIFHEGPAN = 3;

	private static readonly MapField<int, int>.Codec APCPCIBNKHG = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 26u);

	private readonly MapField<int, int> IJLMOLABBLF = new MapField<int, int>();

	public const int FEIOLDOHEPA = 4;

	private int DDHOLDEJLLA;

	public const int FDHBALKKLIE = 5;

	private bool CDBHPKAOBAK;

	public const int DPKHLAGICID = 6;

	private int ODOLDCLEEAH;

	[DebuggerNonUserCode]
	public static MessageParser<IEHDDBHDLBK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneItemRuleReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int FKMFBBHKCOO
	{
		get
		{
			return EDMFEOOEDEI;
		}
		set
		{
			EDMFEOOEDEI = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, int> AHGCMPMFHDB => IJLMOLABBLF;

	[DebuggerNonUserCode]
	public int BGEOHDGJPOC
	{
		get
		{
			return DDHOLDEJLLA;
		}
		set
		{
			DDHOLDEJLLA = value;
		}
	}

	[DebuggerNonUserCode]
	public bool JJAGFKGCCAJ
	{
		get
		{
			return CDBHPKAOBAK;
		}
		set
		{
			CDBHPKAOBAK = value;
		}
	}

	[DebuggerNonUserCode]
	public int FEAOJHGABFL
	{
		get
		{
			return ODOLDCLEEAH;
		}
		set
		{
			ODOLDCLEEAH = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public int LMBMJNJBODE => FKMFBBHKCOO;

	public MapField<int, int> IDOLEIOFMPI => AHGCMPMFHDB;

	public int CCIHPDDOAAO => BGEOHDGJPOC;

	public bool BOKMAOAPECN => JJAGFKGCCAJ;

	public int HDKPMNLABJJ => FEAOJHGABFL;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (FKMFBBHKCOO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(FKMFBBHKCOO);
		}
		IJLMOLABBLF.WriteTo(PIDKCNDGKEF, APCPCIBNKHG);
		if (BGEOHDGJPOC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(BGEOHDGJPOC);
		}
		if (JJAGFKGCCAJ)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(JJAGFKGCCAJ);
		}
		if (FEAOJHGABFL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(FEAOJHGABFL);
		}
	}

	[DebuggerNonUserCode]
	public IEHDDBHDLBK Clone()
	{
		return new IEHDDBHDLBK(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (FKMFBBHKCOO != 0)
		{
			num ^= FKMFBBHKCOO.GetHashCode();
		}
		num ^= AHGCMPMFHDB.GetHashCode();
		if (BGEOHDGJPOC != 0)
		{
			num ^= BGEOHDGJPOC.GetHashCode();
		}
		if (JJAGFKGCCAJ)
		{
			num ^= JJAGFKGCCAJ.GetHashCode();
		}
		if (FEAOJHGABFL != 0)
		{
			num ^= FEAOJHGABFL.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IEHDDBHDLBK);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (FKMFBBHKCOO != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FKMFBBHKCOO);
		}
		num += IJLMOLABBLF.CalculateSize(APCPCIBNKHG);
		if (BGEOHDGJPOC != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BGEOHDGJPOC);
		}
		if (JJAGFKGCCAJ)
		{
			num += 2;
		}
		if (FEAOJHGABFL != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FEAOJHGABFL);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public IEHDDBHDLBK(IEHDDBHDLBK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		EDMFEOOEDEI = FAGMGGJEEDO.EDMFEOOEDEI;
		IJLMOLABBLF = FAGMGGJEEDO.IJLMOLABBLF.Clone();
		DDHOLDEJLLA = FAGMGGJEEDO.DDHOLDEJLLA;
		CDBHPKAOBAK = FAGMGGJEEDO.CDBHPKAOBAK;
		ODOLDCLEEAH = FAGMGGJEEDO.ODOLDCLEEAH;
	}

	[DebuggerNonUserCode]
	public IEHDDBHDLBK()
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
				FKMFBBHKCOO = NJLELAOLJLP.ReadInt32();
				break;
			case 26u:
				IJLMOLABBLF.AddEntriesFrom(NJLELAOLJLP, APCPCIBNKHG);
				break;
			case 32u:
				BGEOHDGJPOC = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				JJAGFKGCCAJ = NJLELAOLJLP.ReadBool();
				break;
			case 48u:
				FEAOJHGABFL = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(IEHDDBHDLBK FAGMGGJEEDO)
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
		if (FKMFBBHKCOO != FAGMGGJEEDO.FKMFBBHKCOO)
		{
			return false;
		}
		if (!AHGCMPMFHDB.Equals(FAGMGGJEEDO.AHGCMPMFHDB))
		{
			return false;
		}
		if (BGEOHDGJPOC != FAGMGGJEEDO.BGEOHDGJPOC)
		{
			return false;
		}
		if (JJAGFKGCCAJ != FAGMGGJEEDO.JJAGFKGCCAJ)
		{
			return false;
		}
		if (FEAOJHGABFL != FAGMGGJEEDO.FEAOJHGABFL)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IEHDDBHDLBK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.FKMFBBHKCOO != 0)
			{
				FKMFBBHKCOO = FAGMGGJEEDO.FKMFBBHKCOO;
			}
			IJLMOLABBLF.Add(FAGMGGJEEDO.IJLMOLABBLF);
			if (FAGMGGJEEDO.BGEOHDGJPOC != 0)
			{
				BGEOHDGJPOC = FAGMGGJEEDO.BGEOHDGJPOC;
			}
			if (FAGMGGJEEDO.JJAGFKGCCAJ)
			{
				JJAGFKGCCAJ = FAGMGGJEEDO.JJAGFKGCCAJ;
			}
			if (FAGMGGJEEDO.FEAOJHGABFL != 0)
			{
				FEAOJHGABFL = FAGMGGJEEDO.FEAOJHGABFL;
			}
		}
	}
}
