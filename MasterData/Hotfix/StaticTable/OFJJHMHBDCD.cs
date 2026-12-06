using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OFJJHMHBDCD : global::LINLNMOMNGG<IAEKPLNJEON>, IMessage<OFJJHMHBDCD>, IMessage, IEquatable<OFJJHMHBDCD>, IDeepCloneable<OFJJHMHBDCD>
{
	private static readonly MessageParser<OFJJHMHBDCD> MMNJJHHIGGP = new MessageParser<OFJJHMHBDCD>(() => new OFJJHMHBDCD());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IAEKPLNJEON> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IAEKPLNJEON.IDHIIDONIOL);

	private readonly RepeatedField<IAEKPLNJEON> LOMMLHFDEBO = new RepeatedField<IAEKPLNJEON>();

	[DebuggerNonUserCode]
	public static MessageParser<OFJJHMHBDCD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventWorldbossVoucherRewardsReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IAEKPLNJEON> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(OFJJHMHBDCD FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public OFJJHMHBDCD Clone()
	{
		return new OFJJHMHBDCD(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OFJJHMHBDCD);
	}

	[DebuggerNonUserCode]
	public OFJJHMHBDCD()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OFJJHMHBDCD FAGMGGJEEDO)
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
	public OFJJHMHBDCD(OFJJHMHBDCD FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<IAEKPLNJEON> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
