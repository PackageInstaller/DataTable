using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ANIPFGLKBNM : FNJFJGIKAEC, IMessage<ANIPFGLKBNM>, IMessage, IEquatable<ANIPFGLKBNM>, IDeepCloneable<ANIPFGLKBNM>
{
	private static readonly MessageParser<ANIPFGLKBNM> MMNJJHHIGGP = new MessageParser<ANIPFGLKBNM>(() => new ANIPFGLKBNM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int CCBNAFCODNB = 3;

	private uint EAGHOAJIIFB;

	public const int AGJOEDILFHA = 4;

	private static readonly MapField<uint, uint>.Codec EKOMDKDNJCH = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 34u);

	private readonly MapField<uint, uint> LPDJBHKBPLH = new MapField<uint, uint>();

	public const int DOFABCKDEMA = 5;

	private uint FLGDCBHPNAC;

	public const int MAGPILEFFNI = 6;

	private string GBOILEAFDFO = "";

	public const int KMNKGNGMELK = 7;

	private uint KMKGOMGFNCI;

	[DebuggerNonUserCode]
	public static MessageParser<ANIPFGLKBNM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityBingoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public MapField<uint, uint> OBGIPLBHKIM => LPDJBHKBPLH;

	[DebuggerNonUserCode]
	public uint OBPCMMHMMAP
	{
		get
		{
			return FLGDCBHPNAC;
		}
		set
		{
			FLGDCBHPNAC = value;
		}
	}

	[DebuggerNonUserCode]
	public string GHBJDJEKAFI
	{
		get
		{
			return GBOILEAFDFO;
		}
		set
		{
			GBOILEAFDFO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint KHFIFEMKFPK
	{
		get
		{
			return KMKGOMGFNCI;
		}
		set
		{
			KMKGOMGFNCI = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public uint OLJNLKIMMFB => ACHCCCDNPPM;

	public MapField<uint, uint> KDDAAFBDHFG => OBGIPLBHKIM;

	public uint LHCDGANMCBA => OBPCMMHMMAP;

	public string FIALDJOANIO => GHBJDJEKAFI;

	public uint NGEBGLJKNAL => KHFIFEMKFPK;

	[DebuggerNonUserCode]
	public bool Equals(ANIPFGLKBNM FAGMGGJEEDO)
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
		if (ACHCCCDNPPM != FAGMGGJEEDO.ACHCCCDNPPM)
		{
			return false;
		}
		if (!OBGIPLBHKIM.Equals(FAGMGGJEEDO.OBGIPLBHKIM))
		{
			return false;
		}
		if (OBPCMMHMMAP != FAGMGGJEEDO.OBPCMMHMMAP)
		{
			return false;
		}
		if (GHBJDJEKAFI != FAGMGGJEEDO.GHBJDJEKAFI)
		{
			return false;
		}
		if (KHFIFEMKFPK != FAGMGGJEEDO.KHFIFEMKFPK)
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
		if (ACHCCCDNPPM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(ACHCCCDNPPM);
		}
		LPDJBHKBPLH.WriteTo(PIDKCNDGKEF, EKOMDKDNJCH);
		if (OBPCMMHMMAP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(OBPCMMHMMAP);
		}
		if (GHBJDJEKAFI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(GHBJDJEKAFI);
		}
		if (KHFIFEMKFPK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(KHFIFEMKFPK);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ANIPFGLKBNM FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.ACHCCCDNPPM != 0)
		{
			ACHCCCDNPPM = FAGMGGJEEDO.ACHCCCDNPPM;
		}
		LPDJBHKBPLH.Add(FAGMGGJEEDO.LPDJBHKBPLH);
		if (FAGMGGJEEDO.OBPCMMHMMAP != 0)
		{
			OBPCMMHMMAP = FAGMGGJEEDO.OBPCMMHMMAP;
		}
		if (FAGMGGJEEDO.GHBJDJEKAFI.Length != 0)
		{
			GHBJDJEKAFI = FAGMGGJEEDO.GHBJDJEKAFI;
		}
		if (FAGMGGJEEDO.KHFIFEMKFPK != 0)
		{
			KHFIFEMKFPK = FAGMGGJEEDO.KHFIFEMKFPK;
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
		if (ACHCCCDNPPM != 0)
		{
			num ^= ACHCCCDNPPM.GetHashCode();
		}
		num ^= OBGIPLBHKIM.GetHashCode();
		if (OBPCMMHMMAP != 0)
		{
			num ^= OBPCMMHMMAP.GetHashCode();
		}
		if (GHBJDJEKAFI.Length != 0)
		{
			num ^= GHBJDJEKAFI.GetHashCode();
		}
		if (KHFIFEMKFPK != 0)
		{
			num ^= KHFIFEMKFPK.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public ANIPFGLKBNM Clone()
	{
		return new ANIPFGLKBNM(this);
	}

	[DebuggerNonUserCode]
	public ANIPFGLKBNM(ANIPFGLKBNM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		EAGHOAJIIFB = FAGMGGJEEDO.EAGHOAJIIFB;
		LPDJBHKBPLH = FAGMGGJEEDO.LPDJBHKBPLH.Clone();
		FLGDCBHPNAC = FAGMGGJEEDO.FLGDCBHPNAC;
		GBOILEAFDFO = FAGMGGJEEDO.GBOILEAFDFO;
		KMKGOMGFNCI = FAGMGGJEEDO.KMKGOMGFNCI;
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
			case 24u:
				ACHCCCDNPPM = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				LPDJBHKBPLH.AddEntriesFrom(NJLELAOLJLP, EKOMDKDNJCH);
				break;
			case 40u:
				OBPCMMHMMAP = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				GHBJDJEKAFI = NJLELAOLJLP.ReadString();
				break;
			case 56u:
				KHFIFEMKFPK = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public ANIPFGLKBNM()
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
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (ACHCCCDNPPM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ACHCCCDNPPM);
		}
		num += LPDJBHKBPLH.CalculateSize(EKOMDKDNJCH);
		if (OBPCMMHMMAP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBPCMMHMMAP);
		}
		if (GHBJDJEKAFI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GHBJDJEKAFI);
		}
		if (KHFIFEMKFPK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KHFIFEMKFPK);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ANIPFGLKBNM);
	}
}
