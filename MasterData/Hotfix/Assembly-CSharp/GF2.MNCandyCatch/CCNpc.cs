using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

namespace GF2.MNCandyCatch;

public class CCNpc : MonoBehaviour
{
	public bool isPause;

	public bool orientationLeft;

	public float initPosX;

	public int offset;

	private Vector3 MHFMKDBFFCB = new Vector3(-17f, 0f, 0f);

	private Vector3 NBAHGOLKKAF = new Vector3(17f, 0f, 0f);

	private float LIFEJANPMJI = 4f;

	private Vector3 KKMGPCFKKFN = Vector3.zero;

	private Transform JELIMOCMDBK;

	private Transform OLHNMHCKJGC;

	private Transform EKHIPBAPIDC;

	private List<IADHMLHGDHL> IAKJFELKJCP;

	private List<IADHMLHGDHL> HOOKGINJCKE = new List<IADHMLHGDHL>();

	private List<float> PFADMNOEBKI;

	private void LAILDJDFFNP()
	{
		IADHMLHGDHL dMLAAAJAFLL = KDENLFDGBAL.GADEFNBEGOF(HOOKGINJCKE, offset);
		CandyCatchFoodItem candyCatchFoodItem = MonoSingleton<CandyCatchGameManager>.IMEHFOJFKKB.OJPKJKGGLJI.OCHGHHONGBB();
		candyCatchFoodItem.PKBKGFGNFBL(dMLAAAJAFLL);
		candyCatchFoodItem.transform.position = JELIMOCMDBK.position;
		candyCatchFoodItem.transform.SetParent(MonoSingleton<CandyCatchGameManager>.IMEHFOJFKKB.transform, worldPositionStays: true);
		candyCatchFoodItem.GGEDAFGGFOG(KCILNKKMMAA: false);
		float num = KDENLFDGBAL.MOHBFIJMDCO(PFADMNOEBKI, offset);
		if (MonoSingleton<CandyCatchGameManager>.IMEHFOJFKKB.IsDoubleDrop)
		{
			num *= (float)MonoSingleton<CandyCatchGameManager>.IMEHFOJFKKB.DoubleDropRate / 1000f;
		}
		Singleton<HLABMHNEGHL>.Instance.IGEEDENCGJL(num, (object BPHHALPPCME) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 7;
			/*Error near IL_0003: Unknown opcode: 0xAC*/;
		});
	}

	private void Update()
	{
		if (!isPause)
		{
			KKMGPCFKKFN = (orientationLeft ? Vector3.left : Vector3.right) * LIFEJANPMJI * Time.deltaTime;
			transform.localPosition += KKMGPCFKKFN;
			if (transform.localPosition.x > NBAHGOLKKAF.x)
			{
				KKMGPCFKKFN = Vector3.zero;
				orientationLeft = !orientationLeft;
				GCOMOJDHOPL();
				transform.localPosition = NBAHGOLKKAF;
			}
			else if (transform.localPosition.x < MHFMKDBFFCB.x)
			{
				KKMGPCFKKFN = Vector3.zero;
				orientationLeft = !orientationLeft;
				GCOMOJDHOPL();
				transform.localPosition = MHFMKDBFFCB;
			}
		}
	}

	public void GGEDAFGGFOG(bool KCILNKKMMAA)
	{
		isPause = KCILNKKMMAA;
		MonoSingleton<CandyCatchGameManager>.IMEHFOJFKKB.OJPKJKGGLJI.GGEDAFGGFOG(KCILNKKMMAA);
	}

	private void GCOMOJDHOPL()
	{
		transform.localScale = new Vector3(orientationLeft ? (-1.3f) : 1.3f, 1.3f, 1.3f);
	}

	[CompilerGenerated]
	private void JEHHMCLOLFK(object BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 7;
		/*Error near IL_0003: Unknown opcode: 0xAC*/;
	}

	public void CIODABHFLNB(bool HBFIOEDMGFI)
	{
		OLHNMHCKJGC.KJKHOEOBEPE(!HBFIOEDMGFI);
		EKHIPBAPIDC.KJKHOEOBEPE(HBFIOEDMGFI);
	}

	private void Start()
	{
		MHFMKDBFFCB = new Vector3(LAKBOGLJOCL.MHFMKDBFFCB, 0f, 0f);
		NBAHGOLKKAF = new Vector3(LAKBOGLJOCL.NBAHGOLKKAF, 0f, 0f);
		LIFEJANPMJI = BPFLPDBCAJM.IMEHFOJFKKB.EAGGKBDCMPL.CEDFPHGNNFN;
		transform.localPosition = new Vector3(initPosX, transform.localPosition.y, transform.localPosition.z);
		GCOMOJDHOPL();
		CIODABHFLNB(HBFIOEDMGFI: false);
		float num = (float)BPFLPDBCAJM.IMEHFOJFKKB.CICKLNEGFNH.LOLINHPOAKE;
		List<double> list = new List<double>();
		list.AddRange(BPFLPDBCAJM.IMEHFOJFKKB.EAGGKBDCMPL.OIHPJCIMIEF);
		if (list.Count == 2 && list.get_Item(0) < list.get_Item(1))
		{
			PFADMNOEBKI = new List<float>();
			while (list.get_Item(0) + (double)num < list.get_Item(1))
			{
				PFADMNOEBKI.Add((float)list.get_Item(0) + num);
				list.get_Item(0) += num;
			}
		}
		IAKJFELKJCP = new List<IADHMLHGDHL>();
		foreach (uint item in LKPKEOCIFAI.PPKGCLPAOHM.GetDataById(BPFLPDBCAJM.IMEHFOJFKKB.EAGGKBDCMPL.EIOMKCPJIBA).BJHIGAPDGBP)
		{
			IAKJFELKJCP.Add(LKPKEOCIFAI.KLFGGGEICDA.GetDataById(item));
		}
	}

	private void JJLMCAMMHAC()
	{
		HOOKGINJCKE.Clear();
		foreach (IADHMLHGDHL item in IAKJFELKJCP)
		{
			if (BPFLPDBCAJM.IMEHFOJFKKB.OAJELPMBKNK >= item.PHMPHBLCBPO)
			{
				HOOKGINJCKE.Add(item);
			}
		}
	}

	private void Awake()
	{
		GGEDAFGGFOG(KCILNKKMMAA: true);
		JELIMOCMDBK = transform.Find("DropPoint");
		OLHNMHCKJGC = transform.Find("effect_hint/01");
		EKHIPBAPIDC = transform.Find("effect_hint/02");
	}

	public void HMJHLNNPMPD()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 7;
		/*Error near IL_0003: Unknown opcode: 0xAC*/;
	}
}
