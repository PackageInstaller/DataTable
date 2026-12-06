using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OBKIFAGPLOD : global::LINLNMOMNGG<NPJOBKMCFKI>, IMessage<OBKIFAGPLOD>, IMessage, IEquatable<OBKIFAGPLOD>, IDeepCloneable<OBKIFAGPLOD>
{
	private static readonly MessageParser<OBKIFAGPLOD> MMNJJHHIGGP = new MessageParser<OBKIFAGPLOD>(() => new OBKIFAGPLOD());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NPJOBKMCFKI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NPJOBKMCFKI.IDHIIDONIOL);

	private readonly RepeatedField<NPJOBKMCFKI> LOMMLHFDEBO = new RepeatedField<NPJOBKMCFKI>();

	[DebuggerNonUserCode]
	public static MessageParser<OBKIFAGPLOD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovResultConfigReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NPJOBKMCFKI> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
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
	public OBKIFAGPLOD(OBKIFAGPLOD FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OBKIFAGPLOD);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OBKIFAGPLOD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(OBKIFAGPLOD FAGMGGJEEDO)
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
	public OBKIFAGPLOD Clone()
	{
		return new OBKIFAGPLOD(this);
	}

	[DebuggerNonUserCode]
	public OBKIFAGPLOD()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<NPJOBKMCFKI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
