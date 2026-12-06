using System.Collections.Generic;
using CommonFrameWork;
using FogOfWarRenderer;
using UnityEngine;

public class NIEHMIMBDMB
{
	private bool NJGKICPJIHN;

	private string GBFAEKJKOBO = "Darkzone/{0}/_LevelNode.prefab";

	private string ECOMBIJOOPI = "Assets/ArtsResource/Scene/Darkzone/{0}/Common/{0}{1}_SubSceneDataV1_Runtime.asset";

	private string JEAHHHMMLLC = "l_darkzone_{0}/_ColliderNode.prefab";

	protected List<BOGLKKHBNEL> PNALLEPMBIM;

	private float MPFCFALGHBJ;

	public float KFEPOFHDMJA => MPFCFALGHBJ;

	private string OPFGOEMHFHA(bool DAKLEAABHML, uint IHCHOJFOAAJ)
	{
		string[] array = null;
		array = ((!DAKLEAABHML) ? LKPKEOCIFAI.JOGOLIGLKON.GetDataById(IHCHOJFOAAJ).NKLOIHCAJOG.Split(FOLNGIKNDAM.CKOIMEADDLI) : LKPKEOCIFAI.HNHIICDIFNN.GetDataById(IHCHOJFOAAJ).NKLOIHCAJOG.Split(FOLNGIKNDAM.CKOIMEADDLI));
		return array[array.Length - 1];
	}

	private void OLOAHCKNFMJ(float DEFOAMHMDLH)
	{
		MPFCFALGHBJ = DEFOAMHMDLH;
		if (DEFOAMHMDLH == 1f)
		{
			NJGKICPJIHN = true;
			DMAIBPDOCDD.BCGHGKINAJC?.BDHNNFEOILM(OLOAHCKNFMJ);
		}
	}

	private void IHFKKEFPGOM(uint IHCHOJFOAAJ, bool DAKLEAABHML, Vector3 HIBJHKBGELE, int JFDBEBMJNEE)
	{
		GameObject gameObject = CKABOMNFOLJ.EOOJPPCBNLE<GameObject>(Singleton<JIHMNDGPNMF>.Instance.OPFEHNODOGA(string.Format(GBFAEKJKOBO, OPFGOEMHFHA(DAKLEAABHML, IHCHOJFOAAJ))));
		GameObject gameObject2 = null;
		if (null != gameObject)
		{
			gameObject2 = Object.Instantiate(gameObject);
			gameObject2.transform.position = HIBJHKBGELE;
			Transform transform = gameObject2.transform.Find("Canvas");
			if (transform != null)
			{
				Object.DestroyImmediate(transform.gameObject);
			}
			if (!DAKLEAABHML)
			{
				Transform transform2 = gameObject2.transform.Find("_Camera");
				if (transform2 != null)
				{
					Object.DestroyImmediate(transform2.gameObject);
				}
				gameObject2.name = $"{gameObject2.name}_{IHCHOJFOAAJ.ToString()}";
			}
		}
		string text = null;
		text = ((!DAKLEAABHML) ? LKPKEOCIFAI.JOGOLIGLKON.GetDataById(IHCHOJFOAAJ).KILFPECINGN : LKPKEOCIFAI.HNHIICDIFNN.GetDataById(IHCHOJFOAAJ).KILFPECINGN);
		GameObject gameObject3 = CKABOMNFOLJ.EOOJPPCBNLE<GameObject>(Singleton<JIHMNDGPNMF>.Instance.CJNAEBAKDCF(text));
		GameObject gameObject4 = null;
		if (null != gameObject3)
		{
			gameObject4 = Object.Instantiate(gameObject3);
			gameObject4.transform.position = HIBJHKBGELE;
			if (!DAKLEAABHML)
			{
				gameObject4.name = $"{gameObject4.name}_{IHCHOJFOAAJ.ToString()}";
			}
		}
		if (null != gameObject2)
		{
			DMAIBPDOCDD.CNEGNMJOJDI.ANMHDMDOECK(gameObject2, JFDBEBMJNEE);
			if (!DAKLEAABHML && DMAIBPDOCDD.JOFCDBFLMNO.PLOMCILFBBK.BLKOEBLOPKK(JFDBEBMJNEE, out var FDDMBOMMIPI))
			{
				FDDMBOMMIPI.AFPFFJBFNPA(gameObject2);
			}
		}
		if (null != gameObject4)
		{
			DMAIBPDOCDD.CNEGNMJOJDI.NLMKFNPGECD(gameObject4);
		}
	}

	public bool EJDNGDNKGOK()
	{
		return NJGKICPJIHN;
	}

