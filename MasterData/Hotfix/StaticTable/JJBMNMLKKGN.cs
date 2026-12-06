using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JJBMNMLKKGN : global::LINLNMOMNGG<CONDFODNIPL>, IMessage<JJBMNMLKKGN>, IMessage, IEquatable<JJBMNMLKKGN>, IDeepCloneable<JJBMNMLKKGN>
{
	private static readonly MessageParser<JJBMNMLKKGN> MMNJJHHIGGP = new MessageParser<JJBMNMLKKGN>(() => new JJBMNMLKKGN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CONDFODNIPL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CONDFODNIPL.IDHIIDONIOL);

	private readonly RepeatedField<CONDFODNIPL> LOMMLHFDEBO = new RepeatedField<CONDFODNIPL>();

	[DebuggerNonUserCode]
	public static MessageParser<JJBMNMLKKGN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyOutfitReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CONDFODNIPL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public JJBMNMLKKGN()
	{
	}

	[DebuggerNonUserCode]
	public JJBMNMLKKGN Clone()
	{
		return new JJBMNMLKKGN(this);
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
	public bool Equals(JJBMNMLKKGN FAGMGGJEEDO)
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
	public JJBMNMLKKGN(JJBMNMLKKGN FAGMGGJEEDO)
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
	public void MergeFrom(JJBMNMLKKGN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JJBMNMLKKGN);
	}

	public override RepeatedField<CONDFODNIPL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
