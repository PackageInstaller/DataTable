using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;

public class HNPFEEOGIDC
{
	[CompilerGenerated]
	private sealed class NMIAGIOHLJC
	{
		public HNPFEEOGIDC _003C_003E4__this;

		public Action action;

		public NMIAGIOHLJC()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void KFPKNFPOEBJ(string s, UnityEngine.Object o, object arg3)
		{
			_003C_003E4__this.JEHODCMDFDK = (GameObject)o;
			_003C_003E4__this.JEHODCMDFDK.transform.SetParent(Singleton<KPAPOJAFCEN>.Instance.KFONEAKIICM.transform, worldPositionStays: false);
			_003C_003E4__this.IDKAGPOKAKM = _003C_003E4__this.JEHODCMDFDK.transform.Find("Root").GetComponent<Animator>();
			_003C_003E4__this.GIGAKMODCPL = _003C_003E4__this.JEHODCMDFDK.transform.Find("Root/GrpBoneTop").GetComponent<Animator>();
			_003C_003E4__this.PBOBBJPLJGF = _003C_003E4__this.JEHODCMDFDK.transform.Find("Root/ImgBottom").GetComponent<Animator>();
			_003C_003E4__this.AHHPJJCGIDN = _003C_003E4__this.JEHODCMDFDK.transform.Find("Root/GrpBonds").GetComponentsInChildren<Animator>();
			_003C_003E4__this.OMELHJFIGAE();
			_003C_003E4__this.ENGADFKMDHK();
			action?.Invoke();
			Singleton<KPAPOJAFCEN>.Instance.PDLFODLBCBC?.Invoke();
			Singleton<KPAPOJAFCEN>.Instance.PDLFODLBCBC = null;
			_003C_003E4__this.DKBOOGPPDCO = false;
		}
	}

	[CompilerGenerated]
	private sealed class PLOJFPJHHCF
	{
		public int state;

		public int index;

		public HNPFEEOGIDC _003C_003E4__this;

		internal void DHEJKAIDCIJ()
		{
			int value = 0;
			switch (state)
			{
			case 0:
			case 1:
				value = 0;
				break;
			case 2:
				value = 1;
				break;
			case 3:
				value = 2;
				break;
			}
			if (index == 0)
			{
				_003C_003E4__this.GIGAKMODCPL.SetInteger("Switch", state);
			}
			if (state == 2)
			{
				_003C_003E4__this.AHHPJJCGIDN[index].SetTrigger("Fx_01");
			}
			if (index == _003C_003E4__this.AHHPJJCGIDN.Length - 1)
			{
				if (state == 2 || state == 3)
				{
					_003C_003E4__this.IDKAGPOKAKM.ResetTrigger("FadeOut");
					_003C_003E4__this.IDKAGPOKAKM.ResetTrigger("FadeIn");
					_003C_003E4__this.IDKAGPOKAKM.SetTrigger("AllActive");
				}
				else
				{
					_003C_003E4__this.PBOBBJPLJGF.SetInteger("Switch", value);
				}
			}
			else
			{
				_003C_003E4__this.AHHPJJCGIDN[index].SetInteger("Switch", state);
			}
		}

		public PLOJFPJHHCF()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	[CompilerGenerated]
	private sealed class CKDKDDLCFNF
	{
		public HNPFEEOGIDC _003C_003E4__this;

		public bool enabled;

		public CKDKDDLCFNF()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void NMBBKKDMJAB()
		{
			if (!_003C_003E4__this.JEHODCMDFDK.activeSelf.Equals(enabled))
			{
				if (enabled)
				{
					_003C_003E4__this.FJCKNDEFDKB();
				}
				else
				{
					_003C_003E4__this.JEHODCMDFDK.SetActive(value: false);
				}
			}
		}
	}

	[CompilerGenerated]
	private GameObject EKFEAOEFPFG__BackingField;

	private Animator IDKAGPOKAKM;

	private Animator GIGAKMODCPL;

	private Animator PBOBBJPLJGF;

	private Animator[] AHHPJJCGIDN;

	private bool DKBOOGPPDCO;

