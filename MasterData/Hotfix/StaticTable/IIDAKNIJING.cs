using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IIDAKNIJING : global::LINLNMOMNGG<FCBLEOHLHAC>, IMessage<IIDAKNIJING>, IMessage, IEquatable<IIDAKNIJING>, IDeepCloneable<IIDAKNIJING>
{
	private static readonly MessageParser<IIDAKNIJING> MMNJJHHIGGP = new MessageParser<IIDAKNIJING>(() => new IIDAKNIJING());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FCBLEOHLHAC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FCBLEOHLHAC.IDHIIDONIOL);

	private readonly RepeatedField<FCBLEOHLHAC> LOMMLHFDEBO = new RepeatedField<FCBLEOHLHAC>();

	[DebuggerNonUserCode]
	public static MessageParser<IIDAKNIJING> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChessStageSchemeReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FCBLEOHLHAC> MDOEPDEILIN => LOMMLHFDEBO;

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
	public bool Equals(IIDAKNIJING FAGMGGJEEDO)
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
	public IIDAKNIJING Clone()
	{
		return new IIDAKNIJING(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IIDAKNIJING FAGMGGJEEDO)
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
	public IIDAKNIJING()
	{
	}

	[DebuggerNonUserCode]
	public IIDAKNIJING(IIDAKNIJING FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<FCBLEOHLHAC> GHMPEKMPECH()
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IIDAKNIJING);
	}
}
