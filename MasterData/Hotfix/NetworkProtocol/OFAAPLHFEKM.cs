using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class OFAAPLHFEKM : IMessage<OFAAPLHFEKM>, IMessage, IEquatable<OFAAPLHFEKM>, IDeepCloneable<OFAAPLHFEKM>, IBufferMessage
{
	private static readonly MessageParser<OFAAPLHFEKM> MMNJJHHIGGP = new MessageParser<OFAAPLHFEKM>(() => new OFAAPLHFEKM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GMLJPJAJEBM = 1;

	private uint CGJLLHBHKPF;

	public const int MBAMOLEIBEH = 2;

	private static readonly FieldCodec<uint> BJLBCCKIHBG = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> FMANGKDBABF = new RepeatedField<uint>();

	public const int EDAOBKBJOBO = 3;

	private static readonly FieldCodec<uint> OFOJIAOCDDM = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> AJFBBMOGKKF = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OFAAPLHFEKM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => AfkReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OFOMKEHBOKB
	{
		get
		{
			return CGJLLHBHKPF;
		}
		set
		{
			CGJLLHBHKPF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> NAPAONNHNJG => FMANGKDBABF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> PDBNBPEHBMK => AJFBBMOGKKF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OFAAPLHFEKM);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OFOMKEHBOKB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OFOMKEHBOKB);
		}
		FMANGKDBABF.WriteTo(ref PIDKCNDGKEF, BJLBCCKIHBG);
		AJFBBMOGKKF.WriteTo(ref PIDKCNDGKEF, OFOJIAOCDDM);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OFAAPLHFEKM(OFAAPLHFEKM FAGMGGJEEDO)
		: this()
	{
		CGJLLHBHKPF = FAGMGGJEEDO.CGJLLHBHKPF;
		FMANGKDBABF = FAGMGGJEEDO.FMANGKDBABF.Clone();
		AJFBBMOGKKF = FAGMGGJEEDO.AJFBBMOGKKF.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OFOMKEHBOKB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OFOMKEHBOKB);
		}
		num += FMANGKDBABF.CalculateSize(BJLBCCKIHBG);
		num += AJFBBMOGKKF.CalculateSize(OFOJIAOCDDM);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (OFOMKEHBOKB != 0)
		{
			num ^= OFOMKEHBOKB.GetHashCode();
		}
		num ^= FMANGKDBABF.GetHashCode();
		num ^= AJFBBMOGKKF.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OFAAPLHFEKM()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OFAAPLHFEKM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OFOMKEHBOKB != 0)
			{
				OFOMKEHBOKB = FAGMGGJEEDO.OFOMKEHBOKB;
			}
			FMANGKDBABF.Add(FAGMGGJEEDO.FMANGKDBABF);
			AJFBBMOGKKF.Add(FAGMGGJEEDO.AJFBBMOGKKF);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(OFAAPLHFEKM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OFOMKEHBOKB != FAGMGGJEEDO.OFOMKEHBOKB)
		{
			return false;
		}
		if (!FMANGKDBABF.Equals(FAGMGGJEEDO.FMANGKDBABF))
		{
			return false;
		}
		if (!AJFBBMOGKKF.Equals(FAGMGGJEEDO.AJFBBMOGKKF))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
				OFOMKEHBOKB = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				FMANGKDBABF.AddEntriesFrom(ref NJLELAOLJLP, BJLBCCKIHBG);
				break;
			case 24u:
			case 26u:
				AJFBBMOGKKF.AddEntriesFrom(ref NJLELAOLJLP, OFOJIAOCDDM);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OFAAPLHFEKM Clone()
	{
		return new OFAAPLHFEKM(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
