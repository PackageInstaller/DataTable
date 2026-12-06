using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HKJBOMKCOFE : global::LINLNMOMNGG<OHEEHDILKCE>, IMessage<HKJBOMKCOFE>, IMessage, IEquatable<HKJBOMKCOFE>, IDeepCloneable<HKJBOMKCOFE>
{
	private static readonly MessageParser<HKJBOMKCOFE> MMNJJHHIGGP = new MessageParser<HKJBOMKCOFE>(() => new HKJBOMKCOFE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OHEEHDILKCE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OHEEHDILKCE.IDHIIDONIOL);

	private readonly RepeatedField<OHEEHDILKCE> LOMMLHFDEBO = new RepeatedField<OHEEHDILKCE>();

	[DebuggerNonUserCode]
	public static MessageParser<HKJBOMKCOFE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsEndgameProtocolEffectReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OHEEHDILKCE> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public HKJBOMKCOFE()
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
	public HKJBOMKCOFE Clone()
	{
		return new HKJBOMKCOFE(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(HKJBOMKCOFE FAGMGGJEEDO)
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
	public void MergeFrom(HKJBOMKCOFE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public HKJBOMKCOFE(HKJBOMKCOFE FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HKJBOMKCOFE);
	}

	public override RepeatedField<OHEEHDILKCE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
