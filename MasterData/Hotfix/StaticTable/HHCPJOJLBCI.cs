using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HHCPJOJLBCI : global::LINLNMOMNGG<DAAHAPKMLIJ>, IMessage<HHCPJOJLBCI>, IMessage, IEquatable<HHCPJOJLBCI>, IDeepCloneable<HHCPJOJLBCI>
{
	private static readonly MessageParser<HHCPJOJLBCI> MMNJJHHIGGP = new MessageParser<HHCPJOJLBCI>(() => new HHCPJOJLBCI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DAAHAPKMLIJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DAAHAPKMLIJ.IDHIIDONIOL);

	private readonly RepeatedField<DAAHAPKMLIJ> LOMMLHFDEBO = new RepeatedField<DAAHAPKMLIJ>();

	[DebuggerNonUserCode]
	public static MessageParser<HHCPJOJLBCI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PuzzleBubbleReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DAAHAPKMLIJ> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<DAAHAPKMLIJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public HHCPJOJLBCI Clone()
	{
		return new HHCPJOJLBCI(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public HHCPJOJLBCI(HHCPJOJLBCI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HHCPJOJLBCI);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public HHCPJOJLBCI()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HHCPJOJLBCI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
	public bool Equals(HHCPJOJLBCI FAGMGGJEEDO)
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
