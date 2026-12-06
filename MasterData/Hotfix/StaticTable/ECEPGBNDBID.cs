using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ECEPGBNDBID : global::LINLNMOMNGG<JKDALJHGKOK>, IMessage<ECEPGBNDBID>, IMessage, IEquatable<ECEPGBNDBID>, IDeepCloneable<ECEPGBNDBID>
{
	private static readonly MessageParser<ECEPGBNDBID> MMNJJHHIGGP = new MessageParser<ECEPGBNDBID>(() => new ECEPGBNDBID());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JKDALJHGKOK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JKDALJHGKOK.IDHIIDONIOL);

	private readonly RepeatedField<JKDALJHGKOK> LOMMLHFDEBO = new RepeatedField<JKDALJHGKOK>();

	[DebuggerNonUserCode]
	public static MessageParser<ECEPGBNDBID> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => NrtpvpLevelReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JKDALJHGKOK> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public ECEPGBNDBID Clone()
	{
		return new ECEPGBNDBID(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(ECEPGBNDBID FAGMGGJEEDO)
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
	public ECEPGBNDBID()
	{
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
	public ECEPGBNDBID(ECEPGBNDBID FAGMGGJEEDO)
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
	public void MergeFrom(ECEPGBNDBID FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<JKDALJHGKOK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ECEPGBNDBID);
	}
}
