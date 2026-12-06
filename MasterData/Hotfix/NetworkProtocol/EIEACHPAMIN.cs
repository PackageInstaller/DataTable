using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class EIEACHPAMIN : IMessage<EIEACHPAMIN>, IMessage, IEquatable<EIEACHPAMIN>, IDeepCloneable<EIEACHPAMIN>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<EIEACHPAMIN> MMNJJHHIGGP = new MessageParser<EIEACHPAMIN>(() => new EIEACHPAMIN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EJNHDNJDENO = 1;

	private static readonly FieldCodec<KFKOCFMOPPE> CKAJBKKDELK = FieldCodec.ForMessage(10u, KFKOCFMOPPE.IDHIIDONIOL);

	private readonly RepeatedField<KFKOCFMOPPE> OIMLMDBNKCO = new RepeatedField<KFKOCFMOPPE>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EIEACHPAMIN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => SystemReflection.Descriptor.MessageTypes.get_Item(28);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<KFKOCFMOPPE> OOHBLBIMLHK => OIMLMDBNKCO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= OIMLMDBNKCO.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EIEACHPAMIN);
	}

	public uint KGGCAEPMFHB()
	{
		return 10445u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += OIMLMDBNKCO.CalculateSize(CKAJBKKDELK);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EIEACHPAMIN(EIEACHPAMIN FAGMGGJEEDO)
		: this()
	{
		OIMLMDBNKCO = FAGMGGJEEDO.OIMLMDBNKCO.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EIEACHPAMIN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			OIMLMDBNKCO.Add(FAGMGGJEEDO.OIMLMDBNKCO);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public EIEACHPAMIN()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EIEACHPAMIN Clone()
	{
		return new EIEACHPAMIN(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EIEACHPAMIN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!OIMLMDBNKCO.Equals(FAGMGGJEEDO.OIMLMDBNKCO))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
				OIMLMDBNKCO.AddEntriesFrom(ref NJLELAOLJLP, CKAJBKKDELK);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		OIMLMDBNKCO.WriteTo(ref PIDKCNDGKEF, CKAJBKKDELK);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
