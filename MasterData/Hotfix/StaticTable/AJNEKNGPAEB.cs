using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AJNEKNGPAEB : global::LINLNMOMNGG<EPKCLGJDHJM>, IMessage<AJNEKNGPAEB>, IMessage, IEquatable<AJNEKNGPAEB>, IDeepCloneable<AJNEKNGPAEB>
{
	private static readonly MessageParser<AJNEKNGPAEB> MMNJJHHIGGP = new MessageParser<AJNEKNGPAEB>(() => new AJNEKNGPAEB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EPKCLGJDHJM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EPKCLGJDHJM.IDHIIDONIOL);

	private readonly RepeatedField<EPKCLGJDHJM> LOMMLHFDEBO = new RepeatedField<EPKCLGJDHJM>();

	[DebuggerNonUserCode]
	public static MessageParser<AJNEKNGPAEB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsModelConfigReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EPKCLGJDHJM> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<EPKCLGJDHJM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AJNEKNGPAEB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public AJNEKNGPAEB()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public AJNEKNGPAEB Clone()
	{
		return new AJNEKNGPAEB(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(AJNEKNGPAEB FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as AJNEKNGPAEB);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public AJNEKNGPAEB(AJNEKNGPAEB FAGMGGJEEDO)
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
}
