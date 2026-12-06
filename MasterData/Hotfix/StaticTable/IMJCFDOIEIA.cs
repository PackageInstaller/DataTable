using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IMJCFDOIEIA : global::LINLNMOMNGG<FHOHOJKMEFJ>, IMessage<IMJCFDOIEIA>, IMessage, IEquatable<IMJCFDOIEIA>, IDeepCloneable<IMJCFDOIEIA>
{
	private static readonly MessageParser<IMJCFDOIEIA> MMNJJHHIGGP = new MessageParser<IMJCFDOIEIA>(() => new IMJCFDOIEIA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FHOHOJKMEFJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FHOHOJKMEFJ.IDHIIDONIOL);

	private readonly RepeatedField<FHOHOJKMEFJ> LOMMLHFDEBO = new RepeatedField<FHOHOJKMEFJ>();

	[DebuggerNonUserCode]
	public static MessageParser<IMJCFDOIEIA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventEndlessTowerRankReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FHOHOJKMEFJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IMJCFDOIEIA);
	}

	[DebuggerNonUserCode]
	public IMJCFDOIEIA()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public IMJCFDOIEIA(IMJCFDOIEIA FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(IMJCFDOIEIA FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IMJCFDOIEIA FAGMGGJEEDO)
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
	public IMJCFDOIEIA Clone()
	{
		return new IMJCFDOIEIA(this);
	}

	public override RepeatedField<FHOHOJKMEFJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
