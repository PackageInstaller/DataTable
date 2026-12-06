using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EPMOAPIAEAJ : global::LINLNMOMNGG<JCGNBJIGBCG>, IMessage<EPMOAPIAEAJ>, IMessage, IEquatable<EPMOAPIAEAJ>, IDeepCloneable<EPMOAPIAEAJ>
{
	private static readonly MessageParser<EPMOAPIAEAJ> MMNJJHHIGGP = new MessageParser<EPMOAPIAEAJ>(() => new EPMOAPIAEAJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JCGNBJIGBCG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JCGNBJIGBCG.IDHIIDONIOL);

	private readonly RepeatedField<JCGNBJIGBCG> LOMMLHFDEBO = new RepeatedField<JCGNBJIGBCG>();

	[DebuggerNonUserCode]
	public static MessageParser<EPMOAPIAEAJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChessSkillLevelReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JCGNBJIGBCG> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public EPMOAPIAEAJ Clone()
	{
		return new EPMOAPIAEAJ(this);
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

	public override RepeatedField<JCGNBJIGBCG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public EPMOAPIAEAJ(EPMOAPIAEAJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public EPMOAPIAEAJ()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EPMOAPIAEAJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(EPMOAPIAEAJ FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EPMOAPIAEAJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
