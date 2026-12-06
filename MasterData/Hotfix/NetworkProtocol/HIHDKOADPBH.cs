using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HIHDKOADPBH : IMessage<HIHDKOADPBH>, IMessage, IEquatable<HIHDKOADPBH>, IDeepCloneable<HIHDKOADPBH>, IBufferMessage
{
	private static readonly MessageParser<HIHDKOADPBH> MMNJJHHIGGP = new MessageParser<HIHDKOADPBH>(() => new HIHDKOADPBH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CJKNAADOOHC = 1;

	private uint MEOKILPIJBK;

	public const int LKOGKOHIKOL = 2;

	private static readonly MapField<uint, uint>.Codec BJGOJHJDEDJ = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 18u);

	private readonly MapField<uint, uint> AAMBJCCDHAK = new MapField<uint, uint>();

	public const int HPGEMLICBKA = 3;

	private ulong PHFOHHDLABG;

	public const int BBNEFFIGHID = 4;

	private uint BEHLCBFKKAP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HIHDKOADPBH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public MapField<uint, uint> AHAJGMLIJFK => AAMBJCCDHAK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong IAPGEFJKMMO
	{
		get
		{
			return PHFOHHDLABG;
		}
		set
		{
			PHFOHHDLABG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HIHDKOADPBH);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (ACIBPBNJPFD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(ACIBPBNJPFD);
		}
		AAMBJCCDHAK.WriteTo(ref PIDKCNDGKEF, BJGOJHJDEDJ);
		if (IAPGEFJKMMO != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt64(IAPGEFJKMMO);
		}
		if (FLJIBJPOFDB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(FLJIBJPOFDB);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HIHDKOADPBH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (ACIBPBNJPFD != FAGMGGJEEDO.ACIBPBNJPFD)
		{
			return false;
		}
		if (!AHAJGMLIJFK.Equals(FAGMGGJEEDO.AHAJGMLIJFK))
		{
			return false;
		}
		if (IAPGEFJKMMO != FAGMGGJEEDO.IAPGEFJKMMO)
		{
			return false;
		}
		if (FLJIBJPOFDB != FAGMGGJEEDO.FLJIBJPOFDB)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HIHDKOADPBH(HIHDKOADPBH FAGMGGJEEDO)
		: this()
	{
		MEOKILPIJBK = FAGMGGJEEDO.MEOKILPIJBK;
		AAMBJCCDHAK = FAGMGGJEEDO.AAMBJCCDHAK.Clone();
		PHFOHHDLABG = FAGMGGJEEDO.PHFOHHDLABG;
		BEHLCBFKKAP = FAGMGGJEEDO.BEHLCBFKKAP;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HIHDKOADPBH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.ACIBPBNJPFD != 0)
			{
				ACIBPBNJPFD = FAGMGGJEEDO.ACIBPBNJPFD;
			}
			AAMBJCCDHAK.Add(FAGMGGJEEDO.AAMBJCCDHAK);
			if (FAGMGGJEEDO.IAPGEFJKMMO != 0L)
			{
				IAPGEFJKMMO = FAGMGGJEEDO.IAPGEFJKMMO;
			}
			if (FAGMGGJEEDO.FLJIBJPOFDB != 0)
			{
				FLJIBJPOFDB = FAGMGGJEEDO.FLJIBJPOFDB;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HIHDKOADPBH()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (ACIBPBNJPFD != 0)
		{
			num ^= ACIBPBNJPFD.GetHashCode();
		}
		num ^= AHAJGMLIJFK.GetHashCode();
		if (IAPGEFJKMMO != 0L)
		{
			num ^= IAPGEFJKMMO.GetHashCode();
		}
		if (FLJIBJPOFDB != 0)
		{
			num ^= FLJIBJPOFDB.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HIHDKOADPBH Clone()
	{
		return new HIHDKOADPBH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (ACIBPBNJPFD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ACIBPBNJPFD);
		}
		num += AAMBJCCDHAK.CalculateSize(BJGOJHJDEDJ);
		if (IAPGEFJKMMO != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(IAPGEFJKMMO);
		}
		if (FLJIBJPOFDB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FLJIBJPOFDB);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
				ACIBPBNJPFD = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				AAMBJCCDHAK.AddEntriesFrom(ref NJLELAOLJLP, BJGOJHJDEDJ);
				break;
			case 24u:
				IAPGEFJKMMO = NJLELAOLJLP.ReadUInt64();
				break;
			case 32u:
				FLJIBJPOFDB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
