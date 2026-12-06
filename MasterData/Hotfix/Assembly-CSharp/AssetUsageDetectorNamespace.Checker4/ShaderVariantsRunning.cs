using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

namespace AssetUsageDetectorNamespace.Checker4;

public class ShaderVariantsRunning : MonoBehaviour
{
	public GameObject[] sub;

	public bool isFinish;

	private bool MPKBDMAKDDD;

	private List<Vector3> DHFDANCIMGL;

	private int IPFGDEPAIHJ;

	private int GBFDGLCHEBG;

	private int ELJMJNKKOGM;

	public void LPGHBBNLIFA(List<Vector3> NJLELAOLJLP, int KBHJNFFHMEM = 0)
	{
		GBFDGLCHEBG = -1;
		IPFGDEPAIHJ = 0;
		ELJMJNKKOGM = KBHJNFFHMEM;
		MPKBDMAKDDD = true;
		isFinish = false;
		for (int i = 0; i < sub.Length; i++)
		{
			sub[i].SetActive(value: false);
			if (i == KBHJNFFHMEM)
			{
				sub[i].SetActive(value: true);
			}
		}
		DHFDANCIMGL = NJLELAOLJLP;
	}

	public void LPGHBBNLIFA(Dictionary<Vector3, string> NJLELAOLJLP, int KBHJNFFHMEM = 0)
	{
		LPGHBBNLIFA(NJLELAOLJLP.Keys.ToList(), KBHJNFFHMEM);
	}

	private void Start()
	{
		RenderPipelineManager.beginFrameRendering += HBHNECPKLFO;
		RenderPipelineManager.endFrameRendering += DCIBJDHPPBL;
	}

	public ShaderVariantsRunning()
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

	private void BEMMEKCHICN(int APGMMJAKMDK)
	{
		if (IPFGDEPAIHJ >= 4 || ELJMJNKKOGM >= sub.Length)
		{
			if (ELJMJNKKOGM < sub.Length)
			{
				LPGHBBNLIFA(DHFDANCIMGL, ELJMJNKKOGM + 1);
				return;
			}
			MPKBDMAKDDD = false;
			isFinish = true;
			return;
		}
		GBFDGLCHEBG = APGMMJAKMDK;
		if (GBFDGLCHEBG >= DHFDANCIMGL.Count)
		{
			GBFDGLCHEBG = 0;
			IPFGDEPAIHJ++;
			transform.Rotate(Vector3.up, 90f);
		}
		transform.position = DHFDANCIMGL.get_Item(GBFDGLCHEBG);
	}

	private void HBHNECPKLFO(ScriptableRenderContext LBAGFFMFJLC, Camera[] AHNNFLHBGGE)
	{
		if (MPKBDMAKDDD)
		{
			BEMMEKCHICN(GBFDGLCHEBG + 1);
		}
	}

	private void DCIBJDHPPBL(ScriptableRenderContext LBAGFFMFJLC, Camera[] AHNNFLHBGGE)
	{
		_ = MPKBDMAKDDD;
	}

	private void OnDestroy()
	{
		RenderPipelineManager.beginFrameRendering -= HBHNECPKLFO;
		RenderPipelineManager.endFrameRendering -= DCIBJDHPPBL;
	}
}
