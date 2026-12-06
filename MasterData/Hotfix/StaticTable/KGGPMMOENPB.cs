using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KGGPMMOENPB : global::LINLNMOMNGG<IHDGEBNBHEE>, IMessage<KGGPMMOENPB>, IMessage, IEquatable<KGGPMMOENPB>, IDeepCloneable<KGGPMMOENPB>
{
	private static readonly MessageParser<KGGPMMOENPB> MMNJJHHIGGP = new MessageParser<KGGPMMOENPB>(() => new KGGPMMOENPB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IHDGEBNBHEE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IHDGEBNBHEE.IDHIIDONIOL);

	private readonly RepeatedField<IHDGEBNBHEE> LOMMLHFDEBO = new RepeatedField<IHDGEBNBHEE>();

	[DebuggerNonUserCode]
	public static MessageParser<KGGPMMOENPB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ButtgameNpcReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IHDGEBNBHEE> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
	public void MergeFrom(KGGPMMOENPB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(KGGPMMOENPB FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as KGGPMMOENPB);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public KGGPMMOENPB()
	{
	}

	[DebuggerNonUserCode]
	public KGGPMMOENPB Clone()
	{
		return new KGGPMMOENPB(this);
	}

	[DebuggerNonUserCode]
	public KGGPMMOENPB(KGGPMMOENPB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<IHDGEBNBHEE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
