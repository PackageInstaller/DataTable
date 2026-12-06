using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NOENMHANNIK : global::LINLNMOMNGG<MNBCNOONEKO>, IMessage<NOENMHANNIK>, IMessage, IEquatable<NOENMHANNIK>, IDeepCloneable<NOENMHANNIK>
{
	private static readonly MessageParser<NOENMHANNIK> MMNJJHHIGGP = new MessageParser<NOENMHANNIK>(() => new NOENMHANNIK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MNBCNOONEKO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MNBCNOONEKO.IDHIIDONIOL);

	private readonly RepeatedField<MNBCNOONEKO> LOMMLHFDEBO = new RepeatedField<MNBCNOONEKO>();

	[DebuggerNonUserCode]
	public static MessageParser<NOENMHANNIK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ModPowerEffectReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MNBCNOONEKO> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public NOENMHANNIK(NOENMHANNIK FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public NOENMHANNIK Clone()
	{
		return new NOENMHANNIK(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(NOENMHANNIK FAGMGGJEEDO)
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

	public override RepeatedField<MNBCNOONEKO> GHMPEKMPECH()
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
	public NOENMHANNIK()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
	public void MergeFrom(NOENMHANNIK FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NOENMHANNIK);
	}
}
