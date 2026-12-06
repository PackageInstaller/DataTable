using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

public class IAMNDJBEGHA
{
	private bool PCMLDLDHGMK;

	private float CCPLHODDOLJ;

	private float MALKDCFFHJI;

	private float NBNMFEJDPGA;

	private float NNGMBEAHCCB;

	private GameObject LPPPBLPFLEB;

	private AJKNCHEJGEA ALFJGNBLCGA;

	[CompilerGenerated]
	private float IJLILHCKBCL__BackingField;

	public float MHNLELMDLHI
	{
		[CompilerGenerated]
		get
		{
			return IJLILHCKBCL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IJLILHCKBCL__BackingField = value;
		}
	}

	private void MCPAFIMFBJP()
	{
		if (!(LPPPBLPFLEB == null))
		{
			MALKDCFFHJI = LPPPBLPFLEB.transform.eulerAngles.y;
			NBNMFEJDPGA = 0f;
			PCMLDLDHGMK = true;
		}
	}

	public void LKOLLIOIEBI()
	{
		if (PCMLDLDHGMK && !(LPPPBLPFLEB == null))
		{
			NBNMFEJDPGA += Time.deltaTime;
			float num = Mathf.Clamp01(NBNMFEJDPGA / NNGMBEAHCCB);
			float t = (1f - Mathf.Cos(num * (float)Math.PI)) * 0.5f;
			float y = Mathf.LerpAngle(MALKDCFFHJI, CCPLHODDOLJ, t);
			LPPPBLPFLEB.transform.rotation = Quaternion.Euler(0f, y, 0f);
			if (num >= 1f)
			{
				LPPPBLPFLEB.transform.rotation = Quaternion.Euler(0f, CCPLHODDOLJ, 0f);
				NIJCKENBIHJ();
			}
		}
	}

	public void NIJCKENBIHJ()
	{
		LoggerHelper.Info("[AVG3D] Rotate done.");
		ALFJGNBLCGA?.OFCHJEBIIKP();
		ALFJGNBLCGA = null;
		PCMLDLDHGMK = false;
		LPPPBLPFLEB = null;
	}

	public IAMNDJBEGHA(GameObject IEELGIJIDAL)
	{
		LPPPBLPFLEB = IEELGIJIDAL;
	}

	[CompilerGenerated]
	private void GIOGOGHDPHD(object BPHHALPPCME)
	{
		MCPAFIMFBJP();
	}

	public void JPGCFBKOFCH()
	{
		if (NNGMBEAHCCB <= 0f)
		{
			LoggerHelper.Error("[AVG3d] Duration 不可小于0");
		}
		else if (MHNLELMDLHI > 0f)
		{
			ALFJGNBLCGA?.OFCHJEBIIKP();
			ALFJGNBLCGA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(MHNLELMDLHI, (object BPHHALPPCME) =>
			{
				MCPAFIMFBJP();
			});
		}
		else
		{
			MCPAFIMFBJP();
		}
	}

	public void CJINIBIHACP(float LDFDKFBCNIF, float DHGMFPJDFNG, float MKLGCENPBKL)
	{
		if (!(LPPPBLPFLEB == null))
		{
			NNGMBEAHCCB = MKLGCENPBKL;
			MHNLELMDLHI = LDFDKFBCNIF;
			CCPLHODDOLJ = LPPPBLPFLEB.transform.eulerAngles.y + DHGMFPJDFNG;
			CCPLHODDOLJ = BNBIEELLEML.GBAEPEIHKLE(CCPLHODDOLJ);
		}
	}
}
