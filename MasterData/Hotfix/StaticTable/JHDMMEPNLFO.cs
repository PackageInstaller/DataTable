using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JHDMMEPNLFO : global::LINLNMOMNGG<OCGEOHHNMEE>, IMessage<JHDMMEPNLFO>, IMessage, IEquatable<JHDMMEPNLFO>, IDeepCloneable<JHDMMEPNLFO>
{
	private static readonly MessageParser<JHDMMEPNLFO> MMNJJHHIGGP = new MessageParser<JHDMMEPNLFO>(() => new JHDMMEPNLFO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OCGEOHHNMEE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OCGEOHHNMEE.IDHIIDONIOL);

	private readonly RepeatedField<OCGEOHHNMEE> LOMMLHFDEBO = new RepeatedField<OCGEOHHNMEE>();

	[DebuggerNonUserCode]
	public static MessageParser<JHDMMEPNLFO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarSurveyTutorialReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OCGEOHHNMEE> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JHDMMEPNLFO);
	}

	[DebuggerNonUserCode]
	public JHDMMEPNLFO(JHDMMEPNLFO FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JHDMMEPNLFO FAGMGGJEEDO)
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
	public JHDMMEPNLFO Clone()
	{
		return new JHDMMEPNLFO(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(JHDMMEPNLFO FAGMGGJEEDO)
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

	public override RepeatedField<OCGEOHHNMEE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public JHDMMEPNLFO()
	{
	}
}
