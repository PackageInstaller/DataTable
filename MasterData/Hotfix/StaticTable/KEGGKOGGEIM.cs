using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KEGGKOGGEIM : FNJFJGIKAEC, IMessage<KEGGKOGGEIM>, IMessage, IEquatable<KEGGKOGGEIM>, IDeepCloneable<KEGGKOGGEIM>
{
	private static readonly MessageParser<KEGGKOGGEIM> MMNJJHHIGGP = new MessageParser<KEGGKOGGEIM>(() => new KEGGKOGGEIM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int PHNCBOKILEF = 2;

	private string ICEJGMCDNAD = "";

	public const int BFPPDJPDCCG = 3;

	private string FGNECNLBFPK = "";

	public const int CNGFPANHNMA = 4;

	private string PPOFNHDAEFG = "";

	[DebuggerNonUserCode]
	public static MessageParser<KEGGKOGGEIM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyCookModelReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string AEMIODFJKKJ
	{
		get
		{
			return ICEJGMCDNAD;
		}
		set
		{
			ICEJGMCDNAD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string FABLNMFMNOM
	{
		get
		{
			return FGNECNLBFPK;
		}
		set
		{
			FGNECNLBFPK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string CHJINDHFCCO
	{
		get
		{
			return PPOFNHDAEFG;
		}
		set
		{
			PPOFNHDAEFG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string FPGEFLMBLHH => AEMIODFJKKJ;

	public string PMDNIFEGFPI => FABLNMFMNOM;

	public string JPOGOEFJAPA => CHJINDHFCCO;

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
				AEMIODFJKKJ = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				FABLNMFMNOM = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				CHJINDHFCCO = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KEGGKOGGEIM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.AEMIODFJKKJ.Length != 0)
			{
				AEMIODFJKKJ = FAGMGGJEEDO.AEMIODFJKKJ;
			}
			if (FAGMGGJEEDO.FABLNMFMNOM.Length != 0)
			{
				FABLNMFMNOM = FAGMGGJEEDO.FABLNMFMNOM;
			}
			if (FAGMGGJEEDO.CHJINDHFCCO.Length != 0)
			{
				CHJINDHFCCO = FAGMGGJEEDO.CHJINDHFCCO;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (AEMIODFJKKJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(AEMIODFJKKJ);
		}
		if (FABLNMFMNOM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(FABLNMFMNOM);
		}
		if (CHJINDHFCCO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(CHJINDHFCCO);
		}
	}

	[DebuggerNonUserCode]
	public KEGGKOGGEIM(KEGGKOGGEIM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ICEJGMCDNAD = FAGMGGJEEDO.ICEJGMCDNAD;
		FGNECNLBFPK = FAGMGGJEEDO.FGNECNLBFPK;
		PPOFNHDAEFG = FAGMGGJEEDO.PPOFNHDAEFG;
	}

	[DebuggerNonUserCode]
	public bool Equals(KEGGKOGGEIM FAGMGGJEEDO)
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
		if (AEMIODFJKKJ != FAGMGGJEEDO.AEMIODFJKKJ)
		{
			return false;
		}
		if (FABLNMFMNOM != FAGMGGJEEDO.FABLNMFMNOM)
		{
			return false;
		}
		if (CHJINDHFCCO != FAGMGGJEEDO.CHJINDHFCCO)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public KEGGKOGGEIM Clone()
	{
		return new KEGGKOGGEIM(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (AEMIODFJKKJ.Length != 0)
		{
			num ^= AEMIODFJKKJ.GetHashCode();
		}
		if (FABLNMFMNOM.Length != 0)
		{
			num ^= FABLNMFMNOM.GetHashCode();
		}
		if (CHJINDHFCCO.Length != 0)
		{
			num ^= CHJINDHFCCO.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public KEGGKOGGEIM()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KEGGKOGGEIM);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (AEMIODFJKKJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AEMIODFJKKJ);
		}
		if (FABLNMFMNOM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FABLNMFMNOM);
		}
		if (CHJINDHFCCO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CHJINDHFCCO);
		}
		return num;
	}
}
