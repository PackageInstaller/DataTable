using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NAGCALIGPHH : global::LINLNMOMNGG<CNCPILCJHKI>, IMessage<NAGCALIGPHH>, IMessage, IEquatable<NAGCALIGPHH>, IDeepCloneable<NAGCALIGPHH>
{
	private static readonly MessageParser<NAGCALIGPHH> MMNJJHHIGGP = new MessageParser<NAGCALIGPHH>(() => new NAGCALIGPHH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CNCPILCJHKI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CNCPILCJHKI.IDHIIDONIOL);

	private readonly RepeatedField<CNCPILCJHKI> LOMMLHFDEBO = new RepeatedField<CNCPILCJHKI>();

	[DebuggerNonUserCode]
	public static MessageParser<NAGCALIGPHH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => VoiceOthersReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CNCPILCJHKI> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(NAGCALIGPHH FAGMGGJEEDO)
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
	public NAGCALIGPHH()
	{
	}

	[DebuggerNonUserCode]
	public NAGCALIGPHH Clone()
	{
		return new NAGCALIGPHH(this);
	}

	[DebuggerNonUserCode]
	public NAGCALIGPHH(NAGCALIGPHH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NAGCALIGPHH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<CNCPILCJHKI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NAGCALIGPHH);
	}
}
