using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PEMOKADNFBP : global::LINLNMOMNGG<FHKLCGGFMLM>, IMessage<PEMOKADNFBP>, IMessage, IEquatable<PEMOKADNFBP>, IDeepCloneable<PEMOKADNFBP>
{
	private static readonly MessageParser<PEMOKADNFBP> MMNJJHHIGGP = new MessageParser<PEMOKADNFBP>(() => new PEMOKADNFBP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FHKLCGGFMLM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FHKLCGGFMLM.IDHIIDONIOL);

	private readonly RepeatedField<FHKLCGGFMLM> LOMMLHFDEBO = new RepeatedField<FHKLCGGFMLM>();

	[DebuggerNonUserCode]
	public static MessageParser<PEMOKADNFBP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyEventSectionReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FHKLCGGFMLM> MDOEPDEILIN => LOMMLHFDEBO;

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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PEMOKADNFBP);
	}

	[DebuggerNonUserCode]
	public bool Equals(PEMOKADNFBP FAGMGGJEEDO)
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
	public PEMOKADNFBP(PEMOKADNFBP FAGMGGJEEDO)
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
	public PEMOKADNFBP Clone()
	{
		return new PEMOKADNFBP(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PEMOKADNFBP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
	public PEMOKADNFBP()
	{
	}

	public override RepeatedField<FHKLCGGFMLM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
