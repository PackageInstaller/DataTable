using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JAMFHCFEPLG : global::LINLNMOMNGG<APJJDNKLCGD>, IMessage<JAMFHCFEPLG>, IMessage, IEquatable<JAMFHCFEPLG>, IDeepCloneable<JAMFHCFEPLG>
{
	private static readonly MessageParser<JAMFHCFEPLG> MMNJJHHIGGP = new MessageParser<JAMFHCFEPLG>(() => new JAMFHCFEPLG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<APJJDNKLCGD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, APJJDNKLCGD.IDHIIDONIOL);

	private readonly RepeatedField<APJJDNKLCGD> LOMMLHFDEBO = new RepeatedField<APJJDNKLCGD>();

	[DebuggerNonUserCode]
	public static MessageParser<JAMFHCFEPLG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DailyRewardGroupReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<APJJDNKLCGD> MDOEPDEILIN => LOMMLHFDEBO;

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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JAMFHCFEPLG);
	}

	[DebuggerNonUserCode]
	public JAMFHCFEPLG()
	{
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
	public JAMFHCFEPLG(JAMFHCFEPLG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<APJJDNKLCGD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public JAMFHCFEPLG Clone()
	{
		return new JAMFHCFEPLG(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(JAMFHCFEPLG FAGMGGJEEDO)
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
	public void MergeFrom(JAMFHCFEPLG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
