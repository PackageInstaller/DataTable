using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MAJJPHNKMKL : Singleton<MAJJPHNKMKL>
{
	public class KPADONCLCPE
	{
		[CompilerGenerated]
		private sealed class ALGAKGAAANH
		{
			public KPADONCLCPE _003C_003E4__this;

			public Action callback;

			public Action<object> _003C_003E9__1;

			public ALGAKGAAANH()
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

			internal void EGDCLADKECJ(object o2)
			{
				_003C_003E4__this.OFCHJEBIIKP();
				_003C_003E4__this.ACBMGGBHFJB = null;
				callback?.Invoke();
			}

			internal void JDBBCAAFJLG(object o1)
			{
				_003C_003E4__this.DHDDIAKBKOB(MCHCBNJDIDL: false);
				_003C_003E4__this.DEPDHNIBCJB = null;
				_003C_003E4__this.ACBMGGBHFJB = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object obj) =>
				{
					_003C_003E4__this.OFCHJEBIIKP();
					_003C_003E4__this.ACBMGGBHFJB = null;
					callback?.Invoke();
				});
			}
		}

		[CompilerGenerated]
		private sealed class AIKDEJNPEFB
		{
			public KPADONCLCPE _003C_003E4__this;

			public Action callback;

			public Action<object> _003C_003E9__1;

			internal void ELEPPEGCEIO(object o1)
			{
				_003C_003E4__this.DHDDIAKBKOB(MCHCBNJDIDL: false);
				_003C_003E4__this.DEPDHNIBCJB = null;
				_003C_003E4__this.ACBMGGBHFJB = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object obj) =>
				{
					_003C_003E4__this.OFCHJEBIIKP();
					_003C_003E4__this.ACBMGGBHFJB = null;
					callback?.Invoke();
				});
			}

			internal void BIEGMJNBGFG(object o2)
			{
				_003C_003E4__this.OFCHJEBIIKP();
				_003C_003E4__this.ACBMGGBHFJB = null;
				callback?.Invoke();
			}

			public AIKDEJNPEFB()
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

		private GameObject LLJMDMEOLKJ;

		private GameObject EANLGNOHIBE;

		private Animator EOBHELMIIEL;

		private AJKNCHEJGEA DEPDHNIBCJB;

		private AJKNCHEJGEA ACBMGGBHFJB;

		private Text FHPOJGFKFOI;

		private RectTransform OCJJGAOBAFC;

		private Transform ABNAMNEFCBL;

		private Transform MGGKHFGGLFF;

		private Text LMBKNOJLCKD;

		private Transform CKPPICCOBJA;

		private Transform MJNBAAAOAFE;

		public void LPGHBBNLIFA(GameObject PJIBLJBPEAO)
		{
			LLJMDMEOLKJ = PJIBLJBPEAO;
			LuaBindingNew component = PJIBLJBPEAO.GetComponent<LuaBindingNew>();
			FHPOJGFKFOI = component.GMBACJEEACH<Text>("mTextSkill");
			OCJJGAOBAFC = component.GMBACJEEACH<RectTransform>("mRoot");
			EOBHELMIIEL = component.GMBACJEEACH<Animator>("mAnim");
			ABNAMNEFCBL = component.GMBACJEEACH<Transform>("mTransSupport");
			MGGKHFGGLFF = component.GMBACJEEACH<Transform>("mTransSubNum");
			LMBKNOJLCKD = component.GMBACJEEACH<Text>("mTextSunNum");
			CKPPICCOBJA = component.GMBACJEEACH<Transform>("mTransLineG");
			MJNBAAAOAFE = component.GMBACJEEACH<Transform>("mImgLine");
		}

		public KPADONCLCPE()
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

		public void CIBFCNOAAFI(uint KKGHFGOJGPJ, uint CMIJCFHPPEM, Action JJKNCOLEFOO)
		{
			AIKDEJNPEFB CS_0024_003C_003E8__locals8 = new AIKDEJNPEFB();
			CS_0024_003C_003E8__locals8._003C_003E4__this = this;
			CS_0024_003C_003E8__locals8.callback = JJKNCOLEFOO;
			if (DEPDHNIBCJB != null && !DEPDHNIBCJB.LLLONELJNAG)
			{
				DEPDHNIBCJB.OFCHJEBIIKP();
			}
			if (ACBMGGBHFJB != null && !ACBMGGBHFJB.LLLONELJNAG)
			{
				ACBMGGBHFJB.OFCHJEBIIKP();
			}
			LLJMDMEOLKJ.transform.SetAsFirstSibling();
			LLJMDMEOLKJ.SetActive(value: true);
			MGGKHFGGLFF.KJKHOEOBEPE(JLDANEKNAAH: true);
			HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(CMIJCFHPPEM);
			if (dataById != null)
			{
				FHPOJGFKFOI.text = HOMJKCMHFCE.OEFJKLGKDEC(80395) + " " + dataById.MOLMKCBPIAH.EFBNCCHMFCE;
			}
			LMBKNOJLCKD.text = KKGHFGOJGPJ.ToString();
			DEPDHNIBCJB = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2f, (object o1) =>
			{
				CS_0024_003C_003E8__locals8._003C_003E4__this.DHDDIAKBKOB(MCHCBNJDIDL: false);
				CS_0024_003C_003E8__locals8._003C_003E4__this.DEPDHNIBCJB = null;
				CS_0024_003C_003E8__locals8._003C_003E4__this.ACBMGGBHFJB = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object obj) =>
				{
					CS_0024_003C_003E8__locals8._003C_003E4__this.OFCHJEBIIKP();
					CS_0024_003C_003E8__locals8._003C_003E4__this.ACBMGGBHFJB = null;
					CS_0024_003C_003E8__locals8.callback?.Invoke();
				});
			});
		}

		public void FPNPPHIPMGF(bool IMBDBDFDNLH)
		{
			if (LLJMDMEOLKJ.activeSelf != IMBDBDFDNLH)
			{
				LLJMDMEOLKJ.SetActive(IMBDBDFDNLH);
			}
		}

		public void DHDDIAKBKOB(bool MCHCBNJDIDL = true)
		{
			if (MCHCBNJDIDL)
			{
				EOBHELMIIEL.SetTrigger("FadeIn");
			}
			else
			{
				EOBHELMIIEL.SetTrigger("FadeOut");
			}
		}

		public void OFCHJEBIIKP()
		{
			if (LLJMDMEOLKJ != null)
			{
				LLJMDMEOLKJ.SetActive(value: false);
			}
		}

		public void FJCKNDEFDKB(GEDOJPFMCMG IOJPEFJHEJM, uint CMIJCFHPPEM, Action JJKNCOLEFOO)
		{
			ALGAKGAAANH CS_0024_003C_003E8__locals8 = new ALGAKGAAANH();
			CS_0024_003C_003E8__locals8._003C_003E4__this = this;
			CS_0024_003C_003E8__locals8.callback = JJKNCOLEFOO;
			if (DEPDHNIBCJB != null && !DEPDHNIBCJB.LLLONELJNAG)
			{
				DEPDHNIBCJB.OFCHJEBIIKP();
			}
			if (ACBMGGBHFJB != null && !ACBMGGBHFJB.LLLONELJNAG)
			{
				ACBMGGBHFJB.OFCHJEBIIKP();
			}
			HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(CMIJCFHPPEM);
			if (IOJPEFJHEJM is HDNNIADDKFP)
			{
				ABNAMNEFCBL.KJKHOEOBEPE(JLDANEKNAAH: true);
				CKPPICCOBJA.KJKHOEOBEPE(dataById.MIPELPHMBBM);
				MJNBAAAOAFE.KJKHOEOBEPE(!dataById.MIPELPHMBBM);
				FHPOJGFKFOI.text = HOMJKCMHFCE.OEFJKLGKDEC(80395) + " " + dataById.MOLMKCBPIAH.EFBNCCHMFCE;
			}
			else if (dataById.CJKKIJMKKHP == 30)
			{
				if (string.Empty == JPKBLHJDOAI.MEKONCAOKFG(dataById.MOLMKCBPIAH))
				{
					EJNIMGOPKGL dataById2 = LKPKEOCIFAI.DGINJBPBGEM.GetDataById(IOJPEFJHEJM.GOOJKACKHMK.HOHEFNPLCLH);
					if (dataById2 != null)
					{
						FHPOJGFKFOI.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80397), dataById2.MOLMKCBPIAH.EFBNCCHMFCE);
					}
					else
					{
						FHPOJGFKFOI.text = HOMJKCMHFCE.OEFJKLGKDEC(80395) + " " + dataById.MOLMKCBPIAH.EFBNCCHMFCE;
					}
				}
				else
				{
					FHPOJGFKFOI.text = HOMJKCMHFCE.OEFJKLGKDEC(80395) + " " + dataById.MOLMKCBPIAH.EFBNCCHMFCE;
				}
			}
			else
			{
				MGLKIEKFGIE dataById3 = LKPKEOCIFAI.LCONOMEHDLD.GetDataById(CMIJCFHPPEM, ignoreEmpty: true);
				uint num = ((dataById3 != null && dataById3.MEHKCJEJPLI?.Length > 0) ? dataById3.MEHKCJEJPLI[0] : 0u);
				if (num == 0)
				{
					num = LKPKEOCIFAI.NLAODJBMLNK.GetDataById(CMIJCFHPPEM, ignoreEmpty: true)?.JFIFEFPEBFB ?? 0;
				}
				if (num == 0 || !Singleton<IPOOJMGOLIE>.Instance.KDCDMMDJDBH(num))
				{
					FHPOJGFKFOI.text = HOMJKCMHFCE.OEFJKLGKDEC(80395) + " " + dataById.MOLMKCBPIAH.EFBNCCHMFCE;
				}
				else
				{
					uint num2 = 0u;
					NDODIDCKCDK dataById4 = LKPKEOCIFAI.CLCFGMBMCLP.GetDataById(num, ignoreEmpty: true);
					if (dataById4 != null && dataById4.BCLPJLOHLBP == CMIJCFHPPEM)
					{
						num2 = 1u;
					}
					NCPGKEIOPNM dataById5 = LKPKEOCIFAI.HCBLIEJJDLD.GetDataById(num, ignoreEmpty: true);
					if (dataById5 != null)
					{
						foreach (uint item in dataById5.BJHIGAPDGBP)
						{
							FDNCKJIPEBA dataById6 = LKPKEOCIFAI.OPEOJLNNACI.GetDataById(item);
							if (HOMJKCMHFCE.LCKCNCHCODK(item, HOMJKCMHFCE.AMIMOHLAOML.SpTalentKey) && dataById6.BCLPJLOHLBP == CMIJCFHPPEM)
							{
								num2 = dataById6.JJDBINEHHEK + 1;
							}
						}
					}
					FHPOJGFKFOI.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(592067), dataById.MOLMKCBPIAH.EFBNCCHMFCE, num2.ToString());
				}
			}
			LLJMDMEOLKJ.transform.SetAsFirstSibling();
			LLJMDMEOLKJ.SetActive(value: true);
			DEPDHNIBCJB = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2f, (object o1) =>
			{
				CS_0024_003C_003E8__locals8._003C_003E4__this.DHDDIAKBKOB(MCHCBNJDIDL: false);
				CS_0024_003C_003E8__locals8._003C_003E4__this.DEPDHNIBCJB = null;
				CS_0024_003C_003E8__locals8._003C_003E4__this.ACBMGGBHFJB = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object obj) =>
				{
					CS_0024_003C_003E8__locals8._003C_003E4__this.OFCHJEBIIKP();
					CS_0024_003C_003E8__locals8._003C_003E4__this.ACBMGGBHFJB = null;
					CS_0024_003C_003E8__locals8.callback?.Invoke();
				});
			});
		}

		public void GCOIBHGFMOC()
		{
			if (DEPDHNIBCJB != null)
			{
				DEPDHNIBCJB.OFCHJEBIIKP();
			}
			if (ACBMGGBHFJB != null)
			{
				ACBMGGBHFJB.OFCHJEBIIKP();
			}
			UnityEngine.Object.Destroy(LLJMDMEOLKJ);
		}

		public void EANFJGHKCNK()
		{
			ABNAMNEFCBL.KJKHOEOBEPE(JLDANEKNAAH: false);
			MGGKHFGGLFF.KJKHOEOBEPE(JLDANEKNAAH: false);
			CKPPICCOBJA.KJKHOEOBEPE(JLDANEKNAAH: false);
			MJNBAAAOAFE.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	[CompilerGenerated]
	private sealed class DNIIEHKHELO
	{
		public MAJJPHNKMKL _003C_003E4__this;

		public KPADONCLCPE tips;

		public uint skillId;

		internal void KIEJFLJKAHE()
		{
			_003C_003E4__this.CPKAGCNHBOH(tips);
			_003C_003E4__this.PPCBKLOFHKF.Remove(skillId);
		}

		public DNIIEHKHELO()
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
	private sealed class KDFHBCBPEIA
	{
		public MAJJPHNKMKL _003C_003E4__this;

		public KPADONCLCPE tips;

		public uint skillId;

		internal void ELEPPEGCEIO()
		{
			_003C_003E4__this.CPKAGCNHBOH(tips);
			_003C_003E4__this.OFEPDDMJFJA.Remove(skillId);
		}

		public KDFHBCBPEIA()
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

	private ScrollListChild BBIPLPPPFFN;

	private readonly Stack<KPADONCLCPE> HELOPHLKIKK = new Stack<KPADONCLCPE>();

	private Dictionary<uint, KPADONCLCPE> PPCBKLOFHKF = new Dictionary<uint, KPADONCLCPE>();

	private Dictionary<uint, KPADONCLCPE> OFEPDDMJFJA = new Dictionary<uint, KPADONCLCPE>();

	private const int DLNMMODBIIJ = 2;

	public void GCOIBHGFMOC()
	{
		foreach (KPADONCLCPE item in HELOPHLKIKK)
		{
			item.GCOIBHGFMOC();
		}
		foreach (KeyValuePair<uint, KPADONCLCPE> item2 in PPCBKLOFHKF)
		{
			item2.Value.GCOIBHGFMOC();
		}
		foreach (KeyValuePair<uint, KPADONCLCPE> item3 in OFEPDDMJFJA)
		{
			item3.Value.GCOIBHGFMOC();
		}
		BBIPLPPPFFN = null;
		HELOPHLKIKK.Clear();
	}

	public void PBIPEBEFKFP(GEDOJPFMCMG IOJPEFJHEJM, uint CMIJCFHPPEM)
	{
		DNIIEHKHELO CS_0024_003C_003E8__locals13 = new DNIIEHKHELO();
		CS_0024_003C_003E8__locals13._003C_003E4__this = this;
		CS_0024_003C_003E8__locals13.skillId = CMIJCFHPPEM;
		if (CS_0024_003C_003E8__locals13.skillId != 0 && !PPCBKLOFHKF.ContainsKey(CS_0024_003C_003E8__locals13.skillId))
		{
			CS_0024_003C_003E8__locals13.tips = AGAIJJMJPGI();
			CS_0024_003C_003E8__locals13.tips.FJCKNDEFDKB(IOJPEFJHEJM, CS_0024_003C_003E8__locals13.skillId, () =>
			{
				CS_0024_003C_003E8__locals13._003C_003E4__this.CPKAGCNHBOH(CS_0024_003C_003E8__locals13.tips);
				CS_0024_003C_003E8__locals13._003C_003E4__this.PPCBKLOFHKF.Remove(CS_0024_003C_003E8__locals13.skillId);
			});
			PPCBKLOFHKF.Add(CS_0024_003C_003E8__locals13.skillId, CS_0024_003C_003E8__locals13.tips);
		}
	}

	public void LPGHBBNLIFA(ScrollListChild OIAPNLFMIFI)
	{
		BBIPLPPPFFN = OIAPNLFMIFI;
		KPADONCLCPE bPNAMLNEDMJ = AGAIJJMJPGI();
		KPADONCLCPE bPNAMLNEDMJ2 = AGAIJJMJPGI();
		CPKAGCNHBOH(bPNAMLNEDMJ);
		CPKAGCNHBOH(bPNAMLNEDMJ2);
	}

	public void CPKAGCNHBOH(KPADONCLCPE BPNAMLNEDMJ)
	{
		Stack<KPADONCLCPE> hELOPHLKIKK = HELOPHLKIKK;
		BPNAMLNEDMJ.FPNPPHIPMGF(IMBDBDFDNLH: false);
		BPNAMLNEDMJ.EANFJGHKCNK();
		hELOPHLKIKK.Push(BPNAMLNEDMJ);
	}

	public void CIBFCNOAAFI(uint KKGHFGOJGPJ, uint CMIJCFHPPEM)
	{
		KDFHBCBPEIA CS_0024_003C_003E8__locals12 = new KDFHBCBPEIA();
		CS_0024_003C_003E8__locals12._003C_003E4__this = this;
		CS_0024_003C_003E8__locals12.skillId = CMIJCFHPPEM;
		if (KKGHFGOJGPJ != 0 && !(BBIPLPPPFFN == null) && !OFEPDDMJFJA.ContainsKey(CS_0024_003C_003E8__locals12.skillId))
		{
			CS_0024_003C_003E8__locals12.tips = AGAIJJMJPGI();
			CS_0024_003C_003E8__locals12.tips.CIBFCNOAAFI(KKGHFGOJGPJ, CS_0024_003C_003E8__locals12.skillId, () =>
			{
				CS_0024_003C_003E8__locals12._003C_003E4__this.CPKAGCNHBOH(CS_0024_003C_003E8__locals12.tips);
				CS_0024_003C_003E8__locals12._003C_003E4__this.OFEPDDMJFJA.Remove(CS_0024_003C_003E8__locals12.skillId);
			});
			OFEPDDMJFJA.Add(CS_0024_003C_003E8__locals12.skillId, CS_0024_003C_003E8__locals12.tips);
		}
	}

	public KPADONCLCPE AGAIJJMJPGI()
	{
		KPADONCLCPE kPADONCLCPE = null;
		Stack<KPADONCLCPE> hELOPHLKIKK = HELOPHLKIKK;
		if (HELOPHLKIKK.Count > 0)
		{
			kPADONCLCPE = hELOPHLKIKK.Pop();
			if (kPADONCLCPE == null)
			{
				GameObject pJIBLJBPEAO = UnityEngine.Object.Instantiate(BBIPLPPPFFN.childItem.gameObject, BBIPLPPPFFN.transform);
				KPADONCLCPE kPADONCLCPE2 = new KPADONCLCPE();
				kPADONCLCPE2.LPGHBBNLIFA(pJIBLJBPEAO);
				return kPADONCLCPE2;
			}
			return kPADONCLCPE;
		}
		GameObject pJIBLJBPEAO2 = UnityEngine.Object.Instantiate(BBIPLPPPFFN.childItem.gameObject, BBIPLPPPFFN.transform);
		KPADONCLCPE kPADONCLCPE3 = new KPADONCLCPE();
		kPADONCLCPE3.LPGHBBNLIFA(pJIBLJBPEAO2);
		return kPADONCLCPE3;
	}

	public void FHOIAKINDFB(uint FNMOIFNDPAO)
	{
	}
}
