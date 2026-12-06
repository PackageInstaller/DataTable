using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DJOBEFCIHIJ : global::LINLNMOMNGG<EDNMHFEGHAA>, IMessage<DJOBEFCIHIJ>, IMessage, IEquatable<DJOBEFCIHIJ>, IDeepCloneable<DJOBEFCIHIJ>
{
	private static readonly MessageParser<DJOBEFCIHIJ> MMNJJHHIGGP = new MessageParser<DJOBEFCIHIJ>(() => new DJOBEFCIHIJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EDNMHFEGHAA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EDNMHFEGHAA.IDHIIDONIOL);

	private readonly RepeatedField<EDNMHFEGHAA> LOMMLHFDEBO = new RepeatedField<EDNMHFEGHAA>();

	[DebuggerNonUserCode]
	public static MessageParser<DJOBEFCIHIJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TpsMissionSkillSeasonGroupReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EDNMHFEGHAA> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<EDNMHFEGHAA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public DJOBEFCIHIJ()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(DJOBEFCIHIJ FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DJOBEFCIHIJ);
	}

	[DebuggerNonUserCode]
	public DJOBEFCIHIJ Clone()
	{
		return new DJOBEFCIHIJ(this);
	}

	[DebuggerNonUserCode]
	public DJOBEFCIHIJ(DJOBEFCIHIJ FAGMGGJEEDO)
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
	public void MergeFrom(DJOBEFCIHIJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
