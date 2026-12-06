using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class POBLMLPKOBD : global::LINLNMOMNGG<GOEMLKCINMI>, IMessage<POBLMLPKOBD>, IMessage, IEquatable<POBLMLPKOBD>, IDeepCloneable<POBLMLPKOBD>
{
	private static readonly MessageParser<POBLMLPKOBD> MMNJJHHIGGP = new MessageParser<POBLMLPKOBD>(() => new POBLMLPKOBD());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GOEMLKCINMI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GOEMLKCINMI.IDHIIDONIOL);

	private readonly RepeatedField<GOEMLKCINMI> LOMMLHFDEBO = new RepeatedField<GOEMLKCINMI>();

	[DebuggerNonUserCode]
	public static MessageParser<POBLMLPKOBD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SystemVersionOpenReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GOEMLKCINMI> MDOEPDEILIN => LOMMLHFDEBO;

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
	public POBLMLPKOBD()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(POBLMLPKOBD FAGMGGJEEDO)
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
	public void MergeFrom(POBLMLPKOBD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public POBLMLPKOBD Clone()
	{
		return new POBLMLPKOBD(this);
	}

	public override RepeatedField<GOEMLKCINMI> GHMPEKMPECH()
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as POBLMLPKOBD);
	}

	[DebuggerNonUserCode]
	public POBLMLPKOBD(POBLMLPKOBD FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
