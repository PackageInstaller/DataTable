using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JIIAIJOGDON : global::LINLNMOMNGG<DHABPBKBDAD>, IMessage<JIIAIJOGDON>, IMessage, IEquatable<JIIAIJOGDON>, IDeepCloneable<JIIAIJOGDON>
{
	private static readonly MessageParser<JIIAIJOGDON> MMNJJHHIGGP = new MessageParser<JIIAIJOGDON>(() => new JIIAIJOGDON());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DHABPBKBDAD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DHABPBKBDAD.IDHIIDONIOL);

	private readonly RepeatedField<DHABPBKBDAD> LOMMLHFDEBO = new RepeatedField<DHABPBKBDAD>();

	[DebuggerNonUserCode]
	public static MessageParser<JIIAIJOGDON> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TpsMissionSkillSeasonGroupReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DHABPBKBDAD> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public JIIAIJOGDON()
	{
	}

	public override RepeatedField<DHABPBKBDAD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(JIIAIJOGDON FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JIIAIJOGDON);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JIIAIJOGDON FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public JIIAIJOGDON Clone()
	{
		return new JIIAIJOGDON(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public JIIAIJOGDON(JIIAIJOGDON FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
