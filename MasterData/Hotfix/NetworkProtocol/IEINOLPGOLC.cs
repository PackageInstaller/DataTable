using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class IEINOLPGOLC : IMessage<IEINOLPGOLC>, IMessage, IEquatable<IEINOLPGOLC>, IDeepCloneable<IEINOLPGOLC>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<IEINOLPGOLC> MMNJJHHIGGP = new MessageParser<IEINOLPGOLC>(() => new IEINOLPGOLC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int POKPLNFFNDO = 1;

	private static readonly FieldCodec<EEEBLCAFBBM> PJAGMGCHDGP = FieldCodec.ForMessage(10u, EEEBLCAFBBM.IDHIIDONIOL);

	private readonly RepeatedField<EEEBLCAFBBM> ELEFIPBHDAK = new RepeatedField<EEEBLCAFBBM>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<IEINOLPGOLC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GuildReflection.Descriptor.MessageTypes.get_Item(64);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<EEEBLCAFBBM> DBJCJDCFJKH => ELEFIPBHDAK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 21960u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IEINOLPGOLC);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IEINOLPGOLC(IEINOLPGOLC FAGMGGJEEDO)
		: this()
	{
		ELEFIPBHDAK = FAGMGGJEEDO.ELEFIPBHDAK.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IEINOLPGOLC()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += ELEFIPBHDAK.CalculateSize(PJAGMGCHDGP);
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
				ELEFIPBHDAK.AddEntriesFrom(ref NJLELAOLJLP, PJAGMGCHDGP);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		ELEFIPBHDAK.WriteTo(ref PIDKCNDGKEF, PJAGMGCHDGP);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IEINOLPGOLC Clone()
	{
		return new IEINOLPGOLC(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(IEINOLPGOLC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!ELEFIPBHDAK.Equals(FAGMGGJEEDO.ELEFIPBHDAK))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(IEINOLPGOLC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			ELEFIPBHDAK.Add(FAGMGGJEEDO.ELEFIPBHDAK);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= ELEFIPBHDAK.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
