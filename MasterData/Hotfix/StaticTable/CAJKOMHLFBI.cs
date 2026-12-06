using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class CAJKOMHLFBI : FNJFJGIKAEC, IMessage<CAJKOMHLFBI>, IMessage, IEquatable<CAJKOMHLFBI>, IDeepCloneable<CAJKOMHLFBI>
{
	private static readonly MessageParser<CAJKOMHLFBI> MMNJJHHIGGP = new MessageParser<CAJKOMHLFBI>(() => new CAJKOMHLFBI());

	public const int JJKDANJPDPL = 1;

	private uint JGEPHLNKFPF;

	public const int JCNLAJELEIA = 2;

	private uint GAOGFOMMBDA;

	public const int GEOGMFGJDEJ = 3;

	private uint LFHGLBDONHF;

	public const int AEPCACLHIPL = 4;

	private string OCABMKKHOGM = "";

	public const int KHJLDEGMBPK = 5;

	private uint NONADLJIBJH;

	public const int IJEFJCKIEDB = 6;

	private uint EFDMDKDJNCM;

	public const int KODDNINCJBM = 7;

	private uint BALIJLJHPGD;

	public const int DHDLEEAOGGN = 8;

	private uint ADMOIJBPJHF;

	public const int MJKOOOBKBDP = 9;

	private JPKBLHJDOAI KCBCLDAGKAK;

	[DebuggerNonUserCode]
	public static MessageParser<CAJKOMHLFBI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PushIdReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint AOMCNIGLHCH
	{
		get
		{
			return JGEPHLNKFPF;
		}
		set
		{
			JGEPHLNKFPF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ODFNNDKHJOC
	{
		get
		{
			return GAOGFOMMBDA;
		}
		set
		{
			GAOGFOMMBDA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KJIFLBLPAIC
	{
		get
		{
			return LFHGLBDONHF;
		}
		set
		{
			LFHGLBDONHF = value;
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
	public uint BGBPIENLECL
	{
		get
		{
			return EFDMDKDJNCM;
		}
		set
		{
			EFDMDKDJNCM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NBEHNODMOJC
	{
		get
		{
			return BALIJLJHPGD;
		}
		set
		{
			BALIJLJHPGD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BOGEBLNMMGD
	{
		get
		{
			return ADMOIJBPJHF;
		}
		set
		{
			ADMOIJBPJHF = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI OMIBMHHMEMM
	{
		get
		{
			return KCBCLDAGKAK;
		}
		set
		{
			KCBCLDAGKAK = value;
		}
	}

	public uint AOEIKJKPOFL => AOMCNIGLHCH;

	public uint AJKJLCIDBCL => ODFNNDKHJOC;

	public uint DFLPEPJDMIM => KJIFLBLPAIC;

	public string BOMCFIJHLCF => IFNONMEJKOE;

	public uint HDLBLNMJEIF => IEHIOEDNFAH;

	public uint JIJGJPHIGNJ => BGBPIENLECL;

	public uint LODKOCMAEEN => NBEHNODMOJC;

	public uint ELKJHEDNKNI => BOGEBLNMMGD;

	public JPKBLHJDOAI CKDEHPPKOEB => OMIBMHHMEMM;

	[DebuggerNonUserCode]
	public CAJKOMHLFBI()
	{
	}

	[DebuggerNonUserCode]
	public CAJKOMHLFBI Clone()
	{
		return new CAJKOMHLFBI(this);
	}

	[DebuggerNonUserCode]
	public CAJKOMHLFBI(CAJKOMHLFBI FAGMGGJEEDO)
		: this()
	{
		JGEPHLNKFPF = FAGMGGJEEDO.JGEPHLNKFPF;
		GAOGFOMMBDA = FAGMGGJEEDO.GAOGFOMMBDA;
		LFHGLBDONHF = FAGMGGJEEDO.LFHGLBDONHF;
		OCABMKKHOGM = FAGMGGJEEDO.OCABMKKHOGM;
		NONADLJIBJH = FAGMGGJEEDO.NONADLJIBJH;
		EFDMDKDJNCM = FAGMGGJEEDO.EFDMDKDJNCM;
		BALIJLJHPGD = FAGMGGJEEDO.BALIJLJHPGD;
		ADMOIJBPJHF = FAGMGGJEEDO.ADMOIJBPJHF;
		OMIBMHHMEMM = ((FAGMGGJEEDO.KCBCLDAGKAK != null) ? FAGMGGJEEDO.OMIBMHHMEMM.Clone() : null);
	}

	[DebuggerNonUserCode]
	public bool Equals(CAJKOMHLFBI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (AOMCNIGLHCH != FAGMGGJEEDO.AOMCNIGLHCH)
		{
			return false;
		}
		if (ODFNNDKHJOC != FAGMGGJEEDO.ODFNNDKHJOC)
		{
			return false;
		}
		if (KJIFLBLPAIC != FAGMGGJEEDO.KJIFLBLPAIC)
		{
			return false;
		}
		if (IFNONMEJKOE != FAGMGGJEEDO.IFNONMEJKOE)
		{
			return false;
		}
		if (IEHIOEDNFAH != FAGMGGJEEDO.IEHIOEDNFAH)
		{
			return false;
		}
		if (BGBPIENLECL != FAGMGGJEEDO.BGBPIENLECL)
		{
			return false;
		}
		if (NBEHNODMOJC != FAGMGGJEEDO.NBEHNODMOJC)
		{
			return false;
		}
		if (BOGEBLNMMGD != FAGMGGJEEDO.BOGEBLNMMGD)
		{
			return false;
		}
		if (!object.Equals(OMIBMHHMEMM, FAGMGGJEEDO.OMIBMHHMEMM))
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
	public int CalculateSize()
	{
		int num = 0;
		if (AOMCNIGLHCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AOMCNIGLHCH);
		}
		if (ODFNNDKHJOC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ODFNNDKHJOC);
		}
		if (KJIFLBLPAIC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KJIFLBLPAIC);
		}
		if (IFNONMEJKOE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IFNONMEJKOE);
		}
		if (IEHIOEDNFAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEHIOEDNFAH);
		}
		if (BGBPIENLECL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BGBPIENLECL);
		}
		if (NBEHNODMOJC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NBEHNODMOJC);
		}
		if (BOGEBLNMMGD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BOGEBLNMMGD);
		}
		if (KCBCLDAGKAK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OMIBMHHMEMM);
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
				AOMCNIGLHCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				ODFNNDKHJOC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				KJIFLBLPAIC = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				IFNONMEJKOE = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				IEHIOEDNFAH = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				BGBPIENLECL = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				NBEHNODMOJC = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				BOGEBLNMMGD = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				if (KCBCLDAGKAK == null)
				{
					KCBCLDAGKAK = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KCBCLDAGKAK);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CAJKOMHLFBI);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CAJKOMHLFBI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.AOMCNIGLHCH != 0)
		{
			AOMCNIGLHCH = FAGMGGJEEDO.AOMCNIGLHCH;
		}
		if (FAGMGGJEEDO.ODFNNDKHJOC != 0)
		{
			ODFNNDKHJOC = FAGMGGJEEDO.ODFNNDKHJOC;
		}
		if (FAGMGGJEEDO.KJIFLBLPAIC != 0)
		{
			KJIFLBLPAIC = FAGMGGJEEDO.KJIFLBLPAIC;
		}
		if (FAGMGGJEEDO.IFNONMEJKOE.Length != 0)
		{
			IFNONMEJKOE = FAGMGGJEEDO.IFNONMEJKOE;
		}
		if (FAGMGGJEEDO.IEHIOEDNFAH != 0)
		{
			IEHIOEDNFAH = FAGMGGJEEDO.IEHIOEDNFAH;
		}
		if (FAGMGGJEEDO.BGBPIENLECL != 0)
		{
			BGBPIENLECL = FAGMGGJEEDO.BGBPIENLECL;
		}
		if (FAGMGGJEEDO.NBEHNODMOJC != 0)
		{
			NBEHNODMOJC = FAGMGGJEEDO.NBEHNODMOJC;
		}
		if (FAGMGGJEEDO.BOGEBLNMMGD != 0)
		{
			BOGEBLNMMGD = FAGMGGJEEDO.BOGEBLNMMGD;
		}
		if (FAGMGGJEEDO.KCBCLDAGKAK != null)
		{
			if (KCBCLDAGKAK == null)
			{
				KCBCLDAGKAK = new JPKBLHJDOAI();
			}
			OMIBMHHMEMM.MergeFrom(FAGMGGJEEDO.OMIBMHHMEMM);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (AOMCNIGLHCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(AOMCNIGLHCH);
		}
		if (ODFNNDKHJOC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(ODFNNDKHJOC);
		}
		if (KJIFLBLPAIC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(KJIFLBLPAIC);
		}
		if (IFNONMEJKOE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(IFNONMEJKOE);
		}
		if (IEHIOEDNFAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(IEHIOEDNFAH);
		}
		if (BGBPIENLECL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(BGBPIENLECL);
		}
		if (NBEHNODMOJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(NBEHNODMOJC);
		}
		if (BOGEBLNMMGD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(BOGEBLNMMGD);
		}
		if (KCBCLDAGKAK != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(OMIBMHHMEMM);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (AOMCNIGLHCH != 0)
		{
			num ^= AOMCNIGLHCH.GetHashCode();
		}
		if (ODFNNDKHJOC != 0)
		{
			num ^= ODFNNDKHJOC.GetHashCode();
		}
		if (KJIFLBLPAIC != 0)
		{
			num ^= KJIFLBLPAIC.GetHashCode();
		}
		if (IFNONMEJKOE.Length != 0)
		{
			num ^= IFNONMEJKOE.GetHashCode();
		}
		if (IEHIOEDNFAH != 0)
		{
			num ^= IEHIOEDNFAH.GetHashCode();
		}
		if (BGBPIENLECL != 0)
		{
			num ^= BGBPIENLECL.GetHashCode();
		}
		if (NBEHNODMOJC != 0)
		{
			num ^= NBEHNODMOJC.GetHashCode();
		}
		if (BOGEBLNMMGD != 0)
		{
			num ^= BOGEBLNMMGD.GetHashCode();
		}
		if (KCBCLDAGKAK != null)
		{
			num ^= OMIBMHHMEMM.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return AOMCNIGLHCH;
	}
}
