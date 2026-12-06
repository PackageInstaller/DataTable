using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HADJLGMDADL : global::LINLNMOMNGG<KKEDKPEFFHM>, IMessage<HADJLGMDADL>, IMessage, IEquatable<HADJLGMDADL>, IDeepCloneable<HADJLGMDADL>
{
	private static readonly MessageParser<HADJLGMDADL> MMNJJHHIGGP = new MessageParser<HADJLGMDADL>(() => new HADJLGMDADL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KKEDKPEFFHM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KKEDKPEFFHM.IDHIIDONIOL);

	private readonly RepeatedField<KKEDKPEFFHM> LOMMLHFDEBO = new RepeatedField<KKEDKPEFFHM>();

	[DebuggerNonUserCode]
	public static MessageParser<HADJLGMDADL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CashGradeReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KKEDKPEFFHM> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<KKEDKPEFFHM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public HADJLGMDADL Clone()
	{
		return new HADJLGMDADL(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(HADJLGMDADL FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HADJLGMDADL);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HADJLGMDADL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public HADJLGMDADL(HADJLGMDADL FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public HADJLGMDADL()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
