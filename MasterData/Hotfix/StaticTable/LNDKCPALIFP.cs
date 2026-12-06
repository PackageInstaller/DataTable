using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LNDKCPALIFP : global::LINLNMOMNGG<LNIJADLJNDL>, IMessage<LNDKCPALIFP>, IMessage, IEquatable<LNDKCPALIFP>, IDeepCloneable<LNDKCPALIFP>
{
	private static readonly MessageParser<LNDKCPALIFP> MMNJJHHIGGP = new MessageParser<LNDKCPALIFP>(() => new LNDKCPALIFP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LNIJADLJNDL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LNIJADLJNDL.IDHIIDONIOL);

	private readonly RepeatedField<LNIJADLJNDL> LOMMLHFDEBO = new RepeatedField<LNIJADLJNDL>();

	[DebuggerNonUserCode]
	public static MessageParser<LNDKCPALIFP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatMythicHardBaseReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LNIJADLJNDL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public LNDKCPALIFP(LNDKCPALIFP FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LNDKCPALIFP);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LNDKCPALIFP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public LNDKCPALIFP Clone()
	{
		return new LNDKCPALIFP(this);
	}

	public override RepeatedField<LNIJADLJNDL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public LNDKCPALIFP()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(LNDKCPALIFP FAGMGGJEEDO)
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
