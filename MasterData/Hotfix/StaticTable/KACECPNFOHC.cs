using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KACECPNFOHC : global::LINLNMOMNGG<ENLCOFFJOPA>, IMessage<KACECPNFOHC>, IMessage, IEquatable<KACECPNFOHC>, IDeepCloneable<KACECPNFOHC>
{
	private static readonly MessageParser<KACECPNFOHC> MMNJJHHIGGP = new MessageParser<KACECPNFOHC>(() => new KACECPNFOHC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<ENLCOFFJOPA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, ENLCOFFJOPA.IDHIIDONIOL);

	private readonly RepeatedField<ENLCOFFJOPA> LOMMLHFDEBO = new RepeatedField<ENLCOFFJOPA>();

	[DebuggerNonUserCode]
	public static MessageParser<KACECPNFOHC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PackageRecommendReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<ENLCOFFJOPA> MDOEPDEILIN => LOMMLHFDEBO;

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

	public override RepeatedField<ENLCOFFJOPA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public KACECPNFOHC Clone()
	{
		return new KACECPNFOHC(this);
	}

	[DebuggerNonUserCode]
	public KACECPNFOHC()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KACECPNFOHC FAGMGGJEEDO)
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
	public KACECPNFOHC(KACECPNFOHC FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public bool Equals(KACECPNFOHC FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KACECPNFOHC);
	}
}
