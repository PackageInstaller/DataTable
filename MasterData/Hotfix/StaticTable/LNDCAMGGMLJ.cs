using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LNDCAMGGMLJ : global::LINLNMOMNGG<MBDIDLLOBNH>, IMessage<LNDCAMGGMLJ>, IMessage, IEquatable<LNDCAMGGMLJ>, IDeepCloneable<LNDCAMGGMLJ>
{
	private static readonly MessageParser<LNDCAMGGMLJ> MMNJJHHIGGP = new MessageParser<LNDCAMGGMLJ>(() => new LNDCAMGGMLJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MBDIDLLOBNH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MBDIDLLOBNH.IDHIIDONIOL);

	private readonly RepeatedField<MBDIDLLOBNH> LOMMLHFDEBO = new RepeatedField<MBDIDLLOBNH>();

	[DebuggerNonUserCode]
	public static MessageParser<LNDCAMGGMLJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatMythicHardSpBuffReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MBDIDLLOBNH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public LNDCAMGGMLJ(LNDCAMGGMLJ FAGMGGJEEDO)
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
	public void MergeFrom(LNDCAMGGMLJ FAGMGGJEEDO)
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
	public LNDCAMGGMLJ Clone()
	{
		return new LNDCAMGGMLJ(this);
	}

	[DebuggerNonUserCode]
	public LNDCAMGGMLJ()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LNDCAMGGMLJ);
	}

	public override RepeatedField<MBDIDLLOBNH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(LNDCAMGGMLJ FAGMGGJEEDO)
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
