using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KALMLCODOFJ : global::LINLNMOMNGG<MPPKBLIFJGE>, IMessage<KALMLCODOFJ>, IMessage, IEquatable<KALMLCODOFJ>, IDeepCloneable<KALMLCODOFJ>
{
	private static readonly MessageParser<KALMLCODOFJ> MMNJJHHIGGP = new MessageParser<KALMLCODOFJ>(() => new KALMLCODOFJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MPPKBLIFJGE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MPPKBLIFJGE.IDHIIDONIOL);

	private readonly RepeatedField<MPPKBLIFJGE> LOMMLHFDEBO = new RepeatedField<MPPKBLIFJGE>();

	[DebuggerNonUserCode]
	public static MessageParser<KALMLCODOFJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GlobalTabReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MPPKBLIFJGE> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public KALMLCODOFJ Clone()
	{
		return new KALMLCODOFJ(this);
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
	public void MergeFrom(KALMLCODOFJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(KALMLCODOFJ FAGMGGJEEDO)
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
	public KALMLCODOFJ(KALMLCODOFJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KALMLCODOFJ);
	}

	[DebuggerNonUserCode]
	public KALMLCODOFJ()
	{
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

	public override RepeatedField<MPPKBLIFJGE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
