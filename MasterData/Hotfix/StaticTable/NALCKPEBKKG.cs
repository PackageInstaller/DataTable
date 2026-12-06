using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NALCKPEBKKG : global::LINLNMOMNGG<OEFCAKCMKJH>, IMessage<NALCKPEBKKG>, IMessage, IEquatable<NALCKPEBKKG>, IDeepCloneable<NALCKPEBKKG>
{
	private static readonly MessageParser<NALCKPEBKKG> MMNJJHHIGGP = new MessageParser<NALCKPEBKKG>(() => new NALCKPEBKKG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OEFCAKCMKJH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OEFCAKCMKJH.IDHIIDONIOL);

	private readonly RepeatedField<OEFCAKCMKJH> LOMMLHFDEBO = new RepeatedField<OEFCAKCMKJH>();

	[DebuggerNonUserCode]
	public static MessageParser<NALCKPEBKKG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RichmanValueReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OEFCAKCMKJH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public NALCKPEBKKG()
	{
	}

	public override RepeatedField<OEFCAKCMKJH> GHMPEKMPECH()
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
	public bool Equals(NALCKPEBKKG FAGMGGJEEDO)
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
	public void MergeFrom(NALCKPEBKKG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NALCKPEBKKG);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public NALCKPEBKKG(NALCKPEBKKG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public NALCKPEBKKG Clone()
	{
		return new NALCKPEBKKG(this);
	}
}
