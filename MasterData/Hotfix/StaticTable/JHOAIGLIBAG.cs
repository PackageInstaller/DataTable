using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JHOAIGLIBAG : global::LINLNMOMNGG<PBLCBBPBEGJ>, IMessage<JHOAIGLIBAG>, IMessage, IEquatable<JHOAIGLIBAG>, IDeepCloneable<JHOAIGLIBAG>
{
	private static readonly MessageParser<JHOAIGLIBAG> MMNJJHHIGGP = new MessageParser<JHOAIGLIBAG>(() => new JHOAIGLIBAG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PBLCBBPBEGJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PBLCBBPBEGJ.IDHIIDONIOL);

	private readonly RepeatedField<PBLCBBPBEGJ> LOMMLHFDEBO = new RepeatedField<PBLCBBPBEGJ>();

	[DebuggerNonUserCode]
	public static MessageParser<JHOAIGLIBAG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GoodsRecommendReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PBLCBBPBEGJ> MDOEPDEILIN => LOMMLHFDEBO;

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
	public JHOAIGLIBAG()
	{
	}

	public override RepeatedField<PBLCBBPBEGJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public JHOAIGLIBAG Clone()
	{
		return new JHOAIGLIBAG(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JHOAIGLIBAG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public JHOAIGLIBAG(JHOAIGLIBAG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(JHOAIGLIBAG FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JHOAIGLIBAG);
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

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
