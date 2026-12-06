using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HHMPIPBAKOG : global::LINLNMOMNGG<DCBHOFEKLFP>, IMessage<HHMPIPBAKOG>, IMessage, IEquatable<HHMPIPBAKOG>, IDeepCloneable<HHMPIPBAKOG>
{
	private static readonly MessageParser<HHMPIPBAKOG> MMNJJHHIGGP = new MessageParser<HHMPIPBAKOG>(() => new HHMPIPBAKOG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DCBHOFEKLFP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DCBHOFEKLFP.IDHIIDONIOL);

	private readonly RepeatedField<DCBHOFEKLFP> LOMMLHFDEBO = new RepeatedField<DCBHOFEKLFP>();

	[DebuggerNonUserCode]
	public static MessageParser<HHMPIPBAKOG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CommandBackgroundReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DCBHOFEKLFP> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HHMPIPBAKOG);
	}

	public override RepeatedField<DCBHOFEKLFP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
	public bool Equals(HHMPIPBAKOG FAGMGGJEEDO)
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
	public void MergeFrom(HHMPIPBAKOG FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public HHMPIPBAKOG(HHMPIPBAKOG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public HHMPIPBAKOG Clone()
	{
		return new HHMPIPBAKOG(this);
	}

	[DebuggerNonUserCode]
	public HHMPIPBAKOG()
	{
	}
}
