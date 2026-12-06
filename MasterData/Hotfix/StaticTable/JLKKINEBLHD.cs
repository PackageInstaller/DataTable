using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JLKKINEBLHD : global::LINLNMOMNGG<KJJCMBGPOAE>, IMessage<JLKKINEBLHD>, IMessage, IEquatable<JLKKINEBLHD>, IDeepCloneable<JLKKINEBLHD>
{
	private static readonly MessageParser<JLKKINEBLHD> MMNJJHHIGGP = new MessageParser<JLKKINEBLHD>(() => new JLKKINEBLHD());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KJJCMBGPOAE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KJJCMBGPOAE.IDHIIDONIOL);

	private readonly RepeatedField<KJJCMBGPOAE> LOMMLHFDEBO = new RepeatedField<KJJCMBGPOAE>();

	[DebuggerNonUserCode]
	public static MessageParser<JLKKINEBLHD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SupportChipBaseChipReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KJJCMBGPOAE> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public JLKKINEBLHD()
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

	public override RepeatedField<KJJCMBGPOAE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JLKKINEBLHD FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public JLKKINEBLHD(JLKKINEBLHD FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(JLKKINEBLHD FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JLKKINEBLHD);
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
	public JLKKINEBLHD Clone()
	{
		return new JLKKINEBLHD(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
