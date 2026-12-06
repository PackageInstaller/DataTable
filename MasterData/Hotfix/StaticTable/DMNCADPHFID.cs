using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DMNCADPHFID : global::LINLNMOMNGG<OCBLMHGKBFG>, IMessage<DMNCADPHFID>, IMessage, IEquatable<DMNCADPHFID>, IDeepCloneable<DMNCADPHFID>
{
	private static readonly MessageParser<DMNCADPHFID> MMNJJHHIGGP = new MessageParser<DMNCADPHFID>(() => new DMNCADPHFID());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OCBLMHGKBFG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OCBLMHGKBFG.IDHIIDONIOL);

	private readonly RepeatedField<OCBLMHGKBFG> LOMMLHFDEBO = new RepeatedField<OCBLMHGKBFG>();

	[DebuggerNonUserCode]
	public static MessageParser<DMNCADPHFID> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SystemDarkovPptReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OCBLMHGKBFG> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<OCBLMHGKBFG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public DMNCADPHFID Clone()
	{
		return new DMNCADPHFID(this);
	}

	[DebuggerNonUserCode]
	public DMNCADPHFID(DMNCADPHFID FAGMGGJEEDO)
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
	public void MergeFrom(DMNCADPHFID FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public DMNCADPHFID()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DMNCADPHFID);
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
	public bool Equals(DMNCADPHFID FAGMGGJEEDO)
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
