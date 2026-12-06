using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class EICKKIBHLNJ : IMessage<EICKKIBHLNJ>, IMessage, IEquatable<EICKKIBHLNJ>, IDeepCloneable<EICKKIBHLNJ>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<EICKKIBHLNJ> MMNJJHHIGGP = new MessageParser<EICKKIBHLNJ>(() => new EICKKIBHLNJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JKNGKMLHHJC = 1;

	private static readonly FieldCodec<MKHECBNKFHP> NCAKCEDPMDG = FieldCodec.ForMessage(10u, MKHECBNKFHP.IDHIIDONIOL);

	private readonly RepeatedField<MKHECBNKFHP> IEHIGGJDGAB = new RepeatedField<MKHECBNKFHP>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EICKKIBHLNJ> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(123);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MKHECBNKFHP> GJPPMAPDKKF => IEHIGGJDGAB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EICKKIBHLNJ);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EICKKIBHLNJ Clone()
	{
		return new EICKKIBHLNJ(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		IEHIGGJDGAB.WriteTo(ref PIDKCNDGKEF, NCAKCEDPMDG);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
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
				IEHIGGJDGAB.AddEntriesFrom(ref NJLELAOLJLP, NCAKCEDPMDG);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EICKKIBHLNJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!IEHIGGJDGAB.Equals(FAGMGGJEEDO.IEHIGGJDGAB))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += IEHIGGJDGAB.CalculateSize(NCAKCEDPMDG);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EICKKIBHLNJ(EICKKIBHLNJ FAGMGGJEEDO)
		: this()
	{
		IEHIGGJDGAB = FAGMGGJEEDO.IEHIGGJDGAB.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= IEHIGGJDGAB.GetHashCode();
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
	public void MergeFrom(EICKKIBHLNJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			IEHIGGJDGAB.Add(FAGMGGJEEDO.IEHIGGJDGAB);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EICKKIBHLNJ()
	{
	}

	public uint KGGCAEPMFHB()
	{
		return 20023u;
	}
}
