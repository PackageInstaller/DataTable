using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CPHENBHFNIN : global::LINLNMOMNGG<CNIPIEEBPIL>, IMessage<CPHENBHFNIN>, IMessage, IEquatable<CPHENBHFNIN>, IDeepCloneable<CPHENBHFNIN>
{
	private static readonly MessageParser<CPHENBHFNIN> MMNJJHHIGGP = new MessageParser<CPHENBHFNIN>(() => new CPHENBHFNIN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CNIPIEEBPIL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CNIPIEEBPIL.IDHIIDONIOL);

	private readonly RepeatedField<CNIPIEEBPIL> LOMMLHFDEBO = new RepeatedField<CNIPIEEBPIL>();

	[DebuggerNonUserCode]
	public static MessageParser<CPHENBHFNIN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TalentKeyBattleSkillReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CNIPIEEBPIL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CPHENBHFNIN FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public CPHENBHFNIN()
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
	public CPHENBHFNIN Clone()
	{
		return new CPHENBHFNIN(this);
	}

	[DebuggerNonUserCode]
	public CPHENBHFNIN(CPHENBHFNIN FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CPHENBHFNIN);
	}

	public override RepeatedField<CNIPIEEBPIL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(CPHENBHFNIN FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
