using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JAIHHAHKAGP : global::LINLNMOMNGG<BAIKBMBFLNB>, IMessage<JAIHHAHKAGP>, IMessage, IEquatable<JAIHHAHKAGP>, IDeepCloneable<JAIHHAHKAGP>
{
	private static readonly MessageParser<JAIHHAHKAGP> MMNJJHHIGGP = new MessageParser<JAIHHAHKAGP>(() => new JAIHHAHKAGP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BAIKBMBFLNB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BAIKBMBFLNB.IDHIIDONIOL);

	private readonly RepeatedField<BAIKBMBFLNB> LOMMLHFDEBO = new RepeatedField<BAIKBMBFLNB>();

	[DebuggerNonUserCode]
	public static MessageParser<JAIHHAHKAGP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildBattleDairybuffReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BAIKBMBFLNB> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<BAIKBMBFLNB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JAIHHAHKAGP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public JAIHHAHKAGP(JAIHHAHKAGP FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(JAIHHAHKAGP FAGMGGJEEDO)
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
	public JAIHHAHKAGP()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JAIHHAHKAGP);
	}

	[DebuggerNonUserCode]
	public JAIHHAHKAGP Clone()
	{
		return new JAIHHAHKAGP(this);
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
