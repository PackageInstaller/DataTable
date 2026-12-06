using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MIAODFBAMIB : global::LINLNMOMNGG<OECBDBAFMAH>, IMessage<MIAODFBAMIB>, IMessage, IEquatable<MIAODFBAMIB>, IDeepCloneable<MIAODFBAMIB>
{
	private static readonly MessageParser<MIAODFBAMIB> MMNJJHHIGGP = new MessageParser<MIAODFBAMIB>(() => new MIAODFBAMIB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OECBDBAFMAH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OECBDBAFMAH.IDHIIDONIOL);

	private readonly RepeatedField<OECBDBAFMAH> LOMMLHFDEBO = new RepeatedField<OECBDBAFMAH>();

	[DebuggerNonUserCode]
	public static MessageParser<MIAODFBAMIB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ModProbabilityShowReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OECBDBAFMAH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public MIAODFBAMIB Clone()
	{
		return new MIAODFBAMIB(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(MIAODFBAMIB FAGMGGJEEDO)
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

	public override RepeatedField<OECBDBAFMAH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public MIAODFBAMIB(MIAODFBAMIB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public MIAODFBAMIB()
	{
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
	public void MergeFrom(MIAODFBAMIB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MIAODFBAMIB);
	}
}
