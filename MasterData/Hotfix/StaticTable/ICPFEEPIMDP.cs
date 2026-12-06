using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ICPFEEPIMDP : global::LINLNMOMNGG<HLOLDIMHKNO>, IMessage<ICPFEEPIMDP>, IMessage, IEquatable<ICPFEEPIMDP>, IDeepCloneable<ICPFEEPIMDP>
{
	private static readonly MessageParser<ICPFEEPIMDP> MMNJJHHIGGP = new MessageParser<ICPFEEPIMDP>(() => new ICPFEEPIMDP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HLOLDIMHKNO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HLOLDIMHKNO.IDHIIDONIOL);

	private readonly RepeatedField<HLOLDIMHKNO> LOMMLHFDEBO = new RepeatedField<HLOLDIMHKNO>();

	[DebuggerNonUserCode]
	public static MessageParser<ICPFEEPIMDP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ControlRoomTaskReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HLOLDIMHKNO> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<HLOLDIMHKNO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public void MergeFrom(ICPFEEPIMDP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public ICPFEEPIMDP Clone()
	{
		return new ICPFEEPIMDP(this);
	}

	[DebuggerNonUserCode]
	public ICPFEEPIMDP()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(ICPFEEPIMDP FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as ICPFEEPIMDP);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
	public ICPFEEPIMDP(ICPFEEPIMDP FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
