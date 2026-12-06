using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BBJLMPJGOPC : global::LINLNMOMNGG<NCAOJAFHLNF>, IMessage<BBJLMPJGOPC>, IMessage, IEquatable<BBJLMPJGOPC>, IDeepCloneable<BBJLMPJGOPC>
{
	private static readonly MessageParser<BBJLMPJGOPC> MMNJJHHIGGP = new MessageParser<BBJLMPJGOPC>(() => new BBJLMPJGOPC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NCAOJAFHLNF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NCAOJAFHLNF.IDHIIDONIOL);

	private readonly RepeatedField<NCAOJAFHLNF> LOMMLHFDEBO = new RepeatedField<NCAOJAFHLNF>();

	[DebuggerNonUserCode]
	public static MessageParser<BBJLMPJGOPC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LoveTalentKeyReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NCAOJAFHLNF> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(BBJLMPJGOPC FAGMGGJEEDO)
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
	public BBJLMPJGOPC(BBJLMPJGOPC FAGMGGJEEDO)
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
	public BBJLMPJGOPC Clone()
	{
		return new BBJLMPJGOPC(this);
	}

	public override RepeatedField<NCAOJAFHLNF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BBJLMPJGOPC);
	}

	[DebuggerNonUserCode]
	public BBJLMPJGOPC()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(BBJLMPJGOPC FAGMGGJEEDO)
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
