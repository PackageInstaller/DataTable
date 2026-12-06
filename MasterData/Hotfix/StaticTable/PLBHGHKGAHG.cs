using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PLBHGHKGAHG : global::LINLNMOMNGG<MCNEBNEPDEA>, IMessage<PLBHGHKGAHG>, IMessage, IEquatable<PLBHGHKGAHG>, IDeepCloneable<PLBHGHKGAHG>
{
	private static readonly MessageParser<PLBHGHKGAHG> MMNJJHHIGGP = new MessageParser<PLBHGHKGAHG>(() => new PLBHGHKGAHG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MCNEBNEPDEA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MCNEBNEPDEA.IDHIIDONIOL);

	private readonly RepeatedField<MCNEBNEPDEA> LOMMLHFDEBO = new RepeatedField<MCNEBNEPDEA>();

	[DebuggerNonUserCode]
	public static MessageParser<PLBHGHKGAHG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Kittycafe2ActConditionReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MCNEBNEPDEA> MDOEPDEILIN => LOMMLHFDEBO;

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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PLBHGHKGAHG);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PLBHGHKGAHG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<MCNEBNEPDEA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(PLBHGHKGAHG FAGMGGJEEDO)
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
	public PLBHGHKGAHG Clone()
	{
		return new PLBHGHKGAHG(this);
	}

	[DebuggerNonUserCode]
	public PLBHGHKGAHG()
	{
	}

	[DebuggerNonUserCode]
	public PLBHGHKGAHG(PLBHGHKGAHG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
