using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PKHHMGHNKBJ : global::LINLNMOMNGG<HECEJNCEHMN>, IMessage<PKHHMGHNKBJ>, IMessage, IEquatable<PKHHMGHNKBJ>, IDeepCloneable<PKHHMGHNKBJ>
{
	private static readonly MessageParser<PKHHMGHNKBJ> MMNJJHHIGGP = new MessageParser<PKHHMGHNKBJ>(() => new PKHHMGHNKBJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HECEJNCEHMN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HECEJNCEHMN.IDHIIDONIOL);

	private readonly RepeatedField<HECEJNCEHMN> LOMMLHFDEBO = new RepeatedField<HECEJNCEHMN>();

	[DebuggerNonUserCode]
	public static MessageParser<PKHHMGHNKBJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsTechLevelReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HECEJNCEHMN> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<HECEJNCEHMN> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PKHHMGHNKBJ);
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
	public bool Equals(PKHHMGHNKBJ FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public PKHHMGHNKBJ()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public PKHHMGHNKBJ(PKHHMGHNKBJ FAGMGGJEEDO)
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
	public PKHHMGHNKBJ Clone()
	{
		return new PKHHMGHNKBJ(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PKHHMGHNKBJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
