using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MBOGFHHKINB : global::LINLNMOMNGG<NJKKFAHOCCO>, IMessage<MBOGFHHKINB>, IMessage, IEquatable<MBOGFHHKINB>, IDeepCloneable<MBOGFHHKINB>
{
	private static readonly MessageParser<MBOGFHHKINB> MMNJJHHIGGP = new MessageParser<MBOGFHHKINB>(() => new MBOGFHHKINB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NJKKFAHOCCO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NJKKFAHOCCO.IDHIIDONIOL);

	private readonly RepeatedField<NJKKFAHOCCO> LOMMLHFDEBO = new RepeatedField<NJKKFAHOCCO>();

	[DebuggerNonUserCode]
	public static MessageParser<MBOGFHHKINB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => KittyCafeArticleReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NJKKFAHOCCO> MDOEPDEILIN => LOMMLHFDEBO;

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
	public MBOGFHHKINB(MBOGFHHKINB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(MBOGFHHKINB FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MBOGFHHKINB);
	}

	[DebuggerNonUserCode]
	public MBOGFHHKINB()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MBOGFHHKINB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
	public MBOGFHHKINB Clone()
	{
		return new MBOGFHHKINB(this);
	}

	public override RepeatedField<NJKKFAHOCCO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
