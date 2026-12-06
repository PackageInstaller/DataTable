using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BMJGONKMHAH : global::LINLNMOMNGG<EEBBCFGHCNF>, IMessage<BMJGONKMHAH>, IMessage, IEquatable<BMJGONKMHAH>, IDeepCloneable<BMJGONKMHAH>
{
	private static readonly MessageParser<BMJGONKMHAH> MMNJJHHIGGP = new MessageParser<BMJGONKMHAH>(() => new BMJGONKMHAH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EEBBCFGHCNF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EEBBCFGHCNF.IDHIIDONIOL);

	private readonly RepeatedField<EEBBCFGHCNF> LOMMLHFDEBO = new RepeatedField<EEBBCFGHCNF>();

	[DebuggerNonUserCode]
	public static MessageParser<BMJGONKMHAH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivitySweepRewardReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EEBBCFGHCNF> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public BMJGONKMHAH Clone()
	{
		return new BMJGONKMHAH(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<EEBBCFGHCNF> GHMPEKMPECH()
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
	public bool Equals(BMJGONKMHAH FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BMJGONKMHAH);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public BMJGONKMHAH(BMJGONKMHAH FAGMGGJEEDO)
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
	public BMJGONKMHAH()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BMJGONKMHAH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
