using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OMAPDFCFEBI : global::LINLNMOMNGG<NGHFEFOMBCH>, IMessage<OMAPDFCFEBI>, IMessage, IEquatable<OMAPDFCFEBI>, IDeepCloneable<OMAPDFCFEBI>
{
	private static readonly MessageParser<OMAPDFCFEBI> MMNJJHHIGGP = new MessageParser<OMAPDFCFEBI>(() => new OMAPDFCFEBI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NGHFEFOMBCH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NGHFEFOMBCH.IDHIIDONIOL);

	private readonly RepeatedField<NGHFEFOMBCH> LOMMLHFDEBO = new RepeatedField<NGHFEFOMBCH>();

	[DebuggerNonUserCode]
	public static MessageParser<OMAPDFCFEBI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EffectPptShowPlanReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NGHFEFOMBCH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public OMAPDFCFEBI()
	{
	}

	[DebuggerNonUserCode]
	public OMAPDFCFEBI Clone()
	{
		return new OMAPDFCFEBI(this);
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

	public override RepeatedField<NGHFEFOMBCH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OMAPDFCFEBI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public OMAPDFCFEBI(OMAPDFCFEBI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(OMAPDFCFEBI FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as OMAPDFCFEBI);
	}
}
