using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OKMINNJBJDI : global::LINLNMOMNGG<PJGPOJDKCLG>, IMessage<OKMINNJBJDI>, IMessage, IEquatable<OKMINNJBJDI>, IDeepCloneable<OKMINNJBJDI>
{
	private static readonly MessageParser<OKMINNJBJDI> MMNJJHHIGGP = new MessageParser<OKMINNJBJDI>(() => new OKMINNJBJDI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PJGPOJDKCLG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PJGPOJDKCLG.IDHIIDONIOL);

	private readonly RepeatedField<PJGPOJDKCLG> LOMMLHFDEBO = new RepeatedField<PJGPOJDKCLG>();

	[DebuggerNonUserCode]
	public static MessageParser<OKMINNJBJDI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyCookIllustrationsLevelReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PJGPOJDKCLG> MDOEPDEILIN => LOMMLHFDEBO;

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
	public bool Equals(OKMINNJBJDI FAGMGGJEEDO)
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
	public void MergeFrom(OKMINNJBJDI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public OKMINNJBJDI Clone()
	{
		return new OKMINNJBJDI(this);
	}

	[DebuggerNonUserCode]
	public OKMINNJBJDI(OKMINNJBJDI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OKMINNJBJDI);
	}

	[DebuggerNonUserCode]
	public OKMINNJBJDI()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<PJGPOJDKCLG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
