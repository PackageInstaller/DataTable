using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.Rendering;

public class LinePathCtrl : MonoBehaviour
{
	private Renderer NOAGMBDKLDL;

	private float GPODLGPMLAP;

	private const int CGOOEAMJFEO = 6;

	private LineRenderer PAFKJFGCDFD;

	private static readonly string FHCPKKKFBEG = "_AddColor";

	private static readonly string EJLJGADEDFL = "_Color";

	private List<Vector3> IJFGAOLEKEH = new List<Vector3>();

	public void FJCKNDEFDKB(GEDOJPFMCMG AGFOOEIJDHF, List<NCNLJOAEJGK> LJOKKHADJFE, bool PBGBGIEIHNG, StageSide ECPLMNIMDGH = StageSide.NAN)
	{
		if (PAFKJFGCDFD == null)
		{
			GameObject gameObject = new GameObject("LinePathObj");
			gameObject.transform.SetParent(Singleton<INILNBIPACN>.Instance.MEDCNDBNIPD);
			PAFKJFGCDFD = gameObject.AddComponent<LineRenderer>();
			PAFKJFGCDFD.alignment = LineAlignment.Local;
			PAFKJFGCDFD.transform.eulerAngles = new Vector3(90f, 0f, 0f);
			PAFKJFGCDFD.material = APEBDBONLFN.OJBEACEOCJG(HNLEPPBJLBO.eMoveLine);
			PAFKJFGCDFD.widthMultiplier = 0.5f;
			PAFKJFGCDFD.startColor = Color.white;
			PAFKJFGCDFD.endColor = Color.white;
			PAFKJFGCDFD.shadowCastingMode = ShadowCastingMode.Off;
			PAFKJFGCDFD.receiveShadows = false;
			PAFKJFGCDFD.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion;
			NOAGMBDKLDL = gameObject.GetComponent<Renderer>();
		}
		PAFKJFGCDFD.enabled = true;
		if (NOAGMBDKLDL != null && NOAGMBDKLDL.material != null)
		{
			Material material = NOAGMBDKLDL.material;
			switch (ECPLMNIMDGH)
			{
			case StageSide.Player1:
				material.SetColor(EJLJGADEDFL, OGHFECDKBND.NNPLPIFJKCD);
				material.SetColor(FHCPKKKFBEG, OGHFECDKBND.CFGMLHGEDDF);
				break;
			case StageSide.Player2:
				material.SetColor(EJLJGADEDFL, OGHFECDKBND.HGHBBFBFJMG);
				material.SetColor(FHCPKKKFBEG, OGHFECDKBND.IGPGLKHCNDK);
				break;
			case StageSide.Player3:
				material.SetColor(EJLJGADEDFL, OGHFECDKBND.PDFGCPNKMHK);
				material.SetColor(FHCPKKKFBEG, OGHFECDKBND.NCEHFAPHGJI);
				break;
			case StageSide.Player4:
				material.SetColor(EJLJGADEDFL, OGHFECDKBND.MAKOKBGBCLJ);
				material.SetColor(FHCPKKKFBEG, OGHFECDKBND.PFELAOFMGJG);
				break;
			default:
				material.SetColor(EJLJGADEDFL, OGHFECDKBND.DDNDFBMOPIO);
				material.SetColor(FHCPKKKFBEG, OGHFECDKBND.KGGHGGIPBDK);
				break;
			}
		}
		Vector3[] aNFFBBPFFAH;
		if (PBGBGIEIHNG && LJOKKHADJFE.Count == 2)
		{
			Vector3 cONEILLICCH = new Vector3(LJOKKHADJFE.get_Item(0).DNDDFBCEICN.x, LJOKKHADJFE.get_Item(0).DNDDFBCEICN.y + 0.5f, LJOKKHADJFE.get_Item(0).DNDDFBCEICN.z);
			Vector3 jCECOLIPJCB = new Vector3(LJOKKHADJFE.get_Item(1).DNDDFBCEICN.x, LJOKKHADJFE.get_Item(1).DNDDFBCEICN.y + 0.5f, LJOKKHADJFE.get_Item(1).DNDDFBCEICN.z);
			bool oPNIPBFBHLJ = false;
			float roleRadius = (AGFOOEIJDHF.AEMIODFJKKJ as BOJFGPGNBNC).KHEOJPKDDPJ.RoleRadius;
			MLGCBFDMNPA mLGCBFDMNPA = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM;
			aNFFBBPFFAH = LAPHFPGPNCG.ALJDBHNNNNI(MCFCFONAKIL: mLGCBFDMNPA.JINMJKMEGOE.HEKPCLACADD(AGFOOEIJDHF), CONEILLICCH: cONEILLICCH, JCECOLIPJCB: jCECOLIPJCB, OPNIPBFBHLJ: oPNIPBFBHLJ, IODBNOAGLBD: mLGCBFDMNPA.NAGCHEHLIDE, DBIAIFGFHBD: mLGCBFDMNPA.PHOLBPNDNGM, KKLLNAOJDIL: roleRadius, ECPLMNIMDGH: AGFOOEIJDHF.HPMLIOLJFFH);
		}
		else
		{
			aNFFBBPFFAH = HMDDOPGJMDK(LJOKKHADJFE);
		}
		List<Vector3> list = AJOOKCLJMAP.BFFCPFJKDBG(aNFFBBPFFAH, 10, 1.8f);
		PAFKJFGCDFD.positionCount = list.Count;
		for (int i = 0; i < list.Count; i++)
		{
			list.get_Item(i) += new Vector3(0f, 0.041f, 0f);
		}
		for (int j = 0; j < list.Count; j++)
		{
			PAFKJFGCDFD.SetPosition(j, list.get_Item(j));
		}
	}

