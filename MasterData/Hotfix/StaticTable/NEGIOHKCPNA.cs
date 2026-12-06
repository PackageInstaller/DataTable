using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NEGIOHKCPNA : global::LINLNMOMNGG<PFBGCEMMBHO>, IMessage<NEGIOHKCPNA>, IMessage, IEquatable<NEGIOHKCPNA>, IDeepCloneable<NEGIOHKCPNA>
{
	private static readonly MessageParser<NEGIOHKCPNA> MMNJJHHIGGP = new MessageParser<NEGIOHKCPNA>(() => new NEGIOHKCPNA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PFBGCEMMBHO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PFBGCEMMBHO.IDHIIDONIOL);

	private readonly RepeatedField<PFBGCEMMBHO> LOMMLHFDEBO = new RepeatedField<PFBGCEMMBHO>();

	[DebuggerNonUserCode]
	public static MessageParser<NEGIOHKCPNA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CommandBackgroundReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PFBGCEMMBHO> MDOEPDEILIN => LOMMLHFDEBO;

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
	public NEGIOHKCPNA()
	{
	}

	[DebuggerNonUserCode]
	public NEGIOHKCPNA(NEGIOHKCPNA FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public NEGIOHKCPNA Clone()
	{
		return new NEGIOHKCPNA(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NEGIOHKCPNA);
	}

	public override RepeatedField<PFBGCEMMBHO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NEGIOHKCPNA FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public bool Equals(NEGIOHKCPNA FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
