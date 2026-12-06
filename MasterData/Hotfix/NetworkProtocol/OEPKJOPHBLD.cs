using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class OEPKJOPHBLD : IMessage<OEPKJOPHBLD>, IMessage, IEquatable<OEPKJOPHBLD>, IDeepCloneable<OEPKJOPHBLD>, IBufferMessage
{
	private static readonly MessageParser<OEPKJOPHBLD> MMNJJHHIGGP = new MessageParser<OEPKJOPHBLD>(() => new OEPKJOPHBLD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AGNPGPHKLIE = 1;

	private static readonly FieldCodec<DBHBEODLNHM> KOHFONKEJBK = FieldCodec.ForMessage(10u, DBHBEODLNHM.IDHIIDONIOL);

	private readonly RepeatedField<DBHBEODLNHM> IMBJECEMFPI = new RepeatedField<DBHBEODLNHM>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<OEPKJOPHBLD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(31);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<DBHBEODLNHM> OLDCFFCHHMK => IMBJECEMFPI;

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
				IMBJECEMFPI.AddEntriesFrom(ref NJLELAOLJLP, KOHFONKEJBK);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		IMBJECEMFPI.WriteTo(ref PIDKCNDGKEF, KOHFONKEJBK);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += IMBJECEMFPI.CalculateSize(KOHFONKEJBK);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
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
	public OEPKJOPHBLD Clone()
	{
		return new OEPKJOPHBLD(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OEPKJOPHBLD()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OEPKJOPHBLD(OEPKJOPHBLD FAGMGGJEEDO)
		: this()
	{
		IMBJECEMFPI = FAGMGGJEEDO.IMBJECEMFPI.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(OEPKJOPHBLD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			IMBJECEMFPI.Add(FAGMGGJEEDO.IMBJECEMFPI);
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OEPKJOPHBLD);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= IMBJECEMFPI.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OEPKJOPHBLD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!IMBJECEMFPI.Equals(FAGMGGJEEDO.IMBJECEMFPI))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
