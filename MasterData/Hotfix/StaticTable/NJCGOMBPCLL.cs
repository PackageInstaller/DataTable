using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NJCGOMBPCLL : global::LINLNMOMNGG<DHBOADAMEPN>, IMessage<NJCGOMBPCLL>, IMessage, IEquatable<NJCGOMBPCLL>, IDeepCloneable<NJCGOMBPCLL>
{
	private static readonly MessageParser<NJCGOMBPCLL> MMNJJHHIGGP = new MessageParser<NJCGOMBPCLL>(() => new NJCGOMBPCLL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DHBOADAMEPN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DHBOADAMEPN.IDHIIDONIOL);

	private readonly RepeatedField<DHBOADAMEPN> LOMMLHFDEBO = new RepeatedField<DHBOADAMEPN>();

	[DebuggerNonUserCode]
	public static MessageParser<NJCGOMBPCLL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleLoadPropertyReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DHBOADAMEPN> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public NJCGOMBPCLL(NJCGOMBPCLL FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public NJCGOMBPCLL Clone()
	{
		return new NJCGOMBPCLL(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public NJCGOMBPCLL()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NJCGOMBPCLL);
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NJCGOMBPCLL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(NJCGOMBPCLL FAGMGGJEEDO)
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

	public override RepeatedField<DHBOADAMEPN> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
