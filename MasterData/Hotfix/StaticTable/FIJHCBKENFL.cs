using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FIJHCBKENFL : global::LINLNMOMNGG<INPNOHPAEKC>, IMessage<FIJHCBKENFL>, IMessage, IEquatable<FIJHCBKENFL>, IDeepCloneable<FIJHCBKENFL>
{
	private static readonly MessageParser<FIJHCBKENFL> MMNJJHHIGGP = new MessageParser<FIJHCBKENFL>(() => new FIJHCBKENFL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<INPNOHPAEKC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, INPNOHPAEKC.IDHIIDONIOL);

	private readonly RepeatedField<INPNOHPAEKC> LOMMLHFDEBO = new RepeatedField<INPNOHPAEKC>();

	[DebuggerNonUserCode]
	public static MessageParser<FIJHCBKENFL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventFreeSkinGuideRewardReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<INPNOHPAEKC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public FIJHCBKENFL Clone()
	{
		return new FIJHCBKENFL(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(FIJHCBKENFL FAGMGGJEEDO)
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
	public FIJHCBKENFL(FIJHCBKENFL FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FIJHCBKENFL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public FIJHCBKENFL()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FIJHCBKENFL);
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

	public override RepeatedField<INPNOHPAEKC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
