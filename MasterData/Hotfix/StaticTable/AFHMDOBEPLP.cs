using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AFHMDOBEPLP : global::LINLNMOMNGG<JHLOAHOIDJA>, IMessage<AFHMDOBEPLP>, IMessage, IEquatable<AFHMDOBEPLP>, IDeepCloneable<AFHMDOBEPLP>
{
	private static readonly MessageParser<AFHMDOBEPLP> MMNJJHHIGGP = new MessageParser<AFHMDOBEPLP>(() => new AFHMDOBEPLP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JHLOAHOIDJA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JHLOAHOIDJA.IDHIIDONIOL);

	private readonly RepeatedField<JHLOAHOIDJA> LOMMLHFDEBO = new RepeatedField<JHLOAHOIDJA>();

	[DebuggerNonUserCode]
	public static MessageParser<AFHMDOBEPLP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RogueChapterCofigReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JHLOAHOIDJA> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<JHLOAHOIDJA> GHMPEKMPECH()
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

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public AFHMDOBEPLP()
	{
	}

	[DebuggerNonUserCode]
	public AFHMDOBEPLP Clone()
	{
		return new AFHMDOBEPLP(this);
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
	public bool Equals(AFHMDOBEPLP FAGMGGJEEDO)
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
	public AFHMDOBEPLP(AFHMDOBEPLP FAGMGGJEEDO)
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
	public void MergeFrom(AFHMDOBEPLP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AFHMDOBEPLP);
	}
}
