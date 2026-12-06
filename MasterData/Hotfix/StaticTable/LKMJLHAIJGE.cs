using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LKMJLHAIJGE : global::LINLNMOMNGG<JELMCMDFCLC>, IMessage<LKMJLHAIJGE>, IMessage, IEquatable<LKMJLHAIJGE>, IDeepCloneable<LKMJLHAIJGE>
{
	private static readonly MessageParser<LKMJLHAIJGE> MMNJJHHIGGP = new MessageParser<LKMJLHAIJGE>(() => new LKMJLHAIJGE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JELMCMDFCLC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JELMCMDFCLC.IDHIIDONIOL);

	private readonly RepeatedField<JELMCMDFCLC> LOMMLHFDEBO = new RepeatedField<JELMCMDFCLC>();

	[DebuggerNonUserCode]
	public static MessageParser<LKMJLHAIJGE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SkinTypeReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JELMCMDFCLC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(LKMJLHAIJGE FAGMGGJEEDO)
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
	public LKMJLHAIJGE()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LKMJLHAIJGE);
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
	public LKMJLHAIJGE(LKMJLHAIJGE FAGMGGJEEDO)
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
	public bool Equals(LKMJLHAIJGE FAGMGGJEEDO)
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
	public LKMJLHAIJGE Clone()
	{
		return new LKMJLHAIJGE(this);
	}

	public override RepeatedField<JELMCMDFCLC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
