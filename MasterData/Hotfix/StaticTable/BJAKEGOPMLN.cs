using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BJAKEGOPMLN : global::LINLNMOMNGG<LOPNCPGKCHG>, IMessage<BJAKEGOPMLN>, IMessage, IEquatable<BJAKEGOPMLN>, IDeepCloneable<BJAKEGOPMLN>
{
	private static readonly MessageParser<BJAKEGOPMLN> MMNJJHHIGGP = new MessageParser<BJAKEGOPMLN>(() => new BJAKEGOPMLN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LOPNCPGKCHG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LOPNCPGKCHG.IDHIIDONIOL);

	private readonly RepeatedField<LOPNCPGKCHG> LOMMLHFDEBO = new RepeatedField<LOPNCPGKCHG>();

	[DebuggerNonUserCode]
	public static MessageParser<BJAKEGOPMLN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarEffectReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LOPNCPGKCHG> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BJAKEGOPMLN);
	}

	[DebuggerNonUserCode]
	public bool Equals(BJAKEGOPMLN FAGMGGJEEDO)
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
	public BJAKEGOPMLN()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BJAKEGOPMLN FAGMGGJEEDO)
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
	public BJAKEGOPMLN(BJAKEGOPMLN FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public BJAKEGOPMLN Clone()
	{
		return new BJAKEGOPMLN(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	public override RepeatedField<LOPNCPGKCHG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
