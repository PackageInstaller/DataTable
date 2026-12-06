using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FPKEDKENEFP : global::LINLNMOMNGG<BKNHJKOJOOK>, IMessage<FPKEDKENEFP>, IMessage, IEquatable<FPKEDKENEFP>, IDeepCloneable<FPKEDKENEFP>
{
	private static readonly MessageParser<FPKEDKENEFP> MMNJJHHIGGP = new MessageParser<FPKEDKENEFP>(() => new FPKEDKENEFP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BKNHJKOJOOK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BKNHJKOJOOK.IDHIIDONIOL);

	private readonly RepeatedField<BKNHJKOJOOK> LOMMLHFDEBO = new RepeatedField<BKNHJKOJOOK>();

	[DebuggerNonUserCode]
	public static MessageParser<FPKEDKENEFP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneSeasonQuestReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BKNHJKOJOOK> MDOEPDEILIN => LOMMLHFDEBO;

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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FPKEDKENEFP);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public FPKEDKENEFP Clone()
	{
		return new FPKEDKENEFP(this);
	}

	[DebuggerNonUserCode]
	public FPKEDKENEFP()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(FPKEDKENEFP FAGMGGJEEDO)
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
	public FPKEDKENEFP(FPKEDKENEFP FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FPKEDKENEFP FAGMGGJEEDO)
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

	public override RepeatedField<BKNHJKOJOOK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
