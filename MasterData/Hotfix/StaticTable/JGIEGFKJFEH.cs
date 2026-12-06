using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JGIEGFKJFEH : IMessage<JGIEGFKJFEH>, IMessage, IEquatable<JGIEGFKJFEH>, IDeepCloneable<JGIEGFKJFEH>
{
	private static readonly MessageParser<JGIEGFKJFEH> MMNJJHHIGGP = new MessageParser<JGIEGFKJFEH>(() => new JGIEGFKJFEH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ECKECIBJHCI = 1;

	private int BJDMHGMOCKL;

	public const int OCGHPKAEPFL = 2;

	private int AADOIBGMNHK;

	public const int IDNDHBJBMFI = 3;

	private int DHLDDGAAAMH;

	public const int FOLLBMBKHBB = 4;

	private int PDKLALKIIGN;

	public const int ALILNAPDPFH = 5;

	private int HPPNCGLKIHH;

	public const int DJCBILPHAGB = 6;

	private int LGHPOBNLAJL;

	public const int PJENFFDKKMD = 7;

	private int POPNCHMFCCB;

	public const int IPAKKGPDMJH = 8;

	private int DNOMGJIPOLB;

	[DebuggerNonUserCode]
	public static MessageParser<JGIEGFKJFEH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LNADIGAFOEC.AJBGJDMNCDO.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public int FJGEBJEBPJG
	{
		get
		{
			return BJDMHGMOCKL;
		}
		set
		{
			BJDMHGMOCKL = value;
		}
	}

	[DebuggerNonUserCode]
	public int DNKINNAGKKE
	{
		get
		{
			return AADOIBGMNHK;
		}
		set
		{
			AADOIBGMNHK = value;
		}
	}

	[DebuggerNonUserCode]
	public int IDANIJOFACG
	{
		get
		{
			return DHLDDGAAAMH;
		}
		set
		{
			DHLDDGAAAMH = value;
		}
	}

	[DebuggerNonUserCode]
	public int GHFFDBEPJBL
	{
		get
		{
			return PDKLALKIIGN;
		}
		set
		{
			PDKLALKIIGN = value;
		}
	}

	[DebuggerNonUserCode]
	public int LHMKJMAFIEI
	{
		get
		{
			return HPPNCGLKIHH;
		}
		set
		{
			HPPNCGLKIHH = value;
		}
	}

	[DebuggerNonUserCode]
	public int MAFDNNGFDJN
	{
		get
		{
			return LGHPOBNLAJL;
		}
		set
		{
			LGHPOBNLAJL = value;
		}
	}

	[DebuggerNonUserCode]
	public int BBGHKMHLGIJ
	{
		get
		{
			return POPNCHMFCCB;
		}
		set
		{
			POPNCHMFCCB = value;
		}
	}

	[DebuggerNonUserCode]
	public int KMLJGKGILAJ
	{
		get
		{
			return DNOMGJIPOLB;
		}
		set
		{
			DNOMGJIPOLB = value;
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (FJGEBJEBPJG != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FJGEBJEBPJG);
		}
		if (DNKINNAGKKE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DNKINNAGKKE);
		}
		if (IDANIJOFACG != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IDANIJOFACG);
		}
		if (GHFFDBEPJBL != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GHFFDBEPJBL);
		}
		if (LHMKJMAFIEI != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LHMKJMAFIEI);
		}
		if (MAFDNNGFDJN != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MAFDNNGFDJN);
		}
		if (BBGHKMHLGIJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BBGHKMHLGIJ);
		}
		if (KMLJGKGILAJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KMLJGKGILAJ);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public JGIEGFKJFEH Clone()
	{
		return new JGIEGFKJFEH(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FJGEBJEBPJG != 0)
		{
			num ^= FJGEBJEBPJG.GetHashCode();
		}
		if (DNKINNAGKKE != 0)
		{
			num ^= DNKINNAGKKE.GetHashCode();
		}
		if (IDANIJOFACG != 0)
		{
			num ^= IDANIJOFACG.GetHashCode();
		}
		if (GHFFDBEPJBL != 0)
		{
			num ^= GHFFDBEPJBL.GetHashCode();
		}
		if (LHMKJMAFIEI != 0)
		{
			num ^= LHMKJMAFIEI.GetHashCode();
		}
		if (MAFDNNGFDJN != 0)
		{
			num ^= MAFDNNGFDJN.GetHashCode();
		}
		if (BBGHKMHLGIJ != 0)
		{
			num ^= BBGHKMHLGIJ.GetHashCode();
		}
		if (KMLJGKGILAJ != 0)
		{
			num ^= KMLJGKGILAJ.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(JGIEGFKJFEH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FJGEBJEBPJG != FAGMGGJEEDO.FJGEBJEBPJG)
		{
			return false;
		}
		if (DNKINNAGKKE != FAGMGGJEEDO.DNKINNAGKKE)
		{
			return false;
		}
		if (IDANIJOFACG != FAGMGGJEEDO.IDANIJOFACG)
		{
			return false;
		}
		if (GHFFDBEPJBL != FAGMGGJEEDO.GHFFDBEPJBL)
		{
			return false;
		}
		if (LHMKJMAFIEI != FAGMGGJEEDO.LHMKJMAFIEI)
		{
			return false;
		}
		if (MAFDNNGFDJN != FAGMGGJEEDO.MAFDNNGFDJN)
		{
			return false;
		}
		if (BBGHKMHLGIJ != FAGMGGJEEDO.BBGHKMHLGIJ)
		{
			return false;
		}
		if (KMLJGKGILAJ != FAGMGGJEEDO.KMLJGKGILAJ)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public JGIEGFKJFEH()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JGIEGFKJFEH);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JGIEGFKJFEH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FJGEBJEBPJG != 0)
			{
				FJGEBJEBPJG = FAGMGGJEEDO.FJGEBJEBPJG;
			}
			if (FAGMGGJEEDO.DNKINNAGKKE != 0)
			{
				DNKINNAGKKE = FAGMGGJEEDO.DNKINNAGKKE;
			}
			if (FAGMGGJEEDO.IDANIJOFACG != 0)
			{
				IDANIJOFACG = FAGMGGJEEDO.IDANIJOFACG;
			}
			if (FAGMGGJEEDO.GHFFDBEPJBL != 0)
			{
				GHFFDBEPJBL = FAGMGGJEEDO.GHFFDBEPJBL;
			}
			if (FAGMGGJEEDO.LHMKJMAFIEI != 0)
			{
				LHMKJMAFIEI = FAGMGGJEEDO.LHMKJMAFIEI;
			}
			if (FAGMGGJEEDO.MAFDNNGFDJN != 0)
			{
				MAFDNNGFDJN = FAGMGGJEEDO.MAFDNNGFDJN;
			}
			if (FAGMGGJEEDO.BBGHKMHLGIJ != 0)
			{
				BBGHKMHLGIJ = FAGMGGJEEDO.BBGHKMHLGIJ;
			}
			if (FAGMGGJEEDO.KMLJGKGILAJ != 0)
			{
				KMLJGKGILAJ = FAGMGGJEEDO.KMLJGKGILAJ;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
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
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, NJLELAOLJLP);
				break;
			case 8u:
				FJGEBJEBPJG = NJLELAOLJLP.ReadInt32();
				break;
			case 16u:
				DNKINNAGKKE = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				IDANIJOFACG = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				GHFFDBEPJBL = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				LHMKJMAFIEI = NJLELAOLJLP.ReadInt32();
				break;
			case 48u:
				MAFDNNGFDJN = NJLELAOLJLP.ReadInt32();
				break;
			case 56u:
				BBGHKMHLGIJ = NJLELAOLJLP.ReadInt32();
				break;
			case 64u:
				KMLJGKGILAJ = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (FJGEBJEBPJG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(FJGEBJEBPJG);
		}
		if (DNKINNAGKKE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(DNKINNAGKKE);
		}
		if (IDANIJOFACG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(IDANIJOFACG);
		}
		if (GHFFDBEPJBL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(GHFFDBEPJBL);
		}
		if (LHMKJMAFIEI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(LHMKJMAFIEI);
		}
		if (MAFDNNGFDJN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(MAFDNNGFDJN);
		}
		if (BBGHKMHLGIJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt32(BBGHKMHLGIJ);
		}
		if (KMLJGKGILAJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteInt32(KMLJGKGILAJ);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	public JGIEGFKJFEH(JGIEGFKJFEH FAGMGGJEEDO)
		: this()
	{
		BJDMHGMOCKL = FAGMGGJEEDO.BJDMHGMOCKL;
		AADOIBGMNHK = FAGMGGJEEDO.AADOIBGMNHK;
		DHLDDGAAAMH = FAGMGGJEEDO.DHLDDGAAAMH;
		PDKLALKIIGN = FAGMGGJEEDO.PDKLALKIIGN;
		HPPNCGLKIHH = FAGMGGJEEDO.HPPNCGLKIHH;
		LGHPOBNLAJL = FAGMGGJEEDO.LGHPOBNLAJL;
		POPNCHMFCCB = FAGMGGJEEDO.POPNCHMFCCB;
		DNOMGJIPOLB = FAGMGGJEEDO.DNOMGJIPOLB;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
