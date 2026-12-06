using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IOBFFBHNDPE : global::LINLNMOMNGG<ALNLMMKGLIL>, IMessage<IOBFFBHNDPE>, IMessage, IEquatable<IOBFFBHNDPE>, IDeepCloneable<IOBFFBHNDPE>
{
	private static readonly MessageParser<IOBFFBHNDPE> MMNJJHHIGGP = new MessageParser<IOBFFBHNDPE>(() => new IOBFFBHNDPE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<ALNLMMKGLIL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, ALNLMMKGLIL.IDHIIDONIOL);

	private readonly RepeatedField<ALNLMMKGLIL> LOMMLHFDEBO = new RepeatedField<ALNLMMKGLIL>();

	[DebuggerNonUserCode]
	public static MessageParser<IOBFFBHNDPE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AmoActivityMainReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<ALNLMMKGLIL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public IOBFFBHNDPE(IOBFFBHNDPE FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public IOBFFBHNDPE()
	{
	}

	public override RepeatedField<ALNLMMKGLIL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public IOBFFBHNDPE Clone()
	{
		return new IOBFFBHNDPE(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(IOBFFBHNDPE FAGMGGJEEDO)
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
	public void MergeFrom(IOBFFBHNDPE FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as IOBFFBHNDPE);
	}
}
