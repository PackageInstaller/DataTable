using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BCDDKHDDFNF : global::LINLNMOMNGG<MINFKMCIPBJ>, IMessage<BCDDKHDDFNF>, IMessage, IEquatable<BCDDKHDDFNF>, IDeepCloneable<BCDDKHDDFNF>
{
	private static readonly MessageParser<BCDDKHDDFNF> MMNJJHHIGGP = new MessageParser<BCDDKHDDFNF>(() => new BCDDKHDDFNF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MINFKMCIPBJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MINFKMCIPBJ.IDHIIDONIOL);

	private readonly RepeatedField<MINFKMCIPBJ> LOMMLHFDEBO = new RepeatedField<MINFKMCIPBJ>();

	[DebuggerNonUserCode]
	public static MessageParser<BCDDKHDDFNF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AudioWeaponReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MINFKMCIPBJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BCDDKHDDFNF);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public BCDDKHDDFNF()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
	public bool Equals(BCDDKHDDFNF FAGMGGJEEDO)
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
	public BCDDKHDDFNF Clone()
	{
		return new BCDDKHDDFNF(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BCDDKHDDFNF FAGMGGJEEDO)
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
	public BCDDKHDDFNF(BCDDKHDDFNF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<MINFKMCIPBJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
