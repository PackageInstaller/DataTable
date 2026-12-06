using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PBGGNNCFOHB : global::LINLNMOMNGG<IPOANCGGJEG>, IMessage<PBGGNNCFOHB>, IMessage, IEquatable<PBGGNNCFOHB>, IDeepCloneable<PBGGNNCFOHB>
{
	private static readonly MessageParser<PBGGNNCFOHB> MMNJJHHIGGP = new MessageParser<PBGGNNCFOHB>(() => new PBGGNNCFOHB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IPOANCGGJEG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IPOANCGGJEG.IDHIIDONIOL);

	private readonly RepeatedField<IPOANCGGJEG> LOMMLHFDEBO = new RepeatedField<IPOANCGGJEG>();

	[DebuggerNonUserCode]
	public static MessageParser<PBGGNNCFOHB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MNgameBicycleConfigReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IPOANCGGJEG> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public PBGGNNCFOHB()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public PBGGNNCFOHB Clone()
	{
		return new PBGGNNCFOHB(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PBGGNNCFOHB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<IPOANCGGJEG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PBGGNNCFOHB);
	}

	[DebuggerNonUserCode]
	public bool Equals(PBGGNNCFOHB FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public PBGGNNCFOHB(PBGGNNCFOHB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
