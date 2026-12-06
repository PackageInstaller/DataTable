using System;
using System.Collections.Generic;
using UnityEngine;

namespace GF.DarKov;

public class DarKovSceneStaticCover : MonoBehaviour
{
	private const string IADBLEFGPNP = "Group";

	private const string IGPFIKJHEDD = "CoverGroup_LA";

	private const string DOENADAGKKO = "[静态掩体]";

	private static readonly JJHIGFGHGMP[] LOMDODJDNFM = new JJHIGFGHGMP[2]
	{
		JJHIGFGHGMP.Sphere,
		JJHIGFGHGMP.Cylinder
	};

	[NonSerialized]
	public float extendWidth = 0.5f;

	[NonSerialized]
	private List<JCFEMIDLKJN.BKBFBIEILPL> DBDOPCDCNAF = new List<JCFEMIDLKJN.BKBFBIEILPL>();

	[NonSerialized]
	private bool GGPCNLGBNII;

	private GBKHGKCNLLH.ICBOBKCDFBF GIOCHPNHOIL(Transform IMJEPJKHLDA)
	{
		GBKHGKCNLLH.ICBOBKCDFBF iCBOBKCDFBF = new GBKHGKCNLLH.ICBOBKCDFBF
		{
			NLCEOGLCJCH = GBNECDDCHHI(IMJEPJKHLDA.name),
			OCIPEFDNGOB = IMJEPJKHLDA.localScale,
			LLNFIDOBHCG = Vector3.zero
		};
		JJHIGFGHGMP nLCEOGLCJCH = iCBOBKCDFBF.NLCEOGLCJCH;
		if ((uint)(nLCEOGLCJCH - 1) <= 1u)
		{
			iCBOBKCDFBF.OCIPEFDNGOB.x /= 2f;
		}
		return iCBOBKCDFBF;
	}

	private void OnDestroy()
	{
		GCOIBHGFMOC();
	}

	private void Update()
	{
		if (!GGPCNLGBNII)
		{
			LPGHBBNLIFA();
		}
	}

	private void Awake()
	{
		KADINNKEBGM();
	}

	public void FLFDFOCADNB()
	{
		GIFDHMAPAAM();
		if (DMAIBPDOCDD.LCCPIFHCKOI == null)
		{
			return;
		}
		foreach (JCFEMIDLKJN.BKBFBIEILPL item in DBDOPCDCNAF)
		{
			DMAIBPDOCDD.LCCPIFHCKOI.OFGDGKFNAHG(item);
		}
	}

	private void LPGHBBNLIFA()
	{
		if (DMAIBPDOCDD.LCCPIFHCKOI == null)
		{
			return;
		}
		GGPCNLGBNII = true;
		if (DBDOPCDCNAF == null || DBDOPCDCNAF.Count == 0)
		{
			KADINNKEBGM();
		}
		if (DBDOPCDCNAF == null)
		{
			return;
		}
		foreach (JCFEMIDLKJN.BKBFBIEILPL item in DBDOPCDCNAF)
		{
			DMAIBPDOCDD.LCCPIFHCKOI.FEPBIDHHCLA(item);
		}
	}

