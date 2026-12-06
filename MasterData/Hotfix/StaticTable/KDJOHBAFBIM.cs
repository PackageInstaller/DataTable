using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KDJOHBAFBIM : global::LINLNMOMNGG<IHABAGBBKKB>, IMessage<KDJOHBAFBIM>, IMessage, IEquatable<KDJOHBAFBIM>, IDeepCloneable<KDJOHBAFBIM>
{
	private static readonly MessageParser<KDJOHBAFBIM> MMNJJHHIGGP = new MessageParser<KDJOHBAFBIM>(() => new KDJOHBAFBIM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IHABAGBBKKB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IHABAGBBKKB.IDHIIDONIOL);

	private readonly RepeatedField<IHABAGBBKKB> LOMMLHFDEBO = new RepeatedField<IHABAGBBKKB>();

	[DebuggerNonUserCode]
	public static MessageParser<KDJOHBAFBIM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Rouge2EventTextReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IHABAGBBKKB> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<IHABAGBBKKB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public KDJOHBAFBIM(KDJOHBAFBIM FAGMGGJEEDO)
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
	public KDJOHBAFBIM()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KDJOHBAFBIM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KDJOHBAFBIM);
	}

	[DebuggerNonUserCode]
	public KDJOHBAFBIM Clone()
	{
		return new KDJOHBAFBIM(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(KDJOHBAFBIM FAGMGGJEEDO)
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
}
