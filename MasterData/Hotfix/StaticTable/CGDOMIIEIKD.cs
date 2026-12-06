using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CGDOMIIEIKD : global::LINLNMOMNGG<AJEKMOBGMKF>, IMessage<CGDOMIIEIKD>, IMessage, IEquatable<CGDOMIIEIKD>, IDeepCloneable<CGDOMIIEIKD>
{
	private static readonly MessageParser<CGDOMIIEIKD> MMNJJHHIGGP = new MessageParser<CGDOMIIEIKD>(() => new CGDOMIIEIKD());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AJEKMOBGMKF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AJEKMOBGMKF.IDHIIDONIOL);

	private readonly RepeatedField<AJEKMOBGMKF> LOMMLHFDEBO = new RepeatedField<AJEKMOBGMKF>();

	[DebuggerNonUserCode]
	public static MessageParser<CGDOMIIEIKD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TimelineConfigReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AJEKMOBGMKF> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<AJEKMOBGMKF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CGDOMIIEIKD);
	}

	[DebuggerNonUserCode]
	public CGDOMIIEIKD(CGDOMIIEIKD FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public CGDOMIIEIKD()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CGDOMIIEIKD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public CGDOMIIEIKD Clone()
	{
		return new CGDOMIIEIKD(this);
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(CGDOMIIEIKD FAGMGGJEEDO)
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
