using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class BBFGIKPHNGL : FNJFJGIKAEC, IMessage<BBFGIKPHNGL>, IMessage, IEquatable<BBFGIKPHNGL>, IDeepCloneable<BBFGIKPHNGL>
{
	private static readonly MessageParser<BBFGIKPHNGL> MMNJJHHIGGP = new MessageParser<BBFGIKPHNGL>(() => new BBFGIKPHNGL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CBJPOENHIHP = 2;

	private uint MJBCDIEELCI;

	public const int CHJLIEMIOEH = 3;

	private uint GNNCFECACID;

	public const int GKMILEEBFEF = 4;

	private uint FAHJAOCHDCI;

	public const int MMIFKHEDEMN = 5;

	private uint ANDJEOKFLIM;

	public const int DDDIBKOKHKK = 6;

	private JPKBLHJDOAI CBEDEOEGADN;

	public const int FHGNPMMDGFH = 7;

	private JPKBLHJDOAI MMLHDJILLNE;

	public const int AEPCACLHIPL = 8;

	private string OCABMKKHOGM = "";

	public const int NEFNFDJALIN = 9;

	private string KJPNKEBDNPE = "";

	[DebuggerNonUserCode]
	public static MessageParser<BBFGIKPHNGL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MonthcardRecommendReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BACOFLHIHAM
	{
		get
		{
			return MJBCDIEELCI;
		}
		set
		{
			MJBCDIEELCI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FPLAAHCJOOB
	{
		get
		{
			return GNNCFECACID;
		}
		set
		{
			GNNCFECACID = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MOKDIAIEGHG
	{
		get
		{
			return FAHJAOCHDCI;
		}
		set
		{
			FAHJAOCHDCI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CIFOEEDKKJG
	{
		get
		{
			return ANDJEOKFLIM;
		}
		set
		{
			ANDJEOKFLIM = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI GOLAOIABNFD
	{
		get
		{
			return CBEDEOEGADN;
		}
		set
		{
			CBEDEOEGADN = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI GIFGBOALACP
	{
		get
		{
			return MMLHDJILLNE;
		}
		set
		{
			MMLHDJILLNE = value;
		}
	}

	[DebuggerNonUserCode]
	public string IFNONMEJKOE
	{
		get
		{
			return OCABMKKHOGM;
		}
		set
		{
			OCABMKKHOGM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string IENFAKKIPEM
	{
		get
		{
			return KJPNKEBDNPE;
		}
		set
		{
			KJPNKEBDNPE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint LLKLNEIEIJE => BACOFLHIHAM;

	public uint LNBOMMMIEAB => FPLAAHCJOOB;

	public uint KPLIDCNCECH => MOKDIAIEGHG;

	public uint AFBCAAPGAIL => CIFOEEDKKJG;

	public JPKBLHJDOAI FGEANDDHBBM => GOLAOIABNFD;

	public JPKBLHJDOAI JBKIOIDPABH => GIFGBOALACP;

	public string BOMCFIJHLCF => IFNONMEJKOE;

	public string GMMOMGEMNBG => IENFAKKIPEM;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BACOFLHIHAM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BACOFLHIHAM);
		}
		if (FPLAAHCJOOB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FPLAAHCJOOB);
		}
		if (MOKDIAIEGHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MOKDIAIEGHG);
		}
		if (CIFOEEDKKJG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CIFOEEDKKJG);
		}
		if (CBEDEOEGADN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GOLAOIABNFD);
		}
		if (MMLHDJILLNE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GIFGBOALACP);
		}
		if (IFNONMEJKOE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IFNONMEJKOE);
		}
		if (IENFAKKIPEM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IENFAKKIPEM);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public BBFGIKPHNGL(BBFGIKPHNGL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MJBCDIEELCI = FAGMGGJEEDO.MJBCDIEELCI;
		GNNCFECACID = FAGMGGJEEDO.GNNCFECACID;
		FAHJAOCHDCI = FAGMGGJEEDO.FAHJAOCHDCI;
		ANDJEOKFLIM = FAGMGGJEEDO.ANDJEOKFLIM;
		GOLAOIABNFD = ((FAGMGGJEEDO.CBEDEOEGADN != null) ? FAGMGGJEEDO.GOLAOIABNFD.Clone() : null);
		GIFGBOALACP = ((FAGMGGJEEDO.MMLHDJILLNE != null) ? FAGMGGJEEDO.GIFGBOALACP.Clone() : null);
		OCABMKKHOGM = FAGMGGJEEDO.OCABMKKHOGM;
		KJPNKEBDNPE = FAGMGGJEEDO.KJPNKEBDNPE;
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
				BACOFLHIHAM = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				FPLAAHCJOOB = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				MOKDIAIEGHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				CIFOEEDKKJG = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				if (CBEDEOEGADN == null)
				{
					CBEDEOEGADN = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(CBEDEOEGADN);
				break;
			case 58u:
				if (MMLHDJILLNE == null)
				{
					MMLHDJILLNE = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(MMLHDJILLNE);
				break;
			case 66u:
				IFNONMEJKOE = NJLELAOLJLP.ReadString();
				break;
			case 74u:
				IENFAKKIPEM = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BBFGIKPHNGL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BACOFLHIHAM != 0)
		{
			BACOFLHIHAM = FAGMGGJEEDO.BACOFLHIHAM;
		}
		if (FAGMGGJEEDO.FPLAAHCJOOB != 0)
		{
			FPLAAHCJOOB = FAGMGGJEEDO.FPLAAHCJOOB;
		}
		if (FAGMGGJEEDO.MOKDIAIEGHG != 0)
		{
			MOKDIAIEGHG = FAGMGGJEEDO.MOKDIAIEGHG;
		}
		if (FAGMGGJEEDO.CIFOEEDKKJG != 0)
		{
			CIFOEEDKKJG = FAGMGGJEEDO.CIFOEEDKKJG;
		}
		if (FAGMGGJEEDO.CBEDEOEGADN != null)
		{
			if (CBEDEOEGADN == null)
			{
				CBEDEOEGADN = new JPKBLHJDOAI();
			}
			GOLAOIABNFD.MergeFrom(FAGMGGJEEDO.GOLAOIABNFD);
		}
		if (FAGMGGJEEDO.MMLHDJILLNE != null)
		{
			if (MMLHDJILLNE == null)
			{
				MMLHDJILLNE = new JPKBLHJDOAI();
			}
			GIFGBOALACP.MergeFrom(FAGMGGJEEDO.GIFGBOALACP);
		}
		if (FAGMGGJEEDO.IFNONMEJKOE.Length != 0)
		{
			IFNONMEJKOE = FAGMGGJEEDO.IFNONMEJKOE;
		}
		if (FAGMGGJEEDO.IENFAKKIPEM.Length != 0)
		{
			IENFAKKIPEM = FAGMGGJEEDO.IENFAKKIPEM;
		}
	}

	[DebuggerNonUserCode]
	public BBFGIKPHNGL()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(BBFGIKPHNGL FAGMGGJEEDO)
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
		if (BACOFLHIHAM != FAGMGGJEEDO.BACOFLHIHAM)
		{
			return false;
		}
		if (FPLAAHCJOOB != FAGMGGJEEDO.FPLAAHCJOOB)
		{
			return false;
		}
		if (MOKDIAIEGHG != FAGMGGJEEDO.MOKDIAIEGHG)
		{
			return false;
		}
		if (CIFOEEDKKJG != FAGMGGJEEDO.CIFOEEDKKJG)
		{
			return false;
		}
		if (!object.Equals(GOLAOIABNFD, FAGMGGJEEDO.GOLAOIABNFD))
		{
			return false;
		}
		if (!object.Equals(GIFGBOALACP, FAGMGGJEEDO.GIFGBOALACP))
		{
			return false;
		}
		if (IFNONMEJKOE != FAGMGGJEEDO.IFNONMEJKOE)
		{
			return false;
		}
		if (IENFAKKIPEM != FAGMGGJEEDO.IENFAKKIPEM)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BBFGIKPHNGL);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BACOFLHIHAM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BACOFLHIHAM);
		}
		if (FPLAAHCJOOB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(FPLAAHCJOOB);
		}
		if (MOKDIAIEGHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(MOKDIAIEGHG);
		}
		if (CIFOEEDKKJG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(CIFOEEDKKJG);
		}
		if (CBEDEOEGADN != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(GOLAOIABNFD);
		}
		if (MMLHDJILLNE != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(GIFGBOALACP);
		}
		if (IFNONMEJKOE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(IFNONMEJKOE);
		}
		if (IENFAKKIPEM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(IENFAKKIPEM);
		}
	}

	[DebuggerNonUserCode]
	public BBFGIKPHNGL Clone()
	{
		return new BBFGIKPHNGL(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BACOFLHIHAM != 0)
		{
			num ^= BACOFLHIHAM.GetHashCode();
		}
		if (FPLAAHCJOOB != 0)
		{
			num ^= FPLAAHCJOOB.GetHashCode();
		}
		if (MOKDIAIEGHG != 0)
		{
			num ^= MOKDIAIEGHG.GetHashCode();
		}
		if (CIFOEEDKKJG != 0)
		{
			num ^= CIFOEEDKKJG.GetHashCode();
		}
		if (CBEDEOEGADN != null)
		{
			num ^= GOLAOIABNFD.GetHashCode();
		}
		if (MMLHDJILLNE != null)
		{
			num ^= GIFGBOALACP.GetHashCode();
		}
		if (IFNONMEJKOE.Length != 0)
		{
			num ^= IFNONMEJKOE.GetHashCode();
		}
		if (IENFAKKIPEM.Length != 0)
		{
			num ^= IENFAKKIPEM.GetHashCode();
		}
		return num;
	}
}
