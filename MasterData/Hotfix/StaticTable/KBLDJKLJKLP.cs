using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KBLDJKLJKLP : global::LINLNMOMNGG<DNGDDNEFBIL>, IMessage<KBLDJKLJKLP>, IMessage, IEquatable<KBLDJKLJKLP>, IDeepCloneable<KBLDJKLJKLP>
{
	private static readonly MessageParser<KBLDJKLJKLP> MMNJJHHIGGP = new MessageParser<KBLDJKLJKLP>(() => new KBLDJKLJKLP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DNGDDNEFBIL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DNGDDNEFBIL.IDHIIDONIOL);

	private readonly RepeatedField<DNGDDNEFBIL> LOMMLHFDEBO = new RepeatedField<DNGDDNEFBIL>();

	[DebuggerNonUserCode]
	public static MessageParser<KBLDJKLJKLP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MotorcycleTrackPointReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DNGDDNEFBIL> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<DNGDDNEFBIL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public KBLDJKLJKLP Clone()
	{
		return new KBLDJKLJKLP(this);
	}

	[DebuggerNonUserCode]
	public KBLDJKLJKLP()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KBLDJKLJKLP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
	public bool Equals(KBLDJKLJKLP FAGMGGJEEDO)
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
	public KBLDJKLJKLP(KBLDJKLJKLP FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KBLDJKLJKLP);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
