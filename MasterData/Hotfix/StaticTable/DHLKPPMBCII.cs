using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DHLKPPMBCII : global::LINLNMOMNGG<CDLPODLFJMG>, IMessage<DHLKPPMBCII>, IMessage, IEquatable<DHLKPPMBCII>, IDeepCloneable<DHLKPPMBCII>
{
	private static readonly MessageParser<DHLKPPMBCII> MMNJJHHIGGP = new MessageParser<DHLKPPMBCII>(() => new DHLKPPMBCII());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CDLPODLFJMG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CDLPODLFJMG.IDHIIDONIOL);

	private readonly RepeatedField<CDLPODLFJMG> LOMMLHFDEBO = new RepeatedField<CDLPODLFJMG>();

	[DebuggerNonUserCode]
	public static MessageParser<DHLKPPMBCII> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RepositoryCategoryReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CDLPODLFJMG> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DHLKPPMBCII FAGMGGJEEDO)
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
	public bool Equals(DHLKPPMBCII FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as DHLKPPMBCII);
	}

	[DebuggerNonUserCode]
	public DHLKPPMBCII()
	{
	}

	public override RepeatedField<CDLPODLFJMG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public DHLKPPMBCII(DHLKPPMBCII FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public DHLKPPMBCII Clone()
	{
		return new DHLKPPMBCII(this);
	}
}
