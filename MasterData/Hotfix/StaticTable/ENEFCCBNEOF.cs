using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ENEFCCBNEOF : global::LINLNMOMNGG<PBOENLBLGMA>, IMessage<ENEFCCBNEOF>, IMessage, IEquatable<ENEFCCBNEOF>, IDeepCloneable<ENEFCCBNEOF>
{
	private static readonly MessageParser<ENEFCCBNEOF> MMNJJHHIGGP = new MessageParser<ENEFCCBNEOF>(() => new ENEFCCBNEOF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PBOENLBLGMA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PBOENLBLGMA.IDHIIDONIOL);

	private readonly RepeatedField<PBOENLBLGMA> LOMMLHFDEBO = new RepeatedField<PBOENLBLGMA>();

	[DebuggerNonUserCode]
	public static MessageParser<ENEFCCBNEOF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyDarkovBadgeUniformReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PBOENLBLGMA> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public ENEFCCBNEOF Clone()
	{
		return new ENEFCCBNEOF(this);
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
	public ENEFCCBNEOF(ENEFCCBNEOF FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<PBOENLBLGMA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(ENEFCCBNEOF FAGMGGJEEDO)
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
	public ENEFCCBNEOF()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ENEFCCBNEOF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ENEFCCBNEOF);
	}
}
