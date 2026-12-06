using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MDCHNNCHAAF : global::LINLNMOMNGG<DGGCNFNKLAG>, IMessage<MDCHNNCHAAF>, IMessage, IEquatable<MDCHNNCHAAF>, IDeepCloneable<MDCHNNCHAAF>
{
	private static readonly MessageParser<MDCHNNCHAAF> MMNJJHHIGGP = new MessageParser<MDCHNNCHAAF>(() => new MDCHNNCHAAF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DGGCNFNKLAG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DGGCNFNKLAG.IDHIIDONIOL);

	private readonly RepeatedField<DGGCNFNKLAG> LOMMLHFDEBO = new RepeatedField<DGGCNFNKLAG>();

	[DebuggerNonUserCode]
	public static MessageParser<MDCHNNCHAAF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GachaClothesReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DGGCNFNKLAG> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public MDCHNNCHAAF(MDCHNNCHAAF FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as MDCHNNCHAAF);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public MDCHNNCHAAF Clone()
	{
		return new MDCHNNCHAAF(this);
	}

	[DebuggerNonUserCode]
	public MDCHNNCHAAF()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(MDCHNNCHAAF FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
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

	public override RepeatedField<DGGCNFNKLAG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MDCHNNCHAAF FAGMGGJEEDO)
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
