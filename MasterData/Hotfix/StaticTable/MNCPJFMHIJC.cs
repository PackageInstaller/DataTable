using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MNCPJFMHIJC : global::LINLNMOMNGG<EEGLHOPCEOB>, IMessage<MNCPJFMHIJC>, IMessage, IEquatable<MNCPJFMHIJC>, IDeepCloneable<MNCPJFMHIJC>
{
	private static readonly MessageParser<MNCPJFMHIJC> MMNJJHHIGGP = new MessageParser<MNCPJFMHIJC>(() => new MNCPJFMHIJC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EEGLHOPCEOB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EEGLHOPCEOB.IDHIIDONIOL);

	private readonly RepeatedField<EEGLHOPCEOB> LOMMLHFDEBO = new RepeatedField<EEGLHOPCEOB>();

	[DebuggerNonUserCode]
	public static MessageParser<MNCPJFMHIJC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageStepReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EEGLHOPCEOB> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<EEGLHOPCEOB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(MNCPJFMHIJC FAGMGGJEEDO)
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
	public MNCPJFMHIJC()
	{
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

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MNCPJFMHIJC);
	}

	[DebuggerNonUserCode]
	public MNCPJFMHIJC Clone()
	{
		return new MNCPJFMHIJC(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MNCPJFMHIJC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public MNCPJFMHIJC(MNCPJFMHIJC FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
