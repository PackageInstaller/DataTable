using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class AALLEKMBHIK : IMessage<AALLEKMBHIK>, IMessage, IEquatable<AALLEKMBHIK>, IDeepCloneable<AALLEKMBHIK>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<AALLEKMBHIK> MMNJJHHIGGP = new MessageParser<AALLEKMBHIK>(() => new AALLEKMBHIK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LAHPFPGAILG = 1;

	private static readonly FieldCodec<CAEGLBFAMDG> AHBPOAANLPJ = FieldCodec.ForMessage(10u, CAEGLBFAMDG.IDHIIDONIOL);

	private readonly RepeatedField<CAEGLBFAMDG> OCNFEBHBGAI = new RepeatedField<CAEGLBFAMDG>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AALLEKMBHIK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => FriendReflection.Descriptor.MessageTypes.get_Item(9);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<CAEGLBFAMDG> KKBPJCNCIOH => OCNFEBHBGAI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AALLEKMBHIK(AALLEKMBHIK FAGMGGJEEDO)
		: this()
	{
		OCNFEBHBGAI = FAGMGGJEEDO.OCNFEBHBGAI.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 10607u;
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
				OCNFEBHBGAI.AddEntriesFrom(ref NJLELAOLJLP, AHBPOAANLPJ);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += OCNFEBHBGAI.CalculateSize(AHBPOAANLPJ);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		OCNFEBHBGAI.WriteTo(ref PIDKCNDGKEF, AHBPOAANLPJ);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AALLEKMBHIK Clone()
	{
		return new AALLEKMBHIK(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AALLEKMBHIK);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AALLEKMBHIK()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(AALLEKMBHIK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!OCNFEBHBGAI.Equals(FAGMGGJEEDO.OCNFEBHBGAI))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AALLEKMBHIK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			OCNFEBHBGAI.Add(FAGMGGJEEDO.OCNFEBHBGAI);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= OCNFEBHBGAI.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
