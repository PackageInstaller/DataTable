using System.Runtime.CompilerServices;
using Google.Protobuf.Collections;
using UnityEngine;

public class MOLODGBNNDN : FMABEJIKOKB, GEPNBLDKMLJ
{
	[CompilerGenerated]
	private bool JGFDBAEJIEC__BackingField;

	[CompilerGenerated]
	private float ENDOGLGCHFO__BackingField;

	[CompilerGenerated]
	private float MDPBOLKDNIA__BackingField;

	private uint CHCAKEGMDOO;

	private readonly Color HDKKLKHIICH = new Color(1f, 0.215f, 0.282f);

	public bool FLJPMDLEHPA
	{
		[CompilerGenerated]
		get
		{
			return JGFDBAEJIEC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JGFDBAEJIEC__BackingField = value;
		}
	}

	public float GNNHOADCENB
	{
		[CompilerGenerated]
		get
		{
			return ENDOGLGCHFO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ENDOGLGCHFO__BackingField = value;
		}
	}

	public float INNEJPOOCGB
	{
		[CompilerGenerated]
		get
		{
			return MDPBOLKDNIA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MDPBOLKDNIA__BackingField = value;
		}
	}

	public bool DHBJPCMBIAH => GNNHOADCENB >= INNEJPOOCGB;

	private void HIHAJCDHPEE(bool EACPKHLOICC)
	{
		FLJPMDLEHPA = EACPKHLOICC;
	}

	public MOLODGBNNDN(BDMBBEEBBJP IGHOKCLHMJE)
		: base(IGHOKCLHMJE)
	{
		int count = GIHKAGKCKEL.BEFNDFPBKPC.EHOCJDMHENJ.ALEECBJIBGE.Count;
		INNEJPOOCGB = (float)(count - 1) / (float)count;
	}

	public void ECEHICEBJCD(ref ENCGPDILLCN BLBAOLKJKLI)
	{
		GNNHOADCENB = 0f;
		FLJPMDLEHPA = false;
		GIHKAGKCKEL.BEFNDFPBKPC.BLMKHCDIEKN.DFBLLFKCJKJ = GIHKAGKCKEL.BEFNDFPBKPC.EHOCJDMHENJ.LCCCLPELFFD;
	}

	public float HOLLJFMNICJ()
	{
		return (float)(GIHKAGKCKEL.BEFNDFPBKPC.EHOCJDMHENJ.ALEECBJIBGE.IndexOf(CHCAKEGMDOO) + 1 + 1) / (float)GIHKAGKCKEL.BEFNDFPBKPC.EHOCJDMHENJ.ALEECBJIBGE.Count;
	}

	public void PMPFGMLCLAO(uint MNLKCDKNLPB)
	{
		CHCAKEGMDOO = MNLKCDKNLPB;
		RepeatedField<uint> repeatedField = GIHKAGKCKEL.BEFNDFPBKPC.EHOCJDMHENJ.ALEECBJIBGE;
		int num = repeatedField.IndexOf(MNLKCDKNLPB);
		HIHAJCDHPEE(num >= 0);
		float num2 = (FLJPMDLEHPA ? ((float)(num + 1) / (float)repeatedField.Count) : 0f);
		if (num2 != GNNHOADCENB)
		{
			GIHKAGKCKEL.IKGMFACKCPA(JHBBJCFBLBE.NBEIDALGGAH(GNGCBBDALLC.SoundFieldStateChanged, KBCCFPEPHBO.MEKONCAOKFG(num2)));
			GNNHOADCENB = num2;
		}
	}

	public override void Destroy()
	{
	}

	public Color LGAEIBCDECG()
	{
		if (!(HOLLJFMNICJ() >= INNEJPOOCGB))
		{
			return Color.green;
		}
		return HDKKLKHIICH;
	}

	public void ANNAMAKHFOD(ref ENCGPDILLCN BLBAOLKJKLI)
	{
	}

	public override void Init()
	{
	}
}
