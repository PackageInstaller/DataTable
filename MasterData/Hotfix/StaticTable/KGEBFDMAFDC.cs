using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KGEBFDMAFDC : global::LINLNMOMNGG<CBHIFLMPBDN>, IMessage<KGEBFDMAFDC>, IMessage, IEquatable<KGEBFDMAFDC>, IDeepCloneable<KGEBFDMAFDC>
{
	private static readonly MessageParser<KGEBFDMAFDC> MMNJJHHIGGP = new MessageParser<KGEBFDMAFDC>(() => new KGEBFDMAFDC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CBHIFLMPBDN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CBHIFLMPBDN.IDHIIDONIOL);

	private readonly RepeatedField<CBHIFLMPBDN> LOMMLHFDEBO = new RepeatedField<CBHIFLMPBDN>();

	[DebuggerNonUserCode]
	public static MessageParser<KGEBFDMAFDC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneSystemEndlessRewardReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CBHIFLMPBDN> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public KGEBFDMAFDC(KGEBFDMAFDC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<CBHIFLMPBDN> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public KGEBFDMAFDC()
	{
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
	public void MergeFrom(KGEBFDMAFDC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(KGEBFDMAFDC FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KGEBFDMAFDC);
	}

	[DebuggerNonUserCode]
	public KGEBFDMAFDC Clone()
	{
		return new KGEBFDMAFDC(this);
	}
}
