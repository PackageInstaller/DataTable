using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DPHCIGGHAHP : global::LINLNMOMNGG<KDPPMAONHIK>, IMessage<DPHCIGGHAHP>, IMessage, IEquatable<DPHCIGGHAHP>, IDeepCloneable<DPHCIGGHAHP>
{
	private static readonly MessageParser<DPHCIGGHAHP> MMNJJHHIGGP = new MessageParser<DPHCIGGHAHP>(() => new DPHCIGGHAHP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KDPPMAONHIK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KDPPMAONHIK.IDHIIDONIOL);

	private readonly RepeatedField<KDPPMAONHIK> LOMMLHFDEBO = new RepeatedField<KDPPMAONHIK>();

	[DebuggerNonUserCode]
	public static MessageParser<DPHCIGGHAHP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RogueShopSellCofigReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KDPPMAONHIK> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DPHCIGGHAHP);
	}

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
	public bool Equals(DPHCIGGHAHP FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public DPHCIGGHAHP()
	{
	}

	[DebuggerNonUserCode]
	public DPHCIGGHAHP(DPHCIGGHAHP FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DPHCIGGHAHP FAGMGGJEEDO)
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
	public DPHCIGGHAHP Clone()
	{
		return new DPHCIGGHAHP(this);
	}

	public override RepeatedField<KDPPMAONHIK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
