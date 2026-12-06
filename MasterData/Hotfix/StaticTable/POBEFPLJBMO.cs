using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class POBEFPLJBMO : global::LINLNMOMNGG<PPNGEMIONBK>, IMessage<POBEFPLJBMO>, IMessage, IEquatable<POBEFPLJBMO>, IDeepCloneable<POBEFPLJBMO>
{
	private static readonly MessageParser<POBEFPLJBMO> MMNJJHHIGGP = new MessageParser<POBEFPLJBMO>(() => new POBEFPLJBMO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PPNGEMIONBK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PPNGEMIONBK.IDHIIDONIOL);

	private readonly RepeatedField<PPNGEMIONBK> LOMMLHFDEBO = new RepeatedField<PPNGEMIONBK>();

	[DebuggerNonUserCode]
	public static MessageParser<POBEFPLJBMO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => WeaponModSkinReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PPNGEMIONBK> MDOEPDEILIN => LOMMLHFDEBO;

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
	public void MergeFrom(POBEFPLJBMO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public POBEFPLJBMO(POBEFPLJBMO FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(POBEFPLJBMO FAGMGGJEEDO)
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
	public POBEFPLJBMO()
	{
	}

	[DebuggerNonUserCode]
	public POBEFPLJBMO Clone()
	{
		return new POBEFPLJBMO(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as POBEFPLJBMO);
	}

	public override RepeatedField<PPNGEMIONBK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
