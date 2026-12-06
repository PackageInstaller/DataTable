using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OLAOFCMMAJP : global::LINLNMOMNGG<PBKOJNBKLBG>, IMessage<OLAOFCMMAJP>, IMessage, IEquatable<OLAOFCMMAJP>, IDeepCloneable<OLAOFCMMAJP>
{
	private static readonly MessageParser<OLAOFCMMAJP> MMNJJHHIGGP = new MessageParser<OLAOFCMMAJP>(() => new OLAOFCMMAJP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PBKOJNBKLBG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PBKOJNBKLBG.IDHIIDONIOL);

	private readonly RepeatedField<PBKOJNBKLBG> LOMMLHFDEBO = new RepeatedField<PBKOJNBKLBG>();

	[DebuggerNonUserCode]
	public static MessageParser<OLAOFCMMAJP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneHiddenStageLoseTextReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PBKOJNBKLBG> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public OLAOFCMMAJP(OLAOFCMMAJP FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OLAOFCMMAJP);
	}

	[DebuggerNonUserCode]
	public bool Equals(OLAOFCMMAJP FAGMGGJEEDO)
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
	public OLAOFCMMAJP()
	{
	}

	[DebuggerNonUserCode]
	public OLAOFCMMAJP Clone()
	{
		return new OLAOFCMMAJP(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OLAOFCMMAJP FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<PBKOJNBKLBG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
