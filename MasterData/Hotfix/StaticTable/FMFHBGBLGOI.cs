using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FMFHBGBLGOI : global::LINLNMOMNGG<INGECMPAHCD>, IMessage<FMFHBGBLGOI>, IMessage, IEquatable<FMFHBGBLGOI>, IDeepCloneable<FMFHBGBLGOI>
{
	private static readonly MessageParser<FMFHBGBLGOI> MMNJJHHIGGP = new MessageParser<FMFHBGBLGOI>(() => new FMFHBGBLGOI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<INGECMPAHCD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, INGECMPAHCD.IDHIIDONIOL);

	private readonly RepeatedField<INGECMPAHCD> LOMMLHFDEBO = new RepeatedField<INGECMPAHCD>();

	[DebuggerNonUserCode]
	public static MessageParser<FMFHBGBLGOI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageSceneShiftReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<INGECMPAHCD> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public FMFHBGBLGOI(FMFHBGBLGOI FAGMGGJEEDO)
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
	public FMFHBGBLGOI Clone()
	{
		return new FMFHBGBLGOI(this);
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

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FMFHBGBLGOI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<INGECMPAHCD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(FMFHBGBLGOI FAGMGGJEEDO)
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
	public FMFHBGBLGOI()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FMFHBGBLGOI);
	}
}
