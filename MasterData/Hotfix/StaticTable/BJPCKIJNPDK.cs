using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BJPCKIJNPDK : global::LINLNMOMNGG<IPACIIMIKPO>, IMessage<BJPCKIJNPDK>, IMessage, IEquatable<BJPCKIJNPDK>, IDeepCloneable<BJPCKIJNPDK>
{
	private static readonly MessageParser<BJPCKIJNPDK> MMNJJHHIGGP = new MessageParser<BJPCKIJNPDK>(() => new BJPCKIJNPDK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IPACIIMIKPO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IPACIIMIKPO.IDHIIDONIOL);

	private readonly RepeatedField<IPACIIMIKPO> LOMMLHFDEBO = new RepeatedField<IPACIIMIKPO>();

	[DebuggerNonUserCode]
	public static MessageParser<BJPCKIJNPDK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MultiWaveRewardReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IPACIIMIKPO> MDOEPDEILIN => LOMMLHFDEBO;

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
	public bool Equals(BJPCKIJNPDK FAGMGGJEEDO)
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

	public override RepeatedField<IPACIIMIKPO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BJPCKIJNPDK);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BJPCKIJNPDK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public BJPCKIJNPDK(BJPCKIJNPDK FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public BJPCKIJNPDK()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public BJPCKIJNPDK Clone()
	{
		return new BJPCKIJNPDK(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
