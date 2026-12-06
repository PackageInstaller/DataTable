using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DEKHMDFOLON : global::LINLNMOMNGG<PAKLJOGNIHE>, IMessage<DEKHMDFOLON>, IMessage, IEquatable<DEKHMDFOLON>, IDeepCloneable<DEKHMDFOLON>
{
	private static readonly MessageParser<DEKHMDFOLON> MMNJJHHIGGP = new MessageParser<DEKHMDFOLON>(() => new DEKHMDFOLON());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PAKLJOGNIHE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PAKLJOGNIHE.IDHIIDONIOL);

	private readonly RepeatedField<PAKLJOGNIHE> LOMMLHFDEBO = new RepeatedField<PAKLJOGNIHE>();

	[DebuggerNonUserCode]
	public static MessageParser<DEKHMDFOLON> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Rouge2PptReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PAKLJOGNIHE> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DEKHMDFOLON);
	}

	[DebuggerNonUserCode]
	public DEKHMDFOLON Clone()
	{
		return new DEKHMDFOLON(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DEKHMDFOLON FAGMGGJEEDO)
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
	public DEKHMDFOLON()
	{
	}

	[DebuggerNonUserCode]
	public DEKHMDFOLON(DEKHMDFOLON FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<PAKLJOGNIHE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(DEKHMDFOLON FAGMGGJEEDO)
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
}