	private void Update()
	{
		if (NOAGMBDKLDL != null)
		{
			if (GPODLGPMLAP < 1f)
			{
				GPODLGPMLAP = ((GPODLGPMLAP + 6f * Time.deltaTime > 1f) ? 1f : (GPODLGPMLAP + 6f * Time.deltaTime));
				NOAGMBDKLDL.material.SetFloat("_Progress", Mathf.Pow(GPODLGPMLAP, 0.5f / (GPODLGPMLAP * 1.5f)));
			}
			else
			{
				NOAGMBDKLDL.material.SetFloat("_Progress", 1f);
			}
		}
	}

	private void OnDestroy()
	{
		if (PAFKJFGCDFD != null && PAFKJFGCDFD.gameObject != null)
		{
			Object.Destroy(PAFKJFGCDFD.gameObject);
			PAFKJFGCDFD = null;
		}
	}

	public void BNMIMODLHDJ()
	{
		if (PAFKJFGCDFD != null)
		{
			PAFKJFGCDFD.enabled = false;
		}
	}

	private Vector3[] HMDDOPGJMDK(List<NCNLJOAEJGK> LJOKKHADJFE)
	{
		IJFGAOLEKEH.Clear();
		Vector3 vector = LJOKKHADJFE.get_Item(0).DNDDFBCEICN;
		IJFGAOLEKEH.Add(vector);
		for (int i = 1; i < LJOKKHADJFE.Count; i++)
		{
			Vector3 vector2 = LJOKKHADJFE.get_Item(i).DNDDFBCEICN;
			if (!Mathf.Approximately(vector.y, vector2.y))
			{
				Vector3 item = Vector3.Lerp(vector, vector2, (vector.y > vector2.y) ? 0.7f : 0.3f);
				item.y = vector.y;
				IJFGAOLEKEH.Add(item);
				item.y = vector2.y;
				IJFGAOLEKEH.Add(item);
			}
			vector = vector2;
			IJFGAOLEKEH.Add(vector);
		}
		return IJFGAOLEKEH.ToArray();
	}
}
