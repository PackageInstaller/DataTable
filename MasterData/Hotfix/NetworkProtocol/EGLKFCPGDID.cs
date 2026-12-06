using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class EGLKFCPGDID : IMessage<EGLKFCPGDID>, IMessage, IEquatable<EGLKFCPGDID>, IDeepCloneable<EGLKFCPGDID>, IBufferMessage
{
	private static readonly MessageParser<EGLKFCPGDID> MMNJJHHIGGP = new MessageParser<EGLKFCPGDID>(() => new EGLKFCPGDID());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LAAAJHKOCAJ = 1;

	private static readonly MapField<uint, NNGABLEPEAH>.Codec FBNMHMKNNFG = new MapField<uint, NNGABLEPEAH>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, NNGABLEPEAH.IDHIIDONIOL), 10u);

	private readonly MapField<uint, NNGABLEPEAH> NKCNGJNICCD = new MapField<uint, NNGABLEPEAH>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EGLKFCPGDID> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovDbReflection.Descriptor.MessageTypes.get_Item(28);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, NNGABLEPEAH> IODNAPHPEOL => NKCNGJNICCD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= IODNAPHPEOL.GetHashCode();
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
	public bool Equals(EGLKFCPGDID FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!IODNAPHPEOL.Equals(FAGMGGJEEDO.IODNAPHPEOL))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EGLKFCPGDID()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EGLKFCPGDID Clone()
	{
		return new EGLKFCPGDID(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		NKCNGJNICCD.WriteTo(ref PIDKCNDGKEF, FBNMHMKNNFG);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EGLKFCPGDID(EGLKFCPGDID FAGMGGJEEDO)
		: this()
	{
		NKCNGJNICCD = FAGMGGJEEDO.NKCNGJNICCD.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EGLKFCPGDID);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(EGLKFCPGDID FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			NKCNGJNICCD.Add(FAGMGGJEEDO.NKCNGJNICCD);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += NKCNGJNICCD.CalculateSize(FBNMHMKNNFG);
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
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				NKCNGJNICCD.AddEntriesFrom(ref NJLELAOLJLP, FBNMHMKNNFG);
			}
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
	public override string ToString()
	{
		return string.Empty;
	}
}
