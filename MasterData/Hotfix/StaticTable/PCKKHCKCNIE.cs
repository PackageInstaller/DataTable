using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PCKKHCKCNIE : global::LINLNMOMNGG<LHKCJKIEHBG>, IMessage<PCKKHCKCNIE>, IMessage, IEquatable<PCKKHCKCNIE>, IDeepCloneable<PCKKHCKCNIE>
{
	private static readonly MessageParser<PCKKHCKCNIE> MMNJJHHIGGP = new MessageParser<PCKKHCKCNIE>(() => new PCKKHCKCNIE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LHKCJKIEHBG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LHKCJKIEHBG.IDHIIDONIOL);

	private readonly RepeatedField<LHKCJKIEHBG> LOMMLHFDEBO = new RepeatedField<LHKCJKIEHBG>();

	[DebuggerNonUserCode]
	public static MessageParser<PCKKHCKCNIE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => HandmadeGroupReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LHKCJKIEHBG> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public PCKKHCKCNIE Clone()
	{
		return new PCKKHCKCNIE(this);
	}

	public override RepeatedField<LHKCJKIEHBG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public PCKKHCKCNIE()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PCKKHCKCNIE);
	}

	[DebuggerNonUserCode]
	public PCKKHCKCNIE(PCKKHCKCNIE FAGMGGJEEDO)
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
	public void MergeFrom(PCKKHCKCNIE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(PCKKHCKCNIE FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
