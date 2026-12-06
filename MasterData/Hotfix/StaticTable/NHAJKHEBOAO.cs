using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NHAJKHEBOAO : global::LINLNMOMNGG<IKGBOHOFDOP>, IMessage<NHAJKHEBOAO>, IMessage, IEquatable<NHAJKHEBOAO>, IDeepCloneable<NHAJKHEBOAO>
{
	private static readonly MessageParser<NHAJKHEBOAO> MMNJJHHIGGP = new MessageParser<NHAJKHEBOAO>(() => new NHAJKHEBOAO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IKGBOHOFDOP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IKGBOHOFDOP.IDHIIDONIOL);

	private readonly RepeatedField<IKGBOHOFDOP> LOMMLHFDEBO = new RepeatedField<IKGBOHOFDOP>();

	[DebuggerNonUserCode]
	public static MessageParser<NHAJKHEBOAO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StoreExchangeShoppingcartReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IKGBOHOFDOP> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NHAJKHEBOAO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public NHAJKHEBOAO(NHAJKHEBOAO FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<IKGBOHOFDOP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public NHAJKHEBOAO()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(NHAJKHEBOAO FAGMGGJEEDO)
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
	public NHAJKHEBOAO Clone()
	{
		return new NHAJKHEBOAO(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NHAJKHEBOAO);
	}
}
