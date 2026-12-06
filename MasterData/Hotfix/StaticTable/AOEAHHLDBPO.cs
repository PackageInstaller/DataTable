using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AOEAHHLDBPO : global::LINLNMOMNGG<HMMOLEJLIBI>, IMessage<AOEAHHLDBPO>, IMessage, IEquatable<AOEAHHLDBPO>, IDeepCloneable<AOEAHHLDBPO>
{
	private static readonly MessageParser<AOEAHHLDBPO> MMNJJHHIGGP = new MessageParser<AOEAHHLDBPO>(() => new AOEAHHLDBPO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HMMOLEJLIBI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HMMOLEJLIBI.IDHIIDONIOL);

	private readonly RepeatedField<HMMOLEJLIBI> LOMMLHFDEBO = new RepeatedField<HMMOLEJLIBI>();

	[DebuggerNonUserCode]
	public static MessageParser<AOEAHHLDBPO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EquipPlanReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HMMOLEJLIBI> MDOEPDEILIN => LOMMLHFDEBO;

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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public AOEAHHLDBPO()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public AOEAHHLDBPO Clone()
	{
		return new AOEAHHLDBPO(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(AOEAHHLDBPO FAGMGGJEEDO)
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
	public void MergeFrom(AOEAHHLDBPO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<HMMOLEJLIBI> GHMPEKMPECH()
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AOEAHHLDBPO);
	}

	[DebuggerNonUserCode]
	public AOEAHHLDBPO(AOEAHHLDBPO FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