	public NIEHMIMBDMB(PKEIDBJMCGH JAJMEIBNDNP)
	{
		NJGKICPJIHN = false;
		MPFCFALGHBJ = 0f;
		uint num = JAJMEIBNDNP.OKGPKENFCEK;
		PNALLEPMBIM = DMAIBPDOCDD.JOFCDBFLMNO.PNALLEPMBIM;
		IHFKKEFPGOM(num, DAKLEAABHML: true, Vector3.zero, 0);
		for (int i = 0; i < PNALLEPMBIM.Count; i++)
		{
			IHFKKEFPGOM(PNALLEPMBIM.get_Item(i).HFBHECCHPEO, DAKLEAABHML: false, PNALLEPMBIM.get_Item(i).LECFINBNEIO / IPDOOONLBFL.PLPKEGNMGJD.AEGDKGKFIEC(), i + 1);
		}
		int num2 = PNALLEPMBIM.Count + 1;
		Vector3[] array = new Vector3[num2];
		string[] array2 = new string[num2];
		Vector2Int[] array3 = new Vector2Int[num2];
		array[0] = Vector3.zero;
		array2[0] = string.Format(ECOMBIJOOPI, OPFGOEMHFHA(DAKLEAABHML: true, num), IPLBBEFEDIP.CJFACLOEAON());
		array3[0] = default;
		for (int j = 0; j < PNALLEPMBIM.Count; j++)
		{
			int num3 = j + 1;
			array2[num3] = string.Format(ECOMBIJOOPI, OPFGOEMHFHA(DAKLEAABHML: false, PNALLEPMBIM.get_Item(j).HFBHECCHPEO), IPLBBEFEDIP.CJFACLOEAON());
			array[num3] = new Vector3(PNALLEPMBIM.get_Item(j).LECFINBNEIO.x, 0f, PNALLEPMBIM.get_Item(j).LECFINBNEIO.z) / IPDOOONLBFL.PLPKEGNMGJD.AEGDKGKFIEC();
			array3[num3] = PNALLEPMBIM.get_Item(j).DHAIGHNJOLD;
		}
		DMAIBPDOCDD.CNEGNMJOJDI.ANFLDELCKPB();
		DMAIBPDOCDD.BCGHGKINAJC?.HAFENBDBILN(num, array2, array, array3, Camera.main, Singleton<JIHMNDGPNMF>.Instance.LIDPLOLFLAM(DMAIBPDOCDD.JOFCDBFLMNO.OBABGIKACIM), DMAIBPDOCDD.JOFCDBFLMNO.FLDODLGBFAF.EFBPHBPNPMH());
		DMAIBPDOCDD.AOMCEGAEPMB.PBEJBIOGEIP();
		if (DMAIBPDOCDD.AOMCEGAEPMB.JOGOBOEPGBF == KBNLHIMGJDG.PCJBIJPGNNK.valid)
		{
			float num4 = IPDOOONLBFL.MHPACOAEGAP.AEGDKGKFIEC();
			Vector2 KBAGFBEEOLP = new Vector2(num4, num4);
			Vector2 MMCDNDLBJID = Vector2.zero;
			DMAIBPDOCDD.JOFCDBFLMNO.EPKEDHLGLIG.HIBINFLMALG(out KBAGFBEEOLP, out MMCDNDLBJID);
			DMAIBPDOCDD.JABHGLLEGHF.BKEDNEKOCBJ(num4);
			FOWRenderer.IMEHFOJFKKB.PGIDNOOALED(KBAGFBEEOLP, MMCDNDLBJID, null);
			PICDFLDFDMD dataById = LKPKEOCIFAI.BHEKPJEDLOH.GetDataById(JAJMEIBNDNP.OBABGIKACIM);
			if (dataById != null)
			{
				NMNCDGNAFAA dataById2 = LKPKEOCIFAI.MGMEGJCPFGN.GetDataById(dataById.APHNAKNEGED);
				FOWRenderer.IMEHFOJFKKB.fogColor = new Color((float)dataById2.HMPKGECGBGP[0], (float)dataById2.HMPKGECGBGP[1], (float)dataById2.HMPKGECGBGP[2], (float)dataById2.HMPKGECGBGP[3]);
			}
			bool hKIAAEDONCG = DMAIBPDOCDD.AOMCEGAEPMB.HKIAAEDONCG;
			DMAIBPDOCDD.JABHGLLEGHF.LLDIPIGKIMB(hKIAAEDONCG);
		}
		DMAIBPDOCDD.BCGHGKINAJC?.PMIFEKHMPAD(OLOAHCKNFMJ);
		if (DMAIBPDOCDD.BCGHGKINAJC == null)
		{
			OLOAHCKNFMJ(1f);
		}
	}
}
