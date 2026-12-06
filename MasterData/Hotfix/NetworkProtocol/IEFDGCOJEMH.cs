using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class IEFDGCOJEMH : IMessage<IEFDGCOJEMH>, IMessage, IEquatable<IEFDGCOJEMH>, IDeepCloneable<IEFDGCOJEMH>, IBufferMessage
{
	private static readonly MessageParser<IEFDGCOJEMH> MMNJJHHIGGP = new MessageParser<IEFDGCOJEMH>(() => new IEFDGCOJEMH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LKJEALDLNJN = 1;

	private static readonly FieldCodec<uint> JIHGJHDAHIG = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> LAFLBAKGJAE = new RepeatedField<uint>();

	public const int ECLKOGFOPII = 2;

	private uint HFKKKJOOMBP;

	public const int AJLCCLLIHCF = 3;

	private bool FAFPBHOPBBF;

	public const int HHEJBKGMDAN = 4;

	private static readonly FieldCodec<uint> IDNDOLPMMBK = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> LDMCKAKIMEM = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<IEFDGCOJEMH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GunReflection.Descriptor.MessageTypes.get_Item(17);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> MEKILAIFELI => LAFLBAKGJAE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BAOEPAKCDLP
	{
		get
		{
			return HFKKKJOOMBP;
		}
		set
		{
			HFKKKJOOMBP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool NBBFFJLIFIC
	{
		get
		{
			return FAFPBHOPBBF;
		}
		set
		{
			FAFPBHOPBBF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> FIIBMIKDFLK => LDMCKAKIMEM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(IEFDGCOJEMH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!LAFLBAKGJAE.Equals(FAGMGGJEEDO.LAFLBAKGJAE))
		{
			return false;
		}
		if (BAOEPAKCDLP != FAGMGGJEEDO.BAOEPAKCDLP)
		{
			return false;
		}
		if (NBBFFJLIFIC != FAGMGGJEEDO.NBBFFJLIFIC)
		{
			return false;
		}
		if (!LDMCKAKIMEM.Equals(FAGMGGJEEDO.LDMCKAKIMEM))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= LAFLBAKGJAE.GetHashCode();
		if (BAOEPAKCDLP != 0)
		{
			num ^= BAOEPAKCDLP.GetHashCode();
		}
		if (NBBFFJLIFIC)
		{
			num ^= NBBFFJLIFIC.GetHashCode();
		}
		num ^= LDMCKAKIMEM.GetHashCode();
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IEFDGCOJEMH(IEFDGCOJEMH FAGMGGJEEDO)
		: this()
	{
		LAFLBAKGJAE = FAGMGGJEEDO.LAFLBAKGJAE.Clone();
		HFKKKJOOMBP = FAGMGGJEEDO.HFKKKJOOMBP;
		FAFPBHOPBBF = FAGMGGJEEDO.FAFPBHOPBBF;
		LDMCKAKIMEM = FAGMGGJEEDO.LDMCKAKIMEM.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += LAFLBAKGJAE.CalculateSize(JIHGJHDAHIG);
		if (BAOEPAKCDLP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BAOEPAKCDLP);
		}
		if (NBBFFJLIFIC)
		{
			num += 2;
		}
		num += LDMCKAKIMEM.CalculateSize(IDNDOLPMMBK);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IEFDGCOJEMH Clone()
	{
		return new IEFDGCOJEMH(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(IEFDGCOJEMH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LAFLBAKGJAE.Add(FAGMGGJEEDO.LAFLBAKGJAE);
			if (FAGMGGJEEDO.BAOEPAKCDLP != 0)
			{
				BAOEPAKCDLP = FAGMGGJEEDO.BAOEPAKCDLP;
			}
			if (FAGMGGJEEDO.NBBFFJLIFIC)
			{
				NBBFFJLIFIC = FAGMGGJEEDO.NBBFFJLIFIC;
			}
			LDMCKAKIMEM.Add(FAGMGGJEEDO.LDMCKAKIMEM);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IEFDGCOJEMH()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IEFDGCOJEMH);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		LAFLBAKGJAE.WriteTo(ref PIDKCNDGKEF, JIHGJHDAHIG);
		if (BAOEPAKCDLP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BAOEPAKCDLP);
		}
		if (NBBFFJLIFIC)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(NBBFFJLIFIC);
		}
		LDMCKAKIMEM.WriteTo(ref PIDKCNDGKEF, IDNDOLPMMBK);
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
			case 10u:
				LAFLBAKGJAE.AddEntriesFrom(ref NJLELAOLJLP, JIHGJHDAHIG);
				break;
			case 16u:
				BAOEPAKCDLP = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NBBFFJLIFIC = NJLELAOLJLP.ReadBool();
				break;
			case 32u:
			case 34u:
				LDMCKAKIMEM.AddEntriesFrom(ref NJLELAOLJLP, IDNDOLPMMBK);
				break;
			}
		}
	}
}
