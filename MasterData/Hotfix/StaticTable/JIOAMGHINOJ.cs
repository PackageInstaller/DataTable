using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JIOAMGHINOJ : global::LINLNMOMNGG<GDAAKJNLGEB>, IMessage<JIOAMGHINOJ>, IMessage, IEquatable<JIOAMGHINOJ>, IDeepCloneable<JIOAMGHINOJ>
{
	private static readonly MessageParser<JIOAMGHINOJ> MMNJJHHIGGP = new MessageParser<JIOAMGHINOJ>(() => new JIOAMGHINOJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GDAAKJNLGEB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GDAAKJNLGEB.IDHIIDONIOL);

	private readonly RepeatedField<GDAAKJNLGEB> LOMMLHFDEBO = new RepeatedField<GDAAKJNLGEB>();

	[DebuggerNonUserCode]
	public static MessageParser<JIOAMGHINOJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DialogTreeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GDAAKJNLGEB> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<GDAAKJNLGEB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public JIOAMGHINOJ(JIOAMGHINOJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public JIOAMGHINOJ()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(JIOAMGHINOJ FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public JIOAMGHINOJ Clone()
	{
		return new JIOAMGHINOJ(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JIOAMGHINOJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JIOAMGHINOJ);
	}
}
