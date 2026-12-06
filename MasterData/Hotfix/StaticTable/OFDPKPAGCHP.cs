using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OFDPKPAGCHP : global::LINLNMOMNGG<JEFKEPJHOOI>, IMessage<OFDPKPAGCHP>, IMessage, IEquatable<OFDPKPAGCHP>, IDeepCloneable<OFDPKPAGCHP>
{
	private static readonly MessageParser<OFDPKPAGCHP> MMNJJHHIGGP = new MessageParser<OFDPKPAGCHP>(() => new OFDPKPAGCHP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JEFKEPJHOOI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JEFKEPJHOOI.IDHIIDONIOL);

	private readonly RepeatedField<JEFKEPJHOOI> LOMMLHFDEBO = new RepeatedField<JEFKEPJHOOI>();

	[DebuggerNonUserCode]
	public static MessageParser<OFDPKPAGCHP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimMenuReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JEFKEPJHOOI> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OFDPKPAGCHP);
	}

	[DebuggerNonUserCode]
	public bool Equals(OFDPKPAGCHP FAGMGGJEEDO)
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
	public void MergeFrom(OFDPKPAGCHP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public OFDPKPAGCHP()
	{
	}

	public override RepeatedField<JEFKEPJHOOI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public OFDPKPAGCHP(OFDPKPAGCHP FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public OFDPKPAGCHP Clone()
	{
		return new OFDPKPAGCHP(this);
	}
}
