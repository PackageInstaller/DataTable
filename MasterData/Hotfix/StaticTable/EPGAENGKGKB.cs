using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EPGAENGKGKB : global::LINLNMOMNGG<OGHBIGCMADO>, IMessage<EPGAENGKGKB>, IMessage, IEquatable<EPGAENGKGKB>, IDeepCloneable<EPGAENGKGKB>
{
	private static readonly MessageParser<EPGAENGKGKB> MMNJJHHIGGP = new MessageParser<EPGAENGKGKB>(() => new EPGAENGKGKB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OGHBIGCMADO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OGHBIGCMADO.IDHIIDONIOL);

	private readonly RepeatedField<OGHBIGCMADO> LOMMLHFDEBO = new RepeatedField<OGHBIGCMADO>();

	[DebuggerNonUserCode]
	public static MessageParser<EPGAENGKGKB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildBattlePointReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OGHBIGCMADO> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EPGAENGKGKB);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public EPGAENGKGKB(EPGAENGKGKB FAGMGGJEEDO)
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

	public override RepeatedField<OGHBIGCMADO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public EPGAENGKGKB()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(EPGAENGKGKB FAGMGGJEEDO)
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
	public EPGAENGKGKB Clone()
	{
		return new EPGAENGKGKB(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EPGAENGKGKB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
}
