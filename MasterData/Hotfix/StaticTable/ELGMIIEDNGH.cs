using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ELGMIIEDNGH : global::LINLNMOMNGG<BLMKKJIPPGI>, IMessage<ELGMIIEDNGH>, IMessage, IEquatable<ELGMIIEDNGH>, IDeepCloneable<ELGMIIEDNGH>
{
	private static readonly MessageParser<ELGMIIEDNGH> MMNJJHHIGGP = new MessageParser<ELGMIIEDNGH>(() => new ELGMIIEDNGH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BLMKKJIPPGI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BLMKKJIPPGI.IDHIIDONIOL);

	private readonly RepeatedField<BLMKKJIPPGI> LOMMLHFDEBO = new RepeatedField<BLMKKJIPPGI>();

	[DebuggerNonUserCode]
	public static MessageParser<ELGMIIEDNGH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BackActivityNavigationReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BLMKKJIPPGI> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public ELGMIIEDNGH Clone()
	{
		return new ELGMIIEDNGH(this);
	}

	[DebuggerNonUserCode]
	public ELGMIIEDNGH()
	{
	}

	[DebuggerNonUserCode]
	public ELGMIIEDNGH(ELGMIIEDNGH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ELGMIIEDNGH);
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(ELGMIIEDNGH FAGMGGJEEDO)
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
	public void MergeFrom(ELGMIIEDNGH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<BLMKKJIPPGI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
