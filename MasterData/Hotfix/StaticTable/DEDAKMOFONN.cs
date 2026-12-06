using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DEDAKMOFONN : global::LINLNMOMNGG<GGKNNFIEMNN>, IMessage<DEDAKMOFONN>, IMessage, IEquatable<DEDAKMOFONN>, IDeepCloneable<DEDAKMOFONN>
{
	private static readonly MessageParser<DEDAKMOFONN> MMNJJHHIGGP = new MessageParser<DEDAKMOFONN>(() => new DEDAKMOFONN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GGKNNFIEMNN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GGKNNFIEMNN.IDHIIDONIOL);

	private readonly RepeatedField<GGKNNFIEMNN> LOMMLHFDEBO = new RepeatedField<GGKNNFIEMNN>();

	[DebuggerNonUserCode]
	public static MessageParser<DEDAKMOFONN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsExplorationMapReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GGKNNFIEMNN> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public DEDAKMOFONN Clone()
	{
		return new DEDAKMOFONN(this);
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DEDAKMOFONN);
	}

	[DebuggerNonUserCode]
	public DEDAKMOFONN(DEDAKMOFONN FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(DEDAKMOFONN FAGMGGJEEDO)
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
	public DEDAKMOFONN()
	{
	}

	public override RepeatedField<GGKNNFIEMNN> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public void MergeFrom(DEDAKMOFONN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