	private GameObject JEHODCMDFDK
	{
		[CompilerGenerated]
		get
		{
			return EKFEAOEFPFG__BackingField;
		}
		[CompilerGenerated]
		set
		{
			EKFEAOEFPFG__BackingField = value;
		}
	}

	private void FBBPANHOJOE(Action EKKHGACDHMG)
	{
		NMIAGIOHLJC CS_0024_003C_003E8__locals16 = new NMIAGIOHLJC();
		CS_0024_003C_003E8__locals16._003C_003E4__this = this;
		CS_0024_003C_003E8__locals16.action = EKKHGACDHMG;
		if (!DKBOOGPPDCO)
		{
			Singleton<JIHMNDGPNMF>.Instance.DNEJNHECBLN("Character/ChrStageUpBonesItemV3_Mesh.prefab", (string s, UnityEngine.Object o, object arg3) =>
			{
				CS_0024_003C_003E8__locals16._003C_003E4__this.JEHODCMDFDK = (GameObject)o;
				CS_0024_003C_003E8__locals16._003C_003E4__this.JEHODCMDFDK.transform.SetParent(Singleton<KPAPOJAFCEN>.Instance.KFONEAKIICM.transform, worldPositionStays: false);
				CS_0024_003C_003E8__locals16._003C_003E4__this.IDKAGPOKAKM = CS_0024_003C_003E8__locals16._003C_003E4__this.JEHODCMDFDK.transform.Find("Root").GetComponent<Animator>();
				CS_0024_003C_003E8__locals16._003C_003E4__this.GIGAKMODCPL = CS_0024_003C_003E8__locals16._003C_003E4__this.JEHODCMDFDK.transform.Find("Root/GrpBoneTop").GetComponent<Animator>();
				CS_0024_003C_003E8__locals16._003C_003E4__this.PBOBBJPLJGF = CS_0024_003C_003E8__locals16._003C_003E4__this.JEHODCMDFDK.transform.Find("Root/ImgBottom").GetComponent<Animator>();
				CS_0024_003C_003E8__locals16._003C_003E4__this.AHHPJJCGIDN = CS_0024_003C_003E8__locals16._003C_003E4__this.JEHODCMDFDK.transform.Find("Root/GrpBonds").GetComponentsInChildren<Animator>();
				CS_0024_003C_003E8__locals16._003C_003E4__this.OMELHJFIGAE();
				CS_0024_003C_003E8__locals16._003C_003E4__this.ENGADFKMDHK();
				CS_0024_003C_003E8__locals16.action?.Invoke();
				Singleton<KPAPOJAFCEN>.Instance.PDLFODLBCBC?.Invoke();
				Singleton<KPAPOJAFCEN>.Instance.PDLFODLBCBC = null;
				CS_0024_003C_003E8__locals16._003C_003E4__this.DKBOOGPPDCO = false;
			});
			DKBOOGPPDCO = true;
		}
	}

	public void AHKPHBNCEFH(bool NGADOECMJMP, bool MNOHGKPJABH = true)
	{
		for (int i = 0; i < AHHPJJCGIDN.Length; i++)
		{
			JFEDIOLNFJG(i, NGADOECMJMP, MNOHGKPJABH);
		}
	}

	public void JBLCKIEHMFM(int JFDBEBMJNEE, string MAMBHNAGHMB)
	{
		AHHPJJCGIDN[JFDBEBMJNEE].ResetTrigger(MAMBHNAGHMB);
	}

	public void ENGADFKMDHK()
	{
		if (!(null == JEHODCMDFDK))
		{
			JEHODCMDFDK.SetActive(value: false);
			JEHODCMDFDK.transform.SetParent(null);
		}
	}

	public void HIBMAIGCEON()
	{
		FPNPPHIPMGF(DOPNDNCHIAB: false);
		FPNPPHIPMGF(DOPNDNCHIAB: true);
		GIGAKMODCPL.SetInteger("Switch", 0);
		PBOBBJPLJGF.SetInteger("Switch", 0);
		Animator[] aHHPJJCGIDN = AHHPJJCGIDN;
		foreach (Animator obj in aHHPJJCGIDN)
		{
			obj.SetInteger("Switch", 0);
			obj.ResetTrigger("Pressed");
			obj.SetTrigger("Normal");
			obj.GetComponent<Button>().interactable = true;
		}
		AHKPHBNCEFH(NGADOECMJMP: true);
	}

