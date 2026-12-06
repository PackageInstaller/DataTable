using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class DzCarLinePathMono : MonoBehaviour
{
	private Renderer NOAGMBDKLDL;

	private float GPODLGPMLAP;

	private const int CGOOEAMJFEO = 6;

	private LineRenderer PAFKJFGCDFD;

	private List<Vector3> IJFGAOLEKEH = new List<Vector3>();

	private void OnDestroy()
	{
		if (PAFKJFGCDFD != null && PAFKJFGCDFD.gameObject != null)
		{
			Object.Destroy(PAFKJFGCDFD.gameObject);
			PAFKJFGCDFD = null;
		}
	}

	private Vector3[] HMDDOPGJMDK(List<Vector3> LHGJAAAEAKC)
	{
		IJFGAOLEKEH.Clear();
		Vector3 vector = LHGJAAAEAKC.get_Item(0);
		IJFGAOLEKEH.Add(vector);
		for (int i = 1; i < LHGJAAAEAKC.Count; i++)
		{
			Vector3 vector2 = LHGJAAAEAKC.get_Item(i);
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

	public void FJCKNDEFDKB(List<Vector3> LHGJAAAEAKC, bool JNCFPBOCENL = true, bool IONLPBPKBHD = true)
	{
		if (PAFKJFGCDFD == null)
		{
			PAFKJFGCDFD = gameObject.AddComponent<LineRenderer>();
			PAFKJFGCDFD.alignment = LineAlignment.Local;
			PAFKJFGCDFD.transform.eulerAngles = new Vector3(90f, 0f, 0f);
			if (JNCFPBOCENL)
			{
				PAFKJFGCDFD.material = APEBDBONLFN.OJBEACEOCJG(HNLEPPBJLBO.eMoveLine);
			}
			else
			{
				PAFKJFGCDFD.material = APEBDBONLFN.OJBEACEOCJG(HNLEPPBJLBO.eTargetLineHighlight);
			}
			PAFKJFGCDFD.widthMultiplier = 0.5f;
			PAFKJFGCDFD.startColor = Color.white;
			PAFKJFGCDFD.endColor = Color.white;
			PAFKJFGCDFD.shadowCastingMode = ShadowCastingMode.Off;
			PAFKJFGCDFD.receiveShadows = false;
			PAFKJFGCDFD.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion;
		}
		PAFKJFGCDFD.enabled = true;
		List<Vector3> list = AJOOKCLJMAP.BFFCPFJKDBG(HMDDOPGJMDK(LHGJAAAEAKC), 10, 1.8f);
		PAFKJFGCDFD.positionCount = list.Count;
		for (int i = 0; i < list.Count; i++)
		{
			list.get_Item(i) += new Vector3(0f, 0.03f, 0f);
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
				PAFKJFGCDFD.material.SetFloat("_Progress", Mathf.Pow(GPODLGPMLAP, 0.5f / (GPODLGPMLAP * 1.5f)));
			}
			else
			{
				PAFKJFGCDFD.material.SetFloat("_Progress", 1f);
			}
		}
	}

	public void BNMIMODLHDJ()
	{
		if (PAFKJFGCDFD != null)
		{
			PAFKJFGCDFD.enabled = false;
		}
	}
}
