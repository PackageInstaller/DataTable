using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LADEBFBOMPP : global::LINLNMOMNGG<MKKFBLBNOOI>, IMessage<LADEBFBOMPP>, IMessage, IEquatable<LADEBFBOMPP>, IDeepCloneable<LADEBFBOMPP>
{
	private static readonly MessageParser<LADEBFBOMPP> MMNJJHHIGGP = new MessageParser<LADEBFBOMPP>(() => new LADEBFBOMPP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MKKFBLBNOOI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MKKFBLBNOOI.IDHIIDONIOL);

	private readonly RepeatedField<MKKFBLBNOOI> LOMMLHFDEBO = new RepeatedField<MKKFBLBNOOI>();

	[DebuggerNonUserCode]
	public static MessageParser<LADEBFBOMPP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ControlFightIndexReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MKKFBLBNOOI> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LADEBFBOMPP);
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public LADEBFBOMPP Clone()
	{
		return new LADEBFBOMPP(this);
	}

	[DebuggerNonUserCode]
	public LADEBFBOMPP()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(LADEBFBOMPP FAGMGGJEEDO)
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
	public LADEBFBOMPP(LADEBFBOMPP FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	public override RepeatedField<MKKFBLBNOOI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LADEBFBOMPP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
