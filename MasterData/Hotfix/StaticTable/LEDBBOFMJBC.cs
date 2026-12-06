using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LEDBBOFMJBC : global::LINLNMOMNGG<GBKBIPFDMCD>, IMessage<LEDBBOFMJBC>, IMessage, IEquatable<LEDBBOFMJBC>, IDeepCloneable<LEDBBOFMJBC>
{
	private static readonly MessageParser<LEDBBOFMJBC> MMNJJHHIGGP = new MessageParser<LEDBBOFMJBC>(() => new LEDBBOFMJBC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GBKBIPFDMCD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GBKBIPFDMCD.IDHIIDONIOL);

	private readonly RepeatedField<GBKBIPFDMCD> LOMMLHFDEBO = new RepeatedField<GBKBIPFDMCD>();

	[DebuggerNonUserCode]
	public static MessageParser<LEDBBOFMJBC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SupportSlotReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GBKBIPFDMCD> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public LEDBBOFMJBC(LEDBBOFMJBC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<GBKBIPFDMCD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LEDBBOFMJBC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public LEDBBOFMJBC()
	{
	}

	[DebuggerNonUserCode]
	public LEDBBOFMJBC Clone()
	{
		return new LEDBBOFMJBC(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(LEDBBOFMJBC FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LEDBBOFMJBC);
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
}
