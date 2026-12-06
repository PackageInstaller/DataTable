using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KEOFGKKKEDB : global::LINLNMOMNGG<IADHMLHGDHL>, IMessage<KEOFGKKKEDB>, IMessage, IEquatable<KEOFGKKKEDB>, IDeepCloneable<KEOFGKKKEDB>
{
	private static readonly MessageParser<KEOFGKKKEDB> MMNJJHHIGGP = new MessageParser<KEOFGKKKEDB>(() => new KEOFGKKKEDB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IADHMLHGDHL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IADHMLHGDHL.IDHIIDONIOL);

	private readonly RepeatedField<IADHMLHGDHL> LOMMLHFDEBO = new RepeatedField<IADHMLHGDHL>();

	[DebuggerNonUserCode]
	public static MessageParser<KEOFGKKKEDB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CandycatchItemDropReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IADHMLHGDHL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(KEOFGKKKEDB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public KEOFGKKKEDB()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public KEOFGKKKEDB Clone()
	{
		return new KEOFGKKKEDB(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KEOFGKKKEDB);
	}

	[DebuggerNonUserCode]
	public bool Equals(KEOFGKKKEDB FAGMGGJEEDO)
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
	public KEOFGKKKEDB(KEOFGKKKEDB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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

	public override RepeatedField<IADHMLHGDHL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
