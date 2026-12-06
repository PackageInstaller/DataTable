using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LLOAAONBFMF : global::LINLNMOMNGG<BAAIOEGFPIH>, IMessage<LLOAAONBFMF>, IMessage, IEquatable<LLOAAONBFMF>, IDeepCloneable<LLOAAONBFMF>
{
	private static readonly MessageParser<LLOAAONBFMF> MMNJJHHIGGP = new MessageParser<LLOAAONBFMF>(() => new LLOAAONBFMF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BAAIOEGFPIH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BAAIOEGFPIH.IDHIIDONIOL);

	private readonly RepeatedField<BAAIOEGFPIH> LOMMLHFDEBO = new RepeatedField<BAAIOEGFPIH>();

	[DebuggerNonUserCode]
	public static MessageParser<LLOAAONBFMF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EffectConditionGroupReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BAAIOEGFPIH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public LLOAAONBFMF(LLOAAONBFMF FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LLOAAONBFMF);
	}

	[DebuggerNonUserCode]
	public LLOAAONBFMF Clone()
	{
		return new LLOAAONBFMF(this);
	}

	[DebuggerNonUserCode]
	public LLOAAONBFMF()
	{
	}

	public override RepeatedField<BAAIOEGFPIH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public bool Equals(LLOAAONBFMF FAGMGGJEEDO)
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
	public void MergeFrom(LLOAAONBFMF FAGMGGJEEDO)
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
}
