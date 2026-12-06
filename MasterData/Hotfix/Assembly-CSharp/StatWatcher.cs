using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class StatWatcher : MonoBehaviour
{
	private float EGLHMKOGCCI = 30f;

	private float PCPMDNCEAFA;

	[NonSerialized]
	public ulong frames;

	public int FPS;

	private const int LBBIPKHHOCC = 15;

	private bool CMAMMDAADOH;

	private bool BJFOHFEEAMN;

	private bool JHDIHLHBLGO;

	[CompilerGenerated]
	private void FHHEHHHOHIM(object BLBAOLKJKLI)
	{
		BJFOHFEEAMN = true;
		CMAMMDAADOH = false;
	}

	public void Start()
	{
		PCPMDNCEAFA = Time.realtimeSinceStartup;
		frames = 0uL;
		CMAMMDAADOH = false;
		BJFOHFEEAMN = false;
	}

	private void DICFJILLLPI()
	{
		bool flag = !Singleton<POIKMNKBCAF>.Instance.LMJOHLCNKHD;
		if (((Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is OFFJEHPJNCP) & flag) && !Singleton<POIKMNKBCAF>.Instance.LMJOHLCNKHD)
		{
			AEIFMLBECMH();
		}
	}

	[CompilerGenerated]
	private void BLJINFMGKCJ(object BLBAOLKJKLI)
	{
		int iMBDBDFDNLH = (int)BLBAOLKJKLI;
		DOIAAKIFOEE.OFGPPPAGNHA(iMBDBDFDNLH);
		DOIAAKIFOEE.MJJPFPHICKM = iMBDBDFDNLH;
		Singleton<MBHDLHCPHHN>.Instance.EAFKOLJEMLL();
		CMAMMDAADOH = false;
	}

	private void OnApplicationFocus(bool BKMCNEJCHLL)
	{
		JHDIHLHBLGO = BKMCNEJCHLL;
		if (BKMCNEJCHLL)
		{
			PCPMDNCEAFA = Time.realtimeSinceStartup;
		}
	}

	private bool NFIMBGJADFE(int IMBDBDFDNLH, out int MMKMCNFLCOF)
	{
		MMKMCNFLCOF = IMBDBDFDNLH;
		switch (MMKMCNFLCOF)
		{
		case -1:
			MMKMCNFLCOF = 1;
			break;
		case 0:
			MMKMCNFLCOF = 0;
			break;
		default:
			MMKMCNFLCOF--;
			if (MMKMCNFLCOF < 0)
			{
				MMKMCNFLCOF = 0;
			}
			break;
		}
		return MMKMCNFLCOF != IMBDBDFDNLH;
	}

	public void Update()
	{
		frames++;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (realtimeSinceStartup > PCPMDNCEAFA + EGLHMKOGCCI)
		{
			FPS = (int)((float)frames / (realtimeSinceStartup - PCPMDNCEAFA));
			frames = 0uL;
			PCPMDNCEAFA = realtimeSinceStartup;
		}
	}

	private void AEIFMLBECMH()
	{
		if (NFIMBGJADFE(DOIAAKIFOEE.MJJPFPHICKM, out var MMKMCNFLCOF))
		{
			CMAMMDAADOH = true;
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(241), HOMJKCMHFCE.OEFJKLGKDEC(242), MMKMCNFLCOF, (object BLBAOLKJKLI) =>
			{
				int iMBDBDFDNLH = (int)BLBAOLKJKLI;
				DOIAAKIFOEE.OFGPPPAGNHA(iMBDBDFDNLH);
				DOIAAKIFOEE.MJJPFPHICKM = iMBDBDFDNLH;
				Singleton<MBHDLHCPHHN>.Instance.EAFKOLJEMLL();
				CMAMMDAADOH = false;
			}, (object BLBAOLKJKLI) =>
			{
				BJFOHFEEAMN = true;
				CMAMMDAADOH = false;
			}, KOOODOBOGBA.OFPKOLFGBEM.SystemInfo);
		}
		else
		{
			BJFOHFEEAMN = true;
		}
	}
}
