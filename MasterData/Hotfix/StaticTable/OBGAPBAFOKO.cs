using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OBGAPBAFOKO : global::LINLNMOMNGG<DECNAKOAMAE>, IMessage<OBGAPBAFOKO>, IMessage, IEquatable<OBGAPBAFOKO>, IDeepCloneable<OBGAPBAFOKO>
{
	private static readonly MessageParser<OBGAPBAFOKO> MMNJJHHIGGP = new MessageParser<OBGAPBAFOKO>(() => new OBGAPBAFOKO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DECNAKOAMAE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DECNAKOAMAE.IDHIIDONIOL);

	private readonly RepeatedField<DECNAKOAMAE> LOMMLHFDEBO = new RepeatedField<DECNAKOAMAE>();

	[DebuggerNonUserCode]
	public static MessageParser<OBGAPBAFOKO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChessChapterReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DECNAKOAMAE> MDOEPDEILIN => LOMMLHFDEBO;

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

	public override RepeatedField<DECNAKOAMAE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(OBGAPBAFOKO FAGMGGJEEDO)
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
	public OBGAPBAFOKO Clone()
	{
		return new OBGAPBAFOKO(this);
	}

	[DebuggerNonUserCode]
	public OBGAPBAFOKO()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OBGAPBAFOKO);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OBGAPBAFOKO FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public OBGAPBAFOKO(OBGAPBAFOKO FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
