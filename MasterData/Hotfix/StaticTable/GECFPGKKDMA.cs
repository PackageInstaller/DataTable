using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GECFPGKKDMA : global::LINLNMOMNGG<APBHBAGHJCD>, IMessage<GECFPGKKDMA>, IMessage, IEquatable<GECFPGKKDMA>, IDeepCloneable<GECFPGKKDMA>
{
	private static readonly MessageParser<GECFPGKKDMA> MMNJJHHIGGP = new MessageParser<GECFPGKKDMA>(() => new GECFPGKKDMA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<APBHBAGHJCD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, APBHBAGHJCD.IDHIIDONIOL);

	private readonly RepeatedField<APBHBAGHJCD> LOMMLHFDEBO = new RepeatedField<APBHBAGHJCD>();

	[DebuggerNonUserCode]
	public static MessageParser<GECFPGKKDMA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Kittycafe2DialogueReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<APBHBAGHJCD> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(GECFPGKKDMA FAGMGGJEEDO)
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
	public GECFPGKKDMA()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public GECFPGKKDMA Clone()
	{
		return new GECFPGKKDMA(this);
	}

	[DebuggerNonUserCode]
	public GECFPGKKDMA(GECFPGKKDMA FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GECFPGKKDMA);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GECFPGKKDMA FAGMGGJEEDO)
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

	public override RepeatedField<APBHBAGHJCD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
