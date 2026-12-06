using System.Collections.Generic;
using UnityEngine;

public class TestProfiler : MonoBehaviour
{
	public GameObject[] runtimeParticles;

	public GameObject[] offlineParticles;

	private List<GameObject> DBMLPGAFDBG;

	private List<GameObject> KADBKNFNAJI;

	private const int HGDGEMNALAM = 15;

	private const float FIKGBNBAOAI = 20f;

	public TestProfiler()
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

	public void EEMDBIABDBB()
	{
		if (DBMLPGAFDBG.Count > 0)
		{
			GameObject obj = DBMLPGAFDBG.get_Item(DBMLPGAFDBG.Count - 1);
			DBMLPGAFDBG.RemoveAt(DBMLPGAFDBG.Count - 1);
			Object.Destroy(obj);
		}
	}

	public void NALKMMNBDLA()
	{
		if (KADBKNFNAJI.Count > 0)
		{
			GameObject obj = KADBKNFNAJI.get_Item(KADBKNFNAJI.Count - 1);
			KADBKNFNAJI.RemoveAt(KADBKNFNAJI.Count - 1);
			Object.Destroy(obj);
		}
	}

	public void FPEBEABLKOH()
	{
		if (offlineParticles != null || offlineParticles.Length != 0)
		{
			GameObject original = offlineParticles[Random.Range(0, offlineParticles.Length)];
			float x = (float)(KADBKNFNAJI.Count % 15) * 20f;
			float z = (float)(-KADBKNFNAJI.Count / 15) * 20f;
			GameObject gameObject = Object.Instantiate(original);
			gameObject.transform.position = new Vector3(x, 0f, z);
			KADBKNFNAJI.Add(gameObject);
		}
	}

	public void AODHEGEFGIK()
	{
		foreach (GameObject item in KADBKNFNAJI)
		{
			item.SetActive(!item.activeSelf);
		}
	}

	public void IFEIOJHOIML()
	{
		if (runtimeParticles != null || runtimeParticles.Length != 0)
		{
			GameObject original = runtimeParticles[Random.Range(0, runtimeParticles.Length)];
			float x = (float)(DBMLPGAFDBG.Count % 15) * 20f;
			float z = (float)(-DBMLPGAFDBG.Count / 15) * 20f;
			GameObject gameObject = Object.Instantiate(original);
			gameObject.transform.position = new Vector3(x, 0f, z);
			DBMLPGAFDBG.Add(gameObject);
		}
	}

	private void Start()
	{
		DBMLPGAFDBG = new List<GameObject>();
		KADBKNFNAJI = new List<GameObject>();
	}

	public void OJPEAGKOIJA()
	{
		foreach (GameObject item in DBMLPGAFDBG)
		{
			item.SetActive(!item.activeSelf);
		}
	}
}
