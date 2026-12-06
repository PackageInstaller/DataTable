using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MKJFMKAOFJA : global::LINLNMOMNGG<EAEGOBPPEJE>, IMessage<MKJFMKAOFJA>, IMessage, IEquatable<MKJFMKAOFJA>, IDeepCloneable<MKJFMKAOFJA>
{
	private static readonly MessageParser<MKJFMKAOFJA> MMNJJHHIGGP = new MessageParser<MKJFMKAOFJA>(() => new MKJFMKAOFJA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EAEGOBPPEJE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EAEGOBPPEJE.IDHIIDONIOL);

	private readonly RepeatedField<EAEGOBPPEJE> LOMMLHFDEBO = new RepeatedField<EAEGOBPPEJE>();

	[DebuggerNonUserCode]
	public static MessageParser<MKJFMKAOFJA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleBuffReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EAEGOBPPEJE> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public MKJFMKAOFJA Clone()
	{
		return new MKJFMKAOFJA(this);
	}

	[DebuggerNonUserCode]
	public MKJFMKAOFJA(MKJFMKAOFJA FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MKJFMKAOFJA FAGMGGJEEDO)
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
	public MKJFMKAOFJA()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(MKJFMKAOFJA FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MKJFMKAOFJA);
	}

	public override RepeatedField<EAEGOBPPEJE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
