using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IHGCFKCODGG : global::LINLNMOMNGG<DLKJKMKGOIC>, IMessage<IHGCFKCODGG>, IMessage, IEquatable<IHGCFKCODGG>, IDeepCloneable<IHGCFKCODGG>
{
	private static readonly MessageParser<IHGCFKCODGG> MMNJJHHIGGP = new MessageParser<IHGCFKCODGG>(() => new IHGCFKCODGG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DLKJKMKGOIC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DLKJKMKGOIC.IDHIIDONIOL);

	private readonly RepeatedField<DLKJKMKGOIC> LOMMLHFDEBO = new RepeatedField<DLKJKMKGOIC>();

	[DebuggerNonUserCode]
	public static MessageParser<IHGCFKCODGG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityItemTaskReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DLKJKMKGOIC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(IHGCFKCODGG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<DLKJKMKGOIC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public IHGCFKCODGG()
	{
	}

	[DebuggerNonUserCode]
	public IHGCFKCODGG(IHGCFKCODGG FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public IHGCFKCODGG Clone()
	{
		return new IHGCFKCODGG(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IHGCFKCODGG);
	}

	[DebuggerNonUserCode]
	public bool Equals(IHGCFKCODGG FAGMGGJEEDO)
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
