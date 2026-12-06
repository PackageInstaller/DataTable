using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class EMFAFMCGNHG : IMessage<EMFAFMCGNHG>, IMessage, IEquatable<EMFAFMCGNHG>, IDeepCloneable<EMFAFMCGNHG>, IBufferMessage
{
	private static readonly MessageParser<EMFAFMCGNHG> MMNJJHHIGGP = new MessageParser<EMFAFMCGNHG>(() => new EMFAFMCGNHG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LENAAAHIAME = 1;

	private ByteString FIKJDBNENNB = ByteString.Empty;

	public const int ACIGNEGFJEL = 2;

	private static readonly FieldCodec<JGKHEECBAEC> MMBIJGOIDJF = FieldCodec.ForMessage(18u, JGKHEECBAEC.IDHIIDONIOL);

	private readonly RepeatedField<JGKHEECBAEC> DFOOPEKDBPB = new RepeatedField<JGKHEECBAEC>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<EMFAFMCGNHG> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneSystemReflection.Descriptor.MessageTypes.get_Item(22);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ByteString IKOAFFHEJKN
	{
		get
		{
			return FIKJDBNENNB;
		}
		set
		{
			FIKJDBNENNB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<JGKHEECBAEC> NDHPAOLAAIL => DFOOPEKDBPB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IKOAFFHEJKN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteBytes(IKOAFFHEJKN);
		}
		DFOOPEKDBPB.WriteTo(ref PIDKCNDGKEF, MMBIJGOIDJF);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IKOAFFHEJKN.Length != 0)
		{
			num ^= IKOAFFHEJKN.GetHashCode();
		}
		num ^= DFOOPEKDBPB.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EMFAFMCGNHG()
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
			case 10u:
				IKOAFFHEJKN = NJLELAOLJLP.ReadBytes();
				break;
			case 18u:
				DFOOPEKDBPB.AddEntriesFrom(ref NJLELAOLJLP, MMBIJGOIDJF);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EMFAFMCGNHG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EMFAFMCGNHG(EMFAFMCGNHG FAGMGGJEEDO)
		: this()
	{
		FIKJDBNENNB = FAGMGGJEEDO.FIKJDBNENNB;
		DFOOPEKDBPB = FAGMGGJEEDO.DFOOPEKDBPB.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(EMFAFMCGNHG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.IKOAFFHEJKN.Length != 0)
			{
				IKOAFFHEJKN = FAGMGGJEEDO.IKOAFFHEJKN;
			}
			DFOOPEKDBPB.Add(FAGMGGJEEDO.DFOOPEKDBPB);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EMFAFMCGNHG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IKOAFFHEJKN != FAGMGGJEEDO.IKOAFFHEJKN)
		{
			return false;
		}
		if (!DFOOPEKDBPB.Equals(FAGMGGJEEDO.DFOOPEKDBPB))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EMFAFMCGNHG Clone()
	{
		return new EMFAFMCGNHG(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (IKOAFFHEJKN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeBytesSize(IKOAFFHEJKN);
		}
		num += DFOOPEKDBPB.CalculateSize(MMBIJGOIDJF);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
