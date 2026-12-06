using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OACJGIONOFJ : global::LINLNMOMNGG<LMKCEPKOJAO>, IMessage<OACJGIONOFJ>, IMessage, IEquatable<OACJGIONOFJ>, IDeepCloneable<OACJGIONOFJ>
{
	private static readonly MessageParser<OACJGIONOFJ> MMNJJHHIGGP = new MessageParser<OACJGIONOFJ>(() => new OACJGIONOFJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LMKCEPKOJAO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LMKCEPKOJAO.IDHIIDONIOL);

	private readonly RepeatedField<LMKCEPKOJAO> LOMMLHFDEBO = new RepeatedField<LMKCEPKOJAO>();

	[DebuggerNonUserCode]
	public static MessageParser<OACJGIONOFJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => NrtpvpMapReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LMKCEPKOJAO> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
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
	public OACJGIONOFJ()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<LMKCEPKOJAO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OACJGIONOFJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OACJGIONOFJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public OACJGIONOFJ(OACJGIONOFJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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

	[DebuggerNonUserCode]
	public OACJGIONOFJ Clone()
	{
		return new OACJGIONOFJ(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(OACJGIONOFJ FAGMGGJEEDO)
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
}
