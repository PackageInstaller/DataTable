using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HBDCNNJFPDC : global::LINLNMOMNGG<EDMDMPHADHM>, IMessage<HBDCNNJFPDC>, IMessage, IEquatable<HBDCNNJFPDC>, IDeepCloneable<HBDCNNJFPDC>
{
	private static readonly MessageParser<HBDCNNJFPDC> MMNJJHHIGGP = new MessageParser<HBDCNNJFPDC>(() => new HBDCNNJFPDC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EDMDMPHADHM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EDMDMPHADHM.IDHIIDONIOL);

	private readonly RepeatedField<EDMDMPHADHM> LOMMLHFDEBO = new RepeatedField<EDMDMPHADHM>();

	[DebuggerNonUserCode]
	public static MessageParser<HBDCNNJFPDC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AnniversaryConfigReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EDMDMPHADHM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public HBDCNNJFPDC(HBDCNNJFPDC FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HBDCNNJFPDC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public HBDCNNJFPDC Clone()
	{
		return new HBDCNNJFPDC(this);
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

	public override RepeatedField<EDMDMPHADHM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public HBDCNNJFPDC()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HBDCNNJFPDC);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(HBDCNNJFPDC FAGMGGJEEDO)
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
}
