using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BPFHAMEIIGH : global::LINLNMOMNGG<LAEFHPMJHHL>, IMessage<BPFHAMEIIGH>, IMessage, IEquatable<BPFHAMEIIGH>, IDeepCloneable<BPFHAMEIIGH>
{
	private static readonly MessageParser<BPFHAMEIIGH> MMNJJHHIGGP = new MessageParser<BPFHAMEIIGH>(() => new BPFHAMEIIGH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LAEFHPMJHHL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LAEFHPMJHHL.IDHIIDONIOL);

	private readonly RepeatedField<LAEFHPMJHHL> LOMMLHFDEBO = new RepeatedField<LAEFHPMJHHL>();

	[DebuggerNonUserCode]
	public static MessageParser<BPFHAMEIIGH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Rouge2BuffPoolReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LAEFHPMJHHL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public BPFHAMEIIGH()
	{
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
	public BPFHAMEIIGH Clone()
	{
		return new BPFHAMEIIGH(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BPFHAMEIIGH FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BPFHAMEIIGH);
	}

	[DebuggerNonUserCode]
	public bool Equals(BPFHAMEIIGH FAGMGGJEEDO)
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

	public override RepeatedField<LAEFHPMJHHL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public BPFHAMEIIGH(BPFHAMEIIGH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