	public void KADINNKEBGM()
	{
		DBDOPCDCNAF.Clear();
		int childCount = base.transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			Transform child = base.transform.GetChild(i);
			JCFEMIDLKJN.BKBFBIEILPL bKBFBIEILPL = new JCFEMIDLKJN.BKBFBIEILPL
			{
				DECAHODEMEC = child.gameObject.GetInstanceID(),
				EEICGDNBCHC = child
			};
			if (child.name.Contains("Group"))
			{
				int childCount2 = child.childCount;
				bKBFBIEILPL.GCAEEHFOMKO = new Transform[childCount2];
				bKBFBIEILPL.HCGOICAFHMJ = new GBKHGKCNLLH.ICBOBKCDFBF[childCount2];
				for (int j = 0; j < childCount2; j++)
				{
					bKBFBIEILPL.GCAEEHFOMKO[j] = child.GetChild(j);
					bKBFBIEILPL.HCGOICAFHMJ[j] = GIOCHPNHOIL(child.GetChild(j));
				}
				Vector3 zero = Vector3.zero;
				Transform[] gCAEEHFOMKO = bKBFBIEILPL.GCAEEHFOMKO;
				foreach (Transform transform in gCAEEHFOMKO)
				{
					zero += transform.position;
				}
				zero /= (float)bKBFBIEILPL.HCGOICAFHMJ.Length;
				bKBFBIEILPL.BMPKMJAHGJB = zero;
				bKBFBIEILPL.MBBACMGANGM = child.rotation;
				Matrix4x4 inverse = Matrix4x4.TRS(zero, Quaternion.identity, Vector3.one).inverse;
				for (int l = 0; l < bKBFBIEILPL.HCGOICAFHMJ.Length; l++)
				{
					bKBFBIEILPL.HCGOICAFHMJ[l].LLNFIDOBHCG = inverse.MultiplyPoint(bKBFBIEILPL.GCAEEHFOMKO[l].position);
				}
			}
			else
			{
				bKBFBIEILPL.HCGOICAFHMJ = new GBKHGKCNLLH.ICBOBKCDFBF[1] { GIOCHPNHOIL(child) };
				bKBFBIEILPL.BMPKMJAHGJB = child.position;
				bKBFBIEILPL.MBBACMGANGM = child.rotation;
			}
			DBDOPCDCNAF.Add(bKBFBIEILPL);
		}
		GIFDHMAPAAM();
	}

	private void GCOIBHGFMOC()
	{
		if (!GGPCNLGBNII || DMAIBPDOCDD.LCCPIFHCKOI == null || DBDOPCDCNAF == null || DBDOPCDCNAF.Count == 0)
		{
			return;
		}
		foreach (JCFEMIDLKJN.BKBFBIEILPL item in DBDOPCDCNAF)
		{
			DMAIBPDOCDD.LCCPIFHCKOI.IJMMNGMILEP(item);
		}
	}

	private JJHIGFGHGMP GBNECDDCHHI(string IDCDGIOHPGO)
	{
		if (IDCDGIOHPGO.Contains("_"))
		{
			string[] array = IDCDGIOHPGO.Split('_');
			for (int i = 0; i < LOMDODJDNFM.Length; i++)
			{
				int num = (int)LOMDODJDNFM[i];
				string text = num.ToString();
				if (array[1] == text)
				{
					return LOMDODJDNFM[i];
				}
			}
		}
		return JJHIGFGHGMP.Cube;
	}

	private void GIFDHMAPAAM()
	{
		GameObject gameObject = GameObject.Find("CoverGroup_LA");
		if (gameObject == null)
		{
			Debug.LogError("[静态掩体]找不到节点CoverGroup_LA");
			return;
		}
		Transform transform = gameObject.transform;
		int count = DBDOPCDCNAF.Count;
		int childCount = transform.childCount;
		if (count != childCount)
		{
			Debug.LogWarning(string.Format("{0}CoverGroup_LD与CoverGroup_LA子节点数量不一致, CoverGroup_LD子节点数:{1}, CoverGroup_LA子节点数:{2}", "[静态掩体]", count, childCount));
		}
		for (int i = 0; i < count; i++)
		{
			if (i < childCount)
			{
				DBDOPCDCNAF.get_Item(i).JEDJHAIAHAK = transform.Find(DBDOPCDCNAF.get_Item(i).EEICGDNBCHC.name)?.gameObject;
				if (DBDOPCDCNAF.get_Item(i).JEDJHAIAHAK == null)
				{
					Debug.LogError("[静态掩体]找不到同名对象" + DBDOPCDCNAF.get_Item(i).EEICGDNBCHC.name + ", 请检查节点名称是否一一对应！");
				}
			}
		}
	}
}
