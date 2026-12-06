using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FDHLCPPDFAJ : global::LINLNMOMNGG<GCHJFNAHLGD>, IMessage<FDHLCPPDFAJ>, IMessage, IEquatable<FDHLCPPDFAJ>, IDeepCloneable<FDHLCPPDFAJ>
{
	private static readonly MessageParser<FDHLCPPDFAJ> MMNJJHHIGGP = new MessageParser<FDHLCPPDFAJ>(() => new FDHLCPPDFAJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GCHJFNAHLGD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GCHJFNAHLGD.IDHIIDONIOL);

	private readonly RepeatedField<GCHJFNAHLGD> LOMMLHFDEBO = new RepeatedField<GCHJFNAHLGD>();

	[DebuggerNonUserCode]
	public static MessageParser<FDHLCPPDFAJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LanguageWeaponElementReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GCHJFNAHLGD> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public FDHLCPPDFAJ Clone()
	{
		return new FDHLCPPDFAJ(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FDHLCPPDFAJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(FDHLCPPDFAJ FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public FDHLCPPDFAJ(FDHLCPPDFAJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FDHLCPPDFAJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<GCHJFNAHLGD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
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
	public FDHLCPPDFAJ()
	{
	}
}
