using System;
using System.Runtime.CompilerServices;

public sealed class OOBFHINDKJK
{
	public const int PCBKOCFNBDO = 11;

	public const float IMMFOEPONEE = 0.25f;

	private readonly float[] MJGNCNELFEH = new float[11];

	private readonly float[] FODKMHDGKKI = new float[11];

	private int NKECONKLHPB;

	private int KDBOLMAOALG;

	public bool JEKKLONAJKK = true;

	[CompilerGenerated]
	private float KENPLHMEJJE__BackingField;

	[CompilerGenerated]
	private float ACNIHHLGACA__BackingField;

	public float HNOBJCCMLLC
	{
		[CompilerGenerated]
		get
		{
			return KENPLHMEJJE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KENPLHMEJJE__BackingField = value;
		}
	}

	public float FKEFFIAJCPJ
	{
		[CompilerGenerated]
		get
		{
			return ACNIHHLGACA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ACNIHHLGACA__BackingField = value;
		}
	}

	public float DKFGGMGIDHM(float AOFIBJHNADB)
	{
		if (AOFIBJHNADB <= 0f)
		{
			return AOFIBJHNADB;
		}
		MJGNCNELFEH[KDBOLMAOALG] = AOFIBJHNADB;
		KDBOLMAOALG = (KDBOLMAOALG + 1) % 11;
		if (NKECONKLHPB < 11)
		{
			NKECONKLHPB++;
		}
		if (NKECONKLHPB < 3)
		{
			HNOBJCCMLLC = AOFIBJHNADB;
			FKEFFIAJCPJ = 0f;
			return AOFIBJHNADB;
		}
		float num = 0f;
		for (int i = 0; i < NKECONKLHPB; i++)
		{
			num += MJGNCNELFEH[i];
		}
		Array.Copy(MJGNCNELFEH, FODKMHDGKKI, NKECONKLHPB);
		Array.Sort(FODKMHDGKKI, 0, NKECONKLHPB);
		HNOBJCCMLLC = FODKMHDGKKI[NKECONKLHPB / 2];
		FKEFFIAJCPJ = Math.Abs(num / (float)NKECONKLHPB - HNOBJCCMLLC) / HNOBJCCMLLC;
		if (!JEKKLONAJKK || !(Math.Abs(AOFIBJHNADB - HNOBJCCMLLC) <= HNOBJCCMLLC * 0.25f))
		{
			return AOFIBJHNADB;
		}
		return HNOBJCCMLLC;
	}

	public void GGMBBFPLMHH()
	{
		NKECONKLHPB = 0;
		KDBOLMAOALG = 0;
		HNOBJCCMLLC = 0f;
		FKEFFIAJCPJ = 0f;
	}
}
