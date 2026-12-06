using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FNCKKHMJKIC : global::LINLNMOMNGG<IEHBNLPAMPL>, IMessage<FNCKKHMJKIC>, IMessage, IEquatable<FNCKKHMJKIC>, IDeepCloneable<FNCKKHMJKIC>
{
	private static readonly MessageParser<FNCKKHMJKIC> MMNJJHHIGGP = new MessageParser<FNCKKHMJKIC>(() => new FNCKKHMJKIC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IEHBNLPAMPL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IEHBNLPAMPL.IDHIIDONIOL);

	private readonly RepeatedField<IEHBNLPAMPL> LOMMLHFDEBO = new RepeatedField<IEHBNLPAMPL>();

	[DebuggerNonUserCode]
	public static MessageParser<FNCKKHMJKIC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GachaCheckReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IEHBNLPAMPL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(FNCKKHMJKIC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public FNCKKHMJKIC Clone()
	{
		return new FNCKKHMJKIC(this);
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
	public FNCKKHMJKIC()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(FNCKKHMJKIC FAGMGGJEEDO)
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

	public override RepeatedField<IEHBNLPAMPL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FNCKKHMJKIC);
	}

	[DebuggerNonUserCode]
	public FNCKKHMJKIC(FNCKKHMJKIC FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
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
}
