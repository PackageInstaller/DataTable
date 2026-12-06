using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ODBAONBMCBP : global::LINLNMOMNGG<JKDBLBBBODA>, IMessage<ODBAONBMCBP>, IMessage, IEquatable<ODBAONBMCBP>, IDeepCloneable<ODBAONBMCBP>
{
	private static readonly MessageParser<ODBAONBMCBP> MMNJJHHIGGP = new MessageParser<ODBAONBMCBP>(() => new ODBAONBMCBP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JKDBLBBBODA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JKDBLBBBODA.IDHIIDONIOL);

	private readonly RepeatedField<JKDBLBBBODA> LOMMLHFDEBO = new RepeatedField<JKDBLBBBODA>();

	[DebuggerNonUserCode]
	public static MessageParser<ODBAONBMCBP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyCookBufferReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JKDBLBBBODA> MDOEPDEILIN => LOMMLHFDEBO;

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
	public ODBAONBMCBP Clone()
	{
		return new ODBAONBMCBP(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(ODBAONBMCBP FAGMGGJEEDO)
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
	public ODBAONBMCBP()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public ODBAONBMCBP(ODBAONBMCBP FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ODBAONBMCBP);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ODBAONBMCBP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<JKDBLBBBODA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
