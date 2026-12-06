using UnityEngine;

public class KCGGDHKFJBC : KHGDGOBIDBF
{
	private const float MGFLNNCGCNH = -9.81f;

	private readonly float FCAPDBEJEPO;

	private readonly float LNLDHLDAEFO;

	private float CKOGABEGJOD;

	private float APMIMDDJENN;

	private Vector3 NABNJKFOCEK;

	private readonly Vector3 GAFALPPCJBI;

	private readonly float LDDBKNKFJGJ;

	private readonly float JADBHPDLAPB;

	private const float MNPAJKKILDC = 2f;

	private int KHNNBAIKNHH;

	private bool LPNNOANIMPN;

	private bool ANPKIDPIJDB()
	{
		if (LDDBKNKFJGJ <= 0f || !EMKDCEAOPID.FMGGODHBDBA(GAFALPPCJBI, out var DPPELIBFEDH, LDDBKNKFJGJ, -1, CJKIGPHMAKG: false) || DPPELIBFEDH.y >= JADBHPDLAPB)
		{
			return false;
		}
		Vector3 vector = DPPELIBFEDH - GAFALPPCJBI;
		vector.y = 0f;
		if (vector.sqrMagnitude > 0.25f)
		{
			return false;
		}
		NABNJKFOCEK = DPPELIBFEDH;
		return true;
	}

	protected override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		if (GIHKAGKCKEL == null)
		{
			HJHNNCMCBGH();
			return;
		}
		APMIMDDJENN += PHLIBECGKMO;
		if (!LPNNOANIMPN)
		{
			if (Time.frameCount == KHNNBAIKNHH)
			{
				return;
			}
			if (!ANPKIDPIJDB())
			{
				if (APMIMDDJENN >= 2f)
				{
					Debug.LogWarning($"MagFog fall timed out waiting for lower NavMesh. origin:{GAFALPPCJBI}, radius:{LDDBKNKFJGJ}, maxGroundY:{JADBHPDLAPB}");
					HJHNNCMCBGH();
				}
				return;
			}
			LPNNOANIMPN = true;
			APMIMDDJENN = 0f;
			GAGJPEMHCFN();
		}
		CKOGABEGJOD += FCAPDBEJEPO * PHLIBECGKMO;
		Vector3 vector = GIHKAGKCKEL.FGFGFDDKLPC;
		vector.y += CKOGABEGJOD * PHLIBECGKMO;
		bool flag = false;
		if (vector.y <= NABNJKFOCEK.y)
		{
			vector = NABNJKFOCEK;
			CKOGABEGJOD = 0f;
			flag = true;
		}
		PJCPPCJMKCM(vector);
		if (flag || APMIMDDJENN >= LNLDHLDAEFO)
		{
			GIHKAGKCKEL.HPMHAMDGPII?.JMPFMEIHELG.HOFNHGOGACB("FallReayEnd", IMBDBDFDNLH: true);
			GIHKAGKCKEL.DIMLPEDMIBI.KCIBLBOIOAI?.HCJLOIEOMLM(vector);
			GIHKAGKCKEL.DIMLPEDMIBI.KCIBLBOIOAI?.MFOBBBPJCLH();
			HJHNNCMCBGH();
		}
	}

	protected override void LKMIJANHBGE()
	{
		APMIMDDJENN = 0f;
		CKOGABEGJOD = 0f;
		KHNNBAIKNHH = Time.frameCount;
		LPNNOANIMPN = false;
	}

	protected override void PGOBNPCMNHA()
	{
		if (LPNNOANIMPN)
		{
			GIHKAGKCKEL?.HPMHAMDGPII?.JMPFMEIHELG.HOFNHGOGACB("FallReayEnd", IMBDBDFDNLH: true);
		}
	}

	public KCGGDHKFJBC(Vector3 CFEBNCIFPFM, float KAPFPJGADNO, float BJHLHCCENOK, float GKLIAEHJENM = -9.81f, float INPHPHODBMF = 8f)
	{
		GAFALPPCJBI = CFEBNCIFPFM;
		LDDBKNKFJGJ = KAPFPJGADNO;
		JADBHPDLAPB = BJHLHCCENOK;
		FCAPDBEJEPO = GKLIAEHJENM;
		LNLDHLDAEFO = INPHPHODBMF;
	}

	private void GAGJPEMHCFN()
	{
		AIIIDGEAPCF aIIIDGEAPCF = GIHKAGKCKEL?.HPMHAMDGPII?.EKECCBHMBDD;
		if (aIIIDGEAPCF == null || aIIIDGEAPCF.JMACNOAHBPJ(MLOPDAPGEGH.Fall))
		{
			GIHKAGKCKEL?.HPMHAMDGPII?.JMPFMEIHELG.HOFNHGOGACB("IsFall", IMBDBDFDNLH: true);
		}
	}
}
