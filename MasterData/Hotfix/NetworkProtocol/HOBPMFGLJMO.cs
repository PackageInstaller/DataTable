using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HOBPMFGLJMO : IMessage<HOBPMFGLJMO>, IMessage, IEquatable<HOBPMFGLJMO>, IDeepCloneable<HOBPMFGLJMO>, IBufferMessage
{
	private static readonly MessageParser<HOBPMFGLJMO> MMNJJHHIGGP = new MessageParser<HOBPMFGLJMO>(() => new HOBPMFGLJMO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DJJAPCODCBA = 1;

	private static readonly MapField<uint, EIMLCDNCGCF>.Codec IFNPMPFDDHO = new MapField<uint, EIMLCDNCGCF>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, EIMLCDNCGCF.IDHIIDONIOL), 10u);

	private readonly MapField<uint, EIMLCDNCGCF> BPJJOFMGPHJ = new MapField<uint, EIMLCDNCGCF>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HOBPMFGLJMO> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattlepassCommonReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, EIMLCDNCGCF> KHEHBPFHPHK => BPJJOFMGPHJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HOBPMFGLJMO Clone()
	{
		return new HOBPMFGLJMO(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= KHEHBPFHPHK.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
				BPJJOFMGPHJ.AddEntriesFrom(ref NJLELAOLJLP, IFNPMPFDDHO);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += BPJJOFMGPHJ.CalculateSize(IFNPMPFDDHO);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HOBPMFGLJMO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			BPJJOFMGPHJ.Add(FAGMGGJEEDO.BPJJOFMGPHJ);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HOBPMFGLJMO(HOBPMFGLJMO FAGMGGJEEDO)
		: this()
	{
		BPJJOFMGPHJ = FAGMGGJEEDO.BPJJOFMGPHJ.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HOBPMFGLJMO);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(HOBPMFGLJMO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!KHEHBPFHPHK.Equals(FAGMGGJEEDO.KHEHBPFHPHK))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		BPJJOFMGPHJ.WriteTo(ref PIDKCNDGKEF, IFNPMPFDDHO);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HOBPMFGLJMO()
	{
	}
}
