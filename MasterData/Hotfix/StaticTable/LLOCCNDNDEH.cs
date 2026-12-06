using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LLOCCNDNDEH : global::LINLNMOMNGG<NLNNEFFLPGD>, IMessage<LLOCCNDNDEH>, IMessage, IEquatable<LLOCCNDNDEH>, IDeepCloneable<LLOCCNDNDEH>
{
	private static readonly MessageParser<LLOCCNDNDEH> MMNJJHHIGGP = new MessageParser<LLOCCNDNDEH>(() => new LLOCCNDNDEH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NLNNEFFLPGD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NLNNEFFLPGD.IDHIIDONIOL);

	private readonly RepeatedField<NLNNEFFLPGD> LOMMLHFDEBO = new RepeatedField<NLNNEFFLPGD>();

	[DebuggerNonUserCode]
	public static MessageParser<LLOCCNDNDEH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsStageLevelReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NLNNEFFLPGD> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LLOCCNDNDEH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(LLOCCNDNDEH FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LLOCCNDNDEH);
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
	public LLOCCNDNDEH(LLOCCNDNDEH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public LLOCCNDNDEH()
	{
	}

	[DebuggerNonUserCode]
	public LLOCCNDNDEH Clone()
	{
		return new LLOCCNDNDEH(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<NLNNEFFLPGD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
