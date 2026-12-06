using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KLFIDEGPPHI : global::LINLNMOMNGG<ANNJDADDKMH>, IMessage<KLFIDEGPPHI>, IMessage, IEquatable<KLFIDEGPPHI>, IDeepCloneable<KLFIDEGPPHI>
{
	private static readonly MessageParser<KLFIDEGPPHI> MMNJJHHIGGP = new MessageParser<KLFIDEGPPHI>(() => new KLFIDEGPPHI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<ANNJDADDKMH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, ANNJDADDKMH.IDHIIDONIOL);

	private readonly RepeatedField<ANNJDADDKMH> LOMMLHFDEBO = new RepeatedField<ANNJDADDKMH>();

	[DebuggerNonUserCode]
	public static MessageParser<KLFIDEGPPHI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MotorcycleGunReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<ANNJDADDKMH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public KLFIDEGPPHI()
	{
	}

	[DebuggerNonUserCode]
	public KLFIDEGPPHI Clone()
	{
		return new KLFIDEGPPHI(this);
	}

	public override RepeatedField<ANNJDADDKMH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public KLFIDEGPPHI(KLFIDEGPPHI FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as KLFIDEGPPHI);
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

	[DebuggerNonUserCode]
	public void MergeFrom(KLFIDEGPPHI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(KLFIDEGPPHI FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
