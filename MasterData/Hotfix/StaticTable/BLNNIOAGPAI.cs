using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BLNNIOAGPAI : global::LINLNMOMNGG<LNBLFBJABLJ>, IMessage<BLNNIOAGPAI>, IMessage, IEquatable<BLNNIOAGPAI>, IDeepCloneable<BLNNIOAGPAI>
{
	private static readonly MessageParser<BLNNIOAGPAI> MMNJJHHIGGP = new MessageParser<BLNNIOAGPAI>(() => new BLNNIOAGPAI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LNBLFBJABLJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LNBLFBJABLJ.IDHIIDONIOL);

	private readonly RepeatedField<LNBLFBJABLJ> LOMMLHFDEBO = new RepeatedField<LNBLFBJABLJ>();

	[DebuggerNonUserCode]
	public static MessageParser<BLNNIOAGPAI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovItemLotteryReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LNBLFBJABLJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public BLNNIOAGPAI()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(BLNNIOAGPAI FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BLNNIOAGPAI);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<LNBLFBJABLJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BLNNIOAGPAI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public BLNNIOAGPAI Clone()
	{
		return new BLNNIOAGPAI(this);
	}

	[DebuggerNonUserCode]
	public BLNNIOAGPAI(BLNNIOAGPAI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
}
