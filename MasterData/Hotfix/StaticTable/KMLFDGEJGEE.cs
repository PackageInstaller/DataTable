using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KMLFDGEJGEE : global::LINLNMOMNGG<EEIOCCIIHDD>, IMessage<KMLFDGEJGEE>, IMessage, IEquatable<KMLFDGEJGEE>, IDeepCloneable<KMLFDGEJGEE>
{
	private static readonly MessageParser<KMLFDGEJGEE> MMNJJHHIGGP = new MessageParser<KMLFDGEJGEE>(() => new KMLFDGEJGEE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EEIOCCIIHDD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EEIOCCIIHDD.IDHIIDONIOL);

	private readonly RepeatedField<EEIOCCIIHDD> LOMMLHFDEBO = new RepeatedField<EEIOCCIIHDD>();

	[DebuggerNonUserCode]
	public static MessageParser<KMLFDGEJGEE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => InformationDetailCsReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EEIOCCIIHDD> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public KMLFDGEJGEE Clone()
	{
		return new KMLFDGEJGEE(this);
	}

	[DebuggerNonUserCode]
	public KMLFDGEJGEE()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public KMLFDGEJGEE(KMLFDGEJGEE FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KMLFDGEJGEE);
	}

	[DebuggerNonUserCode]
	public bool Equals(KMLFDGEJGEE FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<EEIOCCIIHDD> GHMPEKMPECH()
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
	public void MergeFrom(KMLFDGEJGEE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
}
