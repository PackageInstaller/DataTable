using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EPLCHMJBNOJ : global::LINLNMOMNGG<KBJFCBCHFOD>, IMessage<EPLCHMJBNOJ>, IMessage, IEquatable<EPLCHMJBNOJ>, IDeepCloneable<EPLCHMJBNOJ>
{
	private static readonly MessageParser<EPLCHMJBNOJ> MMNJJHHIGGP = new MessageParser<EPLCHMJBNOJ>(() => new EPLCHMJBNOJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KBJFCBCHFOD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KBJFCBCHFOD.IDHIIDONIOL);

	private readonly RepeatedField<KBJFCBCHFOD> LOMMLHFDEBO = new RepeatedField<KBJFCBCHFOD>();

	[DebuggerNonUserCode]
	public static MessageParser<EPLCHMJBNOJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DzPointDepotReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KBJFCBCHFOD> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public EPLCHMJBNOJ()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EPLCHMJBNOJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(EPLCHMJBNOJ FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EPLCHMJBNOJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public EPLCHMJBNOJ(EPLCHMJBNOJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<KBJFCBCHFOD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public EPLCHMJBNOJ Clone()
	{
		return new EPLCHMJBNOJ(this);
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
	public override string ToString()
	{
		return string.Empty;
	}
}
