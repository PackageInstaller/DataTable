using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JEBJAIKPIKK : global::LINLNMOMNGG<ABIKKKHAJBD>, IMessage<JEBJAIKPIKK>, IMessage, IEquatable<JEBJAIKPIKK>, IDeepCloneable<JEBJAIKPIKK>
{
	private static readonly MessageParser<JEBJAIKPIKK> MMNJJHHIGGP = new MessageParser<JEBJAIKPIKK>(() => new JEBJAIKPIKK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<ABIKKKHAJBD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, ABIKKKHAJBD.IDHIIDONIOL);

	private readonly RepeatedField<ABIKKKHAJBD> LOMMLHFDEBO = new RepeatedField<ABIKKKHAJBD>();

	[DebuggerNonUserCode]
	public static MessageParser<JEBJAIKPIKK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleEffectConditionReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<ABIKKKHAJBD> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JEBJAIKPIKK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(JEBJAIKPIKK FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as JEBJAIKPIKK);
	}

	public override RepeatedField<ABIKKKHAJBD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public JEBJAIKPIKK Clone()
	{
		return new JEBJAIKPIKK(this);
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

	[DebuggerNonUserCode]
	public JEBJAIKPIKK()
	{
	}

	[DebuggerNonUserCode]
	public JEBJAIKPIKK(JEBJAIKPIKK FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
