using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IBNBPBKBJOH : global::LINLNMOMNGG<KPOGOLGALPK>, IMessage<IBNBPBKBJOH>, IMessage, IEquatable<IBNBPBKBJOH>, IDeepCloneable<IBNBPBKBJOH>
{
	private static readonly MessageParser<IBNBPBKBJOH> MMNJJHHIGGP = new MessageParser<IBNBPBKBJOH>(() => new IBNBPBKBJOH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KPOGOLGALPK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KPOGOLGALPK.IDHIIDONIOL);

	private readonly RepeatedField<KPOGOLGALPK> LOMMLHFDEBO = new RepeatedField<KPOGOLGALPK>();

	[DebuggerNonUserCode]
	public static MessageParser<IBNBPBKBJOH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimIdleReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KPOGOLGALPK> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(IBNBPBKBJOH FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as IBNBPBKBJOH);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IBNBPBKBJOH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public IBNBPBKBJOH()
	{
	}

	[DebuggerNonUserCode]
	public IBNBPBKBJOH(IBNBPBKBJOH FAGMGGJEEDO)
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

	public override RepeatedField<KPOGOLGALPK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public IBNBPBKBJOH Clone()
	{
		return new IBNBPBKBJOH(this);
	}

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
}
