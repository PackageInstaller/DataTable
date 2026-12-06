using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JEGDEAEJMEB : global::LINLNMOMNGG<CFOALKFCDOE>, IMessage<JEGDEAEJMEB>, IMessage, IEquatable<JEGDEAEJMEB>, IDeepCloneable<JEGDEAEJMEB>
{
	private static readonly MessageParser<JEGDEAEJMEB> MMNJJHHIGGP = new MessageParser<JEGDEAEJMEB>(() => new JEGDEAEJMEB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CFOALKFCDOE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CFOALKFCDOE.IDHIIDONIOL);

	private readonly RepeatedField<CFOALKFCDOE> LOMMLHFDEBO = new RepeatedField<CFOALKFCDOE>();

	[DebuggerNonUserCode]
	public static MessageParser<JEGDEAEJMEB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeGunDesReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CFOALKFCDOE> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JEGDEAEJMEB);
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
	public JEGDEAEJMEB()
	{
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(JEGDEAEJMEB FAGMGGJEEDO)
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

	public override RepeatedField<CFOALKFCDOE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public JEGDEAEJMEB Clone()
	{
		return new JEGDEAEJMEB(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JEGDEAEJMEB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public JEGDEAEJMEB(JEGDEAEJMEB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
