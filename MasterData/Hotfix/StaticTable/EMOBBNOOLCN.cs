using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EMOBBNOOLCN : global::LINLNMOMNGG<PHFHLPOCEAP>, IMessage<EMOBBNOOLCN>, IMessage, IEquatable<EMOBBNOOLCN>, IDeepCloneable<EMOBBNOOLCN>
{
	private static readonly MessageParser<EMOBBNOOLCN> MMNJJHHIGGP = new MessageParser<EMOBBNOOLCN>(() => new EMOBBNOOLCN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PHFHLPOCEAP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PHFHLPOCEAP.IDHIIDONIOL);

	private readonly RepeatedField<PHFHLPOCEAP> LOMMLHFDEBO = new RepeatedField<PHFHLPOCEAP>();

	[DebuggerNonUserCode]
	public static MessageParser<EMOBBNOOLCN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PersonalInformationGlobalConfigReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PHFHLPOCEAP> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(EMOBBNOOLCN FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as EMOBBNOOLCN);
	}

	[DebuggerNonUserCode]
	public EMOBBNOOLCN(EMOBBNOOLCN FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<PHFHLPOCEAP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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

	[DebuggerNonUserCode]
	public EMOBBNOOLCN Clone()
	{
		return new EMOBBNOOLCN(this);
	}

	[DebuggerNonUserCode]
	public EMOBBNOOLCN()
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
	public void MergeFrom(EMOBBNOOLCN FAGMGGJEEDO)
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
}
