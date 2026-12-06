using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class EPNAAAKLIGB : FNJFJGIKAEC, IMessage<EPNAAAKLIGB>, IMessage, IEquatable<EPNAAAKLIGB>, IDeepCloneable<EPNAAAKLIGB>
{
	private static readonly MessageParser<EPNAAAKLIGB> MMNJJHHIGGP = new MessageParser<EPNAAAKLIGB>(() => new EPNAAAKLIGB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int KJDGCMPNEGF = 2;

	private uint DLCJDMPHCIK;

	public const int KHJLDEGMBPK = 3;

	private uint NONADLJIBJH;

	public const int GPBBMNFDOJH = 4;

	private string BCILGCGGPHP = "";

	public const int NECMNGANBNL = 5;

	private string GNHNCFKBAHH = "";

	public const int MAFLKCNOKEC = 6;

	private JPKBLHJDOAI NNLDBJPJPHO;

	public const int HBGOFNHFGNK = 7;

	private string IJLNFFBALJC = "";

	public const int LNNNGJILAIM = 8;

	private string LAKIAJLNELF = "";

	[DebuggerNonUserCode]
	public static MessageParser<EPNAAAKLIGB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AfkAssistantReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint HPFJDJLMIGD
	{
		get
		{
			return DLCJDMPHCIK;
		}
		set
		{
			DLCJDMPHCIK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IEHIOEDNFAH
	{
		get
		{
			return NONADLJIBJH;
		}
		set
		{
			NONADLJIBJH = value;
		}
	}

	[DebuggerNonUserCode]
	public string JBILJPLONND
	{
		get
		{
			return BCILGCGGPHP;
		}
		set
		{
			BCILGCGGPHP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DFICPAFCEEJ
	{
		get
		{
			return GNHNCFKBAHH;
		}
		set
		{
			GNHNCFKBAHH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI HDICDCMKIIJ
	{
		get
		{
			return NNLDBJPJPHO;
		}
		set
		{
			NNLDBJPJPHO = value;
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
	public string KEGFPAKKDAL
	{
		get
		{
			return LAKIAJLNELF;
		}
		set
		{
			LAKIAJLNELF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint EPCOOECJFFH => HPFJDJLMIGD;

	public uint HDLBLNMJEIF => IEHIOEDNFAH;

	public string KMHPDOFFFHG => JBILJPLONND;

	public string HKGOFHLBFJI => DFICPAFCEEJ;

	public JPKBLHJDOAI ADDOEFIDCLO => HDICDCMKIIJ;

	public string HJANMMINPGN => GPCAEFFCAME;

	public string FGOJAPFIHAG => KEGFPAKKDAL;

	[DebuggerNonUserCode]
	public EPNAAAKLIGB(EPNAAAKLIGB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		DLCJDMPHCIK = FAGMGGJEEDO.DLCJDMPHCIK;
		NONADLJIBJH = FAGMGGJEEDO.NONADLJIBJH;
		BCILGCGGPHP = FAGMGGJEEDO.BCILGCGGPHP;
		GNHNCFKBAHH = FAGMGGJEEDO.GNHNCFKBAHH;
		HDICDCMKIIJ = ((FAGMGGJEEDO.NNLDBJPJPHO != null) ? FAGMGGJEEDO.HDICDCMKIIJ.Clone() : null);
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		LAKIAJLNELF = FAGMGGJEEDO.LAKIAJLNELF;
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
				HPFJDJLMIGD = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				IEHIOEDNFAH = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				JBILJPLONND = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				DFICPAFCEEJ = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				if (NNLDBJPJPHO == null)
				{
					NNLDBJPJPHO = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(NNLDBJPJPHO);
				break;
			case 58u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				KEGFPAKKDAL = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (HPFJDJLMIGD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HPFJDJLMIGD);
		}
		if (IEHIOEDNFAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IEHIOEDNFAH);
		}
		if (JBILJPLONND.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(JBILJPLONND);
		}
		if (DFICPAFCEEJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(DFICPAFCEEJ);
		}
		if (NNLDBJPJPHO != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(HDICDCMKIIJ);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (KEGFPAKKDAL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(KEGFPAKKDAL);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public EPNAAAKLIGB()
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
		if (HPFJDJLMIGD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HPFJDJLMIGD);
		}
		if (IEHIOEDNFAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEHIOEDNFAH);
		}
		if (JBILJPLONND.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JBILJPLONND);
		}
		if (DFICPAFCEEJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DFICPAFCEEJ);
		}
		if (NNLDBJPJPHO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HDICDCMKIIJ);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (KEGFPAKKDAL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KEGFPAKKDAL);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EPNAAAKLIGB);
	}

	[DebuggerNonUserCode]
	public EPNAAAKLIGB Clone()
	{
		return new EPNAAAKLIGB(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EPNAAAKLIGB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.HPFJDJLMIGD != 0)
		{
			HPFJDJLMIGD = FAGMGGJEEDO.HPFJDJLMIGD;
		}
		if (FAGMGGJEEDO.IEHIOEDNFAH != 0)
		{
			IEHIOEDNFAH = FAGMGGJEEDO.IEHIOEDNFAH;
		}
		if (FAGMGGJEEDO.JBILJPLONND.Length != 0)
		{
			JBILJPLONND = FAGMGGJEEDO.JBILJPLONND;
		}
		if (FAGMGGJEEDO.DFICPAFCEEJ.Length != 0)
		{
			DFICPAFCEEJ = FAGMGGJEEDO.DFICPAFCEEJ;
		}
		if (FAGMGGJEEDO.NNLDBJPJPHO != null)
		{
			if (NNLDBJPJPHO == null)
			{
				NNLDBJPJPHO = new JPKBLHJDOAI();
			}
			HDICDCMKIIJ.MergeFrom(FAGMGGJEEDO.HDICDCMKIIJ);
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		if (FAGMGGJEEDO.KEGFPAKKDAL.Length != 0)
		{
			KEGFPAKKDAL = FAGMGGJEEDO.KEGFPAKKDAL;
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(EPNAAAKLIGB FAGMGGJEEDO)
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
		if (HPFJDJLMIGD != FAGMGGJEEDO.HPFJDJLMIGD)
		{
			return false;
		}
		if (IEHIOEDNFAH != FAGMGGJEEDO.IEHIOEDNFAH)
		{
			return false;
		}
		if (JBILJPLONND != FAGMGGJEEDO.JBILJPLONND)
		{
			return false;
		}
		if (DFICPAFCEEJ != FAGMGGJEEDO.DFICPAFCEEJ)
		{
			return false;
		}
		if (!object.Equals(HDICDCMKIIJ, FAGMGGJEEDO.HDICDCMKIIJ))
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (KEGFPAKKDAL != FAGMGGJEEDO.KEGFPAKKDAL)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (HPFJDJLMIGD != 0)
		{
			num ^= HPFJDJLMIGD.GetHashCode();
		}
		if (IEHIOEDNFAH != 0)
		{
			num ^= IEHIOEDNFAH.GetHashCode();
		}
		if (JBILJPLONND.Length != 0)
		{
			num ^= JBILJPLONND.GetHashCode();
		}
		if (DFICPAFCEEJ.Length != 0)
		{
			num ^= DFICPAFCEEJ.GetHashCode();
		}
		if (NNLDBJPJPHO != null)
		{
			num ^= HDICDCMKIIJ.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (KEGFPAKKDAL.Length != 0)
		{
			num ^= KEGFPAKKDAL.GetHashCode();
		}
		return num;
	}
}
