using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BEOFOCPPFKE : global::LINLNMOMNGG<AHPAGPPCMDF>, IMessage<BEOFOCPPFKE>, IMessage, IEquatable<BEOFOCPPFKE>, IDeepCloneable<BEOFOCPPFKE>
{
	private static readonly MessageParser<BEOFOCPPFKE> MMNJJHHIGGP = new MessageParser<BEOFOCPPFKE>(() => new BEOFOCPPFKE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AHPAGPPCMDF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AHPAGPPCMDF.IDHIIDONIOL);

	private readonly RepeatedField<AHPAGPPCMDF> LOMMLHFDEBO = new RepeatedField<AHPAGPPCMDF>();

	[DebuggerNonUserCode]
	public static MessageParser<BEOFOCPPFKE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => FightingCapacityReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AHPAGPPCMDF> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<AHPAGPPCMDF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public BEOFOCPPFKE(BEOFOCPPFKE FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(BEOFOCPPFKE FAGMGGJEEDO)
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
	public void MergeFrom(BEOFOCPPFKE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BEOFOCPPFKE);
	}

	[DebuggerNonUserCode]
	public BEOFOCPPFKE()
	{
	}

	[DebuggerNonUserCode]
	public BEOFOCPPFKE Clone()
	{
		return new BEOFOCPPFKE(this);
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
	public override string ToString()
	{
		return string.Empty;
	}
}
