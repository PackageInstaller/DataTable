using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OFGHALJFBII : global::LINLNMOMNGG<NCMLGDECPOE>, IMessage<OFGHALJFBII>, IMessage, IEquatable<OFGHALJFBII>, IDeepCloneable<OFGHALJFBII>
{
	private static readonly MessageParser<OFGHALJFBII> MMNJJHHIGGP = new MessageParser<OFGHALJFBII>(() => new OFGHALJFBII());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NCMLGDECPOE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NCMLGDECPOE.IDHIIDONIOL);

	private readonly RepeatedField<NCMLGDECPOE> LOMMLHFDEBO = new RepeatedField<NCMLGDECPOE>();

	[DebuggerNonUserCode]
	public static MessageParser<OFGHALJFBII> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DzIobjPropertyReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NCMLGDECPOE> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public OFGHALJFBII()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public OFGHALJFBII Clone()
	{
		return new OFGHALJFBII(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(OFGHALJFBII FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OFGHALJFBII FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OFGHALJFBII);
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

	public override RepeatedField<NCMLGDECPOE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public OFGHALJFBII(OFGHALJFBII FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
