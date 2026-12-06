using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class BHACLEHJEHO : IMessage<BHACLEHJEHO>, IMessage, IEquatable<BHACLEHJEHO>, IDeepCloneable<BHACLEHJEHO>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<BHACLEHJEHO> MMNJJHHIGGP = new MessageParser<BHACLEHJEHO>(() => new BHACLEHJEHO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PGDICCPJIMO = 5;

	private uint LEEGEFDPOFE;

	public const int GMIJBHMMJPH = 2;

	private uint JCBGFDPAJJD;

	public const int KDNDIOKOEIB = 3;

	private static readonly MapField<uint, uint>.Codec LEGBHHEPBIF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 26u);

	private readonly MapField<uint, uint> CCBJIGCMCBH = new MapField<uint, uint>();

	public const int DCONOAJDELN = 4;

	private uint OJKLNHALNED;

	public const int ECGKNHJDMGA = 6;

	private static readonly MapField<uint, GJCMJDEOPKH>.Codec BMCIDDMOECL = new MapField<uint, GJCMJDEOPKH>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, GJCMJDEOPKH.IDHIIDONIOL), 50u);

	private readonly MapField<uint, GJCMJDEOPKH> EHFOFGIIHEN = new MapField<uint, GJCMJDEOPKH>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<BHACLEHJEHO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(3);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KPHCPDGPJBC
	{
		get
		{
			return LEEGEFDPOFE;
		}
		set
		{
			LEEGEFDPOFE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DLNMMODBIIJ
	{
		get
		{
			return JCBGFDPAJJD;
		}
		set
		{
			JCBGFDPAJJD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> NLDIEBOKMDP => CCBJIGCMCBH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint LPKFCMPEIPO
	{
		get
		{
			return OJKLNHALNED;
		}
		set
		{
			OJKLNHALNED = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, GJCMJDEOPKH> BKJGILFNHBN => EHFOFGIIHEN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BHACLEHJEHO(BHACLEHJEHO FAGMGGJEEDO)
		: this()
	{
		LEEGEFDPOFE = FAGMGGJEEDO.LEEGEFDPOFE;
		JCBGFDPAJJD = FAGMGGJEEDO.JCBGFDPAJJD;
		CCBJIGCMCBH = FAGMGGJEEDO.CCBJIGCMCBH.Clone();
		OJKLNHALNED = FAGMGGJEEDO.OJKLNHALNED;
		EHFOFGIIHEN = FAGMGGJEEDO.EHFOFGIIHEN.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (KPHCPDGPJBC != 0)
		{
			num ^= KPHCPDGPJBC.GetHashCode();
		}
		if (DLNMMODBIIJ != 0)
		{
			num ^= DLNMMODBIIJ.GetHashCode();
		}
		num ^= NLDIEBOKMDP.GetHashCode();
		if (LPKFCMPEIPO != 0)
		{
			num ^= LPKFCMPEIPO.GetHashCode();
		}
		num ^= BKJGILFNHBN.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BHACLEHJEHO()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BHACLEHJEHO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KPHCPDGPJBC != FAGMGGJEEDO.KPHCPDGPJBC)
		{
			return false;
		}
		if (DLNMMODBIIJ != FAGMGGJEEDO.DLNMMODBIIJ)
		{
			return false;
		}
		if (!NLDIEBOKMDP.Equals(FAGMGGJEEDO.NLDIEBOKMDP))
		{
			return false;
		}
		if (LPKFCMPEIPO != FAGMGGJEEDO.LPKFCMPEIPO)
		{
			return false;
		}
		if (!BKJGILFNHBN.Equals(FAGMGGJEEDO.BKJGILFNHBN))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BHACLEHJEHO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.KPHCPDGPJBC != 0)
			{
				KPHCPDGPJBC = FAGMGGJEEDO.KPHCPDGPJBC;
			}
			if (FAGMGGJEEDO.DLNMMODBIIJ != 0)
			{
				DLNMMODBIIJ = FAGMGGJEEDO.DLNMMODBIIJ;
			}
			CCBJIGCMCBH.Add(FAGMGGJEEDO.CCBJIGCMCBH);
			if (FAGMGGJEEDO.LPKFCMPEIPO != 0)
			{
				LPKFCMPEIPO = FAGMGGJEEDO.LPKFCMPEIPO;
			}
			EHFOFGIIHEN.Add(FAGMGGJEEDO.EHFOFGIIHEN);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 12503u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (KPHCPDGPJBC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KPHCPDGPJBC);
		}
		if (DLNMMODBIIJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DLNMMODBIIJ);
		}
		num += CCBJIGCMCBH.CalculateSize(LEGBHHEPBIF);
		if (LPKFCMPEIPO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LPKFCMPEIPO);
		}
		num += EHFOFGIIHEN.CalculateSize(BMCIDDMOECL);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BHACLEHJEHO);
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
			case 16u:
				DLNMMODBIIJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				CCBJIGCMCBH.AddEntriesFrom(ref NJLELAOLJLP, LEGBHHEPBIF);
				break;
			case 32u:
				LPKFCMPEIPO = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				KPHCPDGPJBC = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				EHFOFGIIHEN.AddEntriesFrom(ref NJLELAOLJLP, BMCIDDMOECL);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (DLNMMODBIIJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(DLNMMODBIIJ);
		}
		CCBJIGCMCBH.WriteTo(ref PIDKCNDGKEF, LEGBHHEPBIF);
		if (LPKFCMPEIPO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(LPKFCMPEIPO);
		}
		if (KPHCPDGPJBC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(KPHCPDGPJBC);
		}
		EHFOFGIIHEN.WriteTo(ref PIDKCNDGKEF, BMCIDDMOECL);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BHACLEHJEHO Clone()
	{
		return new BHACLEHJEHO(this);
	}
}
