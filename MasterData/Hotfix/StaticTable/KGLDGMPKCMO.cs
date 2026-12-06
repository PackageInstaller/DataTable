using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KGLDGMPKCMO : global::LINLNMOMNGG<INOIJJGCJOI>, IMessage<KGLDGMPKCMO>, IMessage, IEquatable<KGLDGMPKCMO>, IDeepCloneable<KGLDGMPKCMO>
{
	private static readonly MessageParser<KGLDGMPKCMO> MMNJJHHIGGP = new MessageParser<KGLDGMPKCMO>(() => new KGLDGMPKCMO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<INOIJJGCJOI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, INOIJJGCJOI.IDHIIDONIOL);

	private readonly RepeatedField<INOIJJGCJOI> LOMMLHFDEBO = new RepeatedField<INOIJJGCJOI>();

	[DebuggerNonUserCode]
	public static MessageParser<KGLDGMPKCMO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CakeShowReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<INOIJJGCJOI> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public KGLDGMPKCMO(KGLDGMPKCMO FAGMGGJEEDO)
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
	public bool Equals(KGLDGMPKCMO FAGMGGJEEDO)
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
	public KGLDGMPKCMO()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KGLDGMPKCMO);
	}

	[DebuggerNonUserCode]
	public KGLDGMPKCMO Clone()
	{
		return new KGLDGMPKCMO(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KGLDGMPKCMO FAGMGGJEEDO)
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

	public override RepeatedField<INOIJJGCJOI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
