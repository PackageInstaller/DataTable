using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HBDOBCCMIMC : global::LINLNMOMNGG<LDAKDGIGNHA>, IMessage<HBDOBCCMIMC>, IMessage, IEquatable<HBDOBCCMIMC>, IDeepCloneable<HBDOBCCMIMC>
{
	private static readonly MessageParser<HBDOBCCMIMC> MMNJJHHIGGP = new MessageParser<HBDOBCCMIMC>(() => new HBDOBCCMIMC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LDAKDGIGNHA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LDAKDGIGNHA.IDHIIDONIOL);

	private readonly RepeatedField<LDAKDGIGNHA> LOMMLHFDEBO = new RepeatedField<LDAKDGIGNHA>();

	[DebuggerNonUserCode]
	public static MessageParser<HBDOBCCMIMC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => WeeklyQuestReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LDAKDGIGNHA> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(HBDOBCCMIMC FAGMGGJEEDO)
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
	public void MergeFrom(HBDOBCCMIMC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HBDOBCCMIMC);
	}

	[DebuggerNonUserCode]
	public HBDOBCCMIMC Clone()
	{
		return new HBDOBCCMIMC(this);
	}

	[DebuggerNonUserCode]
	public HBDOBCCMIMC()
	{
	}

	[DebuggerNonUserCode]
	public HBDOBCCMIMC(HBDOBCCMIMC FAGMGGJEEDO)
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

	public override RepeatedField<LDAKDGIGNHA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
