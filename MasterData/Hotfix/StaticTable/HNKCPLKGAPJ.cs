using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HNKCPLKGAPJ : global::LINLNMOMNGG<IIDCJNIMILN>, IMessage<HNKCPLKGAPJ>, IMessage, IEquatable<HNKCPLKGAPJ>, IDeepCloneable<HNKCPLKGAPJ>
{
	private static readonly MessageParser<HNKCPLKGAPJ> MMNJJHHIGGP = new MessageParser<HNKCPLKGAPJ>(() => new HNKCPLKGAPJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IIDCJNIMILN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IIDCJNIMILN.IDHIIDONIOL);

	private readonly RepeatedField<IIDCJNIMILN> LOMMLHFDEBO = new RepeatedField<IIDCJNIMILN>();

	[DebuggerNonUserCode]
	public static MessageParser<HNKCPLKGAPJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CandycatchStarReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IIDCJNIMILN> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HNKCPLKGAPJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(HNKCPLKGAPJ FAGMGGJEEDO)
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
	public HNKCPLKGAPJ Clone()
	{
		return new HNKCPLKGAPJ(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
	public void MergeFrom(HNKCPLKGAPJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public HNKCPLKGAPJ()
	{
	}

	[DebuggerNonUserCode]
	public HNKCPLKGAPJ(HNKCPLKGAPJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<IIDCJNIMILN> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
}
