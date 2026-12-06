using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class CGNKNKPPJLK : IMessage<CGNKNKPPJLK>, IMessage, IEquatable<CGNKNKPPJLK>, IDeepCloneable<CGNKNKPPJLK>, IBufferMessage
{
	private static readonly MessageParser<CGNKNKPPJLK> MMNJJHHIGGP = new MessageParser<CGNKNKPPJLK>(() => new CGNKNKPPJLK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CMCOJDBLCFM = 1;

	private uint BJGHICKJBHE;

	public const int OKMLHDAHKMB = 2;

	private static readonly MapField<uint, OOOEMMGBDKL>.Codec JEHNMJICHEL = new MapField<uint, OOOEMMGBDKL>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, OOOEMMGBDKL.IDHIIDONIOL), 18u);

	private readonly MapField<uint, OOOEMMGBDKL> NGCHFKAFNBN = new MapField<uint, OOOEMMGBDKL>();

	public const int IIDBLDBMEEM = 3;

	private uint LHIDBIMHKKG;

	public const int LEPEBGPPIHA = 4;

	private uint PHGIBNINHOG;

	public const int DGKFGMBHAKN = 5;

	private uint NMODLCLKJMJ;

	public const int KFOLIOAKJFC = 6;

	private uint LPJMOOIKLKP;

	public const int GHKIKKJKEIA = 7;

	private uint JBIMALGGEKI;

	public const int JKCKLIDHLNA = 8;

	private bool IFOFMHHCMHL;

	public const int MCOCBHHMPPD = 9;

	private bool DKDKHPAHDJB;

	public const int FABKLIHICCH = 10;

	private bool GAFCMMHOHDM;

	public const int CFKEPKEBOKD = 11;

	private bool LGFKLGJENOP;

	public const int CMNFFCONFBL = 12;

	private bool FJCGGNNJODL;

	public const int ACHEFDMANPM = 13;

	private bool LIBACKAOAKL;

	public const int LDKKINPCAGG = 14;

	private uint MOMHBHBIPIF;

	public const int AJFMFLGMPOK = 15;

	private long HMIJGLBCEEE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<CGNKNKPPJLK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(42);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NHDMAFCHFIK
	{
		get
		{
			return BJGHICKJBHE;
		}
		set
		{
			BJGHICKJBHE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, OOOEMMGBDKL> CDLGLPAMBLK => NGCHFKAFNBN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OJFHKMNPENK
	{
		get
		{
			return LHIDBIMHKKG;
		}
		set
		{
			LHIDBIMHKKG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JPHBINHCMEL
	{
		get
		{
			return PHGIBNINHOG;
		}
		set
		{
			PHGIBNINHOG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LPCLHAAFECG
	{
		get
		{
			return NMODLCLKJMJ;
		}
		set
		{
			NMODLCLKJMJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint IIBEIBFGFAK
	{
		get
		{
			return LPJMOOIKLKP;
		}
		set
		{
			LPJMOOIKLKP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint EPHCFNCBDAP
	{
		get
		{
			return JBIMALGGEKI;
		}
		set
		{
			JBIMALGGEKI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool FCEOCNMMKBL
	{
		get
		{
			return IFOFMHHCMHL;
		}
		set
		{
			IFOFMHHCMHL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool OBDOCBKADEG
	{
		get
		{
			return DKDKHPAHDJB;
		}
		set
		{
			DKDKHPAHDJB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool CAFHFBANANK
	{
		get
		{
			return GAFCMMHOHDM;
		}
		set
		{
			GAFCMMHOHDM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool BLOOEHGIGEJ
	{
		get
		{
			return LGFKLGJENOP;
		}
		set
		{
			LGFKLGJENOP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool LANHHBKPINE
	{
		get
		{
			return FJCGGNNJODL;
		}
		set
		{
			FJCGGNNJODL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool CPLPNPAEHEM
	{
		get
		{
			return LIBACKAOAKL;
		}
		set
		{
			LIBACKAOAKL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint DBBDIEGFMAK
	{
		get
		{
			return MOMHBHBIPIF;
		}
		set
		{
			MOMHBHBIPIF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long FKJAAIKKCJH
	{
		get
		{
			return HMIJGLBCEEE;
		}
		set
		{
			HMIJGLBCEEE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (NHDMAFCHFIK != 0)
		{
			num ^= NHDMAFCHFIK.GetHashCode();
		}
		num ^= CDLGLPAMBLK.GetHashCode();
		if (OJFHKMNPENK != 0)
		{
			num ^= OJFHKMNPENK.GetHashCode();
		}
		if (JPHBINHCMEL != 0)
		{
			num ^= JPHBINHCMEL.GetHashCode();
		}
		if (LPCLHAAFECG != 0)
		{
			num ^= LPCLHAAFECG.GetHashCode();
		}
		if (IIBEIBFGFAK != 0)
		{
			num ^= IIBEIBFGFAK.GetHashCode();
		}
		if (EPHCFNCBDAP != 0)
		{
			num ^= EPHCFNCBDAP.GetHashCode();
		}
		if (FCEOCNMMKBL)
		{
			num ^= FCEOCNMMKBL.GetHashCode();
		}
		if (OBDOCBKADEG)
		{
			num ^= OBDOCBKADEG.GetHashCode();
		}
		if (CAFHFBANANK)
		{
			num ^= CAFHFBANANK.GetHashCode();
		}
		if (BLOOEHGIGEJ)
		{
			num ^= BLOOEHGIGEJ.GetHashCode();
		}
		if (LANHHBKPINE)
		{
			num ^= LANHHBKPINE.GetHashCode();
		}
		if (CPLPNPAEHEM)
		{
			num ^= CPLPNPAEHEM.GetHashCode();
		}
		if (DBBDIEGFMAK != 0)
		{
			num ^= DBBDIEGFMAK.GetHashCode();
		}
		if (FKJAAIKKCJH != 0L)
		{
			num ^= FKJAAIKKCJH.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (NHDMAFCHFIK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NHDMAFCHFIK);
		}
		num += NGCHFKAFNBN.CalculateSize(JEHNMJICHEL);
		if (OJFHKMNPENK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OJFHKMNPENK);
		}
		if (JPHBINHCMEL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JPHBINHCMEL);
		}
		if (LPCLHAAFECG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LPCLHAAFECG);
		}
		if (IIBEIBFGFAK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IIBEIBFGFAK);
		}
		if (EPHCFNCBDAP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EPHCFNCBDAP);
		}
		if (FCEOCNMMKBL)
		{
			num += 2;
		}
		if (OBDOCBKADEG)
		{
			num += 2;
		}
		if (CAFHFBANANK)
		{
			num += 2;
		}
		if (BLOOEHGIGEJ)
		{
			num += 2;
		}
		if (LANHHBKPINE)
		{
			num += 2;
		}
		if (CPLPNPAEHEM)
		{
			num += 2;
		}
		if (DBBDIEGFMAK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DBBDIEGFMAK);
		}
		if (FKJAAIKKCJH != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(FKJAAIKKCJH);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CGNKNKPPJLK);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 8u:
				NHDMAFCHFIK = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				NGCHFKAFNBN.AddEntriesFrom(ref NJLELAOLJLP, JEHNMJICHEL);
				break;
			case 24u:
				OJFHKMNPENK = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				JPHBINHCMEL = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				LPCLHAAFECG = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				IIBEIBFGFAK = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				EPHCFNCBDAP = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				FCEOCNMMKBL = NJLELAOLJLP.ReadBool();
				break;
			case 72u:
				OBDOCBKADEG = NJLELAOLJLP.ReadBool();
				break;
			case 80u:
				CAFHFBANANK = NJLELAOLJLP.ReadBool();
				break;
			case 88u:
				BLOOEHGIGEJ = NJLELAOLJLP.ReadBool();
				break;
			case 96u:
				LANHHBKPINE = NJLELAOLJLP.ReadBool();
				break;
			case 104u:
				CPLPNPAEHEM = NJLELAOLJLP.ReadBool();
				break;
			case 112u:
				DBBDIEGFMAK = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
				FKJAAIKKCJH = NJLELAOLJLP.ReadInt64();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CGNKNKPPJLK Clone()
	{
		return new CGNKNKPPJLK(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NHDMAFCHFIK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NHDMAFCHFIK);
		}
		NGCHFKAFNBN.WriteTo(ref PIDKCNDGKEF, JEHNMJICHEL);
		if (OJFHKMNPENK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OJFHKMNPENK);
		}
		if (JPHBINHCMEL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(JPHBINHCMEL);
		}
		if (LPCLHAAFECG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(LPCLHAAFECG);
		}
		if (IIBEIBFGFAK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(IIBEIBFGFAK);
		}
		if (EPHCFNCBDAP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(EPHCFNCBDAP);
		}
		if (FCEOCNMMKBL)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteBool(FCEOCNMMKBL);
		}
		if (OBDOCBKADEG)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteBool(OBDOCBKADEG);
		}
		if (CAFHFBANANK)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteBool(CAFHFBANANK);
		}
		if (BLOOEHGIGEJ)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteBool(BLOOEHGIGEJ);
		}
		if (LANHHBKPINE)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteBool(LANHHBKPINE);
		}
		if (CPLPNPAEHEM)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteBool(CPLPNPAEHEM);
		}
		if (DBBDIEGFMAK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(DBBDIEGFMAK);
		}
		if (FKJAAIKKCJH != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteInt64(FKJAAIKKCJH);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CGNKNKPPJLK(CGNKNKPPJLK FAGMGGJEEDO)
		: this()
	{
		BJGHICKJBHE = FAGMGGJEEDO.BJGHICKJBHE;
		NGCHFKAFNBN = FAGMGGJEEDO.NGCHFKAFNBN.Clone();
		LHIDBIMHKKG = FAGMGGJEEDO.LHIDBIMHKKG;
		PHGIBNINHOG = FAGMGGJEEDO.PHGIBNINHOG;
		NMODLCLKJMJ = FAGMGGJEEDO.NMODLCLKJMJ;
		LPJMOOIKLKP = FAGMGGJEEDO.LPJMOOIKLKP;
		JBIMALGGEKI = FAGMGGJEEDO.JBIMALGGEKI;
		IFOFMHHCMHL = FAGMGGJEEDO.IFOFMHHCMHL;
		DKDKHPAHDJB = FAGMGGJEEDO.DKDKHPAHDJB;
		GAFCMMHOHDM = FAGMGGJEEDO.GAFCMMHOHDM;
		LGFKLGJENOP = FAGMGGJEEDO.LGFKLGJENOP;
		FJCGGNNJODL = FAGMGGJEEDO.FJCGGNNJODL;
		LIBACKAOAKL = FAGMGGJEEDO.LIBACKAOAKL;
		MOMHBHBIPIF = FAGMGGJEEDO.MOMHBHBIPIF;
		HMIJGLBCEEE = FAGMGGJEEDO.HMIJGLBCEEE;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(CGNKNKPPJLK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NHDMAFCHFIK != FAGMGGJEEDO.NHDMAFCHFIK)
		{
			return false;
		}
		if (!CDLGLPAMBLK.Equals(FAGMGGJEEDO.CDLGLPAMBLK))
		{
			return false;
		}
		if (OJFHKMNPENK != FAGMGGJEEDO.OJFHKMNPENK)
		{
			return false;
		}
		if (JPHBINHCMEL != FAGMGGJEEDO.JPHBINHCMEL)
		{
			return false;
		}
		if (LPCLHAAFECG != FAGMGGJEEDO.LPCLHAAFECG)
		{
			return false;
		}
		if (IIBEIBFGFAK != FAGMGGJEEDO.IIBEIBFGFAK)
		{
			return false;
		}
		if (EPHCFNCBDAP != FAGMGGJEEDO.EPHCFNCBDAP)
		{
			return false;
		}
		if (FCEOCNMMKBL != FAGMGGJEEDO.FCEOCNMMKBL)
		{
			return false;
		}
		if (OBDOCBKADEG != FAGMGGJEEDO.OBDOCBKADEG)
		{
			return false;
		}
		if (CAFHFBANANK != FAGMGGJEEDO.CAFHFBANANK)
		{
			return false;
		}
		if (BLOOEHGIGEJ != FAGMGGJEEDO.BLOOEHGIGEJ)
		{
			return false;
		}
		if (LANHHBKPINE != FAGMGGJEEDO.LANHHBKPINE)
		{
			return false;
		}
		if (CPLPNPAEHEM != FAGMGGJEEDO.CPLPNPAEHEM)
		{
			return false;
		}
		if (DBBDIEGFMAK != FAGMGGJEEDO.DBBDIEGFMAK)
		{
			return false;
		}
		if (FKJAAIKKCJH != FAGMGGJEEDO.FKJAAIKKCJH)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CGNKNKPPJLK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NHDMAFCHFIK != 0)
			{
				NHDMAFCHFIK = FAGMGGJEEDO.NHDMAFCHFIK;
			}
			NGCHFKAFNBN.Add(FAGMGGJEEDO.NGCHFKAFNBN);
			if (FAGMGGJEEDO.OJFHKMNPENK != 0)
			{
				OJFHKMNPENK = FAGMGGJEEDO.OJFHKMNPENK;
			}
			if (FAGMGGJEEDO.JPHBINHCMEL != 0)
			{
				JPHBINHCMEL = FAGMGGJEEDO.JPHBINHCMEL;
			}
			if (FAGMGGJEEDO.LPCLHAAFECG != 0)
			{
				LPCLHAAFECG = FAGMGGJEEDO.LPCLHAAFECG;
			}
			if (FAGMGGJEEDO.IIBEIBFGFAK != 0)
			{
				IIBEIBFGFAK = FAGMGGJEEDO.IIBEIBFGFAK;
			}
			if (FAGMGGJEEDO.EPHCFNCBDAP != 0)
			{
				EPHCFNCBDAP = FAGMGGJEEDO.EPHCFNCBDAP;
			}
			if (FAGMGGJEEDO.FCEOCNMMKBL)
			{
				FCEOCNMMKBL = FAGMGGJEEDO.FCEOCNMMKBL;
			}
			if (FAGMGGJEEDO.OBDOCBKADEG)
			{
				OBDOCBKADEG = FAGMGGJEEDO.OBDOCBKADEG;
			}
			if (FAGMGGJEEDO.CAFHFBANANK)
			{
				CAFHFBANANK = FAGMGGJEEDO.CAFHFBANANK;
			}
			if (FAGMGGJEEDO.BLOOEHGIGEJ)
			{
				BLOOEHGIGEJ = FAGMGGJEEDO.BLOOEHGIGEJ;
			}
			if (FAGMGGJEEDO.LANHHBKPINE)
			{
				LANHHBKPINE = FAGMGGJEEDO.LANHHBKPINE;
			}
			if (FAGMGGJEEDO.CPLPNPAEHEM)
			{
				CPLPNPAEHEM = FAGMGGJEEDO.CPLPNPAEHEM;
			}
			if (FAGMGGJEEDO.DBBDIEGFMAK != 0)
			{
				DBBDIEGFMAK = FAGMGGJEEDO.DBBDIEGFMAK;
			}
			if (FAGMGGJEEDO.FKJAAIKKCJH != 0L)
			{
				FKJAAIKKCJH = FAGMGGJEEDO.FKJAAIKKCJH;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CGNKNKPPJLK()
	{
	}
}
