using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JBMIDKNOPNM : global::LINLNMOMNGG<OAPANLGLCNK>, IMessage<JBMIDKNOPNM>, IMessage, IEquatable<JBMIDKNOPNM>, IDeepCloneable<JBMIDKNOPNM>
{
	private static readonly MessageParser<JBMIDKNOPNM> MMNJJHHIGGP = new MessageParser<JBMIDKNOPNM>(() => new JBMIDKNOPNM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OAPANLGLCNK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OAPANLGLCNK.IDHIIDONIOL);

	private readonly RepeatedField<OAPANLGLCNK> LOMMLHFDEBO = new RepeatedField<OAPANLGLCNK>();

	[DebuggerNonUserCode]
	public static MessageParser<JBMIDKNOPNM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyCookFilterReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OAPANLGLCNK> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public JBMIDKNOPNM Clone()
	{
		return new JBMIDKNOPNM(this);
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
	public JBMIDKNOPNM()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(JBMIDKNOPNM FAGMGGJEEDO)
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

	public override RepeatedField<OAPANLGLCNK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JBMIDKNOPNM);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JBMIDKNOPNM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public JBMIDKNOPNM(JBMIDKNOPNM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
