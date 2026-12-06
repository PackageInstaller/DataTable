using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PCIAMLNCNGD : global::LINLNMOMNGG<PDMIFAEHPKD>, IMessage<PCIAMLNCNGD>, IMessage, IEquatable<PCIAMLNCNGD>, IDeepCloneable<PCIAMLNCNGD>
{
	private static readonly MessageParser<PCIAMLNCNGD> MMNJJHHIGGP = new MessageParser<PCIAMLNCNGD>(() => new PCIAMLNCNGD());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PDMIFAEHPKD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PDMIFAEHPKD.IDHIIDONIOL);

	private readonly RepeatedField<PDMIFAEHPKD> LOMMLHFDEBO = new RepeatedField<PDMIFAEHPKD>();

	[DebuggerNonUserCode]
	public static MessageParser<PCIAMLNCNGD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MotorcycleTrapReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PDMIFAEHPKD> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<PDMIFAEHPKD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public PCIAMLNCNGD()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(PCIAMLNCNGD FAGMGGJEEDO)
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
	public PCIAMLNCNGD(PCIAMLNCNGD FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PCIAMLNCNGD);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PCIAMLNCNGD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public PCIAMLNCNGD Clone()
	{
		return new PCIAMLNCNGD(this);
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
