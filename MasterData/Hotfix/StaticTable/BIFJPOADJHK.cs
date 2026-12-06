using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BIFJPOADJHK : global::LINLNMOMNGG<AEANICPOPNF>, IMessage<BIFJPOADJHK>, IMessage, IEquatable<BIFJPOADJHK>, IDeepCloneable<BIFJPOADJHK>
{
	private static readonly MessageParser<BIFJPOADJHK> MMNJJHHIGGP = new MessageParser<BIFJPOADJHK>(() => new BIFJPOADJHK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AEANICPOPNF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AEANICPOPNF.IDHIIDONIOL);

	private readonly RepeatedField<AEANICPOPNF> LOMMLHFDEBO = new RepeatedField<AEANICPOPNF>();

	[DebuggerNonUserCode]
	public static MessageParser<BIFJPOADJHK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeBattleReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AEANICPOPNF> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public BIFJPOADJHK Clone()
	{
		return new BIFJPOADJHK(this);
	}

	[DebuggerNonUserCode]
	public BIFJPOADJHK(BIFJPOADJHK FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(BIFJPOADJHK FAGMGGJEEDO)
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
	public void MergeFrom(BIFJPOADJHK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public BIFJPOADJHK()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BIFJPOADJHK);
	}

	public override RepeatedField<AEANICPOPNF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
}
