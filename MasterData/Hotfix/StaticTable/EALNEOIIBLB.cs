using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EALNEOIIBLB : global::LINLNMOMNGG<PJIKADDAKLL>, IMessage<EALNEOIIBLB>, IMessage, IEquatable<EALNEOIIBLB>, IDeepCloneable<EALNEOIIBLB>
{
	private static readonly MessageParser<EALNEOIIBLB> MMNJJHHIGGP = new MessageParser<EALNEOIIBLB>(() => new EALNEOIIBLB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PJIKADDAKLL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PJIKADDAKLL.IDHIIDONIOL);

	private readonly RepeatedField<PJIKADDAKLL> LOMMLHFDEBO = new RepeatedField<PJIKADDAKLL>();

	[DebuggerNonUserCode]
	public static MessageParser<EALNEOIIBLB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneEthnicInformationReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PJIKADDAKLL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public EALNEOIIBLB()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EALNEOIIBLB);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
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
	public EALNEOIIBLB(EALNEOIIBLB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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

	public override RepeatedField<PJIKADDAKLL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public EALNEOIIBLB Clone()
	{
		return new EALNEOIIBLB(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EALNEOIIBLB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(EALNEOIIBLB FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
