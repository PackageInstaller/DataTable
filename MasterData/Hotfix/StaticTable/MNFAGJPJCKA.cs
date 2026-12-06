using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MNFAGJPJCKA : global::LINLNMOMNGG<HPCKMIIBKPN>, IMessage<MNFAGJPJCKA>, IMessage, IEquatable<MNFAGJPJCKA>, IDeepCloneable<MNFAGJPJCKA>
{
	private static readonly MessageParser<MNFAGJPJCKA> MMNJJHHIGGP = new MessageParser<MNFAGJPJCKA>(() => new MNFAGJPJCKA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HPCKMIIBKPN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HPCKMIIBKPN.IDHIIDONIOL);

	private readonly RepeatedField<HPCKMIIBKPN> LOMMLHFDEBO = new RepeatedField<HPCKMIIBKPN>();

	[DebuggerNonUserCode]
	public static MessageParser<MNFAGJPJCKA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CommandAudioReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HPCKMIIBKPN> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(MNFAGJPJCKA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public MNFAGJPJCKA()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public MNFAGJPJCKA(MNFAGJPJCKA FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MNFAGJPJCKA);
	}

	[DebuggerNonUserCode]
	public bool Equals(MNFAGJPJCKA FAGMGGJEEDO)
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

	public override RepeatedField<HPCKMIIBKPN> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public MNFAGJPJCKA Clone()
	{
		return new MNFAGJPJCKA(this);
	}
}
