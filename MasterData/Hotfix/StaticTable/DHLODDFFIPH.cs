using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DHLODDFFIPH : global::LINLNMOMNGG<KACFPMJMCIL>, IMessage<DHLODDFFIPH>, IMessage, IEquatable<DHLODDFFIPH>, IDeepCloneable<DHLODDFFIPH>
{
	private static readonly MessageParser<DHLODDFFIPH> MMNJJHHIGGP = new MessageParser<DHLODDFFIPH>(() => new DHLODDFFIPH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KACFPMJMCIL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KACFPMJMCIL.IDHIIDONIOL);

	private readonly RepeatedField<KACFPMJMCIL> LOMMLHFDEBO = new RepeatedField<KACFPMJMCIL>();

	[DebuggerNonUserCode]
	public static MessageParser<DHLODDFFIPH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChessResultReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KACFPMJMCIL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public DHLODDFFIPH Clone()
	{
		return new DHLODDFFIPH(this);
	}

	[DebuggerNonUserCode]
	public DHLODDFFIPH()
	{
	}

	[DebuggerNonUserCode]
	public DHLODDFFIPH(DHLODDFFIPH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DHLODDFFIPH);
	}

	public override RepeatedField<KACFPMJMCIL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(DHLODDFFIPH FAGMGGJEEDO)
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
	public void MergeFrom(DHLODDFFIPH FAGMGGJEEDO)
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
}
