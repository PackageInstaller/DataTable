using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EHNCJCAOKNH : global::LINLNMOMNGG<DBOPPKPNFNJ>, IMessage<EHNCJCAOKNH>, IMessage, IEquatable<EHNCJCAOKNH>, IDeepCloneable<EHNCJCAOKNH>
{
	private static readonly MessageParser<EHNCJCAOKNH> MMNJJHHIGGP = new MessageParser<EHNCJCAOKNH>(() => new EHNCJCAOKNH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DBOPPKPNFNJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DBOPPKPNFNJ.IDHIIDONIOL);

	private readonly RepeatedField<DBOPPKPNFNJ> LOMMLHFDEBO = new RepeatedField<DBOPPKPNFNJ>();

	[DebuggerNonUserCode]
	public static MessageParser<EHNCJCAOKNH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarGuildquestDairyReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DBOPPKPNFNJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EHNCJCAOKNH);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EHNCJCAOKNH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public EHNCJCAOKNH(EHNCJCAOKNH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<DBOPPKPNFNJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public EHNCJCAOKNH()
	{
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
	public EHNCJCAOKNH Clone()
	{
		return new EHNCJCAOKNH(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(EHNCJCAOKNH FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
