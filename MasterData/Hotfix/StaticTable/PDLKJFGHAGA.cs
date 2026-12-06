using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PDLKJFGHAGA : global::LINLNMOMNGG<MGLOIIHDKKL>, IMessage<PDLKJFGHAGA>, IMessage, IEquatable<PDLKJFGHAGA>, IDeepCloneable<PDLKJFGHAGA>
{
	private static readonly MessageParser<PDLKJFGHAGA> MMNJJHHIGGP = new MessageParser<PDLKJFGHAGA>(() => new PDLKJFGHAGA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MGLOIIHDKKL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MGLOIIHDKKL.IDHIIDONIOL);

	private readonly RepeatedField<MGLOIIHDKKL> LOMMLHFDEBO = new RepeatedField<MGLOIIHDKKL>();

	[DebuggerNonUserCode]
	public static MessageParser<PDLKJFGHAGA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyEventNodeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MGLOIIHDKKL> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<MGLOIIHDKKL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public PDLKJFGHAGA Clone()
	{
		return new PDLKJFGHAGA(this);
	}

	[DebuggerNonUserCode]
	public PDLKJFGHAGA(PDLKJFGHAGA FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PDLKJFGHAGA);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public PDLKJFGHAGA()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PDLKJFGHAGA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(PDLKJFGHAGA FAGMGGJEEDO)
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
