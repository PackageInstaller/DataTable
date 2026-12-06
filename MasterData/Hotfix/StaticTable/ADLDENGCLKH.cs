using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ADLDENGCLKH : global::LINLNMOMNGG<PAJACDPGGCJ>, IMessage<ADLDENGCLKH>, IMessage, IEquatable<ADLDENGCLKH>, IDeepCloneable<ADLDENGCLKH>
{
	private static readonly MessageParser<ADLDENGCLKH> MMNJJHHIGGP = new MessageParser<ADLDENGCLKH>(() => new ADLDENGCLKH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PAJACDPGGCJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PAJACDPGGCJ.IDHIIDONIOL);

	private readonly RepeatedField<PAJACDPGGCJ> LOMMLHFDEBO = new RepeatedField<PAJACDPGGCJ>();

	[DebuggerNonUserCode]
	public static MessageParser<ADLDENGCLKH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SoundTypeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PAJACDPGGCJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ADLDENGCLKH);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ADLDENGCLKH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(ADLDENGCLKH FAGMGGJEEDO)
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
	public ADLDENGCLKH Clone()
	{
		return new ADLDENGCLKH(this);
	}

	[DebuggerNonUserCode]
	public ADLDENGCLKH(ADLDENGCLKH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<PAJACDPGGCJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public ADLDENGCLKH()
	{
	}
}
