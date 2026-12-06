using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DAIAHDBIIKG : global::LINLNMOMNGG<NFGKOOLLNEM>, IMessage<DAIAHDBIIKG>, IMessage, IEquatable<DAIAHDBIIKG>, IDeepCloneable<DAIAHDBIIKG>
{
	private static readonly MessageParser<DAIAHDBIIKG> MMNJJHHIGGP = new MessageParser<DAIAHDBIIKG>(() => new DAIAHDBIIKG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NFGKOOLLNEM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NFGKOOLLNEM.IDHIIDONIOL);

	private readonly RepeatedField<NFGKOOLLNEM> LOMMLHFDEBO = new RepeatedField<NFGKOOLLNEM>();

	[DebuggerNonUserCode]
	public static MessageParser<DAIAHDBIIKG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityResourceListReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NFGKOOLLNEM> MDOEPDEILIN => LOMMLHFDEBO;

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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DAIAHDBIIKG);
	}

	[DebuggerNonUserCode]
	public DAIAHDBIIKG()
	{
	}

	public override RepeatedField<NFGKOOLLNEM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(DAIAHDBIIKG FAGMGGJEEDO)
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
	public void MergeFrom(DAIAHDBIIKG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public DAIAHDBIIKG(DAIAHDBIIKG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public DAIAHDBIIKG Clone()
	{
		return new DAIAHDBIIKG(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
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
