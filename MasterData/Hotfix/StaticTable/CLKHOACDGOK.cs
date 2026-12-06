using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CLKHOACDGOK : global::LINLNMOMNGG<BBAPBOIAFCH>, IMessage<CLKHOACDGOK>, IMessage, IEquatable<CLKHOACDGOK>, IDeepCloneable<CLKHOACDGOK>
{
	private static readonly MessageParser<CLKHOACDGOK> MMNJJHHIGGP = new MessageParser<CLKHOACDGOK>(() => new CLKHOACDGOK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BBAPBOIAFCH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BBAPBOIAFCH.IDHIIDONIOL);

	private readonly RepeatedField<BBAPBOIAFCH> LOMMLHFDEBO = new RepeatedField<BBAPBOIAFCH>();

	[DebuggerNonUserCode]
	public static MessageParser<CLKHOACDGOK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => FunctionsReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BBAPBOIAFCH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public CLKHOACDGOK(CLKHOACDGOK FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<BBAPBOIAFCH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public bool Equals(CLKHOACDGOK FAGMGGJEEDO)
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
	public CLKHOACDGOK()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CLKHOACDGOK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CLKHOACDGOK);
	}

	[DebuggerNonUserCode]
	public CLKHOACDGOK Clone()
	{
		return new CLKHOACDGOK(this);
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
}
