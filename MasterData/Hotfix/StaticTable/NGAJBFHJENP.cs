using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class NGAJBFHJENP : FNJFJGIKAEC, IMessage<NGAJBFHJENP>, IMessage, IEquatable<NGAJBFHJENP>, IDeepCloneable<NGAJBFHJENP>
{
	private static readonly MessageParser<NGAJBFHJENP> MMNJJHHIGGP = new MessageParser<NGAJBFHJENP>(() => new NGAJBFHJENP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FDKHLMIMDFN = 2;

	private uint KNMOEHPGIFE;

	public const int EOHEDGBLBHD = 3;

	private JPKBLHJDOAI EAHJFPAKIOH;

	public const int LJPMBBNCLDP = 4;

	private string PGGEHBDDGNN = "";

	public const int PBFOKJKJANG = 5;

	private string LKABANJEAGM = "";

	public const int OGOGLGMHBMF = 6;

	private JPKBLHJDOAI EKGLPLONOJM;

	public const int MBKDANLEPDK = 7;

	private uint GCMIOPOCHGH;

	public const int ILPGIKPGKNA = 8;

	private uint ICKMMAAPPKG;

	public const int MDEBBNPGAJJ = 9;

	private uint KLOAJHMENFF;

	[DebuggerNonUserCode]
	public static MessageParser<NGAJBFHJENP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TutorialSystempageReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI ODABMLGKIBL
	{
		get
		{
			return EAHJFPAKIOH;
		}
		set
		{
			EAHJFPAKIOH = value;
		}
	}

	[DebuggerNonUserCode]
	public string KBILJHPKPBB
	{
		get
		{
			return PGGEHBDDGNN;
		}
		set
		{
			PGGEHBDDGNN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string KDCLKCNIPEI
	{
		get
		{
			return LKABANJEAGM;
		}
		set
		{
			LKABANJEAGM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI JJMFNBEGIGG
	{
		get
		{
			return EKGLPLONOJM;
		}
		set
		{
			EKGLPLONOJM = value;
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
	public uint CMPIANFIFNM
	{
		get
		{
			return ICKMMAAPPKG;
		}
		set
		{
			ICKMMAAPPKG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MIGCHIKPBIL
	{
		get
		{
			return KLOAJHMENFF;
		}
		set
		{
			KLOAJHMENFF = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KCIPJFKDOHH => NIGNAOPNOIE;

	public JPKBLHJDOAI EFAOABPGIJN => ODABMLGKIBL;

	public string BEEFKANKCAF => KBILJHPKPBB;

	public string OFDOCODFKPL => KDCLKCNIPEI;

	public JPKBLHJDOAI MALELFJHICM => JJMFNBEGIGG;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint OIDEFMDNNDI => CMPIANFIFNM;

	public uint IDFIBFNELBG => MIGCHIKPBIL;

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
		if (EAHJFPAKIOH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ODABMLGKIBL);
		}
		if (KBILJHPKPBB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KBILJHPKPBB);
		}
		if (KDCLKCNIPEI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KDCLKCNIPEI);
		}
		if (EKGLPLONOJM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JJMFNBEGIGG);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (CMPIANFIFNM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CMPIANFIFNM);
		}
		if (MIGCHIKPBIL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MIGCHIKPBIL);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public NGAJBFHJENP()
	{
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
		if (EAHJFPAKIOH != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(ODABMLGKIBL);
		}
		if (KBILJHPKPBB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(KBILJHPKPBB);
		}
		if (KDCLKCNIPEI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(KDCLKCNIPEI);
		}
		if (EKGLPLONOJM != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(JJMFNBEGIGG);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (CMPIANFIFNM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(CMPIANFIFNM);
		}
		if (MIGCHIKPBIL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(MIGCHIKPBIL);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NGAJBFHJENP);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public NGAJBFHJENP(NGAJBFHJENP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		ODABMLGKIBL = ((FAGMGGJEEDO.EAHJFPAKIOH != null) ? FAGMGGJEEDO.ODABMLGKIBL.Clone() : null);
		PGGEHBDDGNN = FAGMGGJEEDO.PGGEHBDDGNN;
		LKABANJEAGM = FAGMGGJEEDO.LKABANJEAGM;
		JJMFNBEGIGG = ((FAGMGGJEEDO.EKGLPLONOJM != null) ? FAGMGGJEEDO.JJMFNBEGIGG.Clone() : null);
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		ICKMMAAPPKG = FAGMGGJEEDO.ICKMMAAPPKG;
		KLOAJHMENFF = FAGMGGJEEDO.KLOAJHMENFF;
	}

	[DebuggerNonUserCode]
	public NGAJBFHJENP Clone()
	{
		return new NGAJBFHJENP(this);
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
				if (EAHJFPAKIOH == null)
				{
					EAHJFPAKIOH = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(EAHJFPAKIOH);
				break;
			case 34u:
				KBILJHPKPBB = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				KDCLKCNIPEI = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				if (EKGLPLONOJM == null)
				{
					EKGLPLONOJM = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(EKGLPLONOJM);
				break;
			case 56u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				CMPIANFIFNM = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				MIGCHIKPBIL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(NGAJBFHJENP FAGMGGJEEDO)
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
		if (!object.Equals(ODABMLGKIBL, FAGMGGJEEDO.ODABMLGKIBL))
		{
			return false;
		}
		if (KBILJHPKPBB != FAGMGGJEEDO.KBILJHPKPBB)
		{
			return false;
		}
		if (KDCLKCNIPEI != FAGMGGJEEDO.KDCLKCNIPEI)
		{
			return false;
		}
		if (!object.Equals(JJMFNBEGIGG, FAGMGGJEEDO.JJMFNBEGIGG))
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (CMPIANFIFNM != FAGMGGJEEDO.CMPIANFIFNM)
		{
			return false;
		}
		if (MIGCHIKPBIL != FAGMGGJEEDO.MIGCHIKPBIL)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NGAJBFHJENP FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.EAHJFPAKIOH != null)
		{
			if (EAHJFPAKIOH == null)
			{
				EAHJFPAKIOH = new JPKBLHJDOAI();
			}
			ODABMLGKIBL.MergeFrom(FAGMGGJEEDO.ODABMLGKIBL);
		}
		if (FAGMGGJEEDO.KBILJHPKPBB.Length != 0)
		{
			KBILJHPKPBB = FAGMGGJEEDO.KBILJHPKPBB;
		}
		if (FAGMGGJEEDO.KDCLKCNIPEI.Length != 0)
		{
			KDCLKCNIPEI = FAGMGGJEEDO.KDCLKCNIPEI;
		}
		if (FAGMGGJEEDO.EKGLPLONOJM != null)
		{
			if (EKGLPLONOJM == null)
			{
				EKGLPLONOJM = new JPKBLHJDOAI();
			}
			JJMFNBEGIGG.MergeFrom(FAGMGGJEEDO.JJMFNBEGIGG);
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.CMPIANFIFNM != 0)
		{
			CMPIANFIFNM = FAGMGGJEEDO.CMPIANFIFNM;
		}
		if (FAGMGGJEEDO.MIGCHIKPBIL != 0)
		{
			MIGCHIKPBIL = FAGMGGJEEDO.MIGCHIKPBIL;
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
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		if (EAHJFPAKIOH != null)
		{
			num ^= ODABMLGKIBL.GetHashCode();
		}
		if (KBILJHPKPBB.Length != 0)
		{
			num ^= KBILJHPKPBB.GetHashCode();
		}
		if (KDCLKCNIPEI.Length != 0)
		{
			num ^= KDCLKCNIPEI.GetHashCode();
		}
		if (EKGLPLONOJM != null)
		{
			num ^= JJMFNBEGIGG.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (CMPIANFIFNM != 0)
		{
			num ^= CMPIANFIFNM.GetHashCode();
		}
		if (MIGCHIKPBIL != 0)
		{
			num ^= MIGCHIKPBIL.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
