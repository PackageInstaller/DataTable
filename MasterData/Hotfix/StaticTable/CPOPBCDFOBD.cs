using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CPOPBCDFOBD : global::LINLNMOMNGG<GNDFHNMACFE>, IMessage<CPOPBCDFOBD>, IMessage, IEquatable<CPOPBCDFOBD>, IDeepCloneable<CPOPBCDFOBD>
{
	private static readonly MessageParser<CPOPBCDFOBD> MMNJJHHIGGP = new MessageParser<CPOPBCDFOBD>(() => new CPOPBCDFOBD());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GNDFHNMACFE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GNDFHNMACFE.IDHIIDONIOL);

	private readonly RepeatedField<GNDFHNMACFE> LOMMLHFDEBO = new RepeatedField<GNDFHNMACFE>();

	[DebuggerNonUserCode]
	public static MessageParser<CPOPBCDFOBD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GeopoliticalCustomizeUnitReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GNDFHNMACFE> MDOEPDEILIN => LOMMLHFDEBO;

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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public CPOPBCDFOBD(CPOPBCDFOBD FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CPOPBCDFOBD);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CPOPBCDFOBD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public CPOPBCDFOBD()
	{
	}

	public override RepeatedField<GNDFHNMACFE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public CPOPBCDFOBD Clone()
	{
		return new CPOPBCDFOBD(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(CPOPBCDFOBD FAGMGGJEEDO)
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
}
