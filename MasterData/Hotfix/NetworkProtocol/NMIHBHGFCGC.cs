using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NMIHBHGFCGC : IMessage<NMIHBHGFCGC>, IMessage, IEquatable<NMIHBHGFCGC>, IDeepCloneable<NMIHBHGFCGC>, IBufferMessage
{
	private static readonly MessageParser<NMIHBHGFCGC> MMNJJHHIGGP = new MessageParser<NMIHBHGFCGC>(() => new NMIHBHGFCGC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KNPLGCJIAMO = 1;

	private ulong FNBDIEJNGMI;

	public const int IMALIOOMKEF = 2;

	private ulong KCGDCDJOBKN;

	public const int CJKNAADOOHC = 3;

	private uint MEOKILPIJBK;

	public const int CABJHLJMMJA = 4;

	private uint ENKBDFOKNMJ;

	public const int LKOGKOHIKOL = 5;

	private static readonly MapField<uint, uint>.Codec BJGOJHJDEDJ = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 42u);

	private readonly MapField<uint, uint> AAMBJCCDHAK = new MapField<uint, uint>();

	public const int BBNEFFIGHID = 6;

	private uint BEHLCBFKKAP;

	public const int ACJOIOJCNFI = 7;

	private static readonly MapField<uint, uint>.Codec OKIJNAADGFM = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 58u);

	private readonly MapField<uint, uint> OHHNPFCDMGA = new MapField<uint, uint>();

	public const int CCBKEFBALOF = 8;

	private long JNIANJLPCKF;

	public const int JBAFHFALGOP = 9;

	private long IPCIBHEPJKH;

	public const int DOOBCMMNEGD = 10;

	private ulong GECJFGCMPJG;

	public const int HIPMDJDJMNM = 11;

	private uint INGCOLLJHHF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<NMIHBHGFCGC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovDbReflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong IDCDOBMGOKG
	{
		get
		{
			return FNBDIEJNGMI;
		}
		set
		{
			FNBDIEJNGMI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong JHOFKPPGHHH
	{
		get
		{
			return KCGDCDJOBKN;
		}
		set
		{
			KCGDCDJOBKN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint ACIBPBNJPFD
	{
		get
		{
			return MEOKILPIJBK;
		}
		set
		{
			MEOKILPIJBK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OEPIAEBJOEN
	{
		get
		{
			return ENKBDFOKNMJ;
		}
		set
		{
			ENKBDFOKNMJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> AHAJGMLIJFK => AAMBJCCDHAK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FLJIBJPOFDB
	{
		get
		{
			return BEHLCBFKKAP;
		}
		set
		{
			BEHLCBFKKAP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> JINKPHMFNAN => OHHNPFCDMGA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long PGNJEOLCBHA
	{
		get
		{
			return JNIANJLPCKF;
		}
		set
		{
			JNIANJLPCKF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long POHHFNEAKGE
	{
		get
		{
			return IPCIBHEPJKH;
		}
		set
		{
			IPCIBHEPJKH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong IAOOMKHPKAL
	{
		get
		{
			return GECJFGCMPJG;
		}
		set
		{
			GECJFGCMPJG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HKFFFNJGKPE
	{
		get
		{
			return INGCOLLJHHF;
		}
		set
		{
			INGCOLLJHHF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NMIHBHGFCGC()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NMIHBHGFCGC);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NMIHBHGFCGC Clone()
	{
		return new NMIHBHGFCGC(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IDCDOBMGOKG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(IDCDOBMGOKG);
		}
		if (JHOFKPPGHHH != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt64(JHOFKPPGHHH);
		}
		if (ACIBPBNJPFD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(ACIBPBNJPFD);
		}
		if (OEPIAEBJOEN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(OEPIAEBJOEN);
		}
		AAMBJCCDHAK.WriteTo(ref PIDKCNDGKEF, BJGOJHJDEDJ);
		if (FLJIBJPOFDB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(FLJIBJPOFDB);
		}
		OHHNPFCDMGA.WriteTo(ref PIDKCNDGKEF, OKIJNAADGFM);
		if (PGNJEOLCBHA != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteInt64(PGNJEOLCBHA);
		}
		if (POHHFNEAKGE != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteInt64(POHHFNEAKGE);
		}
		if (IAOOMKHPKAL != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt64(IAOOMKHPKAL);
		}
		if (HKFFFNJGKPE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(HKFFFNJGKPE);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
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
				IDCDOBMGOKG = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				JHOFKPPGHHH = NJLELAOLJLP.ReadUInt64();
				break;
			case 24u:
				ACIBPBNJPFD = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				OEPIAEBJOEN = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				AAMBJCCDHAK.AddEntriesFrom(ref NJLELAOLJLP, BJGOJHJDEDJ);
				break;
			case 48u:
				FLJIBJPOFDB = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				OHHNPFCDMGA.AddEntriesFrom(ref NJLELAOLJLP, OKIJNAADGFM);
				break;
			case 64u:
				PGNJEOLCBHA = NJLELAOLJLP.ReadInt64();
				break;
			case 72u:
				POHHFNEAKGE = NJLELAOLJLP.ReadInt64();
				break;
			case 80u:
				IAOOMKHPKAL = NJLELAOLJLP.ReadUInt64();
				break;
			case 88u:
				HKFFFNJGKPE = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NMIHBHGFCGC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IDCDOBMGOKG != FAGMGGJEEDO.IDCDOBMGOKG)
		{
			return false;
		}
		if (JHOFKPPGHHH != FAGMGGJEEDO.JHOFKPPGHHH)
		{
			return false;
		}
		if (ACIBPBNJPFD != FAGMGGJEEDO.ACIBPBNJPFD)
		{
			return false;
		}
		if (OEPIAEBJOEN != FAGMGGJEEDO.OEPIAEBJOEN)
		{
			return false;
		}
		if (!AHAJGMLIJFK.Equals(FAGMGGJEEDO.AHAJGMLIJFK))
		{
			return false;
		}
		if (FLJIBJPOFDB != FAGMGGJEEDO.FLJIBJPOFDB)
		{
			return false;
		}
		if (!JINKPHMFNAN.Equals(FAGMGGJEEDO.JINKPHMFNAN))
		{
			return false;
		}
		if (PGNJEOLCBHA != FAGMGGJEEDO.PGNJEOLCBHA)
		{
			return false;
		}
		if (POHHFNEAKGE != FAGMGGJEEDO.POHHFNEAKGE)
		{
			return false;
		}
		if (IAOOMKHPKAL != FAGMGGJEEDO.IAOOMKHPKAL)
		{
			return false;
		}
		if (HKFFFNJGKPE != FAGMGGJEEDO.HKFFFNJGKPE)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (IDCDOBMGOKG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(IDCDOBMGOKG);
		}
		if (JHOFKPPGHHH != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(JHOFKPPGHHH);
		}
		if (ACIBPBNJPFD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ACIBPBNJPFD);
		}
		if (OEPIAEBJOEN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OEPIAEBJOEN);
		}
		num += AAMBJCCDHAK.CalculateSize(BJGOJHJDEDJ);
		if (FLJIBJPOFDB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FLJIBJPOFDB);
		}
		num += OHHNPFCDMGA.CalculateSize(OKIJNAADGFM);
		if (PGNJEOLCBHA != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(PGNJEOLCBHA);
		}
		if (POHHFNEAKGE != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(POHHFNEAKGE);
		}
		if (IAOOMKHPKAL != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(IAOOMKHPKAL);
		}
		if (HKFFFNJGKPE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HKFFFNJGKPE);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NMIHBHGFCGC(NMIHBHGFCGC FAGMGGJEEDO)
		: this()
	{
		FNBDIEJNGMI = FAGMGGJEEDO.FNBDIEJNGMI;
		KCGDCDJOBKN = FAGMGGJEEDO.KCGDCDJOBKN;
		MEOKILPIJBK = FAGMGGJEEDO.MEOKILPIJBK;
		ENKBDFOKNMJ = FAGMGGJEEDO.ENKBDFOKNMJ;
		AAMBJCCDHAK = FAGMGGJEEDO.AAMBJCCDHAK.Clone();
		BEHLCBFKKAP = FAGMGGJEEDO.BEHLCBFKKAP;
		OHHNPFCDMGA = FAGMGGJEEDO.OHHNPFCDMGA.Clone();
		JNIANJLPCKF = FAGMGGJEEDO.JNIANJLPCKF;
		IPCIBHEPJKH = FAGMGGJEEDO.IPCIBHEPJKH;
		GECJFGCMPJG = FAGMGGJEEDO.GECJFGCMPJG;
		INGCOLLJHHF = FAGMGGJEEDO.INGCOLLJHHF;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (IDCDOBMGOKG != 0L)
		{
			num ^= IDCDOBMGOKG.GetHashCode();
		}
		if (JHOFKPPGHHH != 0L)
		{
			num ^= JHOFKPPGHHH.GetHashCode();
		}
		if (ACIBPBNJPFD != 0)
		{
			num ^= ACIBPBNJPFD.GetHashCode();
		}
		if (OEPIAEBJOEN != 0)
		{
			num ^= OEPIAEBJOEN.GetHashCode();
		}
		num ^= AHAJGMLIJFK.GetHashCode();
		if (FLJIBJPOFDB != 0)
		{
			num ^= FLJIBJPOFDB.GetHashCode();
		}
		num ^= JINKPHMFNAN.GetHashCode();
		if (PGNJEOLCBHA != 0L)
		{
			num ^= PGNJEOLCBHA.GetHashCode();
		}
		if (POHHFNEAKGE != 0L)
		{
			num ^= POHHFNEAKGE.GetHashCode();
		}
		if (IAOOMKHPKAL != 0L)
		{
			num ^= IAOOMKHPKAL.GetHashCode();
		}
		if (HKFFFNJGKPE != 0)
		{
			num ^= HKFFFNJGKPE.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(NMIHBHGFCGC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.IDCDOBMGOKG != 0L)
			{
				IDCDOBMGOKG = FAGMGGJEEDO.IDCDOBMGOKG;
			}
			if (FAGMGGJEEDO.JHOFKPPGHHH != 0L)
			{
				JHOFKPPGHHH = FAGMGGJEEDO.JHOFKPPGHHH;
			}
			if (FAGMGGJEEDO.ACIBPBNJPFD != 0)
			{
				ACIBPBNJPFD = FAGMGGJEEDO.ACIBPBNJPFD;
			}
			if (FAGMGGJEEDO.OEPIAEBJOEN != 0)
			{
				OEPIAEBJOEN = FAGMGGJEEDO.OEPIAEBJOEN;
			}
			AAMBJCCDHAK.Add(FAGMGGJEEDO.AAMBJCCDHAK);
			if (FAGMGGJEEDO.FLJIBJPOFDB != 0)
			{
				FLJIBJPOFDB = FAGMGGJEEDO.FLJIBJPOFDB;
			}
			OHHNPFCDMGA.Add(FAGMGGJEEDO.OHHNPFCDMGA);
			if (FAGMGGJEEDO.PGNJEOLCBHA != 0L)
			{
				PGNJEOLCBHA = FAGMGGJEEDO.PGNJEOLCBHA;
			}
			if (FAGMGGJEEDO.POHHFNEAKGE != 0L)
			{
				POHHFNEAKGE = FAGMGGJEEDO.POHHFNEAKGE;
			}
			if (FAGMGGJEEDO.IAOOMKHPKAL != 0L)
			{
				IAOOMKHPKAL = FAGMGGJEEDO.IAOOMKHPKAL;
			}
			if (FAGMGGJEEDO.HKFFFNJGKPE != 0)
			{
				HKFFFNJGKPE = FAGMGGJEEDO.HKFFFNJGKPE;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
