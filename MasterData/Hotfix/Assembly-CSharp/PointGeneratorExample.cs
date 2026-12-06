using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PointGeneratorExample : MonoBehaviour
{
	public float PrefabLength = 100f;

	public float PrefabWidth = 100f;

	private float FGCMPAFPBJP = 10f;

	private float KLCPEBDGJAM = 10f;

	public float minDistance = 1f;

	public int numPoints = 20;

	public GameObject pointPrefab;

	public float edgeRandom = 50f;

	[JDIMOFDFJIA]
	[SerializeField]
	public List<GameObject> generatedPoints = new List<GameObject>();

	private PILOLEEECDF AFEFPMELFFG;

	private List<GameObject> EIPBNHAHCKL = new List<GameObject>();

	public void KGLBMNBHBCE()
	{
		foreach (GameObject item in EIPBNHAHCKL)
		{
			if (item != null)
			{
				Object.DestroyImmediate(item.gameObject);
			}
		}
		EIPBNHAHCKL.Clear();
	}

	public void AJLOENLDOGC()
	{
		if (AFEFPMELFFG != null)
		{
			for (int i = 0; i <= AFEFPMELFFG.GJBJNDPJJNK; i++)
			{
				GameObject gameObject = new GameObject($"line_height_{i}");
				gameObject.transform.SetParent(transform);
				gameObject.transform.localScale = Vector3.one;
				gameObject.AddComponent<Image>().color = Color.red;
				gameObject.transform.localPosition = new Vector3((float)i * AFEFPMELFFG.KMHLBCPKJEO - FGCMPAFPBJP / 2f, 0f, 0f);
				gameObject.GetComponent<RectTransform>().sizeDelta = new Vector2(5f, KLCPEBDGJAM);
				EIPBNHAHCKL.Add(gameObject);
			}
			for (int j = 0; j <= AFEFPMELFFG.OKDGMCINKEF; j++)
			{
				GameObject gameObject2 = new GameObject($"line_width_{j}");
				gameObject2.transform.SetParent(transform);
				gameObject2.transform.localScale = Vector3.one;
				gameObject2.AddComponent<Image>().color = Color.red;
				gameObject2.transform.localPosition = new Vector3(0f, (float)j * AFEFPMELFFG.PGMGIIMCHOM - KLCPEBDGJAM / 2f, 0f);
				gameObject2.GetComponent<RectTransform>().sizeDelta = new Vector2(FGCMPAFPBJP, 5f);
				EIPBNHAHCKL.Add(gameObject2);
			}
		}
	}

	private void JOOMOIKEJFK(Transform NMMILDIJDLE)
	{
		if (pointPrefab != null)
		{
			GameObject gameObject = Object.Instantiate(pointPrefab, NMMILDIJDLE);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localScale = Vector3.one;
			gameObject.GetComponent<RectTransform>().sizeDelta = new Vector2(PrefabLength, PrefabWidth);
		}
		else
		{
			RectTransform rectTransform = new GameObject("DefaultPrefab").AddComponent<RectTransform>();
			rectTransform.transform.SetParent(NMMILDIJDLE);
			rectTransform.localScale = Vector3.one;
			rectTransform.localPosition = Vector3.zero;
			rectTransform.gameObject.AddComponent<Image>().color = Color.white;
			rectTransform.sizeDelta = new Vector2(PrefabLength, PrefabWidth);
		}
	}

	public void PKHAJABJBFC()
	{
		foreach (GameObject generatedPoint in generatedPoints)
		{
			if (generatedPoint != null && generatedPoint.transform.childCount > 0)
			{
				Object.DestroyImmediate(generatedPoint.transform.GetChild(0).gameObject);
			}
		}
	}

	public void MNBMKPCGGPL()
	{
		foreach (GameObject generatedPoint in generatedPoints)
		{
			if (generatedPoint != null)
			{
				Object.DestroyImmediate(generatedPoint);
			}
		}
		generatedPoints.Clear();
	}

	public void CLPOFMFGIJI()
	{
		foreach (GameObject generatedPoint in generatedPoints)
		{
			if (generatedPoint != null && generatedPoint.transform.childCount == 0)
			{
				JOOMOIKEJFK(generatedPoint.transform);
			}
		}
	}

	public void CLAKFMOOKPG()
	{
		MNBMKPCGGPL();
		Rect rect = transform.GetComponent<RectTransform>().rect;
		FGCMPAFPBJP = rect.width;
		KLCPEBDGJAM = rect.height;
		AFEFPMELFFG = new PILOLEEECDF(FGCMPAFPBJP, KLCPEBDGJAM, numPoints, minDistance, edgeRandom);
		foreach (Vector2 item in AFEFPMELFFG.CLAKFMOOKPG())
		{
			GameObject gameObject = new GameObject($"Point_{generatedPoints.Count}");
			gameObject.AddComponent<RectTransform>();
			gameObject.transform.SetParent(transform);
			gameObject.transform.localScale = Vector3.one;
			gameObject.transform.localPosition = new Vector3(item.x - FGCMPAFPBJP / 2f, item.y - KLCPEBDGJAM / 2f, 0f);
			generatedPoints.Add(gameObject);
			JOOMOIKEJFK(gameObject.transform);
		}
	}
}
