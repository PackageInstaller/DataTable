using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GJPNOHNCDCM : global::LINLNMOMNGG<LOMLPPMLFJB>, IMessage<GJPNOHNCDCM>, IMessage, IEquatable<GJPNOHNCDCM>, IDeepCloneable<GJPNOHNCDCM>
{
	private static readonly MessageParser<GJPNOHNCDCM> MMNJJHHIGGP = new MessageParser<GJPNOHNCDCM>(() => new GJPNOHNCDCM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LOMLPPMLFJB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LOMLPPMLFJB.IDHIIDONIOL);

	private readonly RepeatedField<LOMLPPMLFJB> LOMMLHFDEBO = new RepeatedField<LOMLPPMLFJB>();

	[DebuggerNonUserCode]
	public static MessageParser<GJPNOHNCDCM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => UniteStarRewardReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LOMLPPMLFJB> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public GJPNOHNCDCM(GJPNOHNCDCM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GJPNOHNCDCM);
	}

	[DebuggerNonUserCode]
	public bool Equals(GJPNOHNCDCM FAGMGGJEEDO)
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
	public GJPNOHNCDCM Clone()
	{
		return new GJPNOHNCDCM(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GJPNOHNCDCM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<LOMLPPMLFJB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public GJPNOHNCDCM()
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
