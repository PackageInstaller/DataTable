using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HCKHNDEJNIE : global::LINLNMOMNGG<GHLAHDLMIHB>, IMessage<HCKHNDEJNIE>, IMessage, IEquatable<HCKHNDEJNIE>, IDeepCloneable<HCKHNDEJNIE>
{
	private static readonly MessageParser<HCKHNDEJNIE> MMNJJHHIGGP = new MessageParser<HCKHNDEJNIE>(() => new HCKHNDEJNIE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GHLAHDLMIHB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GHLAHDLMIHB.IDHIIDONIOL);

	private readonly RepeatedField<GHLAHDLMIHB> LOMMLHFDEBO = new RepeatedField<GHLAHDLMIHB>();

	[DebuggerNonUserCode]
	public static MessageParser<HCKHNDEJNIE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyOutfitGroupReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GHLAHDLMIHB> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(HCKHNDEJNIE FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public HCKHNDEJNIE()
	{
	}

	[DebuggerNonUserCode]
	public HCKHNDEJNIE Clone()
	{
		return new HCKHNDEJNIE(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HCKHNDEJNIE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HCKHNDEJNIE);
	}

	[DebuggerNonUserCode]
	public HCKHNDEJNIE(HCKHNDEJNIE FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<GHLAHDLMIHB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
