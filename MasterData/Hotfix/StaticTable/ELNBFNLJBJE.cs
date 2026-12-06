using System;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ELNBFNLJBJE : FNJFJGIKAEC, IMessage<ELNBFNLJBJE>, IMessage, IEquatable<ELNBFNLJBJE>, IDeepCloneable<ELNBFNLJBJE>, OCKHJIPBLAO
{
	private static readonly MessageParser<ELNBFNLJBJE> MMNJJHHIGGP = new MessageParser<ELNBFNLJBJE>(() => new ELNBFNLJBJE());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int AJBHGDIODHD = 2;

	private uint KJPKDGJBJLA;

	public const int EPJOEKICHKB = 3;

	private uint JGHHPIEKOFN;

	public const int IAOMFBALPAN = 4;

	private uint MKMCALFLDCH;

	public const int DKFEHPNINNM = 5;

	private uint BEFBMMNOHKC;

	public const int FKGCGOIDOCC = 6;

	private uint PEHFLPOBGGG;

	public const int OLIGBEFKNEP = 7;

	private string DLHBALKIKKM = "";

	public const int AAFLNIFOLPO = 8;

	private string KFHMMJFDBBO = "";

	public const int DHCJELLEMHM = 9;

	private static readonly FieldCodec<int> KCCJHLLJLNB = FieldCodec.ForInt32(74u);

	private readonly RepeatedField<int> NFJAEKBOFHB = new RepeatedField<int>();

	[CompilerGenerated]
	private int[] LBNAHPHDKON__BackingField;

	[DebuggerNonUserCode]
	public static MessageParser<ELNBFNLJBJE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageCellChangeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BLLCPEIPGCL
	{
		get
		{
			return KJPKDGJBJLA;
		}
		set
		{
			KJPKDGJBJLA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint COEBAHCEDBJ
	{
		get
		{
			return JGHHPIEKOFN;
		}
		set
		{
			JGHHPIEKOFN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EMELMHEJHPF
	{
		get
		{
			return MKMCALFLDCH;
		}
		set
		{
			MKMCALFLDCH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GDFHKFCBBIK
	{
		get
		{
			return BEFBMMNOHKC;
		}
		set
		{
			BEFBMMNOHKC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HIJPMDIPOLE
	{
		get
		{
			return PEHFLPOBGGG;
		}
		set
		{
			PEHFLPOBGGG = value;
		}
	}

	[DebuggerNonUserCode]
	public string KFOAMKJIJBA
	{
		get
		{
			return DLHBALKIKKM;
		}
		set
		{
			DLHBALKIKKM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string PIFCIBHINIF
	{
		get
		{
			return KFHMMJFDBBO;
		}
		set
		{
			KFHMMJFDBBO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> KCJGOBPKAEP => NFJAEKBOFHB;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint GFOOPNLBGOH => BLLCPEIPGCL;

	public uint KDBOAMOBOAE => COEBAHCEDBJ;

	public uint CEGAFKDPMEM => EMELMHEJHPF;

	public uint DCPCFLBIKJO => GDFHKFCBBIK;

	public uint NFEGFANAMEM => HIJPMDIPOLE;

	public string ACAGFOMBKEF => KFOAMKJIJBA;

	public string HCBKKLMGBHK => PIFCIBHINIF;

	public RepeatedField<int> FJIJKFHEKBM => KCJGOBPKAEP;

	public int[] LHAGANMAHNH
	{
		[CompilerGenerated]
		get
		{
			return LBNAHPHDKON__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LBNAHPHDKON__BackingField = value;
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public ELNBFNLJBJE(ELNBFNLJBJE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KJPKDGJBJLA = FAGMGGJEEDO.KJPKDGJBJLA;
		JGHHPIEKOFN = FAGMGGJEEDO.JGHHPIEKOFN;
		MKMCALFLDCH = FAGMGGJEEDO.MKMCALFLDCH;
		BEFBMMNOHKC = FAGMGGJEEDO.BEFBMMNOHKC;
		PEHFLPOBGGG = FAGMGGJEEDO.PEHFLPOBGGG;
		DLHBALKIKKM = FAGMGGJEEDO.DLHBALKIKKM;
		KFHMMJFDBBO = FAGMGGJEEDO.KFHMMJFDBBO;
		NFJAEKBOFHB = FAGMGGJEEDO.NFJAEKBOFHB.Clone();
	}

	[DebuggerNonUserCode]
	public ELNBFNLJBJE()
	{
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
				BLLCPEIPGCL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				COEBAHCEDBJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				EMELMHEJHPF = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				GDFHKFCBBIK = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				HIJPMDIPOLE = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				KFOAMKJIJBA = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				PIFCIBHINIF = NJLELAOLJLP.ReadString();
				break;
			case 72u:
			case 74u:
				NFJAEKBOFHB.AddEntriesFrom(NJLELAOLJLP, KCCJHLLJLNB);
				break;
			}
		}
	}

	public void Init()
	{
		LHAGANMAHNH = KCJGOBPKAEP.ToArray();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BLLCPEIPGCL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BLLCPEIPGCL);
		}
		if (COEBAHCEDBJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(COEBAHCEDBJ);
		}
		if (EMELMHEJHPF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(EMELMHEJHPF);
		}
		if (GDFHKFCBBIK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(GDFHKFCBBIK);
		}
		if (HIJPMDIPOLE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(HIJPMDIPOLE);
		}
		if (KFOAMKJIJBA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(KFOAMKJIJBA);
		}
		if (PIFCIBHINIF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(PIFCIBHINIF);
		}
		NFJAEKBOFHB.WriteTo(PIDKCNDGKEF, KCCJHLLJLNB);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BLLCPEIPGCL != 0)
		{
			num ^= BLLCPEIPGCL.GetHashCode();
		}
		if (COEBAHCEDBJ != 0)
		{
			num ^= COEBAHCEDBJ.GetHashCode();
		}
		if (EMELMHEJHPF != 0)
		{
			num ^= EMELMHEJHPF.GetHashCode();
		}
		if (GDFHKFCBBIK != 0)
		{
			num ^= GDFHKFCBBIK.GetHashCode();
		}
		if (HIJPMDIPOLE != 0)
		{
			num ^= HIJPMDIPOLE.GetHashCode();
		}
		if (KFOAMKJIJBA.Length != 0)
		{
			num ^= KFOAMKJIJBA.GetHashCode();
		}
		if (PIFCIBHINIF.Length != 0)
		{
			num ^= PIFCIBHINIF.GetHashCode();
		}
		return num ^ NFJAEKBOFHB.GetHashCode();
	}

	[DebuggerNonUserCode]
	public ELNBFNLJBJE Clone()
	{
		return new ELNBFNLJBJE(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(ELNBFNLJBJE FAGMGGJEEDO)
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
		if (BLLCPEIPGCL != FAGMGGJEEDO.BLLCPEIPGCL)
		{
			return false;
		}
		if (COEBAHCEDBJ != FAGMGGJEEDO.COEBAHCEDBJ)
		{
			return false;
		}
		if (EMELMHEJHPF != FAGMGGJEEDO.EMELMHEJHPF)
		{
			return false;
		}
		if (GDFHKFCBBIK != FAGMGGJEEDO.GDFHKFCBBIK)
		{
			return false;
		}
		if (HIJPMDIPOLE != FAGMGGJEEDO.HIJPMDIPOLE)
		{
			return false;
		}
		if (KFOAMKJIJBA != FAGMGGJEEDO.KFOAMKJIJBA)
		{
			return false;
		}
		if (PIFCIBHINIF != FAGMGGJEEDO.PIFCIBHINIF)
		{
			return false;
		}
		if (!NFJAEKBOFHB.Equals(FAGMGGJEEDO.NFJAEKBOFHB))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ELNBFNLJBJE);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ELNBFNLJBJE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BLLCPEIPGCL != 0)
			{
				BLLCPEIPGCL = FAGMGGJEEDO.BLLCPEIPGCL;
			}
			if (FAGMGGJEEDO.COEBAHCEDBJ != 0)
			{
				COEBAHCEDBJ = FAGMGGJEEDO.COEBAHCEDBJ;
			}
			if (FAGMGGJEEDO.EMELMHEJHPF != 0)
			{
				EMELMHEJHPF = FAGMGGJEEDO.EMELMHEJHPF;
			}
			if (FAGMGGJEEDO.GDFHKFCBBIK != 0)
			{
				GDFHKFCBBIK = FAGMGGJEEDO.GDFHKFCBBIK;
			}
			if (FAGMGGJEEDO.HIJPMDIPOLE != 0)
			{
				HIJPMDIPOLE = FAGMGGJEEDO.HIJPMDIPOLE;
			}
			if (FAGMGGJEEDO.KFOAMKJIJBA.Length != 0)
			{
				KFOAMKJIJBA = FAGMGGJEEDO.KFOAMKJIJBA;
			}
			if (FAGMGGJEEDO.PIFCIBHINIF.Length != 0)
			{
				PIFCIBHINIF = FAGMGGJEEDO.PIFCIBHINIF;
			}
			NFJAEKBOFHB.Add(FAGMGGJEEDO.NFJAEKBOFHB);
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
		if (BLLCPEIPGCL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BLLCPEIPGCL);
		}
		if (COEBAHCEDBJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(COEBAHCEDBJ);
		}
		if (EMELMHEJHPF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EMELMHEJHPF);
		}
		if (GDFHKFCBBIK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GDFHKFCBBIK);
		}
		if (HIJPMDIPOLE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HIJPMDIPOLE);
		}
		if (KFOAMKJIJBA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KFOAMKJIJBA);
		}
		if (PIFCIBHINIF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PIFCIBHINIF);
		}
		return num + NFJAEKBOFHB.CalculateSize(KCCJHLLJLNB);
	}
}
