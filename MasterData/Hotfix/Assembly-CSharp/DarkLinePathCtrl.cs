using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class DarkLinePathCtrl : MonoBehaviour
{
	private Renderer NOAGMBDKLDL;

	private float GPODLGPMLAP;

	private const int CGOOEAMJFEO = 6;

	private LineRenderer PAFKJFGCDFD;

	private List<Vector3> IJFGAOLEKEH = new List<Vector3>();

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

	private void OnDestroy()
	{
		if (PAFKJFGCDFD != null && PAFKJFGCDFD.gameObject != null)
		{
			Object.Destroy(PAFKJFGCDFD.gameObject);
			PAFKJFGCDFD = null;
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

	public void FJCKNDEFDKB(List<NCNLJOAEJGK> LJOKKHADJFE)
	{
		if (PAFKJFGCDFD == null)
		{
			GameObject gameObject = new GameObject("DarkLinePathObj");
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
		List<Vector3> list = AJOOKCLJMAP.BFFCPFJKDBG(HMDDOPGJMDK(LJOKKHADJFE), 10, 1.8f);
		PAFKJFGCDFD.positionCount = list.Count;
		for (int i = 0; i < list.Count; i++)
		{
			PAFKJFGCDFD.SetPosition(i, list.get_Item(i));
		}
	}
}
