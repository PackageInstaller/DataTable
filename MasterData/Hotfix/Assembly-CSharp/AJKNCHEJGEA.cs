using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class AJKNCHEJGEA
{
	private float MKLGCENPBKL;

	public Action<object> KEPBFJCPGCA;

	private object DMLAAAJAFLL;

	private bool IMPBKLKOOHI;

	private bool BDDOLEMFIMJ;

	[CompilerGenerated]
	private bool MCGGIJAOENI__BackingField;

	private int GPBFNMIBNGM;

	private int HCCFOHLOPNL;

	private float LDCJLFMOOJK;

	private string HLKMGAEHODE;

	private bool MPPODPFAKAE;

	public float FHGFCABIMMN => MKLGCENPBKL;

	public object MDOEPDEILIN => DMLAAAJAFLL;

	public bool LLLONELJNAG => IMPBKLKOOHI;

	public bool JGGJOOEEAPN
	{
		[CompilerGenerated]
		get
		{
			return MCGGIJAOENI__BackingField;
		}
		[CompilerGenerated]
		set
		{
			MCGGIJAOENI__BackingField = value;
		}
	}

	public bool FEIPBNPOGBJ => BDDOLEMFIMJ;

	public void CMDIPCEEPHO()
	{
		BDDOLEMFIMJ = true;
	}

	public void IJMGCDPDGDA()
	{
		MPPODPFAKAE = false;
	}

	public AJKNCHEJGEA()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void ACKDNDALPJL(float MKLGCENPBKL)
	{
		this.MKLGCENPBKL = MKLGCENPBKL;
		IMPBKLKOOHI = false;
	}

	public void OFCHJEBIIKP()
	{
		IMPBKLKOOHI = true;
	}

	public void GGEDAFGGFOG()
	{
		MPPODPFAKAE = true;
	}

	public void OEIAOOGFNBJ(float NNGMBEAHCCB, Action<object> OLDPEBOFEGE, object NEEBPPIPBBP, int JJPNBBMLPBG)
	{
		MKLGCENPBKL = NNGMBEAHCCB;
		LDCJLFMOOJK = NNGMBEAHCCB;
		KEPBFJCPGCA = OLDPEBOFEGE;
		DMLAAAJAFLL = NEEBPPIPBBP;
		HCCFOHLOPNL = JJPNBBMLPBG;
		IMPBKLKOOHI = false;
		HLKMGAEHODE = OLDPEBOFEGE.Method.Name;
		MPPODPFAKAE = false;
	}

	public void Update(float PHLIBECGKMO)
	{
		if (MPPODPFAKAE)
		{
			return;
		}
		if (!JGGJOOEEAPN)
		{
			MKLGCENPBKL -= PHLIBECGKMO;
		}
		else
		{
			MKLGCENPBKL -= Time.unscaledDeltaTime;
		}
		if (!(MKLGCENPBKL < 0f) || IMPBKLKOOHI)
		{
			return;
		}
		GPBFNMIBNGM++;
		if (HCCFOHLOPNL <= 0 || GPBFNMIBNGM < HCCFOHLOPNL)
		{
			MKLGCENPBKL = LDCJLFMOOJK;
			IMPBKLKOOHI = false;
		}
		else
		{
			GPBFNMIBNGM = 0;
			IMPBKLKOOHI = true;
		}
		try
		{
			if (KEPBFJCPGCA != null)
			{
				KEPBFJCPGCA(MDOEPDEILIN);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("timer出现问题,回调名称:" + HLKMGAEHODE + "异常:" + ex);
		}
	}
}
