using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CJJPACMKLHH : global::LINLNMOMNGG<NBLMKOOEHAN>, IMessage<CJJPACMKLHH>, IMessage, IEquatable<CJJPACMKLHH>, IDeepCloneable<CJJPACMKLHH>
{
	private static readonly MessageParser<CJJPACMKLHH> MMNJJHHIGGP = new MessageParser<CJJPACMKLHH>(() => new CJJPACMKLHH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NBLMKOOEHAN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NBLMKOOEHAN.IDHIIDONIOL);

	private readonly RepeatedField<NBLMKOOEHAN> LOMMLHFDEBO = new RepeatedField<NBLMKOOEHAN>();

	[DebuggerNonUserCode]
	public static MessageParser<CJJPACMKLHH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TicketRaidStageReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NBLMKOOEHAN> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public CJJPACMKLHH(CJJPACMKLHH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(CJJPACMKLHH FAGMGGJEEDO)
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
	public void MergeFrom(CJJPACMKLHH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public CJJPACMKLHH()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CJJPACMKLHH);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public CJJPACMKLHH Clone()
	{
		return new CJJPACMKLHH(this);
	}

	public override RepeatedField<NBLMKOOEHAN> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
