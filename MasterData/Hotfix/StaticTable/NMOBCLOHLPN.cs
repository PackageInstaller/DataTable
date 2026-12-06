using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NMOBCLOHLPN : global::LINLNMOMNGG<KEBJOGHENOD>, IMessage<NMOBCLOHLPN>, IMessage, IEquatable<NMOBCLOHLPN>, IDeepCloneable<NMOBCLOHLPN>
{
	private static readonly MessageParser<NMOBCLOHLPN> MMNJJHHIGGP = new MessageParser<NMOBCLOHLPN>(() => new NMOBCLOHLPN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KEBJOGHENOD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KEBJOGHENOD.IDHIIDONIOL);

	private readonly RepeatedField<KEBJOGHENOD> LOMMLHFDEBO = new RepeatedField<KEBJOGHENOD>();

	[DebuggerNonUserCode]
	public static MessageParser<NMOBCLOHLPN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Slg2DzBuffConvertEnemyReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KEBJOGHENOD> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NMOBCLOHLPN);
	}

	[DebuggerNonUserCode]
	public NMOBCLOHLPN Clone()
	{
		return new NMOBCLOHLPN(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NMOBCLOHLPN FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<KEBJOGHENOD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public NMOBCLOHLPN(NMOBCLOHLPN FAGMGGJEEDO)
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
	public NMOBCLOHLPN()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(NMOBCLOHLPN FAGMGGJEEDO)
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
}
