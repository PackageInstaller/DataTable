using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LNEKBENEMKG : global::LINLNMOMNGG<DFAMFLNIKOJ>, IMessage<LNEKBENEMKG>, IMessage, IEquatable<LNEKBENEMKG>, IDeepCloneable<LNEKBENEMKG>
{
	private static readonly MessageParser<LNEKBENEMKG> MMNJJHHIGGP = new MessageParser<LNEKBENEMKG>(() => new LNEKBENEMKG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DFAMFLNIKOJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DFAMFLNIKOJ.IDHIIDONIOL);

	private readonly RepeatedField<DFAMFLNIKOJ> LOMMLHFDEBO = new RepeatedField<DFAMFLNIKOJ>();

	[DebuggerNonUserCode]
	public static MessageParser<LNEKBENEMKG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyPhotoCsReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DFAMFLNIKOJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LNEKBENEMKG);
	}

	public override RepeatedField<DFAMFLNIKOJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public LNEKBENEMKG(LNEKBENEMKG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LNEKBENEMKG FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public LNEKBENEMKG()
	{
	}

	[DebuggerNonUserCode]
	public LNEKBENEMKG Clone()
	{
		return new LNEKBENEMKG(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(LNEKBENEMKG FAGMGGJEEDO)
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
