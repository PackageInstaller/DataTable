using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AOFDBCCENII : global::LINLNMOMNGG<EPNAAAKLIGB>, IMessage<AOFDBCCENII>, IMessage, IEquatable<AOFDBCCENII>, IDeepCloneable<AOFDBCCENII>
{
	private static readonly MessageParser<AOFDBCCENII> MMNJJHHIGGP = new MessageParser<AOFDBCCENII>(() => new AOFDBCCENII());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EPNAAAKLIGB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EPNAAAKLIGB.IDHIIDONIOL);

	private readonly RepeatedField<EPNAAAKLIGB> LOMMLHFDEBO = new RepeatedField<EPNAAAKLIGB>();

	[DebuggerNonUserCode]
	public static MessageParser<AOFDBCCENII> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AfkAssistantReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EPNAAAKLIGB> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AOFDBCCENII FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AOFDBCCENII);
	}

	[DebuggerNonUserCode]
	public AOFDBCCENII Clone()
	{
		return new AOFDBCCENII(this);
	}

	[DebuggerNonUserCode]
	public AOFDBCCENII(AOFDBCCENII FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public AOFDBCCENII()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(AOFDBCCENII FAGMGGJEEDO)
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

	public override RepeatedField<EPNAAAKLIGB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
