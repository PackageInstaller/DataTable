using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KNOJDPKFNBN : global::LINLNMOMNGG<CLHIMHMHKJI>, IMessage<KNOJDPKFNBN>, IMessage, IEquatable<KNOJDPKFNBN>, IDeepCloneable<KNOJDPKFNBN>
{
	private static readonly MessageParser<KNOJDPKFNBN> MMNJJHHIGGP = new MessageParser<KNOJDPKFNBN>(() => new KNOJDPKFNBN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CLHIMHMHKJI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CLHIMHMHKJI.IDHIIDONIOL);

	private readonly RepeatedField<CLHIMHMHKJI> LOMMLHFDEBO = new RepeatedField<CLHIMHMHKJI>();

	[DebuggerNonUserCode]
	public static MessageParser<KNOJDPKFNBN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Rouge2ShopReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CLHIMHMHKJI> MDOEPDEILIN => LOMMLHFDEBO;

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
	public KNOJDPKFNBN(KNOJDPKFNBN FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public KNOJDPKFNBN()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(KNOJDPKFNBN FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as KNOJDPKFNBN);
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

	public override RepeatedField<CLHIMHMHKJI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public KNOJDPKFNBN Clone()
	{
		return new KNOJDPKFNBN(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KNOJDPKFNBN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
