using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ODBIHFBCGNJ : global::LINLNMOMNGG<LEEEKGHLBBM>, IMessage<ODBIHFBCGNJ>, IMessage, IEquatable<ODBIHFBCGNJ>, IDeepCloneable<ODBIHFBCGNJ>
{
	private static readonly MessageParser<ODBIHFBCGNJ> MMNJJHHIGGP = new MessageParser<ODBIHFBCGNJ>(() => new ODBIHFBCGNJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LEEEKGHLBBM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LEEEKGHLBBM.IDHIIDONIOL);

	private readonly RepeatedField<LEEEKGHLBBM> LOMMLHFDEBO = new RepeatedField<LEEEKGHLBBM>();

	[DebuggerNonUserCode]
	public static MessageParser<ODBIHFBCGNJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsWeaponLevelReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LEEEKGHLBBM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public ODBIHFBCGNJ Clone()
	{
		return new ODBIHFBCGNJ(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ODBIHFBCGNJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ODBIHFBCGNJ FAGMGGJEEDO)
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
	public bool Equals(ODBIHFBCGNJ FAGMGGJEEDO)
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

	public override RepeatedField<LEEEKGHLBBM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public ODBIHFBCGNJ()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public ODBIHFBCGNJ(ODBIHFBCGNJ FAGMGGJEEDO)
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
