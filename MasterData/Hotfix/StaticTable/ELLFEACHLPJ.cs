using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ELLFEACHLPJ : global::LINLNMOMNGG<CKEOENKEELH>, IMessage<ELLFEACHLPJ>, IMessage, IEquatable<ELLFEACHLPJ>, IDeepCloneable<ELLFEACHLPJ>
{
	private static readonly MessageParser<ELLFEACHLPJ> MMNJJHHIGGP = new MessageParser<ELLFEACHLPJ>(() => new ELLFEACHLPJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CKEOENKEELH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CKEOENKEELH.IDHIIDONIOL);

	private readonly RepeatedField<CKEOENKEELH> LOMMLHFDEBO = new RepeatedField<CKEOENKEELH>();

	[DebuggerNonUserCode]
	public static MessageParser<ELLFEACHLPJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SystemDarkovPptReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CKEOENKEELH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public ELLFEACHLPJ Clone()
	{
		return new ELLFEACHLPJ(this);
	}

	public override RepeatedField<CKEOENKEELH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ELLFEACHLPJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public ELLFEACHLPJ()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ELLFEACHLPJ);
	}

	[DebuggerNonUserCode]
	public ELLFEACHLPJ(ELLFEACHLPJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public bool Equals(ELLFEACHLPJ FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
