using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AMFDOAJEBNL : global::LINLNMOMNGG<AODKIODEIAG>, IMessage<AMFDOAJEBNL>, IMessage, IEquatable<AMFDOAJEBNL>, IDeepCloneable<AMFDOAJEBNL>
{
	private static readonly MessageParser<AMFDOAJEBNL> MMNJJHHIGGP = new MessageParser<AMFDOAJEBNL>(() => new AMFDOAJEBNL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AODKIODEIAG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AODKIODEIAG.IDHIIDONIOL);

	private readonly RepeatedField<AODKIODEIAG> LOMMLHFDEBO = new RepeatedField<AODKIODEIAG>();

	[DebuggerNonUserCode]
	public static MessageParser<AMFDOAJEBNL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AmoActivitySubReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AODKIODEIAG> MDOEPDEILIN => LOMMLHFDEBO;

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

	public override RepeatedField<AODKIODEIAG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AMFDOAJEBNL);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AMFDOAJEBNL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(AMFDOAJEBNL FAGMGGJEEDO)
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
	public AMFDOAJEBNL Clone()
	{
		return new AMFDOAJEBNL(this);
	}

	[DebuggerNonUserCode]
	public AMFDOAJEBNL(AMFDOAJEBNL FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public AMFDOAJEBNL()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
