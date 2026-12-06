using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class BPDMDDCDCFE : IMessage<BPDMDDCDCFE>, IMessage, IEquatable<BPDMDDCDCFE>, IDeepCloneable<BPDMDDCDCFE>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<BPDMDDCDCFE> MMNJJHHIGGP = new MessageParser<BPDMDDCDCFE>(() => new BPDMDDCDCFE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LPDMKABEHLJ = 1;

	private uint PPEKMLDDNND;

	public const int NNMNOONOCDD = 2;

	private static readonly FieldCodec<uint> IMPHKJFPFDO = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> BFOKJDBOKLC = new RepeatedField<uint>();

	public const int KHEKBFIMFAM = 3;

	private static readonly FieldCodec<uint> EAEJOLBPIJH = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> DFJIOMJKHFE = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BPDMDDCDCFE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GunReflection.Descriptor.MessageTypes.get_Item(26);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> AIFPEMCBDCI => BFOKJDBOKLC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> PFNFBOIJGNN => DFJIOMJKHFE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BPDMDDCDCFE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (!BFOKJDBOKLC.Equals(FAGMGGJEEDO.BFOKJDBOKLC))
		{
			return false;
		}
		if (!DFJIOMJKHFE.Equals(FAGMGGJEEDO.DFJIOMJKHFE))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		BFOKJDBOKLC.WriteTo(ref PIDKCNDGKEF, IMPHKJFPFDO);
		DFJIOMJKHFE.WriteTo(ref PIDKCNDGKEF, EAEJOLBPIJH);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BPDMDDCDCFE(BPDMDDCDCFE FAGMGGJEEDO)
		: this()
	{
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		BFOKJDBOKLC = FAGMGGJEEDO.BFOKJDBOKLC.Clone();
		DFJIOMJKHFE = FAGMGGJEEDO.DFJIOMJKHFE.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BPDMDDCDCFE Clone()
	{
		return new BPDMDDCDCFE(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public uint KGGCAEPMFHB()
	{
		return 11140u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BPDMDDCDCFE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			BFOKJDBOKLC.Add(FAGMGGJEEDO.BFOKJDBOKLC);
			DFJIOMJKHFE.Add(FAGMGGJEEDO.DFJIOMJKHFE);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		num += BFOKJDBOKLC.CalculateSize(IMPHKJFPFDO);
		num += DFJIOMJKHFE.CalculateSize(EAEJOLBPIJH);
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
		return Equals(FAGMGGJEEDO as BPDMDDCDCFE);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		num ^= BFOKJDBOKLC.GetHashCode();
		num ^= DFJIOMJKHFE.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BPDMDDCDCFE()
	{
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
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				BFOKJDBOKLC.AddEntriesFrom(ref NJLELAOLJLP, IMPHKJFPFDO);
				break;
			case 24u:
			case 26u:
				DFJIOMJKHFE.AddEntriesFrom(ref NJLELAOLJLP, EAEJOLBPIJH);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
