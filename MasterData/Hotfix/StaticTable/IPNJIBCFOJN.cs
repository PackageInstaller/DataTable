using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IPNJIBCFOJN : global::LINLNMOMNGG<FOIBLAGDOMM>, IMessage<IPNJIBCFOJN>, IMessage, IEquatable<IPNJIBCFOJN>, IDeepCloneable<IPNJIBCFOJN>
{
	private static readonly MessageParser<IPNJIBCFOJN> MMNJJHHIGGP = new MessageParser<IPNJIBCFOJN>(() => new IPNJIBCFOJN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FOIBLAGDOMM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FOIBLAGDOMM.IDHIIDONIOL);

	private readonly RepeatedField<FOIBLAGDOMM> LOMMLHFDEBO = new RepeatedField<FOIBLAGDOMM>();

	[DebuggerNonUserCode]
	public static MessageParser<IPNJIBCFOJN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzonePropertyDescReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FOIBLAGDOMM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public IPNJIBCFOJN(IPNJIBCFOJN FAGMGGJEEDO)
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
	public IPNJIBCFOJN Clone()
	{
		return new IPNJIBCFOJN(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(IPNJIBCFOJN FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public IPNJIBCFOJN()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IPNJIBCFOJN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<FOIBLAGDOMM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IPNJIBCFOJN);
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
