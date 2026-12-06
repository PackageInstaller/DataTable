using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BOPOOOJOKDL : global::LINLNMOMNGG<MGLKIEKFGIE>, IMessage<BOPOOOJOKDL>, IMessage, IEquatable<BOPOOOJOKDL>, IDeepCloneable<BOPOOOJOKDL>
{
	private static readonly MessageParser<BOPOOOJOKDL> MMNJJHHIGGP = new MessageParser<BOPOOOJOKDL>(() => new BOPOOOJOKDL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MGLKIEKFGIE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MGLKIEKFGIE.IDHIIDONIOL);

	private readonly RepeatedField<MGLKIEKFGIE> LOMMLHFDEBO = new RepeatedField<MGLKIEKFGIE>();

	[DebuggerNonUserCode]
	public static MessageParser<BOPOOOJOKDL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TalentKeyBattleSkillReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MGLKIEKFGIE> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BOPOOOJOKDL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BOPOOOJOKDL);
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
	public bool Equals(BOPOOOJOKDL FAGMGGJEEDO)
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

	public override RepeatedField<MGLKIEKFGIE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public BOPOOOJOKDL Clone()
	{
		return new BOPOOOJOKDL(this);
	}

	[DebuggerNonUserCode]
	public BOPOOOJOKDL(BOPOOOJOKDL FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public BOPOOOJOKDL()
	{
	}
}
