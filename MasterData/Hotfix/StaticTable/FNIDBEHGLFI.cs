using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FNIDBEHGLFI : global::LINLNMOMNGG<HBNNHGFFNGO>, IMessage<FNIDBEHGLFI>, IMessage, IEquatable<FNIDBEHGLFI>, IDeepCloneable<FNIDBEHGLFI>
{
	private static readonly MessageParser<FNIDBEHGLFI> MMNJJHHIGGP = new MessageParser<FNIDBEHGLFI>(() => new FNIDBEHGLFI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HBNNHGFFNGO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HBNNHGFFNGO.IDHIIDONIOL);

	private readonly RepeatedField<HBNNHGFFNGO> LOMMLHFDEBO = new RepeatedField<HBNNHGFFNGO>();

	[DebuggerNonUserCode]
	public static MessageParser<FNIDBEHGLFI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildTrendsReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HBNNHGFFNGO> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public FNIDBEHGLFI(FNIDBEHGLFI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public FNIDBEHGLFI Clone()
	{
		return new FNIDBEHGLFI(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FNIDBEHGLFI);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FNIDBEHGLFI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(FNIDBEHGLFI FAGMGGJEEDO)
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
	public FNIDBEHGLFI()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<HBNNHGFFNGO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
