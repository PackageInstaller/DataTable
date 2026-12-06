using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JPDONFNFFHC : global::LINLNMOMNGG<AOIPBOHMHFP>, IMessage<JPDONFNFFHC>, IMessage, IEquatable<JPDONFNFFHC>, IDeepCloneable<JPDONFNFFHC>
{
	private static readonly MessageParser<JPDONFNFFHC> MMNJJHHIGGP = new MessageParser<JPDONFNFFHC>(() => new JPDONFNFFHC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AOIPBOHMHFP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AOIPBOHMHFP.IDHIIDONIOL);

	private readonly RepeatedField<AOIPBOHMHFP> LOMMLHFDEBO = new RepeatedField<AOIPBOHMHFP>();

	[DebuggerNonUserCode]
	public static MessageParser<JPDONFNFFHC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneMapEthnicReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AOIPBOHMHFP> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(JPDONFNFFHC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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

	public override RepeatedField<AOIPBOHMHFP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JPDONFNFFHC);
	}

	[DebuggerNonUserCode]
	public JPDONFNFFHC(JPDONFNFFHC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public JPDONFNFFHC()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public JPDONFNFFHC Clone()
	{
		return new JPDONFNFFHC(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(JPDONFNFFHC FAGMGGJEEDO)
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
