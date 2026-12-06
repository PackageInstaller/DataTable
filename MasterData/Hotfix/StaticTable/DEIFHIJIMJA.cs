using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DEIFHIJIMJA : global::LINLNMOMNGG<FMJKLDNLFOA>, IMessage<DEIFHIJIMJA>, IMessage, IEquatable<DEIFHIJIMJA>, IDeepCloneable<DEIFHIJIMJA>
{
	private static readonly MessageParser<DEIFHIJIMJA> MMNJJHHIGGP = new MessageParser<DEIFHIJIMJA>(() => new DEIFHIJIMJA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FMJKLDNLFOA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FMJKLDNLFOA.IDHIIDONIOL);

	private readonly RepeatedField<FMJKLDNLFOA> LOMMLHFDEBO = new RepeatedField<FMJKLDNLFOA>();

	[DebuggerNonUserCode]
	public static MessageParser<DEIFHIJIMJA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChapterTypeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FMJKLDNLFOA> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public DEIFHIJIMJA(DEIFHIJIMJA FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DEIFHIJIMJA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<FMJKLDNLFOA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DEIFHIJIMJA);
	}

	[DebuggerNonUserCode]
	public DEIFHIJIMJA Clone()
	{
		return new DEIFHIJIMJA(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public DEIFHIJIMJA()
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(DEIFHIJIMJA FAGMGGJEEDO)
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
}
