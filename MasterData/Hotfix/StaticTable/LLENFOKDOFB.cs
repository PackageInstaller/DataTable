using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LLENFOKDOFB : global::LINLNMOMNGG<GJNKHDLMOBD>, IMessage<LLENFOKDOFB>, IMessage, IEquatable<LLENFOKDOFB>, IDeepCloneable<LLENFOKDOFB>
{
	private static readonly MessageParser<LLENFOKDOFB> MMNJJHHIGGP = new MessageParser<LLENFOKDOFB>(() => new LLENFOKDOFB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GJNKHDLMOBD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GJNKHDLMOBD.IDHIIDONIOL);

	private readonly RepeatedField<GJNKHDLMOBD> LOMMLHFDEBO = new RepeatedField<GJNKHDLMOBD>();

	[DebuggerNonUserCode]
	public static MessageParser<LLENFOKDOFB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneModeScheduleV2Reflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GJNKHDLMOBD> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public LLENFOKDOFB()
	{
	}

	public override RepeatedField<GJNKHDLMOBD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LLENFOKDOFB);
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
	public LLENFOKDOFB Clone()
	{
		return new LLENFOKDOFB(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LLENFOKDOFB FAGMGGJEEDO)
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
	public LLENFOKDOFB(LLENFOKDOFB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(LLENFOKDOFB FAGMGGJEEDO)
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
}
