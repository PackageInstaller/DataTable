using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FHJNBCHKLLO : global::LINLNMOMNGG<JJGBOHEKEML>, IMessage<FHJNBCHKLLO>, IMessage, IEquatable<FHJNBCHKLLO>, IDeepCloneable<FHJNBCHKLLO>
{
	private static readonly MessageParser<FHJNBCHKLLO> MMNJJHHIGGP = new MessageParser<FHJNBCHKLLO>(() => new FHJNBCHKLLO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JJGBOHEKEML> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JJGBOHEKEML.IDHIIDONIOL);

	private readonly RepeatedField<JJGBOHEKEML> LOMMLHFDEBO = new RepeatedField<JJGBOHEKEML>();

	[DebuggerNonUserCode]
	public static MessageParser<FHJNBCHKLLO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChapterAvgCsReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JJGBOHEKEML> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public FHJNBCHKLLO()
	{
	}

	[DebuggerNonUserCode]
	public FHJNBCHKLLO Clone()
	{
		return new FHJNBCHKLLO(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FHJNBCHKLLO);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FHJNBCHKLLO FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public FHJNBCHKLLO(FHJNBCHKLLO FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(FHJNBCHKLLO FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<JJGBOHEKEML> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
}
