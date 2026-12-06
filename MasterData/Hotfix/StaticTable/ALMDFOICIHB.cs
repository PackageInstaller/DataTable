using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ALMDFOICIHB : global::LINLNMOMNGG<KHBKEKOODOE>, IMessage<ALMDFOICIHB>, IMessage, IEquatable<ALMDFOICIHB>, IDeepCloneable<ALMDFOICIHB>
{
	private static readonly MessageParser<ALMDFOICIHB> MMNJJHHIGGP = new MessageParser<ALMDFOICIHB>(() => new ALMDFOICIHB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KHBKEKOODOE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KHBKEKOODOE.IDHIIDONIOL);

	private readonly RepeatedField<KHBKEKOODOE> LOMMLHFDEBO = new RepeatedField<KHBKEKOODOE>();

	[DebuggerNonUserCode]
	public static MessageParser<ALMDFOICIHB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DzIngameFactoryReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KHBKEKOODOE> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public ALMDFOICIHB()
	{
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public ALMDFOICIHB Clone()
	{
		return new ALMDFOICIHB(this);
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
	public bool Equals(ALMDFOICIHB FAGMGGJEEDO)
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
	public ALMDFOICIHB(ALMDFOICIHB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ALMDFOICIHB);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ALMDFOICIHB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<KHBKEKOODOE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
