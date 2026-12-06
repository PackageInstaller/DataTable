using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DFPEGAOBGOC : global::LINLNMOMNGG<MBNLPMOOFNJ>, IMessage<DFPEGAOBGOC>, IMessage, IEquatable<DFPEGAOBGOC>, IDeepCloneable<DFPEGAOBGOC>
{
	private static readonly MessageParser<DFPEGAOBGOC> MMNJJHHIGGP = new MessageParser<DFPEGAOBGOC>(() => new DFPEGAOBGOC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MBNLPMOOFNJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MBNLPMOOFNJ.IDHIIDONIOL);

	private readonly RepeatedField<MBNLPMOOFNJ> LOMMLHFDEBO = new RepeatedField<MBNLPMOOFNJ>();

	[DebuggerNonUserCode]
	public static MessageParser<DFPEGAOBGOC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BpTaskTypeClassReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MBNLPMOOFNJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DFPEGAOBGOC);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DFPEGAOBGOC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public DFPEGAOBGOC()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(DFPEGAOBGOC FAGMGGJEEDO)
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

	public override RepeatedField<MBNLPMOOFNJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public DFPEGAOBGOC(DFPEGAOBGOC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public DFPEGAOBGOC Clone()
	{
		return new DFPEGAOBGOC(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
