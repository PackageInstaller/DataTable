using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class AFPAFNDDPKD : FNJFJGIKAEC, IMessage<AFPAFNDDPKD>, IMessage, IEquatable<AFPAFNDDPKD>, IDeepCloneable<AFPAFNDDPKD>
{
	private static readonly MessageParser<AFPAFNDDPKD> MMNJJHHIGGP = new MessageParser<AFPAFNDDPKD>(() => new AFPAFNDDPKD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FDELAJOIECE = 2;

	private uint BFPNPOCNICF;

	public const int OCOGDPOFJIB = 3;

	private uint OOJLOAJKAPJ;

	public const int BCHPAKBNELK = 4;

	private JPKBLHJDOAI NMOILDJEMNP;

	public const int MCNPGPIEPND = 5;

	private string LOBJFCPIKPE = "";

	public const int NJBCINIJAOE = 6;

	private JPKBLHJDOAI NLKLCDEMLHF;

	public const int CILCBMGIIJM = 7;

	private string PLCLDKMMHCL = "";

	[DebuggerNonUserCode]
	public static MessageParser<AFPAFNDDPKD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsCatalogueMainReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint FFAHJOPCPBL
	{
		get
		{
			return BFPNPOCNICF;
		}
		set
		{
			BFPNPOCNICF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KOIMMNKCGEE
	{
		get
		{
			return OOJLOAJKAPJ;
		}
		set
		{
			OOJLOAJKAPJ = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI JJDHDCMAPJF
	{
		get
		{
			return NMOILDJEMNP;
		}
		set
		{
			NMOILDJEMNP = value;
		}
	}

	[DebuggerNonUserCode]
	public string OGEDNHPLDFC
	{
		get
		{
			return LOBJFCPIKPE;
		}
		set
		{
			LOBJFCPIKPE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI BCJEKGJLNNE
	{
		get
		{
			return NLKLCDEMLHF;
		}
		set
		{
			NLKLCDEMLHF = value;
		}
	}

	[DebuggerNonUserCode]
	public string IEAHDAKBDHM
	{
		get
		{
			return PLCLDKMMHCL;
		}
		set
		{
			PLCLDKMMHCL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PGBOJOIBNEE => FFAHJOPCPBL;

	public uint DDEBGGPJONC => KOIMMNKCGEE;

	public JPKBLHJDOAI DEJGCKAIFHD => JJDHDCMAPJF;

	public string NOPHJEJDMOC => OGEDNHPLDFC;

	public JPKBLHJDOAI HJGJGJGAOGB => BCJEKGJLNNE;

	public string OGIFHCMFPKP => IEAHDAKBDHM;

	[DebuggerNonUserCode]
	public bool Equals(AFPAFNDDPKD FAGMGGJEEDO)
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
		if (FFAHJOPCPBL != FAGMGGJEEDO.FFAHJOPCPBL)
		{
			return false;
		}
		if (KOIMMNKCGEE != FAGMGGJEEDO.KOIMMNKCGEE)
		{
			return false;
		}
		if (!object.Equals(JJDHDCMAPJF, FAGMGGJEEDO.JJDHDCMAPJF))
		{
			return false;
		}
		if (OGEDNHPLDFC != FAGMGGJEEDO.OGEDNHPLDFC)
		{
			return false;
		}
		if (!object.Equals(BCJEKGJLNNE, FAGMGGJEEDO.BCJEKGJLNNE))
		{
			return false;
		}
		if (IEAHDAKBDHM != FAGMGGJEEDO.IEAHDAKBDHM)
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
		if (FFAHJOPCPBL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FFAHJOPCPBL);
		}
		if (KOIMMNKCGEE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(KOIMMNKCGEE);
		}
		if (NMOILDJEMNP != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(JJDHDCMAPJF);
		}
		if (OGEDNHPLDFC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(OGEDNHPLDFC);
		}
		if (NLKLCDEMLHF != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(BCJEKGJLNNE);
		}
		if (IEAHDAKBDHM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(IEAHDAKBDHM);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AFPAFNDDPKD);
	}

	[DebuggerNonUserCode]
	public AFPAFNDDPKD Clone()
	{
		return new AFPAFNDDPKD(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (FFAHJOPCPBL != 0)
		{
			num ^= FFAHJOPCPBL.GetHashCode();
		}
		if (KOIMMNKCGEE != 0)
		{
			num ^= KOIMMNKCGEE.GetHashCode();
		}
		if (NMOILDJEMNP != null)
		{
			num ^= JJDHDCMAPJF.GetHashCode();
		}
		if (OGEDNHPLDFC.Length != 0)
		{
			num ^= OGEDNHPLDFC.GetHashCode();
		}
		if (NLKLCDEMLHF != null)
		{
			num ^= BCJEKGJLNNE.GetHashCode();
		}
		if (IEAHDAKBDHM.Length != 0)
		{
			num ^= IEAHDAKBDHM.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public AFPAFNDDPKD()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public AFPAFNDDPKD(AFPAFNDDPKD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BFPNPOCNICF = FAGMGGJEEDO.BFPNPOCNICF;
		OOJLOAJKAPJ = FAGMGGJEEDO.OOJLOAJKAPJ;
		JJDHDCMAPJF = ((FAGMGGJEEDO.NMOILDJEMNP != null) ? FAGMGGJEEDO.JJDHDCMAPJF.Clone() : null);
		LOBJFCPIKPE = FAGMGGJEEDO.LOBJFCPIKPE;
		BCJEKGJLNNE = ((FAGMGGJEEDO.NLKLCDEMLHF != null) ? FAGMGGJEEDO.BCJEKGJLNNE.Clone() : null);
		PLCLDKMMHCL = FAGMGGJEEDO.PLCLDKMMHCL;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (FFAHJOPCPBL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FFAHJOPCPBL);
		}
		if (KOIMMNKCGEE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KOIMMNKCGEE);
		}
		if (NMOILDJEMNP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JJDHDCMAPJF);
		}
		if (OGEDNHPLDFC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OGEDNHPLDFC);
		}
		if (NLKLCDEMLHF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BCJEKGJLNNE);
		}
		if (IEAHDAKBDHM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IEAHDAKBDHM);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AFPAFNDDPKD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.FFAHJOPCPBL != 0)
		{
			FFAHJOPCPBL = FAGMGGJEEDO.FFAHJOPCPBL;
		}
		if (FAGMGGJEEDO.KOIMMNKCGEE != 0)
		{
			KOIMMNKCGEE = FAGMGGJEEDO.KOIMMNKCGEE;
		}
		if (FAGMGGJEEDO.NMOILDJEMNP != null)
		{
			if (NMOILDJEMNP == null)
			{
				NMOILDJEMNP = new JPKBLHJDOAI();
			}
			JJDHDCMAPJF.MergeFrom(FAGMGGJEEDO.JJDHDCMAPJF);
		}
		if (FAGMGGJEEDO.OGEDNHPLDFC.Length != 0)
		{
			OGEDNHPLDFC = FAGMGGJEEDO.OGEDNHPLDFC;
		}
		if (FAGMGGJEEDO.NLKLCDEMLHF != null)
		{
			if (NLKLCDEMLHF == null)
			{
				NLKLCDEMLHF = new JPKBLHJDOAI();
			}
			BCJEKGJLNNE.MergeFrom(FAGMGGJEEDO.BCJEKGJLNNE);
		}
		if (FAGMGGJEEDO.IEAHDAKBDHM.Length != 0)
		{
			IEAHDAKBDHM = FAGMGGJEEDO.IEAHDAKBDHM;
		}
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
				FFAHJOPCPBL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				KOIMMNKCGEE = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				if (NMOILDJEMNP == null)
				{
					NMOILDJEMNP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(NMOILDJEMNP);
				break;
			case 42u:
				OGEDNHPLDFC = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				if (NLKLCDEMLHF == null)
				{
					NLKLCDEMLHF = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(NLKLCDEMLHF);
				break;
			case 58u:
				IEAHDAKBDHM = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}
}
