using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AAKDEONOGFJ : global::LINLNMOMNGG<KOAJEBHJKIH>, IMessage<AAKDEONOGFJ>, IMessage, IEquatable<AAKDEONOGFJ>, IDeepCloneable<AAKDEONOGFJ>
{
	private static readonly MessageParser<AAKDEONOGFJ> MMNJJHHIGGP = new MessageParser<AAKDEONOGFJ>(() => new AAKDEONOGFJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KOAJEBHJKIH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KOAJEBHJKIH.IDHIIDONIOL);

	private readonly RepeatedField<KOAJEBHJKIH> LOMMLHFDEBO = new RepeatedField<KOAJEBHJKIH>();

	[DebuggerNonUserCode]
	public static MessageParser<AAKDEONOGFJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => HintRuleReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KOAJEBHJKIH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public AAKDEONOGFJ()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AAKDEONOGFJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<KOAJEBHJKIH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public AAKDEONOGFJ(AAKDEONOGFJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AAKDEONOGFJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public AAKDEONOGFJ Clone()
	{
		return new AAKDEONOGFJ(this);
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
	public bool Equals(AAKDEONOGFJ FAGMGGJEEDO)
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
