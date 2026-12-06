using System.Collections.Generic;
using UnityEngine;

public class PILOLEEECDF
{
	private float FAMOEBKFMIF;

	private float EIHNINPMFAJ;

	private int HCDDFANNKLN;

	private float GCEPNKKHKMO;

	private float LHDJFKMGNFM;

	public int GJBJNDPJJNK;

	public int OKDGMCINKEF;

	public float KMHLBCPKJEO;

	public float PGMGIIMCHOM;

	private bool IOPCJMEODOH(Vector2 PLBJLNMMDCI, List<Vector2> CJKBPKLCGIC)
	{
		foreach (Vector2 item in CJKBPKLCGIC)
		{
			if (Vector2.Distance(PLBJLNMMDCI, item) < GCEPNKKHKMO)
			{
				return false;
			}
		}
		return true;
	}

	public PILOLEEECDF(float FGCMPAFPBJP, float KLCPEBDGJAM, int JDIODHMMCDI, float NKDPMNMCAED, float DFLOMLCNMFE)
	{
		FAMOEBKFMIF = FGCMPAFPBJP;
		EIHNINPMFAJ = KLCPEBDGJAM;
		HCDDFANNKLN = JDIODHMMCDI;
		GCEPNKKHKMO = NKDPMNMCAED;
		LHDJFKMGNFM = DFLOMLCNMFE;
		OKDGMCINKEF = 3;
		GJBJNDPJJNK = ((JDIODHMMCDI % 3 > 0) ? (JDIODHMMCDI / 3 + 1) : (JDIODHMMCDI / 3));
		KMHLBCPKJEO = FGCMPAFPBJP / (float)GJBJNDPJJNK;
		PGMGIIMCHOM = KLCPEBDGJAM / (float)OKDGMCINKEF;
		if (NKDPMNMCAED >= Mathf.Min(KMHLBCPKJEO, PGMGIIMCHOM) / 2f)
		{
			Debug.LogWarning("最小距离太大,可能无法生成足够的点.");
		}
	}

	private Vector2 FJCCLCJMOAO(int FABHKIENPEK, int LMBGELDDLDF)
	{
		float x = (float)FABHKIENPEK * KMHLBCPKJEO + Random.Range(LHDJFKMGNFM, KMHLBCPKJEO - LHDJFKMGNFM);
		float y = (float)LMBGELDDLDF * PGMGIIMCHOM + Random.Range(LHDJFKMGNFM, PGMGIIMCHOM - LHDJFKMGNFM);
		return new Vector2(x, y);
	}

	public List<Vector2> CLAKFMOOKPG()
	{
		List<Vector2> list = new List<Vector2>();
		for (int i = 0; i < OKDGMCINKEF; i++)
		{
			for (int j = 0; j < GJBJNDPJJNK; j++)
			{
				if (list.Count >= HCDDFANNKLN)
				{
					return list;
				}
				Vector2 vector = FJCCLCJMOAO(j, i);
				if (IOPCJMEODOH(vector, list))
				{
					list.Add(vector);
				}
			}
		}
		return list;
	}
}
