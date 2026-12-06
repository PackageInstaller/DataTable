using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CEFCDJCADBN : global::LINLNMOMNGG<DOFJFJDPBBE>, IMessage<CEFCDJCADBN>, IMessage, IEquatable<CEFCDJCADBN>, IDeepCloneable<CEFCDJCADBN>
{
	private static readonly MessageParser<CEFCDJCADBN> MMNJJHHIGGP = new MessageParser<CEFCDJCADBN>(() => new CEFCDJCADBN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DOFJFJDPBBE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DOFJFJDPBBE.IDHIIDONIOL);

	private readonly RepeatedField<DOFJFJDPBBE> LOMMLHFDEBO = new RepeatedField<DOFJFJDPBBE>();

	[DebuggerNonUserCode]
	public static MessageParser<CEFCDJCADBN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MotorcycleWeaponReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DOFJFJDPBBE> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public CEFCDJCADBN Clone()
	{
		return new CEFCDJCADBN(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public CEFCDJCADBN()
	{
	}

	[DebuggerNonUserCode]
	public CEFCDJCADBN(CEFCDJCADBN FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<DOFJFJDPBBE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CEFCDJCADBN);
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
	public void MergeFrom(CEFCDJCADBN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(CEFCDJCADBN FAGMGGJEEDO)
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
}
