using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PFDJGPEGFHO : global::LINLNMOMNGG<IBNMKMMAJFP>, IMessage<PFDJGPEGFHO>, IMessage, IEquatable<PFDJGPEGFHO>, IDeepCloneable<PFDJGPEGFHO>
{
	private static readonly MessageParser<PFDJGPEGFHO> MMNJJHHIGGP = new MessageParser<PFDJGPEGFHO>(() => new PFDJGPEGFHO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IBNMKMMAJFP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IBNMKMMAJFP.IDHIIDONIOL);

	private readonly RepeatedField<IBNMKMMAJFP> LOMMLHFDEBO = new RepeatedField<IBNMKMMAJFP>();

	[DebuggerNonUserCode]
	public static MessageParser<PFDJGPEGFHO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageEventReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IBNMKMMAJFP> MDOEPDEILIN => LOMMLHFDEBO;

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
	public bool Equals(PFDJGPEGFHO FAGMGGJEEDO)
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
	public PFDJGPEGFHO Clone()
	{
		return new PFDJGPEGFHO(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PFDJGPEGFHO);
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
	public PFDJGPEGFHO()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PFDJGPEGFHO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public PFDJGPEGFHO(PFDJGPEGFHO FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<IBNMKMMAJFP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
