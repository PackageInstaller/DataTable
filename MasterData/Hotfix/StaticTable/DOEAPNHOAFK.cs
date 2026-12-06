using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DOEAPNHOAFK : global::LINLNMOMNGG<JJBPLKFAJEL>, IMessage<DOEAPNHOAFK>, IMessage, IEquatable<DOEAPNHOAFK>, IDeepCloneable<DOEAPNHOAFK>
{
	private static readonly MessageParser<DOEAPNHOAFK> MMNJJHHIGGP = new MessageParser<DOEAPNHOAFK>(() => new DOEAPNHOAFK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JJBPLKFAJEL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JJBPLKFAJEL.IDHIIDONIOL);

	private readonly RepeatedField<JJBPLKFAJEL> LOMMLHFDEBO = new RepeatedField<JJBPLKFAJEL>();

	[DebuggerNonUserCode]
	public static MessageParser<DOEAPNHOAFK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovBuffConfigReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JJBPLKFAJEL> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<JJBPLKFAJEL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public DOEAPNHOAFK(DOEAPNHOAFK FAGMGGJEEDO)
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
	public DOEAPNHOAFK()
	{
	}

	[DebuggerNonUserCode]
	public DOEAPNHOAFK Clone()
	{
		return new DOEAPNHOAFK(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(DOEAPNHOAFK FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public void MergeFrom(DOEAPNHOAFK FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DOEAPNHOAFK);
	}
}
