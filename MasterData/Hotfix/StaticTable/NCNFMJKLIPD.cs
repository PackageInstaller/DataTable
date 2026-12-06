using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NCNFMJKLIPD : global::LINLNMOMNGG<CMJOKLBDPIE>, IMessage<NCNFMJKLIPD>, IMessage, IEquatable<NCNFMJKLIPD>, IDeepCloneable<NCNFMJKLIPD>
{
	private static readonly MessageParser<NCNFMJKLIPD> MMNJJHHIGGP = new MessageParser<NCNFMJKLIPD>(() => new NCNFMJKLIPD());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CMJOKLBDPIE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CMJOKLBDPIE.IDHIIDONIOL);

	private readonly RepeatedField<CMJOKLBDPIE> LOMMLHFDEBO = new RepeatedField<CMJOKLBDPIE>();

	[DebuggerNonUserCode]
	public static MessageParser<NCNFMJKLIPD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DormBranchstateReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CMJOKLBDPIE> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<CMJOKLBDPIE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public NCNFMJKLIPD Clone()
	{
		return new NCNFMJKLIPD(this);
	}

	[DebuggerNonUserCode]
	public NCNFMJKLIPD()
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NCNFMJKLIPD);
	}

	[DebuggerNonUserCode]
	public bool Equals(NCNFMJKLIPD FAGMGGJEEDO)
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
	public void MergeFrom(NCNFMJKLIPD FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public NCNFMJKLIPD(NCNFMJKLIPD FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
