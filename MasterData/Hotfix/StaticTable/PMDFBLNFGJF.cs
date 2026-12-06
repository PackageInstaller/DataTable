using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PMDFBLNFGJF : global::LINLNMOMNGG<HADAAECEBKH>, IMessage<PMDFBLNFGJF>, IMessage, IEquatable<PMDFBLNFGJF>, IDeepCloneable<PMDFBLNFGJF>
{
	private static readonly MessageParser<PMDFBLNFGJF> MMNJJHHIGGP = new MessageParser<PMDFBLNFGJF>(() => new PMDFBLNFGJF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HADAAECEBKH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HADAAECEBKH.IDHIIDONIOL);

	private readonly RepeatedField<HADAAECEBKH> LOMMLHFDEBO = new RepeatedField<HADAAECEBKH>();

	[DebuggerNonUserCode]
	public static MessageParser<PMDFBLNFGJF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => HandmadeConfigReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HADAAECEBKH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public PMDFBLNFGJF()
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
		return Equals(FAGMGGJEEDO as PMDFBLNFGJF);
	}

	[DebuggerNonUserCode]
	public PMDFBLNFGJF Clone()
	{
		return new PMDFBLNFGJF(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<HADAAECEBKH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PMDFBLNFGJF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(PMDFBLNFGJF FAGMGGJEEDO)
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
	public PMDFBLNFGJF(PMDFBLNFGJF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
