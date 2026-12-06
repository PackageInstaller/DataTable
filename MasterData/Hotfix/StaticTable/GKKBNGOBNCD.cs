using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GKKBNGOBNCD : global::LINLNMOMNGG<HCOGKGGKCIM>, IMessage<GKKBNGOBNCD>, IMessage, IEquatable<GKKBNGOBNCD>, IDeepCloneable<GKKBNGOBNCD>
{
	private static readonly MessageParser<GKKBNGOBNCD> MMNJJHHIGGP = new MessageParser<GKKBNGOBNCD>(() => new GKKBNGOBNCD());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HCOGKGGKCIM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HCOGKGGKCIM.IDHIIDONIOL);

	private readonly RepeatedField<HCOGKGGKCIM> LOMMLHFDEBO = new RepeatedField<HCOGKGGKCIM>();

	[DebuggerNonUserCode]
	public static MessageParser<GKKBNGOBNCD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsTechLevelReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HCOGKGGKCIM> MDOEPDEILIN => LOMMLHFDEBO;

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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GKKBNGOBNCD);
	}

	[DebuggerNonUserCode]
	public GKKBNGOBNCD Clone()
	{
		return new GKKBNGOBNCD(this);
	}

	public override RepeatedField<HCOGKGGKCIM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GKKBNGOBNCD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(GKKBNGOBNCD FAGMGGJEEDO)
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
	public GKKBNGOBNCD()
	{
	}

	[DebuggerNonUserCode]
	public GKKBNGOBNCD(GKKBNGOBNCD FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
