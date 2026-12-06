using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ONFEOKGDFMJ : FNJFJGIKAEC, IMessage<ONFEOKGDFMJ>, IMessage, IEquatable<ONFEOKGDFMJ>, IDeepCloneable<ONFEOKGDFMJ>
{
	private static readonly MessageParser<ONFEOKGDFMJ> MMNJJHHIGGP = new MessageParser<ONFEOKGDFMJ>(() => new ONFEOKGDFMJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HBGOFNHFGNK = 2;

	private string IJLNFFBALJC = "";

	public const int NCHKEDPNDEO = 3;

	private string DGFCMGMBPHM = "";

	public const int NNKJDHDJEIC = 4;

	private string NBKJJIHAJNN = "";

	public const int KDNDIOKOEIB = 5;

	private static readonly MapField<uint, uint>.Codec LEGBHHEPBIF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 42u);

	private readonly MapField<uint, uint> CCBJIGCMCBH = new MapField<uint, uint>();

	public const int FLIFBGGFLLF = 6;

	private JPKBLHJDOAI KIHBDDJDDFK;

	[DebuggerNonUserCode]
	public static MessageParser<ONFEOKGDFMJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventMediumGroupReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string GPCAEFFCAME
	{
		get
		{
			return IJLNFFBALJC;
		}
		set
		{
			IJLNFFBALJC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NDKINKFNKEB
	{
		get
		{
			return DGFCMGMBPHM;
		}
		set
		{
			DGFCMGMBPHM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string MJEBFKPOCKF
	{
		get
		{
			return NBKJJIHAJNN;
		}
		set
		{
			NBKJJIHAJNN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> NLDIEBOKMDP => CCBJIGCMCBH;

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MIMMCHNFEFH
	{
		get
		{
			return KIHBDDJDDFK;
		}
		set
		{
			KIHBDDJDDFK = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string HJANMMINPGN => GPCAEFFCAME;

	public string IAEENNJJCLB => NDKINKFNKEB;

	public string NHJLBBCFBII => MJEBFKPOCKF;

	public MapField<uint, uint> AGIAEBKPEIM => NLDIEBOKMDP;

	public JPKBLHJDOAI FOCMHLKGOKE => MIMMCHNFEFH;

	[DebuggerNonUserCode]
	public ONFEOKGDFMJ()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (NDKINKFNKEB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NDKINKFNKEB);
		}
		if (MJEBFKPOCKF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MJEBFKPOCKF);
		}
		num += CCBJIGCMCBH.CalculateSize(LEGBHHEPBIF);
		if (KIHBDDJDDFK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MIMMCHNFEFH);
		}
		return num;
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
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				NDKINKFNKEB = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				MJEBFKPOCKF = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				CCBJIGCMCBH.AddEntriesFrom(NJLELAOLJLP, LEGBHHEPBIF);
				break;
			case 50u:
				if (KIHBDDJDDFK == null)
				{
					KIHBDDJDDFK = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KIHBDDJDDFK);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(ONFEOKGDFMJ FAGMGGJEEDO)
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
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (NDKINKFNKEB != FAGMGGJEEDO.NDKINKFNKEB)
		{
			return false;
		}
		if (MJEBFKPOCKF != FAGMGGJEEDO.MJEBFKPOCKF)
		{
			return false;
		}
		if (!NLDIEBOKMDP.Equals(FAGMGGJEEDO.NLDIEBOKMDP))
		{
			return false;
		}
		if (!object.Equals(MIMMCHNFEFH, FAGMGGJEEDO.MIMMCHNFEFH))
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

	[DebuggerNonUserCode]
	public ONFEOKGDFMJ Clone()
	{
		return new ONFEOKGDFMJ(this);
	}

	[DebuggerNonUserCode]
	public ONFEOKGDFMJ(ONFEOKGDFMJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		DGFCMGMBPHM = FAGMGGJEEDO.DGFCMGMBPHM;
		NBKJJIHAJNN = FAGMGGJEEDO.NBKJJIHAJNN;
		CCBJIGCMCBH = FAGMGGJEEDO.CCBJIGCMCBH.Clone();
		MIMMCHNFEFH = ((FAGMGGJEEDO.KIHBDDJDDFK != null) ? FAGMGGJEEDO.MIMMCHNFEFH.Clone() : null);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ONFEOKGDFMJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		if (FAGMGGJEEDO.NDKINKFNKEB.Length != 0)
		{
			NDKINKFNKEB = FAGMGGJEEDO.NDKINKFNKEB;
		}
		if (FAGMGGJEEDO.MJEBFKPOCKF.Length != 0)
		{
			MJEBFKPOCKF = FAGMGGJEEDO.MJEBFKPOCKF;
		}
		CCBJIGCMCBH.Add(FAGMGGJEEDO.CCBJIGCMCBH);
		if (FAGMGGJEEDO.KIHBDDJDDFK != null)
		{
			if (KIHBDDJDDFK == null)
			{
				KIHBDDJDDFK = new JPKBLHJDOAI();
			}
			MIMMCHNFEFH.MergeFrom(FAGMGGJEEDO.MIMMCHNFEFH);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ONFEOKGDFMJ);
	}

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
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (NDKINKFNKEB.Length != 0)
		{
			num ^= NDKINKFNKEB.GetHashCode();
		}
		if (MJEBFKPOCKF.Length != 0)
		{
			num ^= MJEBFKPOCKF.GetHashCode();
		}
		num ^= NLDIEBOKMDP.GetHashCode();
		if (KIHBDDJDDFK != null)
		{
			num ^= MIMMCHNFEFH.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (NDKINKFNKEB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(NDKINKFNKEB);
		}
		if (MJEBFKPOCKF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(MJEBFKPOCKF);
		}
		CCBJIGCMCBH.WriteTo(PIDKCNDGKEF, LEGBHHEPBIF);
		if (KIHBDDJDDFK != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(MIMMCHNFEFH);
		}
	}
}
