using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MABLDOKDPOB : global::LINLNMOMNGG<BDCFPKIHEMP>, IMessage<MABLDOKDPOB>, IMessage, IEquatable<MABLDOKDPOB>, IDeepCloneable<MABLDOKDPOB>
{
	private static readonly MessageParser<MABLDOKDPOB> MMNJJHHIGGP = new MessageParser<MABLDOKDPOB>(() => new MABLDOKDPOB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BDCFPKIHEMP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BDCFPKIHEMP.IDHIIDONIOL);

	private readonly RepeatedField<BDCFPKIHEMP> LOMMLHFDEBO = new RepeatedField<BDCFPKIHEMP>();

	[DebuggerNonUserCode]
	public static MessageParser<MABLDOKDPOB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovSkillTimelineClipReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BDCFPKIHEMP> MDOEPDEILIN => LOMMLHFDEBO;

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
	public MABLDOKDPOB(MABLDOKDPOB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public MABLDOKDPOB()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public MABLDOKDPOB Clone()
	{
		return new MABLDOKDPOB(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(MABLDOKDPOB FAGMGGJEEDO)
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
	public void MergeFrom(MABLDOKDPOB FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as MABLDOKDPOB);
	}

	public override RepeatedField<BDCFPKIHEMP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
