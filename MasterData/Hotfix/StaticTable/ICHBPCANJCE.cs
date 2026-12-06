using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ICHBPCANJCE : global::LINLNMOMNGG<LKDOLPNHBCP>, IMessage<ICHBPCANJCE>, IMessage, IEquatable<ICHBPCANJCE>, IDeepCloneable<ICHBPCANJCE>
{
	private static readonly MessageParser<ICHBPCANJCE> MMNJJHHIGGP = new MessageParser<ICHBPCANJCE>(() => new ICHBPCANJCE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LKDOLPNHBCP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LKDOLPNHBCP.IDHIIDONIOL);

	private readonly RepeatedField<LKDOLPNHBCP> LOMMLHFDEBO = new RepeatedField<LKDOLPNHBCP>();

	[DebuggerNonUserCode]
	public static MessageParser<ICHBPCANJCE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Avg3DItemReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LKDOLPNHBCP> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public ICHBPCANJCE Clone()
	{
		return new ICHBPCANJCE(this);
	}

	public override RepeatedField<LKDOLPNHBCP> GHMPEKMPECH()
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

	[DebuggerNonUserCode]
	public bool Equals(ICHBPCANJCE FAGMGGJEEDO)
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
	public ICHBPCANJCE()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public ICHBPCANJCE(ICHBPCANJCE FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ICHBPCANJCE);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ICHBPCANJCE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
