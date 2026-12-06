using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OAMNLABFPDO : global::LINLNMOMNGG<AOIKLDHDCKF>, IMessage<OAMNLABFPDO>, IMessage, IEquatable<OAMNLABFPDO>, IDeepCloneable<OAMNLABFPDO>
{
	private static readonly MessageParser<OAMNLABFPDO> MMNJJHHIGGP = new MessageParser<OAMNLABFPDO>(() => new OAMNLABFPDO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AOIKLDHDCKF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AOIKLDHDCKF.IDHIIDONIOL);

	private readonly RepeatedField<AOIKLDHDCKF> LOMMLHFDEBO = new RepeatedField<AOIKLDHDCKF>();

	[DebuggerNonUserCode]
	public static MessageParser<OAMNLABFPDO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => IdcardMedalReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AOIKLDHDCKF> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OAMNLABFPDO);
	}

	[DebuggerNonUserCode]
	public OAMNLABFPDO()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(OAMNLABFPDO FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public OAMNLABFPDO(OAMNLABFPDO FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public OAMNLABFPDO Clone()
	{
		return new OAMNLABFPDO(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	public override RepeatedField<AOIKLDHDCKF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OAMNLABFPDO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
