using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JKGOMNKLELC : global::LINLNMOMNGG<CFGJIDLCGHL>, IMessage<JKGOMNKLELC>, IMessage, IEquatable<JKGOMNKLELC>, IDeepCloneable<JKGOMNKLELC>
{
	private static readonly MessageParser<JKGOMNKLELC> MMNJJHHIGGP = new MessageParser<JKGOMNKLELC>(() => new JKGOMNKLELC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CFGJIDLCGHL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CFGJIDLCGHL.IDHIIDONIOL);

	private readonly RepeatedField<CFGJIDLCGHL> LOMMLHFDEBO = new RepeatedField<CFGJIDLCGHL>();

	[DebuggerNonUserCode]
	public static MessageParser<JKGOMNKLELC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChessSkillLevelGroupReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CFGJIDLCGHL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public JKGOMNKLELC(JKGOMNKLELC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JKGOMNKLELC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public JKGOMNKLELC Clone()
	{
		return new JKGOMNKLELC(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JKGOMNKLELC);
	}

	public override RepeatedField<CFGJIDLCGHL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public JKGOMNKLELC()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(JKGOMNKLELC FAGMGGJEEDO)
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
}
