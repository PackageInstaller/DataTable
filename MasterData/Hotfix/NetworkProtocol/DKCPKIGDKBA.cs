using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class DKCPKIGDKBA : IMessage<DKCPKIGDKBA>, IMessage, IEquatable<DKCPKIGDKBA>, IDeepCloneable<DKCPKIGDKBA>, IBufferMessage
{
	private static readonly MessageParser<DKCPKIGDKBA> MMNJJHHIGGP = new MessageParser<DKCPKIGDKBA>(() => new DKCPKIGDKBA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NBPLAKBMFFE = 1;

	private static readonly MapField<uint, LCKPDPCMGEC>.Codec DCBBBHJNKCH = new MapField<uint, LCKPDPCMGEC>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, LCKPDPCMGEC.IDHIIDONIOL), 10u);

	private readonly MapField<uint, LCKPDPCMGEC> KDPGAODFCNH = new MapField<uint, LCKPDPCMGEC>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DKCPKIGDKBA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovDbReflection.Descriptor.MessageTypes.get_Item(45);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, LCKPDPCMGEC> EEJDOMEICDN => KDPGAODFCNH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DKCPKIGDKBA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!EEJDOMEICDN.Equals(FAGMGGJEEDO.EEJDOMEICDN))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= EEJDOMEICDN.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DKCPKIGDKBA Clone()
	{
		return new DKCPKIGDKBA(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		KDPGAODFCNH.WriteTo(ref PIDKCNDGKEF, DCBBBHJNKCH);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
				KDPGAODFCNH.AddEntriesFrom(ref NJLELAOLJLP, DCBBBHJNKCH);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DKCPKIGDKBA);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += KDPGAODFCNH.CalculateSize(DCBBBHJNKCH);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DKCPKIGDKBA()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DKCPKIGDKBA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			KDPGAODFCNH.Add(FAGMGGJEEDO.KDPGAODFCNH);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DKCPKIGDKBA(DKCPKIGDKBA FAGMGGJEEDO)
		: this()
	{
		KDPGAODFCNH = FAGMGGJEEDO.KDPGAODFCNH.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
