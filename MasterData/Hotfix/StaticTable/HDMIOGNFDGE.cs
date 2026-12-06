using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HDMIOGNFDGE : global::LINLNMOMNGG<LNNEDKJDJPD>, IMessage<HDMIOGNFDGE>, IMessage, IEquatable<HDMIOGNFDGE>, IDeepCloneable<HDMIOGNFDGE>
{
	private static readonly MessageParser<HDMIOGNFDGE> MMNJJHHIGGP = new MessageParser<HDMIOGNFDGE>(() => new HDMIOGNFDGE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LNNEDKJDJPD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LNNEDKJDJPD.IDHIIDONIOL);

	private readonly RepeatedField<LNNEDKJDJPD> LOMMLHFDEBO = new RepeatedField<LNNEDKJDJPD>();

	[DebuggerNonUserCode]
	public static MessageParser<HDMIOGNFDGE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarSinglequestReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LNNEDKJDJPD> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<LNNEDKJDJPD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(HDMIOGNFDGE FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public HDMIOGNFDGE Clone()
	{
		return new HDMIOGNFDGE(this);
	}

	[DebuggerNonUserCode]
	public HDMIOGNFDGE()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public HDMIOGNFDGE(HDMIOGNFDGE FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HDMIOGNFDGE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HDMIOGNFDGE);
	}
}
