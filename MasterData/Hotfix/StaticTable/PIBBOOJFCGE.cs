using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PIBBOOJFCGE : global::LINLNMOMNGG<HHFNDGPBNPN>, IMessage<PIBBOOJFCGE>, IMessage, IEquatable<PIBBOOJFCGE>, IDeepCloneable<PIBBOOJFCGE>
{
	private static readonly MessageParser<PIBBOOJFCGE> MMNJJHHIGGP = new MessageParser<PIBBOOJFCGE>(() => new PIBBOOJFCGE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HHFNDGPBNPN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HHFNDGPBNPN.IDHIIDONIOL);

	private readonly RepeatedField<HHFNDGPBNPN> LOMMLHFDEBO = new RepeatedField<HHFNDGPBNPN>();

	[DebuggerNonUserCode]
	public static MessageParser<PIBBOOJFCGE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityGachaRewardReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HHFNDGPBNPN> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public PIBBOOJFCGE()
	{
	}

	public override RepeatedField<HHFNDGPBNPN> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public PIBBOOJFCGE(PIBBOOJFCGE FAGMGGJEEDO)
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
	public bool Equals(PIBBOOJFCGE FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public PIBBOOJFCGE Clone()
	{
		return new PIBBOOJFCGE(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PIBBOOJFCGE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PIBBOOJFCGE);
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
}