	public void BGEOHDGJPOC()
	{
		DKBOOGPPDCO = false;
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(JEHODCMDFDK);
		JEHODCMDFDK.transform.SetParent(null);
		AHHPJJCGIDN = null;
		JEHODCMDFDK = null;
	}

	public HNPFEEOGIDC()
	{
		FBBPANHOJOE(null);
	}

	private void PDAEMCMFBDK(int JFDBEBMJNEE)
	{
		Transform transform = AHHPJJCGIDN[JFDBEBMJNEE].transform.Find("Text_Num");
		if (!(null == transform))
		{
			TextMesh component = transform.GetComponent<TextMesh>();
			if (null != component)
			{
				component.text = $"AO-0{JFDBEBMJNEE + 1}";
			}
		}
	}

	private void OMELHJFIGAE()
	{
		for (int i = 0; i < AHHPJJCGIDN.Length; i++)
		{
			PDAEMCMFBDK(i);
		}
	}

	public void CLMHOJPALNN(int JFDBEBMJNEE, int DCNCKLOKFJM)
	{
		PLOJFPJHHCF CS_0024_003C_003E8__locals22 = new PLOJFPJHHCF();
		CS_0024_003C_003E8__locals22.state = DCNCKLOKFJM;
		CS_0024_003C_003E8__locals22.index = JFDBEBMJNEE;
		CS_0024_003C_003E8__locals22._003C_003E4__this = this;
		if (FGGGLNNKBCG())
		{
			FBBPANHOJOE(() =>
			{
				int value = 0;
				switch (CS_0024_003C_003E8__locals22.state)
				{
				case 0:
				case 1:
					value = 0;
					break;
				case 2:
					value = 1;
					break;
				case 3:
					value = 2;
					break;
				}
				if (CS_0024_003C_003E8__locals22.index == 0)
				{
					CS_0024_003C_003E8__locals22._003C_003E4__this.GIGAKMODCPL.SetInteger("Switch", CS_0024_003C_003E8__locals22.state);
				}
				if (CS_0024_003C_003E8__locals22.state == 2)
				{
					CS_0024_003C_003E8__locals22._003C_003E4__this.AHHPJJCGIDN[CS_0024_003C_003E8__locals22.index].SetTrigger("Fx_01");
				}
				if (CS_0024_003C_003E8__locals22.index == CS_0024_003C_003E8__locals22._003C_003E4__this.AHHPJJCGIDN.Length - 1)
				{
					if (CS_0024_003C_003E8__locals22.state == 2 || CS_0024_003C_003E8__locals22.state == 3)
					{
						CS_0024_003C_003E8__locals22._003C_003E4__this.IDKAGPOKAKM.ResetTrigger("FadeOut");
						CS_0024_003C_003E8__locals22._003C_003E4__this.IDKAGPOKAKM.ResetTrigger("FadeIn");
						CS_0024_003C_003E8__locals22._003C_003E4__this.IDKAGPOKAKM.SetTrigger("AllActive");
					}
					else
					{
						CS_0024_003C_003E8__locals22._003C_003E4__this.PBOBBJPLJGF.SetInteger("Switch", value);
					}
				}
				else
				{
					CS_0024_003C_003E8__locals22._003C_003E4__this.AHHPJJCGIDN[CS_0024_003C_003E8__locals22.index].SetInteger("Switch", CS_0024_003C_003E8__locals22.state);
				}
			});
		}
		else
		{
			CS_0024_003C_003E8__locals22.DHEJKAIDCIJ();
		}
	}

	public void CIAEDPEJOJI(bool DOPNDNCHIAB)
	{
		IDKAGPOKAKM.ResetTrigger("FadeOut");
		IDKAGPOKAKM.ResetTrigger("FadeIn");
		if (DOPNDNCHIAB)
		{
			IDKAGPOKAKM.SetTrigger("FadeIn");
		}
		else
		{
			IDKAGPOKAKM.SetTrigger("FadeOut");
		}
	}

