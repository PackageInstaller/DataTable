using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KINABJJHCMC : global::LINLNMOMNGG<FCJGIPPGDAH>, IMessage<KINABJJHCMC>, IMessage, IEquatable<KINABJJHCMC>, IDeepCloneable<KINABJJHCMC>
{
	private static readonly MessageParser<KINABJJHCMC> MMNJJHHIGGP = new MessageParser<KINABJJHCMC>(() => new KINABJJHCMC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FCJGIPPGDAH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FCJGIPPGDAH.IDHIIDONIOL);

	private readonly RepeatedField<FCJGIPPGDAH> LOMMLHFDEBO = new RepeatedField<FCJGIPPGDAH>();

	[DebuggerNonUserCode]
	public static MessageParser<KINABJJHCMC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RobotFriendReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FCJGIPPGDAH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(KINABJJHCMC FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<FCJGIPPGDAH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public KINABJJHCMC Clone()
	{
		return new KINABJJHCMC(this);
	}

	[DebuggerNonUserCode]
	public KINABJJHCMC()
	{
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
		return Equals(FAGMGGJEEDO as KINABJJHCMC);
	}

	[DebuggerNonUserCode]
	public bool Equals(KINABJJHCMC FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public KINABJJHCMC(KINABJJHCMC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
