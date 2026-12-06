using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FJDLKNJBMFJ : global::LINLNMOMNGG<ODJGHCMBEPF>, IMessage<FJDLKNJBMFJ>, IMessage, IEquatable<FJDLKNJBMFJ>, IDeepCloneable<FJDLKNJBMFJ>
{
	private static readonly MessageParser<FJDLKNJBMFJ> MMNJJHHIGGP = new MessageParser<FJDLKNJBMFJ>(() => new FJDLKNJBMFJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<ODJGHCMBEPF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, ODJGHCMBEPF.IDHIIDONIOL);

	private readonly RepeatedField<ODJGHCMBEPF> LOMMLHFDEBO = new RepeatedField<ODJGHCMBEPF>();

	[DebuggerNonUserCode]
	public static MessageParser<FJDLKNJBMFJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsQuestTargetGroupReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<ODJGHCMBEPF> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public FJDLKNJBMFJ(FJDLKNJBMFJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public FJDLKNJBMFJ Clone()
	{
		return new FJDLKNJBMFJ(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public FJDLKNJBMFJ()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(FJDLKNJBMFJ FAGMGGJEEDO)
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

	public override RepeatedField<ODJGHCMBEPF> GHMPEKMPECH()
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
	public void MergeFrom(FJDLKNJBMFJ FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as FJDLKNJBMFJ);
	}
}
