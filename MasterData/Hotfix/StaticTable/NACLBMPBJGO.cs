using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NACLBMPBJGO : IMessage<NACLBMPBJGO>, IMessage, IEquatable<NACLBMPBJGO>, IDeepCloneable<NACLBMPBJGO>
{
	private static readonly MessageParser<NACLBMPBJGO> MMNJJHHIGGP = new MessageParser<NACLBMPBJGO>(() => new NACLBMPBJGO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PBHEIAHKNJD = 1;

	private string GNLIAMDGJOG = "";

	public const int EIECHIBGHPG = 2;

	private string HIHJAGJLANO = "";

	public const int IMBIICNIFCA = 3;

	private static readonly FieldCodec<JGIEGFKJFEH> IGKMHBJCNKB = FieldCodec.ForMessage(26u, JGIEGFKJFEH.IDHIIDONIOL);

	private readonly RepeatedField<JGIEGFKJFEH> LALINIHAOBN = new RepeatedField<JGIEGFKJFEH>();

	private bool EHHMPFBCLFD;

	private readonly List<JGIEGFKJFEH> MHAOGMMNILC = new List<JGIEGFKJFEH>();

	private int JDIJEPMGHOP;

	private int LEGCKMGADNJ;

	private readonly JGIEGFKJFEH[] ECECLFMECPH = new JGIEGFKJFEH[2];

	[DebuggerNonUserCode]
	public static MessageParser<NACLBMPBJGO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LNADIGAFOEC.AJBGJDMNCDO.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public string LPKNPCOLKDJ
	{
		get
		{
			return GNLIAMDGJOG;
		}
		set
		{
			GNLIAMDGJOG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string KKKCAGAAEDA
	{
		get
		{
			return HIHJAGJLANO;
		}
		set
		{
			HIHJAGJLANO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<JGIEGFKJFEH> FIEDCPEEAPO => LALINIHAOBN;

	[DebuggerNonUserCode]
	public NACLBMPBJGO Clone()
	{
		return new NACLBMPBJGO(this);
	}

	public float NNANHFAGKBI(float LMPKNNDBFFF)
	{
		if (!EHHMPFBCLFD)
		{
			MHAOGMMNILC.AddRange(FIEDCPEEAPO);
			MHAOGMMNILC.Sort((JGIEGFKJFEH x, JGIEGFKJFEH y) => x.FJGEBJEBPJG - y.FJGEBJEBPJG);
			JGIEGFKJFEH jGIEGFKJFEH = MHAOGMMNILC.Last();
			JDIJEPMGHOP = jGIEGFKJFEH.FJGEBJEBPJG;
			LEGCKMGADNJ = jGIEGFKJFEH.DNKINNAGKKE;
			EHHMPFBCLFD = true;
		}
		int num = CGEMHMDNGBH.BGIOJLCMCEN(LMPKNNDBFFF * 1000f);
		int num2 = num / JDIJEPMGHOP;
		int lMPKNNDBFFF = num - JDIJEPMGHOP * num2;
		return CLDMIAEIBJC(GDCDJKFABHL(lMPKNNDBFFF), lMPKNNDBFFF) + (float)LEGCKMGADNJ * 0.001f * (float)num2;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, NJLELAOLJLP);
				break;
			case 10u:
				LPKNPCOLKDJ = NJLELAOLJLP.ReadString();
				break;
			case 18u:
				KKKCAGAAEDA = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				LALINIHAOBN.AddEntriesFrom(NJLELAOLJLP, IGKMHBJCNKB);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (LPKNPCOLKDJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteString(LPKNPCOLKDJ);
		}
		if (KKKCAGAAEDA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(KKKCAGAAEDA);
		}
		LALINIHAOBN.WriteTo(PIDKCNDGKEF, IGKMHBJCNKB);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	public NACLBMPBJGO(NACLBMPBJGO FAGMGGJEEDO)
		: this()
	{
		GNLIAMDGJOG = FAGMGGJEEDO.GNLIAMDGJOG;
		HIHJAGJLANO = FAGMGGJEEDO.HIHJAGJLANO;
		LALINIHAOBN = FAGMGGJEEDO.LALINIHAOBN.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	private static void ALJBPEHEOJI(JGIEGFKJFEH[] HNOBBGPDBPK, out float ACCGGGPIHAM, out float FMDHHEJLPML, out float EPCMFJADIGC, out float GLMFLEDLPEK)
	{
		float num = (float)HNOBBGPDBPK[0].FJGEBJEBPJG * 0.001f;
		float num2 = (float)HNOBBGPDBPK[0].DNKINNAGKKE * 0.001f;
		float num3 = (float)HNOBBGPDBPK[0].GHFFDBEPJBL * 0.001f;
		float num4 = (float)HNOBBGPDBPK[1].FJGEBJEBPJG * 0.001f;
		float num5 = (float)HNOBBGPDBPK[1].DNKINNAGKKE * 0.001f;
		float num6 = (float)HNOBBGPDBPK[1].IDANIJOFACG * 0.001f;
		ACCGGGPIHAM = (num * num3 + num * num6 - num4 * num3 - num4 * num6 - 2f * num2 + 2f * num5) / (num * num * num - num4 * num4 * num4 + 3f * num * num4 * num4 - 3f * num * num * num4);
		FMDHHEJLPML = ((0f - num) * num * num3 - 2f * num * num * num6 + 2f * num4 * num4 * num3 + num4 * num4 * num6 - num * num4 * num3 + num * num4 * num6 + 3f * num * num2 - 3f * num * num5 + 3f * num2 * num4 - 3f * num4 * num5) / (num * num * num - num4 * num4 * num4 + 3f * num * num4 * num4 - 3f * num * num * num4);
		EPCMFJADIGC = (num * num * num * num6 - num4 * num4 * num4 * num3 - num * num4 * num4 * num3 - 2f * num * num4 * num4 * num6 + 2f * num * num * num4 * num3 + num * num * num4 * num6 - 6f * num * num2 * num4 + 6f * num * num4 * num5) / (num * num * num - num4 * num4 * num4 + 3f * num * num4 * num4 - 3f * num * num * num4);
		GLMFLEDLPEK = (num * num4 * num4 * num4 * num3 - num * num * num4 * num4 * num3 + num * num * num4 * num4 * num6 - num * num * num * num4 * num6 - num2 * num4 * num4 * num4 + num * num * num * num5 + 3f * num * num2 * num4 * num4 - 3f * num * num * num4 * num5) / (num * num * num - num4 * num4 * num4 + 3f * num * num4 * num4 - 3f * num * num * num4);
	}

	[DebuggerNonUserCode]
	public bool Equals(NACLBMPBJGO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LPKNPCOLKDJ != FAGMGGJEEDO.LPKNPCOLKDJ)
		{
			return false;
		}
		if (KKKCAGAAEDA != FAGMGGJEEDO.KKKCAGAAEDA)
		{
			return false;
		}
		if (!LALINIHAOBN.Equals(FAGMGGJEEDO.LALINIHAOBN))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	private JGIEGFKJFEH[] GDCDJKFABHL(int LMPKNNDBFFF)
	{
		int num = 0;
		for (int i = 0; i < MHAOGMMNILC.Count - 1; i++)
		{
			if (MHAOGMMNILC.get_Item(i).FJGEBJEBPJG <= LMPKNNDBFFF && MHAOGMMNILC.get_Item(i + 1).FJGEBJEBPJG > LMPKNNDBFFF)
			{
				num = i;
				break;
			}
		}
		ECECLFMECPH[0] = MHAOGMMNILC.get_Item(num);
		ECECLFMECPH[1] = MHAOGMMNILC.get_Item(num + 1);
		return ECECLFMECPH;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NACLBMPBJGO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.LPKNPCOLKDJ.Length != 0)
			{
				LPKNPCOLKDJ = FAGMGGJEEDO.LPKNPCOLKDJ;
			}
			if (FAGMGGJEEDO.KKKCAGAAEDA.Length != 0)
			{
				KKKCAGAAEDA = FAGMGGJEEDO.KKKCAGAAEDA;
			}
			LALINIHAOBN.Add(FAGMGGJEEDO.LALINIHAOBN);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	private float CLDMIAEIBJC(JGIEGFKJFEH[] HNOBBGPDBPK, int LMPKNNDBFFF)
	{
		ALJBPEHEOJI(HNOBBGPDBPK, out var ACCGGGPIHAM, out var FMDHHEJLPML, out var EPCMFJADIGC, out var GLMFLEDLPEK);
		float num = (float)LMPKNNDBFFF * 0.001f;
		return ACCGGGPIHAM * num * num * num + FMDHHEJLPML * num * num + EPCMFJADIGC * num + GLMFLEDLPEK;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LPKNPCOLKDJ.Length != 0)
		{
			num ^= LPKNPCOLKDJ.GetHashCode();
		}
		if (KKKCAGAAEDA.Length != 0)
		{
			num ^= KKKCAGAAEDA.GetHashCode();
		}
		num ^= LALINIHAOBN.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (LPKNPCOLKDJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LPKNPCOLKDJ);
		}
		if (KKKCAGAAEDA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KKKCAGAAEDA);
		}
		num += LALINIHAOBN.CalculateSize(IGKMHBJCNKB);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NACLBMPBJGO);
	}

	[DebuggerNonUserCode]
	public NACLBMPBJGO()
	{
	}
}
