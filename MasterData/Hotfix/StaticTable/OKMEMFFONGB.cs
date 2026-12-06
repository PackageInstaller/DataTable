using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class OKMEMFFONGB : FNJFJGIKAEC, IMessage<OKMEMFFONGB>, IMessage, IEquatable<OKMEMFFONGB>, IDeepCloneable<OKMEMFFONGB>
{
	private static readonly MessageParser<OKMEMFFONGB> MMNJJHHIGGP = new MessageParser<OKMEMFFONGB>(() => new OKMEMFFONGB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int AHHMKHEDDBB = 2;

	private JPKBLHJDOAI MKHJOKPMOGM;

	public const int ILODPIGIPJP = 3;

	private JPKBLHJDOAI APMJGIGHIMF;

	public const int KEMIPOHLEIO = 4;

	private string KONLIMBAGJJ = "";

	public const int PLPHHLANONE = 5;

	private uint HHGPMCPFEOL;

	public const int NJMDIKCDBDF = 6;

	private uint MMKAIFKJGLE;

	public const int LJGJOHOADFF = 7;

	private uint LMKADJKMKOH;

	public const int LPEDMBDKCLN = 8;

	private uint FOMJKANDNLJ;

	public const int BDDFNIMNFJE = 9;

	private uint JEGOHMAKIDJ;

	[DebuggerNonUserCode]
	public static MessageParser<OKMEMFFONGB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DungeonBuffReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI OCOOAOBGNGM
	{
		get
		{
			return MKHJOKPMOGM;
		}
		set
		{
			MKHJOKPMOGM = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI JKHLOJHBMDD
	{
		get
		{
			return APMJGIGHIMF;
		}
		set
		{
			APMJGIGHIMF = value;
		}
	}

	[DebuggerNonUserCode]
	public string OFOCIOIBEPP
	{
		get
		{
			return KONLIMBAGJJ;
		}
		set
		{
			KONLIMBAGJJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint NFFKJPBFJEF
	{
		get
		{
			return HHGPMCPFEOL;
		}
		set
		{
			HHGPMCPFEOL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BKEMNEMBIHN
	{
		get
		{
			return MMKAIFKJGLE;
		}
		set
		{
			MMKAIFKJGLE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DMFCIEJGAOF
	{
		get
		{
			return LMKADJKMKOH;
		}
		set
		{
			LMKADJKMKOH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AICNFPFBKID
	{
		get
		{
			return FOMJKANDNLJ;
		}
		set
		{
			FOMJKANDNLJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PNDDNGFFABI
	{
		get
		{
			return JEGOHMAKIDJ;
		}
		set
		{
			JEGOHMAKIDJ = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI NMINKOKIIGE => OCOOAOBGNGM;

	public JPKBLHJDOAI MFDGJNDEAPN => JKHLOJHBMDD;

	public string MBLGFAHCJKB => OFOCIOIBEPP;

	public uint NPHIFIMDPEA => NFFKJPBFJEF;

	public uint KJMHAAGGCJB => BKEMNEMBIHN;

	public uint KMEMBBANHBD => DMFCIEJGAOF;

	public uint GGPPDNNGPEK => AICNFPFBKID;

	public uint HBKJIFKKNKE => PNDDNGFFABI;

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
				if (MKHJOKPMOGM == null)
				{
					MKHJOKPMOGM = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(MKHJOKPMOGM);
				break;
			case 26u:
				if (APMJGIGHIMF == null)
				{
					APMJGIGHIMF = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(APMJGIGHIMF);
				break;
			case 34u:
				OFOCIOIBEPP = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				NFFKJPBFJEF = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				BKEMNEMBIHN = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				DMFCIEJGAOF = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				AICNFPFBKID = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				PNDDNGFFABI = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OKMEMFFONGB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.MKHJOKPMOGM != null)
		{
			if (MKHJOKPMOGM == null)
			{
				MKHJOKPMOGM = new JPKBLHJDOAI();
			}
			OCOOAOBGNGM.MergeFrom(FAGMGGJEEDO.OCOOAOBGNGM);
		}
		if (FAGMGGJEEDO.APMJGIGHIMF != null)
		{
			if (APMJGIGHIMF == null)
			{
				APMJGIGHIMF = new JPKBLHJDOAI();
			}
			JKHLOJHBMDD.MergeFrom(FAGMGGJEEDO.JKHLOJHBMDD);
		}
		if (FAGMGGJEEDO.OFOCIOIBEPP.Length != 0)
		{
			OFOCIOIBEPP = FAGMGGJEEDO.OFOCIOIBEPP;
		}
		if (FAGMGGJEEDO.NFFKJPBFJEF != 0)
		{
			NFFKJPBFJEF = FAGMGGJEEDO.NFFKJPBFJEF;
		}
		if (FAGMGGJEEDO.BKEMNEMBIHN != 0)
		{
			BKEMNEMBIHN = FAGMGGJEEDO.BKEMNEMBIHN;
		}
		if (FAGMGGJEEDO.DMFCIEJGAOF != 0)
		{
			DMFCIEJGAOF = FAGMGGJEEDO.DMFCIEJGAOF;
		}
		if (FAGMGGJEEDO.AICNFPFBKID != 0)
		{
			AICNFPFBKID = FAGMGGJEEDO.AICNFPFBKID;
		}
		if (FAGMGGJEEDO.PNDDNGFFABI != 0)
		{
			PNDDNGFFABI = FAGMGGJEEDO.PNDDNGFFABI;
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OKMEMFFONGB);
	}

	[DebuggerNonUserCode]
	public OKMEMFFONGB()
	{
	}

	[DebuggerNonUserCode]
	public OKMEMFFONGB(OKMEMFFONGB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		OCOOAOBGNGM = ((FAGMGGJEEDO.MKHJOKPMOGM != null) ? FAGMGGJEEDO.OCOOAOBGNGM.Clone() : null);
		JKHLOJHBMDD = ((FAGMGGJEEDO.APMJGIGHIMF != null) ? FAGMGGJEEDO.JKHLOJHBMDD.Clone() : null);
		KONLIMBAGJJ = FAGMGGJEEDO.KONLIMBAGJJ;
		HHGPMCPFEOL = FAGMGGJEEDO.HHGPMCPFEOL;
		MMKAIFKJGLE = FAGMGGJEEDO.MMKAIFKJGLE;
		LMKADJKMKOH = FAGMGGJEEDO.LMKADJKMKOH;
		FOMJKANDNLJ = FAGMGGJEEDO.FOMJKANDNLJ;
		JEGOHMAKIDJ = FAGMGGJEEDO.JEGOHMAKIDJ;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(OKMEMFFONGB FAGMGGJEEDO)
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
		if (!object.Equals(OCOOAOBGNGM, FAGMGGJEEDO.OCOOAOBGNGM))
		{
			return false;
		}
		if (!object.Equals(JKHLOJHBMDD, FAGMGGJEEDO.JKHLOJHBMDD))
		{
			return false;
		}
		if (OFOCIOIBEPP != FAGMGGJEEDO.OFOCIOIBEPP)
		{
			return false;
		}
		if (NFFKJPBFJEF != FAGMGGJEEDO.NFFKJPBFJEF)
		{
			return false;
		}
		if (BKEMNEMBIHN != FAGMGGJEEDO.BKEMNEMBIHN)
		{
			return false;
		}
		if (DMFCIEJGAOF != FAGMGGJEEDO.DMFCIEJGAOF)
		{
			return false;
		}
		if (AICNFPFBKID != FAGMGGJEEDO.AICNFPFBKID)
		{
			return false;
		}
		if (PNDDNGFFABI != FAGMGGJEEDO.PNDDNGFFABI)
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
		if (MKHJOKPMOGM != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(OCOOAOBGNGM);
		}
		if (APMJGIGHIMF != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(JKHLOJHBMDD);
		}
		if (OFOCIOIBEPP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(OFOCIOIBEPP);
		}
		if (NFFKJPBFJEF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(NFFKJPBFJEF);
		}
		if (BKEMNEMBIHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(BKEMNEMBIHN);
		}
		if (DMFCIEJGAOF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(DMFCIEJGAOF);
		}
		if (AICNFPFBKID != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(AICNFPFBKID);
		}
		if (PNDDNGFFABI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(PNDDNGFFABI);
		}
	}

	[DebuggerNonUserCode]
	public OKMEMFFONGB Clone()
	{
		return new OKMEMFFONGB(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MKHJOKPMOGM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OCOOAOBGNGM);
		}
		if (APMJGIGHIMF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JKHLOJHBMDD);
		}
		if (OFOCIOIBEPP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OFOCIOIBEPP);
		}
		if (NFFKJPBFJEF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NFFKJPBFJEF);
		}
		if (BKEMNEMBIHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BKEMNEMBIHN);
		}
		if (DMFCIEJGAOF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DMFCIEJGAOF);
		}
		if (AICNFPFBKID != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AICNFPFBKID);
		}
		if (PNDDNGFFABI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PNDDNGFFABI);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MKHJOKPMOGM != null)
		{
			num ^= OCOOAOBGNGM.GetHashCode();
		}
		if (APMJGIGHIMF != null)
		{
			num ^= JKHLOJHBMDD.GetHashCode();
		}
		if (OFOCIOIBEPP.Length != 0)
		{
			num ^= OFOCIOIBEPP.GetHashCode();
		}
		if (NFFKJPBFJEF != 0)
		{
			num ^= NFFKJPBFJEF.GetHashCode();
		}
		if (BKEMNEMBIHN != 0)
		{
			num ^= BKEMNEMBIHN.GetHashCode();
		}
		if (DMFCIEJGAOF != 0)
		{
			num ^= DMFCIEJGAOF.GetHashCode();
		}
		if (AICNFPFBKID != 0)
		{
			num ^= AICNFPFBKID.GetHashCode();
		}
		if (PNDDNGFFABI != 0)
		{
			num ^= PNDDNGFFABI.GetHashCode();
		}
		return num;
	}
}
