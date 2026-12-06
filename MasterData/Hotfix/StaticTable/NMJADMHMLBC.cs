using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NMJADMHMLBC : global::LINLNMOMNGG<BNAJOHABKEA>, IMessage<NMJADMHMLBC>, IMessage, IEquatable<NMJADMHMLBC>, IDeepCloneable<NMJADMHMLBC>
{
	private static readonly MessageParser<NMJADMHMLBC> MMNJJHHIGGP = new MessageParser<NMJADMHMLBC>(() => new NMJADMHMLBC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BNAJOHABKEA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BNAJOHABKEA.IDHIIDONIOL);

	private readonly RepeatedField<BNAJOHABKEA> LOMMLHFDEBO = new RepeatedField<BNAJOHABKEA>();

	[DebuggerNonUserCode]
	public static MessageParser<NMJADMHMLBC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneTalentTreeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BNAJOHABKEA> MDOEPDEILIN => LOMMLHFDEBO;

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

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(NMJADMHMLBC FAGMGGJEEDO)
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
	public void MergeFrom(NMJADMHMLBC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NMJADMHMLBC);
	}

	[DebuggerNonUserCode]
	public NMJADMHMLBC()
	{
	}

	[DebuggerNonUserCode]
	public NMJADMHMLBC(NMJADMHMLBC FAGMGGJEEDO)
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

	public override RepeatedField<BNAJOHABKEA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public NMJADMHMLBC Clone()
	{
		return new NMJADMHMLBC(this);
	}
}
