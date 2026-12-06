using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LHMFHPEGBPG : global::LINLNMOMNGG<DFEIFKEFNDM>, IMessage<LHMFHPEGBPG>, IMessage, IEquatable<LHMFHPEGBPG>, IDeepCloneable<LHMFHPEGBPG>
{
	private static readonly MessageParser<LHMFHPEGBPG> MMNJJHHIGGP = new MessageParser<LHMFHPEGBPG>(() => new LHMFHPEGBPG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DFEIFKEFNDM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DFEIFKEFNDM.IDHIIDONIOL);

	private readonly RepeatedField<DFEIFKEFNDM> LOMMLHFDEBO = new RepeatedField<DFEIFKEFNDM>();

	[DebuggerNonUserCode]
	public static MessageParser<LHMFHPEGBPG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageAdditionalGridInfoReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DFEIFKEFNDM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(LHMFHPEGBPG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(LHMFHPEGBPG FAGMGGJEEDO)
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
	public LHMFHPEGBPG()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LHMFHPEGBPG);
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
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
	public LHMFHPEGBPG(LHMFHPEGBPG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public LHMFHPEGBPG Clone()
	{
		return new LHMFHPEGBPG(this);
	}

	public override RepeatedField<DFEIFKEFNDM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
