using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MIEPBCOPJCC : global::LINLNMOMNGG<KGCPOOAEMMG>, IMessage<MIEPBCOPJCC>, IMessage, IEquatable<MIEPBCOPJCC>, IDeepCloneable<MIEPBCOPJCC>
{
	private static readonly MessageParser<MIEPBCOPJCC> MMNJJHHIGGP = new MessageParser<MIEPBCOPJCC>(() => new MIEPBCOPJCC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KGCPOOAEMMG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KGCPOOAEMMG.IDHIIDONIOL);

	private readonly RepeatedField<KGCPOOAEMMG> LOMMLHFDEBO = new RepeatedField<KGCPOOAEMMG>();

	[DebuggerNonUserCode]
	public static MessageParser<MIEPBCOPJCC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LoadingTipsReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KGCPOOAEMMG> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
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

	public override RepeatedField<KGCPOOAEMMG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MIEPBCOPJCC);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MIEPBCOPJCC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public MIEPBCOPJCC Clone()
	{
		return new MIEPBCOPJCC(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public MIEPBCOPJCC(MIEPBCOPJCC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(MIEPBCOPJCC FAGMGGJEEDO)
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
	public MIEPBCOPJCC()
	{
	}
}
