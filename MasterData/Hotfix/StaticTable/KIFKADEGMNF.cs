using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KIFKADEGMNF : global::LINLNMOMNGG<KDOCKFEFFNH>, IMessage<KIFKADEGMNF>, IMessage, IEquatable<KIFKADEGMNF>, IDeepCloneable<KIFKADEGMNF>
{
	private static readonly MessageParser<KIFKADEGMNF> MMNJJHHIGGP = new MessageParser<KIFKADEGMNF>(() => new KIFKADEGMNF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KDOCKFEFFNH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KDOCKFEFFNH.IDHIIDONIOL);

	private readonly RepeatedField<KDOCKFEFFNH> LOMMLHFDEBO = new RepeatedField<KDOCKFEFFNH>();

	[DebuggerNonUserCode]
	public static MessageParser<KIFKADEGMNF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StspVoiceReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KDOCKFEFFNH> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<KDOCKFEFFNH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public KIFKADEGMNF(KIFKADEGMNF FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KIFKADEGMNF);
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public KIFKADEGMNF()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KIFKADEGMNF FAGMGGJEEDO)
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
	public KIFKADEGMNF Clone()
	{
		return new KIFKADEGMNF(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(KIFKADEGMNF FAGMGGJEEDO)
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
}
