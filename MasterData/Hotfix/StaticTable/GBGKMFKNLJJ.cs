using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GBGKMFKNLJJ : global::LINLNMOMNGG<FIKAHCPFBDP>, IMessage<GBGKMFKNLJJ>, IMessage, IEquatable<GBGKMFKNLJJ>, IDeepCloneable<GBGKMFKNLJJ>
{
	private static readonly MessageParser<GBGKMFKNLJJ> MMNJJHHIGGP = new MessageParser<GBGKMFKNLJJ>(() => new GBGKMFKNLJJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FIKAHCPFBDP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FIKAHCPFBDP.IDHIIDONIOL);

	private readonly RepeatedField<FIKAHCPFBDP> LOMMLHFDEBO = new RepeatedField<FIKAHCPFBDP>();

	[DebuggerNonUserCode]
	public static MessageParser<GBGKMFKNLJJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsExclusiveWeaponTaskReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FIKAHCPFBDP> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GBGKMFKNLJJ);
	}

	public override RepeatedField<FIKAHCPFBDP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public GBGKMFKNLJJ Clone()
	{
		return new GBGKMFKNLJJ(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GBGKMFKNLJJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public GBGKMFKNLJJ(GBGKMFKNLJJ FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(GBGKMFKNLJJ FAGMGGJEEDO)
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
	public GBGKMFKNLJJ()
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
