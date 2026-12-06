using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KAIHDJEMCBO : global::LINLNMOMNGG<KCJOPGJEPAG>, IMessage<KAIHDJEMCBO>, IMessage, IEquatable<KAIHDJEMCBO>, IDeepCloneable<KAIHDJEMCBO>
{
	private static readonly MessageParser<KAIHDJEMCBO> MMNJJHHIGGP = new MessageParser<KAIHDJEMCBO>(() => new KAIHDJEMCBO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KCJOPGJEPAG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KCJOPGJEPAG.IDHIIDONIOL);

	private readonly RepeatedField<KCJOPGJEPAG> LOMMLHFDEBO = new RepeatedField<KCJOPGJEPAG>();

	[DebuggerNonUserCode]
	public static MessageParser<KAIHDJEMCBO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventWorldbossMissionReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KCJOPGJEPAG> MDOEPDEILIN => LOMMLHFDEBO;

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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public KAIHDJEMCBO Clone()
	{
		return new KAIHDJEMCBO(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(KAIHDJEMCBO FAGMGGJEEDO)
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
	public KAIHDJEMCBO()
	{
	}

	public override RepeatedField<KCJOPGJEPAG> GHMPEKMPECH()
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
	public KAIHDJEMCBO(KAIHDJEMCBO FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KAIHDJEMCBO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KAIHDJEMCBO);
	}
}
