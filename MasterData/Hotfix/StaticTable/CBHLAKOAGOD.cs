using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CBHLAKOAGOD : global::LINLNMOMNGG<JGBLHODACKO>, IMessage<CBHLAKOAGOD>, IMessage, IEquatable<CBHLAKOAGOD>, IDeepCloneable<CBHLAKOAGOD>
{
	private static readonly MessageParser<CBHLAKOAGOD> MMNJJHHIGGP = new MessageParser<CBHLAKOAGOD>(() => new CBHLAKOAGOD());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JGBLHODACKO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JGBLHODACKO.IDHIIDONIOL);

	private readonly RepeatedField<JGBLHODACKO> LOMMLHFDEBO = new RepeatedField<JGBLHODACKO>();

	[DebuggerNonUserCode]
	public static MessageParser<CBHLAKOAGOD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyCookWildcardReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JGBLHODACKO> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public CBHLAKOAGOD Clone()
	{
		return new CBHLAKOAGOD(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CBHLAKOAGOD);
	}

	public override RepeatedField<JGBLHODACKO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public CBHLAKOAGOD(CBHLAKOAGOD FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public CBHLAKOAGOD()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CBHLAKOAGOD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(CBHLAKOAGOD FAGMGGJEEDO)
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
