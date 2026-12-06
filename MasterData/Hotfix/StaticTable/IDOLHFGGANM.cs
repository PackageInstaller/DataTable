using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IDOLHFGGANM : global::LINLNMOMNGG<ICKLJKMFDCP>, IMessage<IDOLHFGGANM>, IMessage, IEquatable<IDOLHFGGANM>, IDeepCloneable<IDOLHFGGANM>
{
	private static readonly MessageParser<IDOLHFGGANM> MMNJJHHIGGP = new MessageParser<IDOLHFGGANM>(() => new IDOLHFGGANM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<ICKLJKMFDCP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, ICKLJKMFDCP.IDHIIDONIOL);

	private readonly RepeatedField<ICKLJKMFDCP> LOMMLHFDEBO = new RepeatedField<ICKLJKMFDCP>();

	[DebuggerNonUserCode]
	public static MessageParser<IDOLHFGGANM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ButtgameIdReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<ICKLJKMFDCP> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public IDOLHFGGANM(IDOLHFGGANM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<ICKLJKMFDCP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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

	[DebuggerNonUserCode]
	public void MergeFrom(IDOLHFGGANM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public IDOLHFGGANM Clone()
	{
		return new IDOLHFGGANM(this);
	}

	[DebuggerNonUserCode]
	public IDOLHFGGANM()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IDOLHFGGANM);
	}

	[DebuggerNonUserCode]
	public bool Equals(IDOLHFGGANM FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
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
}
