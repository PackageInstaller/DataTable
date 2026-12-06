using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GIDMNAFFNLL : global::LINLNMOMNGG<AMOPPCKGGOC>, IMessage<GIDMNAFFNLL>, IMessage, IEquatable<GIDMNAFFNLL>, IDeepCloneable<GIDMNAFFNLL>
{
	private static readonly MessageParser<GIDMNAFFNLL> MMNJJHHIGGP = new MessageParser<GIDMNAFFNLL>(() => new GIDMNAFFNLL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AMOPPCKGGOC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AMOPPCKGGOC.IDHIIDONIOL);

	private readonly RepeatedField<AMOPPCKGGOC> LOMMLHFDEBO = new RepeatedField<AMOPPCKGGOC>();

	[DebuggerNonUserCode]
	public static MessageParser<GIDMNAFFNLL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CostReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AMOPPCKGGOC> MDOEPDEILIN => LOMMLHFDEBO;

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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GIDMNAFFNLL);
	}

	[DebuggerNonUserCode]
	public GIDMNAFFNLL Clone()
	{
		return new GIDMNAFFNLL(this);
	}

	[DebuggerNonUserCode]
	public GIDMNAFFNLL(GIDMNAFFNLL FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public GIDMNAFFNLL()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(GIDMNAFFNLL FAGMGGJEEDO)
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

	public override RepeatedField<AMOPPCKGGOC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public void MergeFrom(GIDMNAFFNLL FAGMGGJEEDO)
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
}
