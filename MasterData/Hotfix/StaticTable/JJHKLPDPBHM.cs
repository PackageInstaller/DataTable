using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JJHKLPDPBHM : global::LINLNMOMNGG<IMJMOEKGBCO>, IMessage<JJHKLPDPBHM>, IMessage, IEquatable<JJHKLPDPBHM>, IDeepCloneable<JJHKLPDPBHM>
{
	private static readonly MessageParser<JJHKLPDPBHM> MMNJJHHIGGP = new MessageParser<JJHKLPDPBHM>(() => new JJHKLPDPBHM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IMJMOEKGBCO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IMJMOEKGBCO.IDHIIDONIOL);

	private readonly RepeatedField<IMJMOEKGBCO> LOMMLHFDEBO = new RepeatedField<IMJMOEKGBCO>();

	[DebuggerNonUserCode]
	public static MessageParser<JJHKLPDPBHM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbySpotLocationReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IMJMOEKGBCO> MDOEPDEILIN => LOMMLHFDEBO;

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
	public JJHKLPDPBHM(JJHKLPDPBHM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public JJHKLPDPBHM()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<IMJMOEKGBCO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JJHKLPDPBHM);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JJHKLPDPBHM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public JJHKLPDPBHM Clone()
	{
		return new JJHKLPDPBHM(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(JJHKLPDPBHM FAGMGGJEEDO)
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
}
