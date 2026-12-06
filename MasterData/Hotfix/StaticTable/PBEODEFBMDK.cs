using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PBEODEFBMDK : global::LINLNMOMNGG<CBONBBJHEDG>, IMessage<PBEODEFBMDK>, IMessage, IEquatable<PBEODEFBMDK>, IDeepCloneable<PBEODEFBMDK>
{
	private static readonly MessageParser<PBEODEFBMDK> MMNJJHHIGGP = new MessageParser<PBEODEFBMDK>(() => new PBEODEFBMDK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CBONBBJHEDG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CBONBBJHEDG.IDHIIDONIOL);

	private readonly RepeatedField<CBONBBJHEDG> LOMMLHFDEBO = new RepeatedField<CBONBBJHEDG>();

	[DebuggerNonUserCode]
	public static MessageParser<PBEODEFBMDK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimConfigReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CBONBBJHEDG> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public PBEODEFBMDK()
	{
	}

	public override RepeatedField<CBONBBJHEDG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PBEODEFBMDK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PBEODEFBMDK);
	}

	[DebuggerNonUserCode]
	public PBEODEFBMDK Clone()
	{
		return new PBEODEFBMDK(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(PBEODEFBMDK FAGMGGJEEDO)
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
	public PBEODEFBMDK(PBEODEFBMDK FAGMGGJEEDO)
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
}
