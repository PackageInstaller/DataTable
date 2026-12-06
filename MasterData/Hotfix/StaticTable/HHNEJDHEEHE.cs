using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HHNEJDHEEHE : global::LINLNMOMNGG<OLLKCJPJHII>, IMessage<HHNEJDHEEHE>, IMessage, IEquatable<HHNEJDHEEHE>, IDeepCloneable<HHNEJDHEEHE>
{
	private static readonly MessageParser<HHNEJDHEEHE> MMNJJHHIGGP = new MessageParser<HHNEJDHEEHE>(() => new HHNEJDHEEHE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OLLKCJPJHII> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OLLKCJPJHII.IDHIIDONIOL);

	private readonly RepeatedField<OLLKCJPJHII> LOMMLHFDEBO = new RepeatedField<OLLKCJPJHII>();

	[DebuggerNonUserCode]
	public static MessageParser<HHNEJDHEEHE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Rouge2EntranceReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OLLKCJPJHII> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(HHNEJDHEEHE FAGMGGJEEDO)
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
	public HHNEJDHEEHE()
	{
	}

	public override RepeatedField<OLLKCJPJHII> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HHNEJDHEEHE);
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
	public HHNEJDHEEHE Clone()
	{
		return new HHNEJDHEEHE(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HHNEJDHEEHE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public HHNEJDHEEHE(HHNEJDHEEHE FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}
}
