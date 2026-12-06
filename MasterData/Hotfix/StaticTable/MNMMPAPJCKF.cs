using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MNMMPAPJCKF : global::LINLNMOMNGG<OKFPIILDHKJ>, IMessage<MNMMPAPJCKF>, IMessage, IEquatable<MNMMPAPJCKF>, IDeepCloneable<MNMMPAPJCKF>
{
	private static readonly MessageParser<MNMMPAPJCKF> MMNJJHHIGGP = new MessageParser<MNMMPAPJCKF>(() => new MNMMPAPJCKF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OKFPIILDHKJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OKFPIILDHKJ.IDHIIDONIOL);

	private readonly RepeatedField<OKFPIILDHKJ> LOMMLHFDEBO = new RepeatedField<OKFPIILDHKJ>();

	[DebuggerNonUserCode]
	public static MessageParser<MNMMPAPJCKF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CharacterAvgTypeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OKFPIILDHKJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public MNMMPAPJCKF(MNMMPAPJCKF FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public MNMMPAPJCKF()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MNMMPAPJCKF);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MNMMPAPJCKF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(MNMMPAPJCKF FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public MNMMPAPJCKF Clone()
	{
		return new MNMMPAPJCKF(this);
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

	public override RepeatedField<OKFPIILDHKJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
