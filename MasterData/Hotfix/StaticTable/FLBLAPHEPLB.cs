using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FLBLAPHEPLB : global::LINLNMOMNGG<DJEEPJNHIDF>, IMessage<FLBLAPHEPLB>, IMessage, IEquatable<FLBLAPHEPLB>, IDeepCloneable<FLBLAPHEPLB>
{
	private static readonly MessageParser<FLBLAPHEPLB> MMNJJHHIGGP = new MessageParser<FLBLAPHEPLB>(() => new FLBLAPHEPLB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DJEEPJNHIDF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DJEEPJNHIDF.IDHIIDONIOL);

	private readonly RepeatedField<DJEEPJNHIDF> LOMMLHFDEBO = new RepeatedField<DJEEPJNHIDF>();

	[DebuggerNonUserCode]
	public static MessageParser<FLBLAPHEPLB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarAreaGroupReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DJEEPJNHIDF> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public FLBLAPHEPLB Clone()
	{
		return new FLBLAPHEPLB(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(FLBLAPHEPLB FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as FLBLAPHEPLB);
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

	public override RepeatedField<DJEEPJNHIDF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public void MergeFrom(FLBLAPHEPLB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public FLBLAPHEPLB()
	{
	}

	[DebuggerNonUserCode]
	public FLBLAPHEPLB(FLBLAPHEPLB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
