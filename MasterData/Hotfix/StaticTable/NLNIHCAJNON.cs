using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NLNIHCAJNON : global::LINLNMOMNGG<KEEKIBHJKDH>, IMessage<NLNIHCAJNON>, IMessage, IEquatable<NLNIHCAJNON>, IDeepCloneable<NLNIHCAJNON>
{
	private static readonly MessageParser<NLNIHCAJNON> MMNJJHHIGGP = new MessageParser<NLNIHCAJNON>(() => new NLNIHCAJNON());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KEEKIBHJKDH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KEEKIBHJKDH.IDHIIDONIOL);

	private readonly RepeatedField<KEEKIBHJKDH> LOMMLHFDEBO = new RepeatedField<KEEKIBHJKDH>();

	[DebuggerNonUserCode]
	public static MessageParser<NLNIHCAJNON> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StspLevelReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KEEKIBHJKDH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public NLNIHCAJNON(NLNIHCAJNON FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public NLNIHCAJNON()
	{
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
	public void MergeFrom(NLNIHCAJNON FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
		return Equals(FAGMGGJEEDO as NLNIHCAJNON);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<KEEKIBHJKDH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public NLNIHCAJNON Clone()
	{
		return new NLNIHCAJNON(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(NLNIHCAJNON FAGMGGJEEDO)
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
}
