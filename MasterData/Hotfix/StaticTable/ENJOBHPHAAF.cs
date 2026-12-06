using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ENJOBHPHAAF : global::LINLNMOMNGG<BMDHDMBEALE>, IMessage<ENJOBHPHAAF>, IMessage, IEquatable<ENJOBHPHAAF>, IDeepCloneable<ENJOBHPHAAF>
{
	private static readonly MessageParser<ENJOBHPHAAF> MMNJJHHIGGP = new MessageParser<ENJOBHPHAAF>(() => new ENJOBHPHAAF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BMDHDMBEALE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BMDHDMBEALE.IDHIIDONIOL);

	private readonly RepeatedField<BMDHDMBEALE> LOMMLHFDEBO = new RepeatedField<BMDHDMBEALE>();

	[DebuggerNonUserCode]
	public static MessageParser<ENJOBHPHAAF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsFilterTagReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BMDHDMBEALE> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ENJOBHPHAAF FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ENJOBHPHAAF);
	}

	public override RepeatedField<BMDHDMBEALE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public ENJOBHPHAAF Clone()
	{
		return new ENJOBHPHAAF(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(ENJOBHPHAAF FAGMGGJEEDO)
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
	public ENJOBHPHAAF(ENJOBHPHAAF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public ENJOBHPHAAF()
	{
	}
}
