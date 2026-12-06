using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BGGHMNGKEDB : global::LINLNMOMNGG<AJKKAJPOGEP>, IMessage<BGGHMNGKEDB>, IMessage, IEquatable<BGGHMNGKEDB>, IDeepCloneable<BGGHMNGKEDB>
{
	private static readonly MessageParser<BGGHMNGKEDB> MMNJJHHIGGP = new MessageParser<BGGHMNGKEDB>(() => new BGGHMNGKEDB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AJKKAJPOGEP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AJKKAJPOGEP.IDHIIDONIOL);

	private readonly RepeatedField<AJKKAJPOGEP> LOMMLHFDEBO = new RepeatedField<AJKKAJPOGEP>();

	[DebuggerNonUserCode]
	public static MessageParser<BGGHMNGKEDB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CakeBlessReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AJKKAJPOGEP> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BGGHMNGKEDB);
	}

	[DebuggerNonUserCode]
	public BGGHMNGKEDB Clone()
	{
		return new BGGHMNGKEDB(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public BGGHMNGKEDB()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BGGHMNGKEDB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(BGGHMNGKEDB FAGMGGJEEDO)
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
	public BGGHMNGKEDB(BGGHMNGKEDB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<AJKKAJPOGEP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
