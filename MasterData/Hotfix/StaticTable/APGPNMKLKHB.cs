using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class APGPNMKLKHB : FNJFJGIKAEC, IMessage<APGPNMKLKHB>, IMessage, IEquatable<APGPNMKLKHB>, IDeepCloneable<APGPNMKLKHB>
{
	private static readonly MessageParser<APGPNMKLKHB> MMNJJHHIGGP = new MessageParser<APGPNMKLKHB>(() => new APGPNMKLKHB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private string BIEBIKNGKIC = "";

	public const int MBKDANLEPDK = 3;

	private int GCMIOPOCHGH;

	public const int KDHNMEAAAAD = 4;

	private static readonly FieldCodec<string> CPBIAAJFDIB = FieldCodec.ForString(34u);

	private readonly RepeatedField<string> LMAJIOFDFPE = new RepeatedField<string>();

	public const int HCFJNOKCEEK = 5;

	private uint DDNPGNHJBIP;

	public const int FFHHFGJAAKO = 6;

	private uint JJMGJBNGPID;

	public const int ONGPHJFGLGB = 7;

	private uint IHGFDODHHAN;

	[DebuggerNonUserCode]
	public static MessageParser<APGPNMKLKHB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CameraReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int NLCEOGLCJCH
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
	public RepeatedField<string> BJPHPFFLPPA => LMAJIOFDFPE;

	[DebuggerNonUserCode]
	public uint AANEPEMFCFB
	{
		get
		{
			return DDNPGNHJBIP;
		}
		set
		{
			DDNPGNHJBIP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HDGFANPGCCE
	{
		get
		{
			return JJMGJBNGPID;
		}
		set
		{
			JJMGJBNGPID = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GMGHJDNBJDB
	{
		get
		{
			return IHGFDODHHAN;
		}
		set
		{
			IHGFDODHHAN = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string LOFOELMBDBM => MOLMKCBPIAH;

	public int PAPJDGEPNMB => NLCEOGLCJCH;

	public RepeatedField<string> JOKHGFMKLHL => BJPHPFFLPPA;

	public uint FIFLBFLDBMD => AANEPEMFCFB;

	public uint DMGIDECONIG => HDGFANPGCCE;

	public uint MOOCPNCFOND => GMGHJDNBJDB;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(NLCEOGLCJCH);
		}
		LMAJIOFDFPE.WriteTo(PIDKCNDGKEF, CPBIAAJFDIB);
		if (AANEPEMFCFB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(AANEPEMFCFB);
		}
		if (HDGFANPGCCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(HDGFANPGCCE);
		}
		if (GMGHJDNBJDB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(GMGHJDNBJDB);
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
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		num ^= LMAJIOFDFPE.GetHashCode();
		if (AANEPEMFCFB != 0)
		{
			num ^= AANEPEMFCFB.GetHashCode();
		}
		if (HDGFANPGCCE != 0)
		{
			num ^= HDGFANPGCCE.GetHashCode();
		}
		if (GMGHJDNBJDB != 0)
		{
			num ^= GMGHJDNBJDB.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public APGPNMKLKHB(APGPNMKLKHB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		LMAJIOFDFPE = FAGMGGJEEDO.LMAJIOFDFPE.Clone();
		DDNPGNHJBIP = FAGMGGJEEDO.DDNPGNHJBIP;
		JJMGJBNGPID = FAGMGGJEEDO.JJMGJBNGPID;
		IHGFDODHHAN = FAGMGGJEEDO.IHGFDODHHAN;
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
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadInt32();
				break;
			case 34u:
				LMAJIOFDFPE.AddEntriesFrom(NJLELAOLJLP, CPBIAAJFDIB);
				break;
			case 40u:
				AANEPEMFCFB = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				HDGFANPGCCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				GMGHJDNBJDB = NJLELAOLJLP.ReadUInt32();
				break;
			}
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
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NLCEOGLCJCH);
		}
		num += LMAJIOFDFPE.CalculateSize(CPBIAAJFDIB);
		if (AANEPEMFCFB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AANEPEMFCFB);
		}
		if (HDGFANPGCCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HDGFANPGCCE);
		}
		if (GMGHJDNBJDB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GMGHJDNBJDB);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(APGPNMKLKHB FAGMGGJEEDO)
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
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (!LMAJIOFDFPE.Equals(FAGMGGJEEDO.LMAJIOFDFPE))
		{
			return false;
		}
		if (AANEPEMFCFB != FAGMGGJEEDO.AANEPEMFCFB)
		{
			return false;
		}
		if (HDGFANPGCCE != FAGMGGJEEDO.HDGFANPGCCE)
		{
			return false;
		}
		if (GMGHJDNBJDB != FAGMGGJEEDO.GMGHJDNBJDB)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public APGPNMKLKHB()
	{
	}

	[DebuggerNonUserCode]
	public APGPNMKLKHB Clone()
	{
		return new APGPNMKLKHB(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(APGPNMKLKHB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
			{
				MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			LMAJIOFDFPE.Add(FAGMGGJEEDO.LMAJIOFDFPE);
			if (FAGMGGJEEDO.AANEPEMFCFB != 0)
			{
				AANEPEMFCFB = FAGMGGJEEDO.AANEPEMFCFB;
			}
			if (FAGMGGJEEDO.HDGFANPGCCE != 0)
			{
				HDGFANPGCCE = FAGMGGJEEDO.HDGFANPGCCE;
			}
			if (FAGMGGJEEDO.GMGHJDNBJDB != 0)
			{
				GMGHJDNBJDB = FAGMGGJEEDO.GMGHJDNBJDB;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as APGPNMKLKHB);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
