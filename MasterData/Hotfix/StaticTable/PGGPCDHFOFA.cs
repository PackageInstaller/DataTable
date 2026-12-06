using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PGGPCDHFOFA : global::LINLNMOMNGG<APNFFNDDIIK>, IMessage<PGGPCDHFOFA>, IMessage, IEquatable<PGGPCDHFOFA>, IDeepCloneable<PGGPCDHFOFA>
{
	private static readonly MessageParser<PGGPCDHFOFA> MMNJJHHIGGP = new MessageParser<PGGPCDHFOFA>(() => new PGGPCDHFOFA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<APNFFNDDIIK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, APNFFNDDIIK.IDHIIDONIOL);

	private readonly RepeatedField<APNFFNDDIIK> LOMMLHFDEBO = new RepeatedField<APNFFNDDIIK>();

	[DebuggerNonUserCode]
	public static MessageParser<PGGPCDHFOFA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GachaCumulativeGroupReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<APNFFNDDIIK> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(PGGPCDHFOFA FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public PGGPCDHFOFA(PGGPCDHFOFA FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public PGGPCDHFOFA()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(PGGPCDHFOFA FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PGGPCDHFOFA);
	}

	[DebuggerNonUserCode]
	public PGGPCDHFOFA Clone()
	{
		return new PGGPCDHFOFA(this);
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

	public override RepeatedField<APNFFNDDIIK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
