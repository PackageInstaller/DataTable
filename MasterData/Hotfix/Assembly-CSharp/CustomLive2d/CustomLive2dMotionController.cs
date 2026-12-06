using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace CustomLive2d;

public class CustomLive2dMotionController : MonoBehaviour, CAKKIBNOMFF
{
	[SerializeField]
	public Action<float> AnimationEndHandler;

	private float HGLJJIIGBEH;

	private int DOHFOEMFMKJ;

	private CustomLive2dMotionData JPFCPGLBOKF;

	private CustomLive2dRender[] ANCKJMIDEKO;

	private CustomLive2dFadeMotionList HJHDLAIFDFD;

	private bool PLLGFHPPJJI;

	[CompilerGenerated]
	private readonly bool EMKALNECDBI__BackingField;

	[CompilerGenerated]
	private bool PCIOIJKAEAN__BackingField;

	private CustomLive2dRender[] IEDCKKJPOEK
	{
		get
		{
			if (ANCKJMIDEKO == null)
			{
				ANCKJMIDEKO = GetComponentsInChildren<CustomLive2dRender>();
			}
			return ANCKJMIDEKO;
		}
	}

	public int FHLFFMNNOAP => EBAALPIFLFI.GJAJALDAHPA;

	public bool CHNIADMGAJM
	{
		[CompilerGenerated]
		get
		{
			return EMKALNECDBI__BackingField;
		}
	}

	public bool PFPLDNCNEGB
	{
		[CompilerGenerated]
		get
		{
			return PCIOIJKAEAN__BackingField;
		}
		[CompilerGenerated]
		set
		{
			PCIOIJKAEAN__BackingField = value;
		}
	}

	public void GGDJNBLADFD(CustomLive2dMotionData PIADGGEDBAE, int DBCJOJGIAGB = 0, int OFEAMDIDEMG = 2, bool ABIFNFEAIOP = true, float GMLNMKJCLGK = 1f)
	{
		if (PIADGGEDBAE == null || !enabled || !PLLGFHPPJJI || OFEAMDIDEMG != 3)
		{
			Debug.Log("can't start motion.");
			return;
		}
		HGLJJIIGBEH = 0f;
		DOHFOEMFMKJ = 0;
		JPFCPGLBOKF = PIADGGEDBAE;
		NNANHFAGKBI(0f);
		Debug.Log("[Live2d] Start Play Motion Anim " + PIADGGEDBAE.name);
	}

	public CustomLive2dMotionController()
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

	public void LIMOHMBEMPI()
	{
		NNANHFAGKBI(HGLJJIIGBEH);
		HGLJJIIGBEH += Time.deltaTime;
	}

	public void IFEOEGOLKAI()
	{
		if (PLLGFHPPJJI && enabled && !(JPFCPGLBOKF == null))
		{
			LIMOHMBEMPI();
		}
	}

	public void AOGJLPCPFGJ()
	{
		JPFCPGLBOKF = null;
		HGLJJIIGBEH = 0f;
		DOHFOEMFMKJ = 0;
		CustomLive2dRender[] array = IEDCKKJPOEK;
		foreach (CustomLive2dRender customLive2dRender in array)
		{
			if (customLive2dRender != null)
			{
				customLive2dRender.CHJNLPALMIA();
			}
		}
	}

	private void OnEnable()
	{
		PLLGFHPPJJI = true;
	}

	public void MONEBKPEEGH(int HAGBONMOMGL, int DBCJOJGIAGB = 0)
	{
	}

	private void OnDisable()
	{
		PLLGFHPPJJI = false;
		AOGJLPCPFGJ();
	}

	private void IEDIEHFKBPN(int DBCJOJGIAGB, float BELEJMIPJMO)
	{
		if (AnimationEndHandler != null)
		{
			AnimationEndHandler(BELEJMIPJMO);
		}
	}

	public bool AKPBKEPENNO(int DBCJOJGIAGB = 0)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public void AMHGEONNOAA()
	{
		CustomLive2dRender[] array = IEDCKKJPOEK;
		for (int i = 0; i < array.Length; i++)
		{
			array[i]?.OEBNCOAHIOO(HAMJCPFIONN: false);
		}
	}

	public void NNANHFAGKBI(float LMPKNNDBFFF)
	{
		HGLJJIIGBEH = ((float.IsNaN(LMPKNNDBFFF) || LMPKNNDBFFF < 0f) ? 0f : LMPKNNDBFFF);
		if (float.IsPositiveInfinity(HGLJJIIGBEH))
		{
			HGLJJIIGBEH = float.MaxValue;
		}
		float num = HGLJJIIGBEH * 20f;
		int pMPFKPHJBBP = (DOHFOEMFMKJ = ((num >= 2.1474836E+09f) ? int.MaxValue : Mathf.FloorToInt(num)));
		CustomLive2dRender[] array = IEDCKKJPOEK;
		foreach (CustomLive2dRender customLive2dRender in array)
		{
			if (!(customLive2dRender == null))
			{
				if (enabled && JPFCPGLBOKF != null && JPFCPGLBOKF.BAJFDJFMNKF(customLive2dRender.name, pMPFKPHJBBP, out var DCNCKLOKFJM))
				{
					bool kFILEJLMNAD = JPFCPGLBOKF.MotionAffectVisibleIndex != null && JPFCPGLBOKF.CBIDKLMBOEL(customLive2dRender.name);
					customLive2dRender.OMEPNNEFDNO(DCNCKLOKFJM, kFILEJLMNAD);
				}
				else
				{
					customLive2dRender.CHJNLPALMIA();
				}
			}
		}
	}
}
