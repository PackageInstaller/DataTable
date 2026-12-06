using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BDMLEEKKAFL : global::LINLNMOMNGG<PLJKGHBCCNC>, IMessage<BDMLEEKKAFL>, IMessage, IEquatable<BDMLEEKKAFL>, IDeepCloneable<BDMLEEKKAFL>
{
	private static readonly MessageParser<BDMLEEKKAFL> MMNJJHHIGGP = new MessageParser<BDMLEEKKAFL>(() => new BDMLEEKKAFL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PLJKGHBCCNC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PLJKGHBCCNC.IDHIIDONIOL);

	private readonly RepeatedField<PLJKGHBCCNC> LOMMLHFDEBO = new RepeatedField<PLJKGHBCCNC>();

	[DebuggerNonUserCode]
	public static MessageParser<BDMLEEKKAFL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MotorcycleMissionReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PLJKGHBCCNC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BDMLEEKKAFL);
	}

	[DebuggerNonUserCode]
	public BDMLEEKKAFL Clone()
	{
		return new BDMLEEKKAFL(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public BDMLEEKKAFL()
	{
	}

	[DebuggerNonUserCode]
	public BDMLEEKKAFL(BDMLEEKKAFL FAGMGGJEEDO)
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
	public bool Equals(BDMLEEKKAFL FAGMGGJEEDO)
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
	public void MergeFrom(BDMLEEKKAFL FAGMGGJEEDO)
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

	public override RepeatedField<PLJKGHBCCNC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
