using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HMAKMODOANH : global::LINLNMOMNGG<POONAAGGGOL>, IMessage<HMAKMODOANH>, IMessage, IEquatable<HMAKMODOANH>, IDeepCloneable<HMAKMODOANH>
{
	private static readonly MessageParser<HMAKMODOANH> MMNJJHHIGGP = new MessageParser<HMAKMODOANH>(() => new HMAKMODOANH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<POONAAGGGOL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, POONAAGGGOL.IDHIIDONIOL);

	private readonly RepeatedField<POONAAGGGOL> LOMMLHFDEBO = new RepeatedField<POONAAGGGOL>();

	[DebuggerNonUserCode]
	public static MessageParser<HMAKMODOANH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimSynthesisTransferReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<POONAAGGGOL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public HMAKMODOANH Clone()
	{
		return new HMAKMODOANH(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HMAKMODOANH FAGMGGJEEDO)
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

	public override RepeatedField<POONAAGGGOL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public HMAKMODOANH()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
	public bool Equals(HMAKMODOANH FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as HMAKMODOANH);
	}

	[DebuggerNonUserCode]
	public HMAKMODOANH(HMAKMODOANH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
