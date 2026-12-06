using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class ABGNLNMNCAN : IMessage<ABGNLNMNCAN>, IMessage, IEquatable<ABGNLNMNCAN>, IDeepCloneable<ABGNLNMNCAN>, IBufferMessage
{
	private static readonly MessageParser<ABGNLNMNCAN> MMNJJHHIGGP = new MessageParser<ABGNLNMNCAN>(() => new ABGNLNMNCAN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DAIHCMFKFIO = 1;

	private uint EIANHKOHGHH;

	public const int DOBONPOHPKE = 2;

	private long OLGEKMIJDJJ;

	public const int LJBIJJGOFLL = 3;

	private long OMAJABJDNOB;

	public const int LGFDLJLAGEK = 4;

	private static readonly FieldCodec<uint> PFFJMGLPEOE = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> ONJHCPHHHOB = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ABGNLNMNCAN> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DbBaseReflection.Descriptor.MessageTypes.get_Item(8);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NAKPBDEJJHN
	{
		get
		{
			return EIANHKOHGHH;
		}
		set
		{
			EIANHKOHGHH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long OLFFCCHBKAN
	{
		get
		{
			return OLGEKMIJDJJ;
		}
		set
		{
			OLGEKMIJDJJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long OLHCEDOOEKK
	{
		get
		{
			return OMAJABJDNOB;
		}
		set
		{
			OMAJABJDNOB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> KOGPDNOFCDO => ONJHCPHHHOB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ABGNLNMNCAN);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(ABGNLNMNCAN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NAKPBDEJJHN != FAGMGGJEEDO.NAKPBDEJJHN)
		{
			return false;
		}
		if (OLFFCCHBKAN != FAGMGGJEEDO.OLFFCCHBKAN)
		{
			return false;
		}
		if (OLHCEDOOEKK != FAGMGGJEEDO.OLHCEDOOEKK)
		{
			return false;
		}
		if (!ONJHCPHHHOB.Equals(FAGMGGJEEDO.ONJHCPHHHOB))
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
	public void MergeFrom(ABGNLNMNCAN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NAKPBDEJJHN != 0)
			{
				NAKPBDEJJHN = FAGMGGJEEDO.NAKPBDEJJHN;
			}
			if (FAGMGGJEEDO.OLFFCCHBKAN != 0L)
			{
				OLFFCCHBKAN = FAGMGGJEEDO.OLFFCCHBKAN;
			}
			if (FAGMGGJEEDO.OLHCEDOOEKK != 0L)
			{
				OLHCEDOOEKK = FAGMGGJEEDO.OLHCEDOOEKK;
			}
			ONJHCPHHHOB.Add(FAGMGGJEEDO.ONJHCPHHHOB);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ABGNLNMNCAN()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ABGNLNMNCAN Clone()
	{
		return new ABGNLNMNCAN(this);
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
				NAKPBDEJJHN = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				OLFFCCHBKAN = NJLELAOLJLP.ReadInt64();
				break;
			case 24u:
				OLHCEDOOEKK = NJLELAOLJLP.ReadInt64();
				break;
			case 32u:
			case 34u:
				ONJHCPHHHOB.AddEntriesFrom(ref NJLELAOLJLP, PFFJMGLPEOE);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NAKPBDEJJHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NAKPBDEJJHN);
		}
		if (OLFFCCHBKAN != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OLFFCCHBKAN);
		}
		if (OLHCEDOOEKK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OLHCEDOOEKK);
		}
		num += ONJHCPHHHOB.CalculateSize(PFFJMGLPEOE);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NAKPBDEJJHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NAKPBDEJJHN);
		}
		if (OLFFCCHBKAN != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(OLFFCCHBKAN);
		}
		if (OLHCEDOOEKK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt64(OLHCEDOOEKK);
		}
		ONJHCPHHHOB.WriteTo(ref PIDKCNDGKEF, PFFJMGLPEOE);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (NAKPBDEJJHN != 0)
		{
			num ^= NAKPBDEJJHN.GetHashCode();
		}
		if (OLFFCCHBKAN != 0L)
		{
			num ^= OLFFCCHBKAN.GetHashCode();
		}
		if (OLHCEDOOEKK != 0L)
		{
			num ^= OLHCEDOOEKK.GetHashCode();
		}
		num ^= ONJHCPHHHOB.GetHashCode();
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
	public ABGNLNMNCAN(ABGNLNMNCAN FAGMGGJEEDO)
		: this()
	{
		EIANHKOHGHH = FAGMGGJEEDO.EIANHKOHGHH;
		OLGEKMIJDJJ = FAGMGGJEEDO.OLGEKMIJDJJ;
		OMAJABJDNOB = FAGMGGJEEDO.OMAJABJDNOB;
		ONJHCPHHHOB = FAGMGGJEEDO.ONJHCPHHHOB.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
