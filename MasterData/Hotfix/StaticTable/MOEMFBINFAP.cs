using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MOEMFBINFAP : global::LINLNMOMNGG<KGHADNCIGCP>, IMessage<MOEMFBINFAP>, IMessage, IEquatable<MOEMFBINFAP>, IDeepCloneable<MOEMFBINFAP>
{
	private static readonly MessageParser<MOEMFBINFAP> MMNJJHHIGGP = new MessageParser<MOEMFBINFAP>(() => new MOEMFBINFAP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KGHADNCIGCP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KGHADNCIGCP.IDHIIDONIOL);

	private readonly RepeatedField<KGHADNCIGCP> LOMMLHFDEBO = new RepeatedField<KGHADNCIGCP>();

	[DebuggerNonUserCode]
	public static MessageParser<MOEMFBINFAP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimTaskIndexReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KGHADNCIGCP> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public MOEMFBINFAP()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MOEMFBINFAP);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<KGHADNCIGCP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(MOEMFBINFAP FAGMGGJEEDO)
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
	public MOEMFBINFAP Clone()
	{
		return new MOEMFBINFAP(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MOEMFBINFAP FAGMGGJEEDO)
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
	public MOEMFBINFAP(MOEMFBINFAP FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
