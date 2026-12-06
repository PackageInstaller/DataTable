using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HLGJAIKEMFJ : global::LINLNMOMNGG<KDPCGKHFFJC>, IMessage<HLGJAIKEMFJ>, IMessage, IEquatable<HLGJAIKEMFJ>, IDeepCloneable<HLGJAIKEMFJ>
{
	private static readonly MessageParser<HLGJAIKEMFJ> MMNJJHHIGGP = new MessageParser<HLGJAIKEMFJ>(() => new HLGJAIKEMFJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KDPCGKHFFJC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KDPCGKHFFJC.IDHIIDONIOL);

	private readonly RepeatedField<KDPCGKHFFJC> LOMMLHFDEBO = new RepeatedField<KDPCGKHFFJC>();

	[DebuggerNonUserCode]
	public static MessageParser<HLGJAIKEMFJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CandycatchStageReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KDPCGKHFFJC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HLGJAIKEMFJ);
	}

	[DebuggerNonUserCode]
	public HLGJAIKEMFJ(HLGJAIKEMFJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(HLGJAIKEMFJ FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HLGJAIKEMFJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<KDPCGKHFFJC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public HLGJAIKEMFJ Clone()
	{
		return new HLGJAIKEMFJ(this);
	}

	[DebuggerNonUserCode]
	public HLGJAIKEMFJ()
	{
	}
}
