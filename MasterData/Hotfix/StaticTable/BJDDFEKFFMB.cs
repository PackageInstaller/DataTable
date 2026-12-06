using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BJDDFEKFFMB : global::LINLNMOMNGG<CHHNBGHOLJJ>, IMessage<BJDDFEKFFMB>, IMessage, IEquatable<BJDDFEKFFMB>, IDeepCloneable<BJDDFEKFFMB>
{
	private static readonly MessageParser<BJDDFEKFFMB> MMNJJHHIGGP = new MessageParser<BJDDFEKFFMB>(() => new BJDDFEKFFMB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CHHNBGHOLJJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CHHNBGHOLJJ.IDHIIDONIOL);

	private readonly RepeatedField<CHHNBGHOLJJ> LOMMLHFDEBO = new RepeatedField<CHHNBGHOLJJ>();

	[DebuggerNonUserCode]
	public static MessageParser<BJDDFEKFFMB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventMiniProgramReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CHHNBGHOLJJ> MDOEPDEILIN => LOMMLHFDEBO;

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
	public BJDDFEKFFMB(BJDDFEKFFMB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<CHHNBGHOLJJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public BJDDFEKFFMB()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BJDDFEKFFMB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public BJDDFEKFFMB Clone()
	{
		return new BJDDFEKFFMB(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(BJDDFEKFFMB FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BJDDFEKFFMB);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
