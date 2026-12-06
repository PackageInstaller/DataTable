using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GNONBMBKCLF : global::LINLNMOMNGG<NPNFJKLMKJD>, IMessage<GNONBMBKCLF>, IMessage, IEquatable<GNONBMBKCLF>, IDeepCloneable<GNONBMBKCLF>
{
	private static readonly MessageParser<GNONBMBKCLF> MMNJJHHIGGP = new MessageParser<GNONBMBKCLF>(() => new GNONBMBKCLF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NPNFJKLMKJD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NPNFJKLMKJD.IDHIIDONIOL);

	private readonly RepeatedField<NPNFJKLMKJD> LOMMLHFDEBO = new RepeatedField<NPNFJKLMKJD>();

	[DebuggerNonUserCode]
	public static MessageParser<GNONBMBKCLF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarMonsterSequenceReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NPNFJKLMKJD> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public GNONBMBKCLF()
	{
	}

	public override RepeatedField<NPNFJKLMKJD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GNONBMBKCLF);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GNONBMBKCLF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public GNONBMBKCLF Clone()
	{
		return new GNONBMBKCLF(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(GNONBMBKCLF FAGMGGJEEDO)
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
	public GNONBMBKCLF(GNONBMBKCLF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
