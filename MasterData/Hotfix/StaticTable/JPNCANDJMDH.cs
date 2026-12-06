using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JPNCANDJMDH : global::LINLNMOMNGG<GBODIIGNLIF>, IMessage<JPNCANDJMDH>, IMessage, IEquatable<JPNCANDJMDH>, IDeepCloneable<JPNCANDJMDH>
{
	private static readonly MessageParser<JPNCANDJMDH> MMNJJHHIGGP = new MessageParser<JPNCANDJMDH>(() => new JPNCANDJMDH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GBODIIGNLIF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GBODIIGNLIF.IDHIIDONIOL);

	private readonly RepeatedField<GBODIIGNLIF> LOMMLHFDEBO = new RepeatedField<GBODIIGNLIF>();

	[DebuggerNonUserCode]
	public static MessageParser<JPNCANDJMDH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarStoryParagraphReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GBODIIGNLIF> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public JPNCANDJMDH Clone()
	{
		return new JPNCANDJMDH(this);
	}

	public override RepeatedField<GBODIIGNLIF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public JPNCANDJMDH(JPNCANDJMDH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public JPNCANDJMDH()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JPNCANDJMDH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(JPNCANDJMDH FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JPNCANDJMDH);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
