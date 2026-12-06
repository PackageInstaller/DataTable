using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NLOMNHMPBAM : global::LINLNMOMNGG<FPBLHLODEAN>, IMessage<NLOMNHMPBAM>, IMessage, IEquatable<NLOMNHMPBAM>, IDeepCloneable<NLOMNHMPBAM>
{
	private static readonly MessageParser<NLOMNHMPBAM> MMNJJHHIGGP = new MessageParser<NLOMNHMPBAM>(() => new NLOMNHMPBAM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FPBLHLODEAN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FPBLHLODEAN.IDHIIDONIOL);

	private readonly RepeatedField<FPBLHLODEAN> LOMMLHFDEBO = new RepeatedField<FPBLHLODEAN>();

	[DebuggerNonUserCode]
	public static MessageParser<NLOMNHMPBAM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StspSettingReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FPBLHLODEAN> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<FPBLHLODEAN> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public NLOMNHMPBAM(NLOMNHMPBAM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public NLOMNHMPBAM Clone()
	{
		return new NLOMNHMPBAM(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(NLOMNHMPBAM FAGMGGJEEDO)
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
	public NLOMNHMPBAM()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NLOMNHMPBAM);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NLOMNHMPBAM FAGMGGJEEDO)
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
}
