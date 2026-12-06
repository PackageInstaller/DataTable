using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OIKNIIHEEHF : global::LINLNMOMNGG<GNPCKBEKLEH>, IMessage<OIKNIIHEEHF>, IMessage, IEquatable<OIKNIIHEEHF>, IDeepCloneable<OIKNIIHEEHF>
{
	private static readonly MessageParser<OIKNIIHEEHF> MMNJJHHIGGP = new MessageParser<OIKNIIHEEHF>(() => new OIKNIIHEEHF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GNPCKBEKLEH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GNPCKBEKLEH.IDHIIDONIOL);

	private readonly RepeatedField<GNPCKBEKLEH> LOMMLHFDEBO = new RepeatedField<GNPCKBEKLEH>();

	[DebuggerNonUserCode]
	public static MessageParser<OIKNIIHEEHF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsUnlockRecipeReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GNPCKBEKLEH> MDOEPDEILIN => LOMMLHFDEBO;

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
	public OIKNIIHEEHF(OIKNIIHEEHF FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OIKNIIHEEHF);
	}

	[DebuggerNonUserCode]
	public bool Equals(OIKNIIHEEHF FAGMGGJEEDO)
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
	public OIKNIIHEEHF Clone()
	{
		return new OIKNIIHEEHF(this);
	}

	[DebuggerNonUserCode]
	public OIKNIIHEEHF()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OIKNIIHEEHF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<GNPCKBEKLEH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
