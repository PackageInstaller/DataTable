using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NMGJODFDJBJ : global::LINLNMOMNGG<GMNIKKKELPH>, IMessage<NMGJODFDJBJ>, IMessage, IEquatable<NMGJODFDJBJ>, IDeepCloneable<NMGJODFDJBJ>
{
	private static readonly MessageParser<NMGJODFDJBJ> MMNJJHHIGGP = new MessageParser<NMGJODFDJBJ>(() => new NMGJODFDJBJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GMNIKKKELPH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GMNIKKKELPH.IDHIIDONIOL);

	private readonly RepeatedField<GMNIKKKELPH> LOMMLHFDEBO = new RepeatedField<GMNIKKKELPH>();

	[DebuggerNonUserCode]
	public static MessageParser<NMGJODFDJBJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyMNgameDoodlejumpLevelReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GMNIKKKELPH> MDOEPDEILIN => LOMMLHFDEBO;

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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public NMGJODFDJBJ()
	{
	}

	[DebuggerNonUserCode]
	public NMGJODFDJBJ(NMGJODFDJBJ FAGMGGJEEDO)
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
	public NMGJODFDJBJ Clone()
	{
		return new NMGJODFDJBJ(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(NMGJODFDJBJ FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NMGJODFDJBJ);
	}

	public override RepeatedField<GMNIKKKELPH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NMGJODFDJBJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
