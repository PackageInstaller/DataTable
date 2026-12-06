using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AHEHJJFJMCA : global::LINLNMOMNGG<HGJCGDMMLGI>, IMessage<AHEHJJFJMCA>, IMessage, IEquatable<AHEHJJFJMCA>, IDeepCloneable<AHEHJJFJMCA>
{
	private static readonly MessageParser<AHEHJJFJMCA> MMNJJHHIGGP = new MessageParser<AHEHJJFJMCA>(() => new AHEHJJFJMCA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HGJCGDMMLGI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HGJCGDMMLGI.IDHIIDONIOL);

	private readonly RepeatedField<HGJCGDMMLGI> LOMMLHFDEBO = new RepeatedField<HGJCGDMMLGI>();

	[DebuggerNonUserCode]
	public static MessageParser<AHEHJJFJMCA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GachaRecommendReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HGJCGDMMLGI> MDOEPDEILIN => LOMMLHFDEBO;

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

	[DebuggerNonUserCode]
	public void MergeFrom(AHEHJJFJMCA FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as AHEHJJFJMCA);
	}

	[DebuggerNonUserCode]
	public AHEHJJFJMCA(AHEHJJFJMCA FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public AHEHJJFJMCA Clone()
	{
		return new AHEHJJFJMCA(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(AHEHJJFJMCA FAGMGGJEEDO)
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

	public override RepeatedField<HGJCGDMMLGI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public AHEHJJFJMCA()
	{
	}
}
