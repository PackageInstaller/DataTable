using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OBJDDIJPHLC : global::LINLNMOMNGG<LIFBIGEGPHL>, IMessage<OBJDDIJPHLC>, IMessage, IEquatable<OBJDDIJPHLC>, IDeepCloneable<OBJDDIJPHLC>
{
	private static readonly MessageParser<OBJDDIJPHLC> MMNJJHHIGGP = new MessageParser<OBJDDIJPHLC>(() => new OBJDDIJPHLC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LIFBIGEGPHL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LIFBIGEGPHL.IDHIIDONIOL);

	private readonly RepeatedField<LIFBIGEGPHL> LOMMLHFDEBO = new RepeatedField<LIFBIGEGPHL>();

	[DebuggerNonUserCode]
	public static MessageParser<OBJDDIJPHLC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RichmanEventDoubleReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LIFBIGEGPHL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OBJDDIJPHLC);
	}

	[DebuggerNonUserCode]
	public OBJDDIJPHLC Clone()
	{
		return new OBJDDIJPHLC(this);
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
	public bool Equals(OBJDDIJPHLC FAGMGGJEEDO)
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
	public OBJDDIJPHLC(OBJDDIJPHLC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OBJDDIJPHLC FAGMGGJEEDO)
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

	public override RepeatedField<LIFBIGEGPHL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public OBJDDIJPHLC()
	{
	}
}
