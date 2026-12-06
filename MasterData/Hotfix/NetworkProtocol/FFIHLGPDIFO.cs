using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class FFIHLGPDIFO : IMessage<FFIHLGPDIFO>, IMessage, IEquatable<FFIHLGPDIFO>, IDeepCloneable<FFIHLGPDIFO>, IBufferMessage
{
	private static readonly MessageParser<FFIHLGPDIFO> MMNJJHHIGGP = new MessageParser<FFIHLGPDIFO>(() => new FFIHLGPDIFO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ANCKBDDLBAH = 1;

	private bool HCPDBCCPBPA;

	public const int DHFPDJJOMMO = 2;

	private static readonly FieldCodec<KCDIFBIOEOF> FKGJMHJIAID = FieldCodec.ForMessage(18u, KCDIFBIOEOF.IDHIIDONIOL);

	private readonly RepeatedField<KCDIFBIOEOF> KJKKECHOFFD = new RepeatedField<KCDIFBIOEOF>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FFIHLGPDIFO> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GunReflection.Descriptor.MessageTypes.get_Item(12);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool PGGIPMNNIKI
	{
		get
		{
			return HCPDBCCPBPA;
		}
		set
		{
			HCPDBCCPBPA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<KCDIFBIOEOF> JKPMHPDCONM => KJKKECHOFFD;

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
				PGGIPMNNIKI = NJLELAOLJLP.ReadBool();
				break;
			case 18u:
				KJKKECHOFFD.AddEntriesFrom(ref NJLELAOLJLP, FKGJMHJIAID);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(FFIHLGPDIFO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PGGIPMNNIKI != FAGMGGJEEDO.PGGIPMNNIKI)
		{
			return false;
		}
		if (!KJKKECHOFFD.Equals(FAGMGGJEEDO.KJKKECHOFFD))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(FFIHLGPDIFO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PGGIPMNNIKI)
			{
				PGGIPMNNIKI = FAGMGGJEEDO.PGGIPMNNIKI;
			}
			KJKKECHOFFD.Add(FAGMGGJEEDO.KJKKECHOFFD);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public int CalculateSize()
	{
		int num = 0;
		if (PGGIPMNNIKI)
		{
			num += 2;
		}
		num += KJKKECHOFFD.CalculateSize(FKGJMHJIAID);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (PGGIPMNNIKI)
		{
			num ^= PGGIPMNNIKI.GetHashCode();
		}
		num ^= KJKKECHOFFD.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FFIHLGPDIFO()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FFIHLGPDIFO Clone()
	{
		return new FFIHLGPDIFO(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PGGIPMNNIKI)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteBool(PGGIPMNNIKI);
		}
		KJKKECHOFFD.WriteTo(ref PIDKCNDGKEF, FKGJMHJIAID);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FFIHLGPDIFO);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FFIHLGPDIFO(FFIHLGPDIFO FAGMGGJEEDO)
		: this()
	{
		HCPDBCCPBPA = FAGMGGJEEDO.HCPDBCCPBPA;
		KJKKECHOFFD = FAGMGGJEEDO.KJKKECHOFFD.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
