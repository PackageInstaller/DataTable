using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MKJLGCCNJDO : global::LINLNMOMNGG<KNDEFIDDDAE>, IMessage<MKJLGCCNJDO>, IMessage, IEquatable<MKJLGCCNJDO>, IDeepCloneable<MKJLGCCNJDO>
{
	private static readonly MessageParser<MKJLGCCNJDO> MMNJJHHIGGP = new MessageParser<MKJLGCCNJDO>(() => new MKJLGCCNJDO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KNDEFIDDDAE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KNDEFIDDDAE.IDHIIDONIOL);

	private readonly RepeatedField<KNDEFIDDDAE> LOMMLHFDEBO = new RepeatedField<KNDEFIDDDAE>();

	[DebuggerNonUserCode]
	public static MessageParser<MKJLGCCNJDO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LotteryV2PhaseBelongReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KNDEFIDDDAE> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MKJLGCCNJDO);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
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
	public MKJLGCCNJDO Clone()
	{
		return new MKJLGCCNJDO(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(MKJLGCCNJDO FAGMGGJEEDO)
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
	public MKJLGCCNJDO()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public MKJLGCCNJDO(MKJLGCCNJDO FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MKJLGCCNJDO FAGMGGJEEDO)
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

	public override RepeatedField<KNDEFIDDDAE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
