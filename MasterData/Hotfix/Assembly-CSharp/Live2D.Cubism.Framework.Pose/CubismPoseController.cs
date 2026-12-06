using System;
using System.Runtime.CompilerServices;
using Live2D.Cubism.Core;
using UnityEngine;

namespace Live2D.Cubism.Framework.Pose;

public sealed class CubismPoseController : MonoBehaviour, KKAGGKILCDO
{
	[SerializeField]
	public int defaultPoseIndex;

	private const float OAKINLKGFLD = 0.15f;

	private CubismModel MNEODOOAINF;

	[CompilerGenerated]
	private bool PCIOIJKAEAN__BackingField;

	private IALIECNHICP[][] FLICIMJEMOE;

	[HideInInspector]
	public bool PFPLDNCNEGB
	{
		[CompilerGenerated]
		get
		{
			return PCIOIJKAEAN__BackingField;
		}
		[CompilerGenerated]
		set
		{
			PCIOIJKAEAN__BackingField = value;
		}
	}

	public int FHLFFMNNOAP => GLLHDGPCJGC.NPEDDNANFBG;

	public bool CHNIADMGAJM
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	private void HPGAKNNFEPL()
	{
		for (int i = 0; i < FLICIMJEMOE.Length; i++)
		{
			for (int j = 0; j < FLICIMJEMOE[i].Length; j++)
			{
				CubismPart[] bBANIFMDIMJ = FLICIMJEMOE[i][j].BBANIFMDIMJ;
				if (bBANIFMDIMJ == null)
				{
					continue;
				}
				float opacity = FLICIMJEMOE[i][j].LPICLDHLGJC.Opacity;
				foreach (CubismPart cubismPart in bBANIFMDIMJ)
				{
					if (cubismPart != null)
					{
						cubismPart.Opacity = opacity;
					}
				}
			}
		}
	}

	private void AAPLDKKIPNI()
	{
		for (int i = 0; i < FLICIMJEMOE.Length; i++)
		{
			for (int j = 0; j < FLICIMJEMOE[i].Length; j++)
			{
				FLICIMJEMOE[i][j].KMMKDFGCGLI = FLICIMJEMOE[i][j].LPICLDHLGJC.Opacity;
			}
		}
	}

	private void NKOFBAOLNLH()
	{
		for (int i = 0; i < FLICIMJEMOE.Length; i++)
		{
			int num = -1;
			float num2 = 1f;
			for (int j = 0; j < FLICIMJEMOE[i].Length; j++)
			{
				CubismPart lPICLDHLGJC = FLICIMJEMOE[i][j].LPICLDHLGJC;
				if (lPICLDHLGJC.Opacity > FLICIMJEMOE[i][j].KMMKDFGCGLI)
				{
					num = j;
					num2 = lPICLDHLGJC.Opacity;
					break;
				}
			}
			if (num < 0)
			{
				break;
			}
			for (int k = 0; k < FLICIMJEMOE[i].Length; k++)
			{
				if (k != num)
				{
					CubismPart lPICLDHLGJC2 = FLICIMJEMOE[i][k].LPICLDHLGJC;
					float num3 = lPICLDHLGJC2.Opacity;
					if ((1f - num3) * (1f - num2) > 0.15f)
					{
						num3 = 1f - 0.15f / (1f - num2);
					}
					if (lPICLDHLGJC2.Opacity > num3)
					{
						lPICLDHLGJC2.Opacity = num3;
					}
				}
			}
		}
	}

	public void IFEOEGOLKAI()
	{
		if (enabled && !(MNEODOOAINF == null) && FLICIMJEMOE != null)
		{
			NKOFBAOLNLH();
			HPGAKNNFEPL();
			AAPLDKKIPNI();
		}
	}

	public void OOBMAFNFHCM()
	{
		MNEODOOAINF = this.EJMBEPBDDBH();
		if (MNEODOOAINF == null)
		{
			return;
		}
		Component[] oCFPBMHKNFO = MNEODOOAINF.PCKGGIMNNOC;
		CubismPosePart[] array = oCFPBMHKNFO.EFAPEMFCKID<CubismPosePart>();
		for (int i = 0; i < array.Length; i++)
		{
			int groupIndex = array[i].GroupIndex;
			int partIndex = array[i].PartIndex;
			if (FLICIMJEMOE == null || FLICIMJEMOE.Length <= groupIndex)
			{
				Array.Resize(ref FLICIMJEMOE, groupIndex + 1);
			}
			if (FLICIMJEMOE[groupIndex] == null || FLICIMJEMOE[groupIndex].Length <= partIndex)
			{
				Array.Resize(ref FLICIMJEMOE[groupIndex], partIndex + 1);
			}
			FLICIMJEMOE[groupIndex][partIndex].DKBJCDICOMF = array[i];
			FLICIMJEMOE[groupIndex][partIndex].LPICLDHLGJC = array[i].GetComponent<CubismPart>();
			defaultPoseIndex = ((defaultPoseIndex >= 0) ? defaultPoseIndex : 0);
			if (partIndex != defaultPoseIndex)
			{
				FLICIMJEMOE[groupIndex][partIndex].LPICLDHLGJC.Opacity = 0f;
			}
			FLICIMJEMOE[groupIndex][partIndex].KMMKDFGCGLI = FLICIMJEMOE[groupIndex][partIndex].LPICLDHLGJC.Opacity;
			if (array[i].Link != null && array[i].Link.Length != 0)
			{
				FLICIMJEMOE[groupIndex][partIndex].BBANIFMDIMJ = new CubismPart[array[i].Link.Length];
				for (int j = 0; j < array[i].Link.Length; j++)
				{
					string iHCHOJFOAAJ = array[i].Link[j];
					FLICIMJEMOE[groupIndex][partIndex].BBANIFMDIMJ[j] = MNEODOOAINF.PCKGGIMNNOC.OGHGDCFEJJF(iHCHOJFOAAJ);
				}
			}
		}
		PFPLDNCNEGB = GetComponent<CubismUpdateController>() != null;
	}

	public CubismPoseController()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void LateUpdate()
	{
		if (!PFPLDNCNEGB)
		{
			IFEOEGOLKAI();
		}
	}

	private void OnEnable()
	{
		OOBMAFNFHCM();
	}
}
