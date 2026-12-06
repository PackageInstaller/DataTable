using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LBOAKPPFGHP : global::LINLNMOMNGG<EEOGNMEANHK>, IMessage<LBOAKPPFGHP>, IMessage, IEquatable<LBOAKPPFGHP>, IDeepCloneable<LBOAKPPFGHP>
{
	private static readonly MessageParser<LBOAKPPFGHP> MMNJJHHIGGP = new MessageParser<LBOAKPPFGHP>(() => new LBOAKPPFGHP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EEOGNMEANHK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EEOGNMEANHK.IDHIIDONIOL);

	private readonly RepeatedField<EEOGNMEANHK> LOMMLHFDEBO = new RepeatedField<EEOGNMEANHK>();

	[DebuggerNonUserCode]
	public static MessageParser<LBOAKPPFGHP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MotorcycleTaskReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EEOGNMEANHK> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public LBOAKPPFGHP(LBOAKPPFGHP FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LBOAKPPFGHP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 10)
			{
				NJLELAOLJLP.SkipLastField();
			}
			else
			{
				LOMMLHFDEBO.AddEntriesFrom(NJLELAOLJLP, IKCNIGOHBDJ);
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(LBOAKPPFGHP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!LOMMLHFDEBO.Equals(FAGMGGJEEDO.LOMMLHFDEBO))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public LBOAKPPFGHP()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LBOAKPPFGHP);
	}

	[DebuggerNonUserCode]
	public LBOAKPPFGHP Clone()
	{
		return new LBOAKPPFGHP(this);
	}

	public override RepeatedField<EEOGNMEANHK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
