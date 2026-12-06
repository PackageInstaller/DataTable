using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PANJFFLBDGH : FNJFJGIKAEC, IMessage<PANJFFLBDGH>, IMessage, IEquatable<PANJFFLBDGH>, IDeepCloneable<PANJFFLBDGH>
{
	private static readonly MessageParser<PANJFFLBDGH> MMNJJHHIGGP = new MessageParser<PANJFFLBDGH>(() => new PANJFFLBDGH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HHMLNEDABHC = 2;

	private uint DEAGPFIFAJB;

	public const int AIHDBDIABJL = 3;

	private uint LMEAHLHMNJM;

	public const int DOBONPOHPKE = 4;

	private long OLGEKMIJDJJ;

	public const int LJBIJJGOFLL = 5;

	private long OMAJABJDNOB;

	public const int BFFELCGFJJH = 6;

	private string KIIJDINCHPE = "";

	public const int BANAKEDLOEA = 7;

	private uint PLLLACDKHNI;

	public const int GCAMKFELENB = 8;

	private string PPCOPGONCJP = "";

	public const int KDNDIOKOEIB = 9;

	private static readonly MapField<uint, int>.Codec LEGBHHEPBIF = new MapField<uint, int>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForInt32(16u), 74u);

	private readonly MapField<uint, int> CCBJIGCMCBH = new MapField<uint, int>();

	[DebuggerNonUserCode]
	public static MessageParser<PANJFFLBDGH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyFestivalReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint ILKDELKKEJM
	{
		get
		{
			return DEAGPFIFAJB;
		}
		set
		{
			DEAGPFIFAJB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LGJGAFHEEKM
	{
		get
		{
			return LMEAHLHMNJM;
		}
		set
		{
			LMEAHLHMNJM = value;
		}
	}

	[DebuggerNonUserCode]
	public long OLFFCCHBKAN
	{
		get
		{
			return OLGEKMIJDJJ;
		}
		set
		{
			OLGEKMIJDJJ = value;
		}
	}

	[DebuggerNonUserCode]
	public long OLHCEDOOEKK
	{
		get
		{
			return OMAJABJDNOB;
		}
		set
		{
			OMAJABJDNOB = value;
		}
	}

	[DebuggerNonUserCode]
	public string JHBHBAINNCP
	{
		get
		{
			return KIIJDINCHPE;
		}
		set
		{
			KIIJDINCHPE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint DMHCKOJOPNN
	{
		get
		{
			return PLLLACDKHNI;
		}
		set
		{
			PLLLACDKHNI = value;
		}
	}

	[DebuggerNonUserCode]
	public string MOBOMJOGPIK
	{
		get
		{
			return PPCOPGONCJP;
		}
		set
		{
			PPCOPGONCJP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, int> NLDIEBOKMDP => CCBJIGCMCBH;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint EKCNEEEADNC => ILKDELKKEJM;

	public uint BJAJPGONHEO => LGJGAFHEEKM;

	public long ACFFDNHHDGH => OLFFCCHBKAN;

	public long GINCOJIAGKC => OLHCEDOOEKK;

	public string DJHKCIMONGH => JHBHBAINNCP;

	public uint IOEOPLEFHBJ => DMHCKOJOPNN;

	public string FGKOBABLIJG => MOBOMJOGPIK;

	public MapField<uint, int> AGIAEBKPEIM => NLDIEBOKMDP;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public PANJFFLBDGH()
	{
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
				ILKDELKKEJM = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				LGJGAFHEEKM = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				OLFFCCHBKAN = NJLELAOLJLP.ReadInt64();
				break;
			case 40u:
				OLHCEDOOEKK = NJLELAOLJLP.ReadInt64();
				break;
			case 50u:
				JHBHBAINNCP = NJLELAOLJLP.ReadString();
				break;
			case 56u:
				DMHCKOJOPNN = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				MOBOMJOGPIK = NJLELAOLJLP.ReadString();
				break;
			case 74u:
				CCBJIGCMCBH.AddEntriesFrom(NJLELAOLJLP, LEGBHHEPBIF);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PANJFFLBDGH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.ILKDELKKEJM != 0)
			{
				ILKDELKKEJM = FAGMGGJEEDO.ILKDELKKEJM;
			}
			if (FAGMGGJEEDO.LGJGAFHEEKM != 0)
			{
				LGJGAFHEEKM = FAGMGGJEEDO.LGJGAFHEEKM;
			}
			if (FAGMGGJEEDO.OLFFCCHBKAN != 0L)
			{
				OLFFCCHBKAN = FAGMGGJEEDO.OLFFCCHBKAN;
			}
			if (FAGMGGJEEDO.OLHCEDOOEKK != 0L)
			{
				OLHCEDOOEKK = FAGMGGJEEDO.OLHCEDOOEKK;
			}
			if (FAGMGGJEEDO.JHBHBAINNCP.Length != 0)
			{
				JHBHBAINNCP = FAGMGGJEEDO.JHBHBAINNCP;
			}
			if (FAGMGGJEEDO.DMHCKOJOPNN != 0)
			{
				DMHCKOJOPNN = FAGMGGJEEDO.DMHCKOJOPNN;
			}
			if (FAGMGGJEEDO.MOBOMJOGPIK.Length != 0)
			{
				MOBOMJOGPIK = FAGMGGJEEDO.MOBOMJOGPIK;
			}
			CCBJIGCMCBH.Add(FAGMGGJEEDO.CCBJIGCMCBH);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(PANJFFLBDGH FAGMGGJEEDO)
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
		if (ILKDELKKEJM != FAGMGGJEEDO.ILKDELKKEJM)
		{
			return false;
		}
		if (LGJGAFHEEKM != FAGMGGJEEDO.LGJGAFHEEKM)
		{
			return false;
		}
		if (OLFFCCHBKAN != FAGMGGJEEDO.OLFFCCHBKAN)
		{
			return false;
		}
		if (OLHCEDOOEKK != FAGMGGJEEDO.OLHCEDOOEKK)
		{
			return false;
		}
		if (JHBHBAINNCP != FAGMGGJEEDO.JHBHBAINNCP)
		{
			return false;
		}
		if (DMHCKOJOPNN != FAGMGGJEEDO.DMHCKOJOPNN)
		{
			return false;
		}
		if (MOBOMJOGPIK != FAGMGGJEEDO.MOBOMJOGPIK)
		{
			return false;
		}
		if (!NLDIEBOKMDP.Equals(FAGMGGJEEDO.NLDIEBOKMDP))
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
		if (ILKDELKKEJM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ILKDELKKEJM);
		}
		if (LGJGAFHEEKM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LGJGAFHEEKM);
		}
		if (OLFFCCHBKAN != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OLFFCCHBKAN);
		}
		if (OLHCEDOOEKK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OLHCEDOOEKK);
		}
		if (JHBHBAINNCP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JHBHBAINNCP);
		}
		if (DMHCKOJOPNN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DMHCKOJOPNN);
		}
		if (MOBOMJOGPIK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOBOMJOGPIK);
		}
		return num + CCBJIGCMCBH.CalculateSize(LEGBHHEPBIF);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (ILKDELKKEJM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(ILKDELKKEJM);
		}
		if (LGJGAFHEEKM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(LGJGAFHEEKM);
		}
		if (OLFFCCHBKAN != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt64(OLFFCCHBKAN);
		}
		if (OLHCEDOOEKK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt64(OLHCEDOOEKK);
		}
		if (JHBHBAINNCP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(JHBHBAINNCP);
		}
		if (DMHCKOJOPNN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(DMHCKOJOPNN);
		}
		if (MOBOMJOGPIK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(MOBOMJOGPIK);
		}
		CCBJIGCMCBH.WriteTo(PIDKCNDGKEF, LEGBHHEPBIF);
	}

	[DebuggerNonUserCode]
	public PANJFFLBDGH(PANJFFLBDGH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		DEAGPFIFAJB = FAGMGGJEEDO.DEAGPFIFAJB;
		LMEAHLHMNJM = FAGMGGJEEDO.LMEAHLHMNJM;
		OLGEKMIJDJJ = FAGMGGJEEDO.OLGEKMIJDJJ;
		OMAJABJDNOB = FAGMGGJEEDO.OMAJABJDNOB;
		KIIJDINCHPE = FAGMGGJEEDO.KIIJDINCHPE;
		PLLLACDKHNI = FAGMGGJEEDO.PLLLACDKHNI;
		PPCOPGONCJP = FAGMGGJEEDO.PPCOPGONCJP;
		CCBJIGCMCBH = FAGMGGJEEDO.CCBJIGCMCBH.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (ILKDELKKEJM != 0)
		{
			num ^= ILKDELKKEJM.GetHashCode();
		}
		if (LGJGAFHEEKM != 0)
		{
			num ^= LGJGAFHEEKM.GetHashCode();
		}
		if (OLFFCCHBKAN != 0L)
		{
			num ^= OLFFCCHBKAN.GetHashCode();
		}
		if (OLHCEDOOEKK != 0L)
		{
			num ^= OLHCEDOOEKK.GetHashCode();
		}
		if (JHBHBAINNCP.Length != 0)
		{
			num ^= JHBHBAINNCP.GetHashCode();
		}
		if (DMHCKOJOPNN != 0)
		{
			num ^= DMHCKOJOPNN.GetHashCode();
		}
		if (MOBOMJOGPIK.Length != 0)
		{
			num ^= MOBOMJOGPIK.GetHashCode();
		}
		return num ^ NLDIEBOKMDP.GetHashCode();
	}

	[DebuggerNonUserCode]
	public PANJFFLBDGH Clone()
	{
		return new PANJFFLBDGH(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PANJFFLBDGH);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
