using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IKIIEBJMBFL : global::LINLNMOMNGG<DALIDLPANEE>, IMessage<IKIIEBJMBFL>, IMessage, IEquatable<IKIIEBJMBFL>, IDeepCloneable<IKIIEBJMBFL>
{
	private static readonly MessageParser<IKIIEBJMBFL> MMNJJHHIGGP = new MessageParser<IKIIEBJMBFL>(() => new IKIIEBJMBFL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DALIDLPANEE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DALIDLPANEE.IDHIIDONIOL);

	private readonly RepeatedField<DALIDLPANEE> LOMMLHFDEBO = new RepeatedField<DALIDLPANEE>();

	[DebuggerNonUserCode]
	public static MessageParser<IKIIEBJMBFL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsSeasonTaskStageReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DALIDLPANEE> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public IKIIEBJMBFL()
	{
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

	[DebuggerNonUserCode]
	public bool Equals(IKIIEBJMBFL FAGMGGJEEDO)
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
	public IKIIEBJMBFL(IKIIEBJMBFL FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public IKIIEBJMBFL Clone()
	{
		return new IKIIEBJMBFL(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IKIIEBJMBFL);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IKIIEBJMBFL FAGMGGJEEDO)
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

	public override RepeatedField<DALIDLPANEE> GHMPEKMPECH()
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
}
