using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class AJKNBDAGJCJ : IMessage<AJKNBDAGJCJ>, IMessage, IEquatable<AJKNBDAGJCJ>, IDeepCloneable<AJKNBDAGJCJ>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<AJKNBDAGJCJ> MMNJJHHIGGP = new MessageParser<AJKNBDAGJCJ>(() => new AJKNBDAGJCJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MGFBHAMEFGN = 1;

	private uint JFNCNLLOBAA;

	public const int LFICDCOHGLF = 2;

	private static readonly FieldCodec<uint> HDALNKPLPJK = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> KECKOODOAJP = new RepeatedField<uint>();

	public const int MDOOPFILICG = 3;

	private static readonly FieldCodec<uint> FPNNHLABOHG = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> EIOMGOONHIO = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<AJKNBDAGJCJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GuildWarV2Reflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LMCKFHOGJDO
	{
		get
		{
			return JFNCNLLOBAA;
		}
		set
		{
			JFNCNLLOBAA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> CONMKNPOAPA => KECKOODOAJP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> JOBBNHLDMJI => EIOMGOONHIO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AJKNBDAGJCJ Clone()
	{
		return new AJKNBDAGJCJ(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AJKNBDAGJCJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LMCKFHOGJDO != FAGMGGJEEDO.LMCKFHOGJDO)
		{
			return false;
		}
		if (!KECKOODOAJP.Equals(FAGMGGJEEDO.KECKOODOAJP))
		{
			return false;
		}
		if (!EIOMGOONHIO.Equals(FAGMGGJEEDO.EIOMGOONHIO))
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
	public int CalculateSize()
	{
		int num = 0;
		if (LMCKFHOGJDO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LMCKFHOGJDO);
		}
		num += KECKOODOAJP.CalculateSize(HDALNKPLPJK);
		num += EIOMGOONHIO.CalculateSize(FPNNHLABOHG);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AJKNBDAGJCJ(AJKNBDAGJCJ FAGMGGJEEDO)
		: this()
	{
		JFNCNLLOBAA = FAGMGGJEEDO.JFNCNLLOBAA;
		KECKOODOAJP = FAGMGGJEEDO.KECKOODOAJP.Clone();
		EIOMGOONHIO = FAGMGGJEEDO.EIOMGOONHIO.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				LMCKFHOGJDO = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				KECKOODOAJP.AddEntriesFrom(ref NJLELAOLJLP, HDALNKPLPJK);
				break;
			case 24u:
			case 26u:
				EIOMGOONHIO.AddEntriesFrom(ref NJLELAOLJLP, FPNNHLABOHG);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AJKNBDAGJCJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.LMCKFHOGJDO != 0)
			{
				LMCKFHOGJDO = FAGMGGJEEDO.LMCKFHOGJDO;
			}
			KECKOODOAJP.Add(FAGMGGJEEDO.KECKOODOAJP);
			EIOMGOONHIO.Add(FAGMGGJEEDO.EIOMGOONHIO);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (LMCKFHOGJDO != 0)
		{
			num ^= LMCKFHOGJDO.GetHashCode();
		}
		num ^= KECKOODOAJP.GetHashCode();
		num ^= EIOMGOONHIO.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AJKNBDAGJCJ);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AJKNBDAGJCJ()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (LMCKFHOGJDO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LMCKFHOGJDO);
		}
		KECKOODOAJP.WriteTo(ref PIDKCNDGKEF, HDALNKPLPJK);
		EIOMGOONHIO.WriteTo(ref PIDKCNDGKEF, FPNNHLABOHG);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 22143u;
	}
}
