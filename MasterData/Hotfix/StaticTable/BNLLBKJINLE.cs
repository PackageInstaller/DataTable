using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BNLLBKJINLE : global::LINLNMOMNGG<NMMFOOOJLPO>, IMessage<BNLLBKJINLE>, IMessage, IEquatable<BNLLBKJINLE>, IDeepCloneable<BNLLBKJINLE>
{
	private static readonly MessageParser<BNLLBKJINLE> MMNJJHHIGGP = new MessageParser<BNLLBKJINLE>(() => new BNLLBKJINLE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NMMFOOOJLPO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NMMFOOOJLPO.IDHIIDONIOL);

	private readonly RepeatedField<NMMFOOOJLPO> LOMMLHFDEBO = new RepeatedField<NMMFOOOJLPO>();

	[DebuggerNonUserCode]
	public static MessageParser<BNLLBKJINLE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => UavArmReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NMMFOOOJLPO> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public BNLLBKJINLE(BNLLBKJINLE FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
		return Equals(FAGMGGJEEDO as BNLLBKJINLE);
	}

	[DebuggerNonUserCode]
	public BNLLBKJINLE Clone()
	{
		return new BNLLBKJINLE(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(BNLLBKJINLE FAGMGGJEEDO)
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

	public override RepeatedField<NMMFOOOJLPO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BNLLBKJINLE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public BNLLBKJINLE()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
