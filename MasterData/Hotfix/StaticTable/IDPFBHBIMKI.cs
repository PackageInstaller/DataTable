using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IDPFBHBIMKI : global::LINLNMOMNGG<FMDFEKMJECB>, IMessage<IDPFBHBIMKI>, IMessage, IEquatable<IDPFBHBIMKI>, IDeepCloneable<IDPFBHBIMKI>
{
	private static readonly MessageParser<IDPFBHBIMKI> MMNJJHHIGGP = new MessageParser<IDPFBHBIMKI>(() => new IDPFBHBIMKI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FMDFEKMJECB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FMDFEKMJECB.IDHIIDONIOL);

	private readonly RepeatedField<FMDFEKMJECB> LOMMLHFDEBO = new RepeatedField<FMDFEKMJECB>();

	[DebuggerNonUserCode]
	public static MessageParser<IDPFBHBIMKI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LngGiftReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FMDFEKMJECB> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(IDPFBHBIMKI FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IDPFBHBIMKI);
	}

	[DebuggerNonUserCode]
	public IDPFBHBIMKI(IDPFBHBIMKI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public IDPFBHBIMKI()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public IDPFBHBIMKI Clone()
	{
		return new IDPFBHBIMKI(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IDPFBHBIMKI FAGMGGJEEDO)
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

	public override RepeatedField<FMDFEKMJECB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
