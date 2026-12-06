using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IAOLAMKEDID : global::LINLNMOMNGG<JMOONBMAMLJ>, IMessage<IAOLAMKEDID>, IMessage, IEquatable<IAOLAMKEDID>, IDeepCloneable<IAOLAMKEDID>
{
	private static readonly MessageParser<IAOLAMKEDID> MMNJJHHIGGP = new MessageParser<IAOLAMKEDID>(() => new IAOLAMKEDID());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JMOONBMAMLJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JMOONBMAMLJ.IDHIIDONIOL);

	private readonly RepeatedField<JMOONBMAMLJ> LOMMLHFDEBO = new RepeatedField<JMOONBMAMLJ>();

	[DebuggerNonUserCode]
	public static MessageParser<IAOLAMKEDID> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AchievementDetailReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JMOONBMAMLJ> MDOEPDEILIN => LOMMLHFDEBO;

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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public IAOLAMKEDID Clone()
	{
		return new IAOLAMKEDID(this);
	}

	[DebuggerNonUserCode]
	public IAOLAMKEDID()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IAOLAMKEDID);
	}

	[DebuggerNonUserCode]
	public bool Equals(IAOLAMKEDID FAGMGGJEEDO)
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

	public override RepeatedField<JMOONBMAMLJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IAOLAMKEDID FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public IAOLAMKEDID(IAOLAMKEDID FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
