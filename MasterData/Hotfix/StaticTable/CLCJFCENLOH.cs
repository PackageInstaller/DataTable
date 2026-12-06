using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CLCJFCENLOH : global::LINLNMOMNGG<IHFLKPONBLD>, IMessage<CLCJFCENLOH>, IMessage, IEquatable<CLCJFCENLOH>, IDeepCloneable<CLCJFCENLOH>
{
	private static readonly MessageParser<CLCJFCENLOH> MMNJJHHIGGP = new MessageParser<CLCJFCENLOH>(() => new CLCJFCENLOH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IHFLKPONBLD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IHFLKPONBLD.IDHIIDONIOL);

	private readonly RepeatedField<IHFLKPONBLD> LOMMLHFDEBO = new RepeatedField<IHFLKPONBLD>();

	[DebuggerNonUserCode]
	public static MessageParser<CLCJFCENLOH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LngItemReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IHFLKPONBLD> MDOEPDEILIN => LOMMLHFDEBO;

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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public CLCJFCENLOH Clone()
	{
		return new CLCJFCENLOH(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CLCJFCENLOH);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CLCJFCENLOH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public CLCJFCENLOH(CLCJFCENLOH FAGMGGJEEDO)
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
	public bool Equals(CLCJFCENLOH FAGMGGJEEDO)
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
	public CLCJFCENLOH()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	public override RepeatedField<IHFLKPONBLD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
