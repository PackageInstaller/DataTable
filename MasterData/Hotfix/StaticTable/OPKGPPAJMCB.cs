using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OPKGPPAJMCB : global::LINLNMOMNGG<FPGGECHAJBO>, IMessage<OPKGPPAJMCB>, IMessage, IEquatable<OPKGPPAJMCB>, IDeepCloneable<OPKGPPAJMCB>
{
	private static readonly MessageParser<OPKGPPAJMCB> MMNJJHHIGGP = new MessageParser<OPKGPPAJMCB>(() => new OPKGPPAJMCB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FPGGECHAJBO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FPGGECHAJBO.IDHIIDONIOL);

	private readonly RepeatedField<FPGGECHAJBO> LOMMLHFDEBO = new RepeatedField<FPGGECHAJBO>();

	[DebuggerNonUserCode]
	public static MessageParser<OPKGPPAJMCB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CardflipStarReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FPGGECHAJBO> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public OPKGPPAJMCB Clone()
	{
		return new OPKGPPAJMCB(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OPKGPPAJMCB FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public OPKGPPAJMCB(OPKGPPAJMCB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<FPGGECHAJBO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public OPKGPPAJMCB()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(OPKGPPAJMCB FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as OPKGPPAJMCB);
	}
}
