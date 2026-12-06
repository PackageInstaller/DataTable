using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class COIPCEHIMKC : global::LINLNMOMNGG<BLPPDLJEBHA>, IMessage<COIPCEHIMKC>, IMessage, IEquatable<COIPCEHIMKC>, IDeepCloneable<COIPCEHIMKC>
{
	private static readonly MessageParser<COIPCEHIMKC> MMNJJHHIGGP = new MessageParser<COIPCEHIMKC>(() => new COIPCEHIMKC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BLPPDLJEBHA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BLPPDLJEBHA.IDHIIDONIOL);

	private readonly RepeatedField<BLPPDLJEBHA> LOMMLHFDEBO = new RepeatedField<BLPPDLJEBHA>();

	[DebuggerNonUserCode]
	public static MessageParser<COIPCEHIMKC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyNoticeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BLPPDLJEBHA> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<BLPPDLJEBHA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public COIPCEHIMKC()
	{
	}

	[DebuggerNonUserCode]
	public COIPCEHIMKC(COIPCEHIMKC FAGMGGJEEDO)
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
	public void MergeFrom(COIPCEHIMKC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(COIPCEHIMKC FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as COIPCEHIMKC);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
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
	public COIPCEHIMKC Clone()
	{
		return new COIPCEHIMKC(this);
	}
}
