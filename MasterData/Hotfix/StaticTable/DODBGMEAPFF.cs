using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DODBGMEAPFF : global::LINLNMOMNGG<GLGAPHGJHDC>, IMessage<DODBGMEAPFF>, IMessage, IEquatable<DODBGMEAPFF>, IDeepCloneable<DODBGMEAPFF>
{
	private static readonly MessageParser<DODBGMEAPFF> MMNJJHHIGGP = new MessageParser<DODBGMEAPFF>(() => new DODBGMEAPFF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GLGAPHGJHDC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GLGAPHGJHDC.IDHIIDONIOL);

	private readonly RepeatedField<GLGAPHGJHDC> LOMMLHFDEBO = new RepeatedField<GLGAPHGJHDC>();

	[DebuggerNonUserCode]
	public static MessageParser<DODBGMEAPFF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SupportChipBaseSlotReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GLGAPHGJHDC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<GLGAPHGJHDC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DODBGMEAPFF);
	}

	[DebuggerNonUserCode]
	public bool Equals(DODBGMEAPFF FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public DODBGMEAPFF Clone()
	{
		return new DODBGMEAPFF(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public DODBGMEAPFF()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DODBGMEAPFF FAGMGGJEEDO)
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
	public DODBGMEAPFF(DODBGMEAPFF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
