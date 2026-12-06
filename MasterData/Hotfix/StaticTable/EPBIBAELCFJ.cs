using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EPBIBAELCFJ : global::LINLNMOMNGG<JBCBMCNLDCM>, IMessage<EPBIBAELCFJ>, IMessage, IEquatable<EPBIBAELCFJ>, IDeepCloneable<EPBIBAELCFJ>
{
	private static readonly MessageParser<EPBIBAELCFJ> MMNJJHHIGGP = new MessageParser<EPBIBAELCFJ>(() => new EPBIBAELCFJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JBCBMCNLDCM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JBCBMCNLDCM.IDHIIDONIOL);

	private readonly RepeatedField<JBCBMCNLDCM> LOMMLHFDEBO = new RepeatedField<JBCBMCNLDCM>();

	[DebuggerNonUserCode]
	public static MessageParser<EPBIBAELCFJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarBossrushReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JBCBMCNLDCM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EPBIBAELCFJ);
	}

	[DebuggerNonUserCode]
	public EPBIBAELCFJ()
	{
	}

	public override RepeatedField<JBCBMCNLDCM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public EPBIBAELCFJ(EPBIBAELCFJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public EPBIBAELCFJ Clone()
	{
		return new EPBIBAELCFJ(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EPBIBAELCFJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(EPBIBAELCFJ FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