	public void OIMNOACFGGF(int JFDBEBMJNEE, EventTriggerListener.ADAEIOBCAMB AABIELLOGCK)
	{
		EventTriggerListener.GMBACJEEACH(AHHPJJCGIDN[JFDBEBMJNEE].gameObject).onClick = AABIELLOGCK;
	}

	public void OJENCBDEJKF(Vector3 HIBJHKBGELE)
	{
		JEHODCMDFDK.transform.position = HIBJHKBGELE;
	}

	public void BMKMNLEEIMJ(int LLAAIHEOMDD)
	{
		HIBMAIGCEON();
		FPNPPHIPMGF(DOPNDNCHIAB: true);
		if (LLAAIHEOMDD == LKPKEOCIFAI.HJEOEEHIBHG.MONKPOHPFKJ)
		{
			PBOBBJPLJGF.SetInteger("Switch", 2);
			GIGAKMODCPL.SetInteger("Switch", 3);
			Animator[] aHHPJJCGIDN = AHHPJJCGIDN;
			for (int i = 0; i < aHHPJJCGIDN.Length; i++)
			{
				aHHPJJCGIDN[i].SetInteger("Switch", 3);
			}
			CIAEDPEJOJI(DOPNDNCHIAB: true);
			return;
		}
		for (int j = 0; j < AHHPJJCGIDN.Length; j++)
		{
			if (j < LLAAIHEOMDD)
			{
				AHHPJJCGIDN[j].SetInteger("Switch", 2);
			}
			if (LLAAIHEOMDD > 0)
			{
				GIGAKMODCPL.SetInteger("Switch", 2);
			}
		}
		CIAEDPEJOJI(DOPNDNCHIAB: true);
	}

	public bool FGGGLNNKBCG()
	{
		return null == JEHODCMDFDK;
	}

	public Vector3 NFJPIAIIGFN()
	{
		return JEHODCMDFDK.transform.position;
	}

	public void OAKDOBFCDCH(int JFDBEBMJNEE, string MAMBHNAGHMB)
	{
		AHHPJJCGIDN[JFDBEBMJNEE].SetTrigger(MAMBHNAGHMB);
	}

	public void JFEDIOLNFJG(int JFDBEBMJNEE, bool NGADOECMJMP, bool MNOHGKPJABH = true)
	{
		if (MNOHGKPJABH)
		{
			AHHPJJCGIDN[JFDBEBMJNEE].GetComponent<Button>().interactable = NGADOECMJMP;
		}
		Collider component = AHHPJJCGIDN[JFDBEBMJNEE].GetComponent<Collider>();
		if (null != component)
		{
			component.enabled = NGADOECMJMP;
		}
	}

	public void FJCKNDEFDKB()
	{
		if (!(null == JEHODCMDFDK))
		{
			JEHODCMDFDK.transform.SetParent(Singleton<KPAPOJAFCEN>.Instance.KFONEAKIICM.transform, worldPositionStays: false);
			JEHODCMDFDK.SetActive(value: true);
		}
	}

	public void FPNPPHIPMGF(bool DOPNDNCHIAB)
	{
		CKDKDDLCFNF CS_0024_003C_003E8__locals8 = new CKDKDDLCFNF();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.enabled = DOPNDNCHIAB;
		if (FGGGLNNKBCG())
		{
			FBBPANHOJOE(() =>
			{
				if (!CS_0024_003C_003E8__locals8._003C_003E4__this.JEHODCMDFDK.activeSelf.Equals(CS_0024_003C_003E8__locals8.enabled))
				{
					if (CS_0024_003C_003E8__locals8.enabled)
					{
						CS_0024_003C_003E8__locals8._003C_003E4__this.FJCKNDEFDKB();
					}
					else
					{
						CS_0024_003C_003E8__locals8._003C_003E4__this.JEHODCMDFDK.SetActive(value: false);
					}
				}
			});
		}
		else
		{
			CS_0024_003C_003E8__locals8.NMBBKKDMJAB();
		}
	}
}
