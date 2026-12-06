using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LIAAAKDLJGP : global::LINLNMOMNGG<HLFHJEOKGDE>, IMessage<LIAAAKDLJGP>, IMessage, IEquatable<LIAAAKDLJGP>, IDeepCloneable<LIAAAKDLJGP>
{
	private static readonly MessageParser<LIAAAKDLJGP> MMNJJHHIGGP = new MessageParser<LIAAAKDLJGP>(() => new LIAAAKDLJGP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HLFHJEOKGDE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HLFHJEOKGDE.IDHIIDONIOL);

	private readonly RepeatedField<HLFHJEOKGDE> LOMMLHFDEBO = new RepeatedField<HLFHJEOKGDE>();

	[DebuggerNonUserCode]
	public static MessageParser<LIAAAKDLJGP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsStageReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HLFHJEOKGDE> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public LIAAAKDLJGP Clone()
	{
		return new LIAAAKDLJGP(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(LIAAAKDLJGP FAGMGGJEEDO)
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
	public void MergeFrom(LIAAAKDLJGP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public LIAAAKDLJGP()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public LIAAAKDLJGP(LIAAAKDLJGP FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LIAAAKDLJGP);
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

	public override RepeatedField<HLFHJEOKGDE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
