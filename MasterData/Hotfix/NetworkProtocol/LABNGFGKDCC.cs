using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LABNGFGKDCC : IMessage<LABNGFGKDCC>, IMessage, IEquatable<LABNGFGKDCC>, IDeepCloneable<LABNGFGKDCC>, IBufferMessage
{
	private static readonly MessageParser<LABNGFGKDCC> MMNJJHHIGGP = new MessageParser<LABNGFGKDCC>(() => new LABNGFGKDCC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ANOPBBIHPNH = 1;

	private static readonly FieldCodec<FCCBPBKGKCN> MADPMIHAFOH = FieldCodec.ForMessage(10u, FCCBPBKGKCN.IDHIIDONIOL);

	private readonly RepeatedField<FCCBPBKGKCN> CLKECELIKDH = new RepeatedField<FCCBPBKGKCN>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LABNGFGKDCC> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(32);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FCCBPBKGKCN> ONEICHIIOIC => CLKECELIKDH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LABNGFGKDCC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			CLKECELIKDH.Add(FAGMGGJEEDO.CLKECELIKDH);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += CLKECELIKDH.CalculateSize(MADPMIHAFOH);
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
				CLKECELIKDH.AddEntriesFrom(ref NJLELAOLJLP, MADPMIHAFOH);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		CLKECELIKDH.WriteTo(ref PIDKCNDGKEF, MADPMIHAFOH);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LABNGFGKDCC()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= CLKECELIKDH.GetHashCode();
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LABNGFGKDCC Clone()
	{
		return new LABNGFGKDCC(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LABNGFGKDCC(LABNGFGKDCC FAGMGGJEEDO)
		: this()
	{
		CLKECELIKDH = FAGMGGJEEDO.CLKECELIKDH.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LABNGFGKDCC);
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
	public bool Equals(LABNGFGKDCC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!CLKECELIKDH.Equals(FAGMGGJEEDO.CLKECELIKDH))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
