using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ABFCMHKCJFM : global::LINLNMOMNGG<CENFLCBEMEH>, IMessage<ABFCMHKCJFM>, IMessage, IEquatable<ABFCMHKCJFM>, IDeepCloneable<ABFCMHKCJFM>
{
	private static readonly MessageParser<ABFCMHKCJFM> MMNJJHHIGGP = new MessageParser<ABFCMHKCJFM>(() => new ABFCMHKCJFM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CENFLCBEMEH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CENFLCBEMEH.IDHIIDONIOL);

	private readonly RepeatedField<CENFLCBEMEH> LOMMLHFDEBO = new RepeatedField<CENFLCBEMEH>();

	[DebuggerNonUserCode]
	public static MessageParser<ABFCMHKCJFM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ModPowerReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CENFLCBEMEH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(ABFCMHKCJFM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<CENFLCBEMEH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ABFCMHKCJFM);
	}

	[DebuggerNonUserCode]
	public bool Equals(ABFCMHKCJFM FAGMGGJEEDO)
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
	public ABFCMHKCJFM Clone()
	{
		return new ABFCMHKCJFM(this);
	}

	[DebuggerNonUserCode]
	public ABFCMHKCJFM(ABFCMHKCJFM FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public ABFCMHKCJFM()
	{
	}
}
