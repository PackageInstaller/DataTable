using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PAHHDKDMIMB : global::LINLNMOMNGG<MIDFACGIAKO>, IMessage<PAHHDKDMIMB>, IMessage, IEquatable<PAHHDKDMIMB>, IDeepCloneable<PAHHDKDMIMB>
{
	private static readonly MessageParser<PAHHDKDMIMB> MMNJJHHIGGP = new MessageParser<PAHHDKDMIMB>(() => new PAHHDKDMIMB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MIDFACGIAKO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MIDFACGIAKO.IDHIIDONIOL);

	private readonly RepeatedField<MIDFACGIAKO> LOMMLHFDEBO = new RepeatedField<MIDFACGIAKO>();

	[DebuggerNonUserCode]
	public static MessageParser<PAHHDKDMIMB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RichmanEventRankReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MIDFACGIAKO> MDOEPDEILIN => LOMMLHFDEBO;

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
	public PAHHDKDMIMB(PAHHDKDMIMB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PAHHDKDMIMB);
	}

	[DebuggerNonUserCode]
	public PAHHDKDMIMB()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<MIDFACGIAKO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(PAHHDKDMIMB FAGMGGJEEDO)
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
	public PAHHDKDMIMB Clone()
	{
		return new PAHHDKDMIMB(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PAHHDKDMIMB FAGMGGJEEDO)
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
}
