using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JCMLMLLFLFB : global::LINLNMOMNGG<NEPDGMONNAO>, IMessage<JCMLMLLFLFB>, IMessage, IEquatable<JCMLMLLFLFB>, IDeepCloneable<JCMLMLLFLFB>
{
	private static readonly MessageParser<JCMLMLLFLFB> MMNJJHHIGGP = new MessageParser<JCMLMLLFLFB>(() => new JCMLMLLFLFB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NEPDGMONNAO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NEPDGMONNAO.IDHIIDONIOL);

	private readonly RepeatedField<NEPDGMONNAO> LOMMLHFDEBO = new RepeatedField<NEPDGMONNAO>();

	[DebuggerNonUserCode]
	public static MessageParser<JCMLMLLFLFB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Rouge2BattlePoolReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NEPDGMONNAO> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public JCMLMLLFLFB()
	{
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
	public bool Equals(JCMLMLLFLFB FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as JCMLMLLFLFB);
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

	public override RepeatedField<NEPDGMONNAO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JCMLMLLFLFB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public JCMLMLLFLFB(JCMLMLLFLFB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public JCMLMLLFLFB Clone()
	{
		return new JCMLMLLFLFB(this);
	}
}
