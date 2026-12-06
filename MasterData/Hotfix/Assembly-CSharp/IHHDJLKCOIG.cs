using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public class IHHDJLKCOIG : BLEAJLDFPDF
{
	public class DPCEDMOEMNE
	{
		public Vector2 JGGMFFIODPC;

		public Vector3 AFEANGCIHIP;

		public DPCEDMOEMNE()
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
	}

	private enum JEHMOHCEJJG
	{
		None,
		Bottom,
		Top
	}

	private static string OJNEGKGBKCL = "CMGodCamera";

	private Vector4 CKJBBLMGHMB;

	private HLCPJCPAECL PGAELFOALDH;

	private Vector3 AFEANGCIHIP;

	private Vector3 HEENBANFMEK;

	private Vector3 MKEMAJFGGCH;

	private bool BIEDCEFJHGO = true;

	private float KNANNLAAHBJ;

	private float GBOCHNIMIFF;

	private JEHMOHCEJJG HENNAFHMICA;

	private float FHNIJCBANKF;

	private bool CCKPBBGJIEC = true;

	private float JIKOJNJLENG = 15f;

	private Vector3 FABOBLAEOPN;

	private bool IKOAGGENCPC;

	private Camera NKAPEHMHMDB;

	private bool EHPAMNMHGPN(global::HNKLHDJFJJL<EJGDHNKAFLA> FFFGAJGEOLP, object KLEKEKBHFIK, object KADMGCKFHND)
	{
		return true;
	}

	private bool APOJJPILAAK(global::HNKLHDJFJJL<EJGDHNKAFLA> FFFGAJGEOLP, object KLEKEKBHFIK, object KADMGCKFHND)
	{
		if (IKOAGGENCPC || !BKALHKIEALP())
		{
			return true;
		}
		MLCBIPNBJLE(PGAELFOALDH.JHHKBEGIHCL((Vector2)KLEKEKBHFIK));
		Vector3 position = BDBNOABOLEK.transform.position;
		position = MKEMAJFGGCH + AFEANGCIHIP;
		position.y = JIKOJNJLENG;
		BDBNOABOLEK.transform.position = position;
		return true;
	}

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<EJGDHNKAFLA> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		Vector3 position = NKAPEHMHMDB.transform.position;
		CFKGNJFCCFB(MKJAGHBNNEC(OJNEGKGBKCL, AHKOGPKFJLF.LIHLPJEPNBA + OJNEGKGBKCL, 0));
		if (BIEDCEFJHGO)
		{
			GBOCHNIMIFF = position.y;
			KNANNLAAHBJ = BDBNOABOLEK.transform.position.y;
			BIEDCEFJHGO = false;
		}
		BDBNOABOLEK.transform.position = position;
		DPCEDMOEMNE dPCEDMOEMNE = LCHDHKPOFMB as DPCEDMOEMNE;
		AFEANGCIHIP = dPCEDMOEMNE.AFEANGCIHIP;
		HEENBANFMEK = AFEANGCIHIP;
		CCKPBBGJIEC = true;
		HEFCOINBINK(JEHMOHCEJJG.Bottom, EKANEBPKGMP: false);
		FABOBLAEOPN = BDBNOABOLEK.transform.position;
		MKEMAJFGGCH = FABOBLAEOPN - HEENBANFMEK;
		IKOAGGENCPC = false;
		if (LCHDHKPOFMB != null)
		{
			PGAELFOALDH.BJBFLKCMOIG(NKAPEHMHMDB, dPCEDMOEMNE.JGGMFFIODPC, AFEANGCIHIP);
		}
	}

	private bool EEHFNCICPFE(global::HNKLHDJFJJL<EJGDHNKAFLA> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
	{
		if (IKOAGGENCPC || !BKALHKIEALP())
		{
			return true;
		}
		PGAELFOALDH.BJBFLKCMOIG(NKAPEHMHMDB, (Vector2)KLEKEKBHFIK, AFEANGCIHIP);
		return true;
	}

	private void MLCBIPNBJLE(Vector3 IMBDBDFDNLH)
	{
		float x = Mathf.Clamp(IMBDBDFDNLH.x, CKJBBLMGHMB.x, CKJBBLMGHMB.y);
		float z = Mathf.Clamp(IMBDBDFDNLH.z, CKJBBLMGHMB.z, CKJBBLMGHMB.w);
		AFEANGCIHIP = new Vector3(x, AFEANGCIHIP.y, z);
	}

	private void JGAPNABEKNO(Touch ACPEAEHKIMM, Touch EHGMBDEKIFK)
	{
		float num = Vector2.Distance(ACPEAEHKIMM.position, EHGMBDEKIFK.position);
		float fHNIJCBANKF = FHNIJCBANKF;
		FHNIJCBANKF = num;
		bool flag = num > fHNIJCBANKF;
		if (!(Math.Abs(num - fHNIJCBANKF) < 10f))
		{
			if (CCKPBBGJIEC)
			{
				CCKPBBGJIEC = false;
			}
			else if (flag)
			{
				HEFCOINBINK(JEHMOHCEJJG.Bottom);
			}
			else
			{
				HEFCOINBINK(JEHMOHCEJJG.Top);
			}
		}
	}

	private void HEFCOINBINK(JEHMOHCEJJG HENNAFHMICA, bool EKANEBPKGMP = true)
	{
		if (this.HENNAFHMICA != HENNAFHMICA)
		{
			this.HENNAFHMICA = HENNAFHMICA;
			if (HENNAFHMICA == JEHMOHCEJJG.Bottom)
			{
				JIKOJNJLENG = GBOCHNIMIFF;
			}
			else
			{
				JIKOJNJLENG = KNANNLAAHBJ;
			}
			if (!EKANEBPKGMP)
			{
				JFJBDGLCLGG(JIKOJNJLENG);
				return;
			}
			Vector3 position = BDBNOABOLEK.transform.position;
			BDBNOABOLEK.transform.position = FABOBLAEOPN;
			JFJBDGLCLGG(JIKOJNJLENG);
			MKEMAJFGGCH = BDBNOABOLEK.transform.position - HEENBANFMEK;
			BDBNOABOLEK.transform.position = position;
			JFJBDGLCLGG(JIKOJNJLENG);
		}
	}

	private bool CNIJNEJIPJE(global::HNKLHDJFJJL<EJGDHNKAFLA> FFFGAJGEOLP, object KLEKEKBHFIK, object KADMGCKFHND)
	{
		FFFGAJGEOLP.OBOONDNMPED<FOJGAHAEECE>(KADMGCKFHND);
		return true;
	}

	private void JFJBDGLCLGG(float JNMGEKPDOCF)
	{
		Vector3 position = BDBNOABOLEK.transform.position;
		Vector3 eulerAngles = BDBNOABOLEK.transform.localRotation.eulerAngles;
		float num = Mathf.Abs(position.y - JNMGEKPDOCF) / Mathf.Sin(eulerAngles.x * ((float)Math.PI / 180f));
		Vector3 vector = ((HENNAFHMICA == JEHMOHCEJJG.Bottom) ? Vector3.forward : Vector3.back);
		BDBNOABOLEK.transform.Translate(vector * num, Space.Self);
	}

	public override void LKOLLIOIEBI(global::HNKLHDJFJJL<EJGDHNKAFLA> FFFGAJGEOLP, float LPEDLCHNPJK, float AANEOANGHGB)
	{
		base.LKOLLIOIEBI(FFFGAJGEOLP, LPEDLCHNPJK, AANEOANGHGB);
		if (Input.GetAxis("Mouse ScrollWheel") > 0f)
		{
			IKOAGGENCPC = true;
			HEFCOINBINK(JEHMOHCEJJG.Bottom);
		}
		else if (Input.GetAxis("Mouse ScrollWheel") < 0f)
		{
			IKOAGGENCPC = true;
			HEFCOINBINK(JEHMOHCEJJG.Top);
		}
		else
		{
			IKOAGGENCPC = false;
		}
	}

	public override void FAGHHFMMNLH(global::HNKLHDJFJJL<EJGDHNKAFLA> FFFGAJGEOLP)
	{
		base.FAGHHFMMNLH(FFFGAJGEOLP);
		List<string> list = Singleton<CKLDCNIBFAG>.Instance.KGKDMPAAENL.GFAMLAGOGII.IOKOMNJMABB();
		if (list.Count < 2)
		{
			JPEAOPCAEDK.MLMGJKIELBH($"map_scene表中camera_area字段配置错误，ID：{Singleton<CKLDCNIBFAG>.Instance.KGKDMPAAENL.IHCHOJFOAAJ}");
			return;
		}
		Vector2 vector = list.get_Item(0).FDJLOAALOAF();
		Vector2 vector2 = list.get_Item(1).FDJLOAALOAF();
		CKJBBLMGHMB = new Vector4(vector.x, vector2.x, vector.y, vector2.y);
		GEMNPCKGAIA(OJNEGKGBKCL);
		PGAELFOALDH = new HLCPJCPAECL();
		NKAPEHMHMDB = FFFGAJGEOLP.GIHKAGKCKEL.PFPOILLOMNO.IDIFDAKBCOE;
		POKNMPLHGLK(LNMNGHLKAMN.InputCameraMoveBegin, EEHFNCICPFE);
		POKNMPLHGLK(LNMNGHLKAMN.InputCameraMoveStay, APOJJPILAAK);
		POKNMPLHGLK(LNMNGHLKAMN.InputCameraMoveEnd, EHPAMNMHGPN);
		POKNMPLHGLK(LNMNGHLKAMN.SwitchCameraFollow, CNIJNEJIPJE);
	}
}
