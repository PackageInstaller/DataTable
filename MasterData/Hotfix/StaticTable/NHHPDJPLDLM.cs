using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NHHPDJPLDLM : global::LINLNMOMNGG<JAILAIGBMAJ>, IMessage<NHHPDJPLDLM>, IMessage, IEquatable<NHHPDJPLDLM>, IDeepCloneable<NHHPDJPLDLM>
{
	private static readonly MessageParser<NHHPDJPLDLM> MMNJJHHIGGP = new MessageParser<NHHPDJPLDLM>(() => new NHHPDJPLDLM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JAILAIGBMAJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JAILAIGBMAJ.IDHIIDONIOL);

	private readonly RepeatedField<JAILAIGBMAJ> LOMMLHFDEBO = new RepeatedField<JAILAIGBMAJ>();

	[DebuggerNonUserCode]
	public static MessageParser<NHHPDJPLDLM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneEthnicRankReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JAILAIGBMAJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public NHHPDJPLDLM Clone()
	{
		return new NHHPDJPLDLM(this);
	}

	[DebuggerNonUserCode]
	public NHHPDJPLDLM(NHHPDJPLDLM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public NHHPDJPLDLM()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NHHPDJPLDLM);
	}

	[DebuggerNonUserCode]
	public bool Equals(NHHPDJPLDLM FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	public override RepeatedField<JAILAIGBMAJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NHHPDJPLDLM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
}
