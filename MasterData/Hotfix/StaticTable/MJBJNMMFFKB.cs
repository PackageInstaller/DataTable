using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MJBJNMMFFKB : global::LINLNMOMNGG<LDMDBHHNMKH>, IMessage<MJBJNMMFFKB>, IMessage, IEquatable<MJBJNMMFFKB>, IDeepCloneable<MJBJNMMFFKB>
{
	private static readonly MessageParser<MJBJNMMFFKB> MMNJJHHIGGP = new MessageParser<MJBJNMMFFKB>(() => new MJBJNMMFFKB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LDMDBHHNMKH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LDMDBHHNMKH.IDHIIDONIOL);

	private readonly RepeatedField<LDMDBHHNMKH> LOMMLHFDEBO = new RepeatedField<LDMDBHHNMKH>();

	[DebuggerNonUserCode]
	public static MessageParser<MJBJNMMFFKB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CommandBgmCdReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LDMDBHHNMKH> MDOEPDEILIN => LOMMLHFDEBO;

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
		return Equals(FAGMGGJEEDO as MJBJNMMFFKB);
	}

	[DebuggerNonUserCode]
	public MJBJNMMFFKB(MJBJNMMFFKB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MJBJNMMFFKB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public MJBJNMMFFKB Clone()
	{
		return new MJBJNMMFFKB(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(MJBJNMMFFKB FAGMGGJEEDO)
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
	public MJBJNMMFFKB()
	{
	}

	public override RepeatedField<LDMDBHHNMKH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
