using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using Google.Protobuf.Collections;
using Lobby.World;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OHJJMFDGDOF
{
	private class NLILGPAJLCH
	{
		public float NCBOCBMEAOA;

		public float HHGIIFIKHMI;

		public NLILGPAJLCH()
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
	private sealed class KIBCPMPNICH
	{
		public OHJJMFDGDOF _003C_003E4__this;

		public uint gunId;

		public RepeatedField<string> actionClips;

		public int index;

		public bool isLoop;

		internal void BONPJELJFMO()
		{
			_003C_003E4__this.MHMDDFDJJLE(gunId, actionClips, index, isLoop, JJEBFLMBMFK: false);
		}

		public KIBCPMPNICH()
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
	private sealed class NLCODEDOKNG
	{
		public OHJJMFDGDOF _003C_003E4__this;

		public uint gunId;

		public RepeatedField<string> actionClips;

		public int index;

		public bool isLoop;

		internal void OAEAIOCKPDJ()
		{
			_003C_003E4__this.BFDCBBAOOCJ(gunId, actionClips, index, isLoop);
		}

		public NLCODEDOKNG()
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

	private int GBFDGLCHEBG;

	private POKAMNDNFBE IHCBAFBFMCA;

	private List<ADCEECEKCGL> ACIOILLPFND;

	private ADCEECEKCGL HEOHGKFFCKC;

	private KFCIONIMDBI ODJCNLBFNJB;

	private KFCIONIMDBI ANDMJLDPPPP;

	private List<int> PAGEHGJNGFJ;

	private float KPCOJAKOOFC;

	private float KPKDPKDEOGE;

	private bool KLNGLHOHDHK;

	private AutoScrollFade LJFBDGIIKBG;

	private Dictionary<uint, NLILGPAJLCH> HOHICIDBJCI = new Dictionary<uint, NLILGPAJLCH>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton NDHJMEADGPD;

	private GFButton NMLPJKFKOEG;

	private Text DCLHIBHKHKB;

	private ScrollListChild NLKLHGOOPHG;

	private RectTransform AEJKHIPKDNJ;

	private RectTransform NHKAGNOFANF;

	public void MHEEICBDOEE()
	{
	}

	public void IPPHGLHMOEI()
	{
		IPPHGLHMOEI(GBFDGLCHEBG, PAGEHGJNGFJ);
	}

	private void ILMMGEBFOMP(GameObject PJIBLJBPEAO)
	{
		GBFDGLCHEBG++;
		if (GBFDGLCHEBG > PAGEHGJNGFJ.Count - 1)
		{
			GBFDGLCHEBG = 0;
		}
		IPPHGLHMOEI(GBFDGLCHEBG, PAGEHGJNGFJ);
	}

	public void IPPHGLHMOEI(int JFDBEBMJNEE, List<int> AKOAGDPEGBP)
	{
		KLNGLHOHDHK = false;
		NHKAGNOFANF.KJKHOEOBEPE(AEHEKFDGHAJ.MELPHINOKPP);
		AEJKHIPKDNJ.KJKHOEOBEPE(!AEHEKFDGHAJ.MELPHINOKPP);
		PAGEHGJNGFJ = AKOAGDPEGBP;
		GBFDGLCHEBG = JFDBEBMJNEE;
		ACIOILLPFND = IHCBAFBFMCA.EGDAMKAAOEA();
		HEOHGKFFCKC = ACIOILLPFND.get_Item(AKOAGDPEGBP.get_Item(JFDBEBMJNEE));
		if (HEOHGKFFCKC.BGMNOFJDNNH)
		{
			DCLHIBHKHKB.text = Singleton<AccountNetCmdHandler>.Instance.GetName();
		}
		else
		{
			PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(HEOHGKFFCKC.OMPKIALFHKL);
			DCLHIBHKHKB.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
		}
		if (!AEHEKFDGHAJ.MELPHINOKPP)
		{
			if (ODJCNLBFNJB == null)
			{
				ODJCNLBFNJB = new KFCIONIMDBI(NLKLHGOOPHG.GHHMGPGKEBD());
			}
			if (ANDMJLDPPPP == null)
			{
				ANDMJLDPPPP = new KFCIONIMDBI(NLKLHGOOPHG.GHHMGPGKEBD());
			}
			ODJCNLBFNJB.LINABOPJFBO(HEOHGKFFCKC, this);
			ANDMJLDPPPP.AFANNJFNGHI(HEOHGKFFCKC, this);
			EKDBCKPLMCG();
		}
	}

	public void JHMPJCBCGLM(bool FMDHHEJLPML)
	{
		KLNGLHOHDHK = FMDHHEJLPML;
	}

	private void MHMDDFDJJLE(uint GLMHFKJLMDP, RepeatedField<string> BOJBGPANJEG, int JFDBEBMJNEE, bool ABIFNFEAIOP, bool JJEBFLMBMFK = true)
	{
		KIBCPMPNICH CS_0024_003C_003E8__locals18 = new KIBCPMPNICH();
		CS_0024_003C_003E8__locals18._003C_003E4__this = this;
		CS_0024_003C_003E8__locals18.gunId = GLMHFKJLMDP;
		CS_0024_003C_003E8__locals18.actionClips = BOJBGPANJEG;
		CS_0024_003C_003E8__locals18.index = JFDBEBMJNEE;
		CS_0024_003C_003E8__locals18.isLoop = ABIFNFEAIOP;
		if (CS_0024_003C_003E8__locals18.index >= CS_0024_003C_003E8__locals18.actionClips.Count)
		{
			if (!CS_0024_003C_003E8__locals18.isLoop)
			{
				return;
			}
			if (HOHICIDBJCI.TryGetValue(CS_0024_003C_003E8__locals18.gunId, out var value))
			{
				value.NCBOCBMEAOA = 0f;
			}
			CS_0024_003C_003E8__locals18.index = 0;
		}
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InteractMgr.MAHIJFAKIAC().FBOHKCINHCB(CS_0024_003C_003E8__locals18.actionClips[CS_0024_003C_003E8__locals18.index], () =>
		{
			CS_0024_003C_003E8__locals18._003C_003E4__this.MHMDDFDJJLE(CS_0024_003C_003E8__locals18.gunId, CS_0024_003C_003E8__locals18.actionClips, CS_0024_003C_003E8__locals18.index, CS_0024_003C_003E8__locals18.isLoop, JJEBFLMBMFK: false);
		}, JJEBFLMBMFK);
		CS_0024_003C_003E8__locals18.index++;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		NDHJMEADGPD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Left");
		NMLPJKFKOEG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Right");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		NLKLHGOOPHG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mContent");
		AEJKHIPKDNJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Action");
		NHKAGNOFANF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Stop");
	}

	public void FOIKBMLJIDI(ADCEECEKCGL DDIGONODMKN, uint IHCHOJFOAAJ)
	{
		ODJCNLBFNJB.HIDPBHANHMM();
		GNJFKGCMHJF dataById = LKPKEOCIFAI.BBNOOFOJBBG.GetDataById(IHCHOJFOAAJ);
		DDIGONODMKN.DLAFENEMMBH = (DJFCOPFGBLA)dataById.CHBBOLGJAGF;
		DDIGONODMKN.BHHGAOODPKH = PNNGEHPGCCC.None;
		IHCBAFBFMCA.LINABOPJFBO(DDIGONODMKN.OMPKIALFHKL, PNNGEHPGCCC.None);
		IHCBAFBFMCA.AFANNJFNGHI(DDIGONODMKN.OMPKIALFHKL, DDIGONODMKN.DLAFENEMMBH);
		KLNGLHOHDHK = false;
		if (DDIGONODMKN.BGMNOFJDNNH)
		{
			AEHEKFDGHAJ.KIMHHNEBDGA = true;
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InteractMgr.MAHIJFAKIAC().FBOHKCINHCB(dataById.DKFBIEBJFDN, null, JJEBFLMBMFK: true);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InteractMgr.MAHIJFAKIAC().IMOBCLPONBH();
			return;
		}
		GPDCPOHFKPD gPDCPOHFKPD = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.DEEDIMPHIBA(DDIGONODMKN.OMPKIALFHKL);
		if (gPDCPOHFKPD != null && gPDCPOHFKPD.LLJMDMEOLKJ != null)
		{
			gPDCPOHFKPD.MLKGNDMPJPF();
			gPDCPOHFKPD.OIKPHGEEEAP(dataById.DKFBIEBJFDN);
			gPDCPOHFKPD.IMOBCLPONBH();
		}
		if (gPDCPOHFKPD.CJGMPBIJDOL == BMBAMAFMGMP.Lobby)
		{
			return;
		}
		PCODPEIDJAH dataById2 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(gPDCPOHFKPD.GHOANJEJADK);
		CLHFHGJABNF dataById3 = LKPKEOCIFAI.DBHBPOIKAPB.GetDataById(dataById2.HFEHAIICHFN);
		List<Transform> list = LLAIMHIBMGD.ONLCDHGBEAI(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EventManager.EJMHAJEAJJK.transform, $"AVG3DTL_{dataById3.KDOFGHLOOCC}");
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				LLAIMHIBMGD.GOKKALAPJJJ(list.get_Item(i), NMBFAHLNFFF: false);
			}
		}
	}

	private void BFDCBBAOOCJ(uint GLMHFKJLMDP, RepeatedField<string> BOJBGPANJEG, int JFDBEBMJNEE, bool ABIFNFEAIOP)
	{
		NLCODEDOKNG CS_0024_003C_003E8__locals19 = new NLCODEDOKNG();
		CS_0024_003C_003E8__locals19._003C_003E4__this = this;
		CS_0024_003C_003E8__locals19.gunId = GLMHFKJLMDP;
		CS_0024_003C_003E8__locals19.actionClips = BOJBGPANJEG;
		CS_0024_003C_003E8__locals19.index = JFDBEBMJNEE;
		CS_0024_003C_003E8__locals19.isLoop = ABIFNFEAIOP;
		GPDCPOHFKPD gPDCPOHFKPD = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.DEEDIMPHIBA(CS_0024_003C_003E8__locals19.gunId);
		if (gPDCPOHFKPD == null || !(gPDCPOHFKPD.LLJMDMEOLKJ != null))
		{
			return;
		}
		if (CS_0024_003C_003E8__locals19.index >= CS_0024_003C_003E8__locals19.actionClips.Count)
		{
			if (!CS_0024_003C_003E8__locals19.isLoop)
			{
				return;
			}
			if (HOHICIDBJCI.TryGetValue(CS_0024_003C_003E8__locals19.gunId, out var value))
			{
				value.NCBOCBMEAOA = 0f;
			}
			CS_0024_003C_003E8__locals19.index = 0;
		}
		gPDCPOHFKPD.LHPBNJMNOCH(CS_0024_003C_003E8__locals19.actionClips[CS_0024_003C_003E8__locals19.index], () =>
		{
			CS_0024_003C_003E8__locals19._003C_003E4__this.BFDCBBAOOCJ(CS_0024_003C_003E8__locals19.gunId, CS_0024_003C_003E8__locals19.actionClips, CS_0024_003C_003E8__locals19.index, CS_0024_003C_003E8__locals19.isLoop);
		});
		CS_0024_003C_003E8__locals19.index++;
	}

	private void EPOPCFGMODG(GameObject PJIBLJBPEAO)
	{
		GBFDGLCHEBG--;
		if (GBFDGLCHEBG < 0)
		{
			GBFDGLCHEBG = PAGEHGJNGFJ.Count - 1;
		}
		IPPHGLHMOEI(GBFDGLCHEBG, PAGEHGJNGFJ);
	}

	public void IGPDJFNAHMH(ADCEECEKCGL DDIGONODMKN, uint IHCHOJFOAAJ)
	{
		ANDMJLDPPPP.FJPIMMCKLKN();
		CAMFFFOKGEH dataById = LKPKEOCIFAI.MMEGANCKLLC.GetDataById(IHCHOJFOAAJ);
		DDIGONODMKN.BHHGAOODPKH = (PNNGEHPGCCC)dataById.KGJAJFPHMLP;
		DDIGONODMKN.DLAFENEMMBH = DJFCOPFGBLA.None;
		IHCBAFBFMCA.LINABOPJFBO(DDIGONODMKN.OMPKIALFHKL, DDIGONODMKN.BHHGAOODPKH);
		IHCBAFBFMCA.AFANNJFNGHI(DDIGONODMKN.OMPKIALFHKL, DJFCOPFGBLA.None);
		KPCOJAKOOFC = 0f;
		KPKDPKDEOGE = 0f;
		KLNGLHOHDHK = true;
		if (DDIGONODMKN.BGMNOFJDNNH)
		{
			AEHEKFDGHAJ.KIMHHNEBDGA = true;
			string arg = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.BGACJJINPEP();
			for (int i = 0; i < dataById.DKFBIEBJFDN.Count; i++)
			{
				string mCIGEDGMPKK = string.Format(dataById.DKFBIEBJFDN[i], arg);
				AnimationClip animationClip = Singleton<JIHMNDGPNMF>.Instance.PKJKKNAGKFN(mCIGEDGMPKK, ENGECHCLIPL: true);
				KPCOJAKOOFC += animationClip.length;
			}
			MHMDDFDJJLE(DDIGONODMKN.OMPKIALFHKL, dataById.DKFBIEBJFDN, 0, dataById.FIKGBNBAOAI == 0);
		}
		else
		{
			GPDCPOHFKPD gPDCPOHFKPD = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.DEEDIMPHIBA(DDIGONODMKN.OMPKIALFHKL);
			if (gPDCPOHFKPD != null && gPDCPOHFKPD.LLJMDMEOLKJ != null)
			{
				OOEDOMCFFAM dataById2 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(gPDCPOHFKPD.LCGJGHODNLB);
				for (int j = 0; j < dataById.DKFBIEBJFDN.Count; j++)
				{
					AnimationClip animationClip2 = Singleton<JIHMNDGPNMF>.Instance.DMGDHINPKAL(dataById2.HACANAMJBIG, dataById.DKFBIEBJFDN[j]);
					if (animationClip2 != null)
					{
						KPCOJAKOOFC += animationClip2.length;
					}
				}
				BFDCBBAOOCJ(DDIGONODMKN.OMPKIALFHKL, dataById.DKFBIEBJFDN, 0, dataById.FIKGBNBAOAI == 0);
				if (gPDCPOHFKPD.CJGMPBIJDOL != BMBAMAFMGMP.Lobby)
				{
					PCODPEIDJAH dataById3 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(gPDCPOHFKPD.GHOANJEJADK);
					CLHFHGJABNF dataById4 = LKPKEOCIFAI.DBHBPOIKAPB.GetDataById(dataById3.HFEHAIICHFN);
					List<Transform> list = LLAIMHIBMGD.ONLCDHGBEAI(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EventManager.EJMHAJEAJJK.transform, $"AVG3DTL_{dataById4.KDOFGHLOOCC}");
					if (list != null)
					{
						for (int k = 0; k < list.Count; k++)
						{
							LLAIMHIBMGD.GOKKALAPJJJ(list.get_Item(k), NMBFAHLNFFF: false);
						}
					}
				}
			}
		}
		if (!HOHICIDBJCI.TryGetValue(DDIGONODMKN.OMPKIALFHKL, out var value))
		{
			value = new NLILGPAJLCH();
		}
		value.NCBOCBMEAOA = KPKDPKDEOGE;
		value.HHGIIFIKHMI = KPCOJAKOOFC;
		HOHICIDBJCI.set_Item(DDIGONODMKN.OMPKIALFHKL, value);
	}

	private void EKDBCKPLMCG()
	{
		if (PAGEHGJNGFJ.Count <= 1)
		{
			NDHJMEADGPD.KJKHOEOBEPE(JLDANEKNAAH: false);
			NMLPJKFKOEG.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else
		{
			NDHJMEADGPD.KJKHOEOBEPE(JLDANEKNAAH: true);
			NMLPJKFKOEG.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	public void EGEBJJFPHPE()
	{
		if (AEHEKFDGHAJ.MELPHINOKPP || !KLNGLHOHDHK)
		{
			return;
		}
		foreach (KeyValuePair<uint, NLILGPAJLCH> item in HOHICIDBJCI)
		{
			item.Value.NCBOCBMEAOA += Time.deltaTime;
		}
		if (HOHICIDBJCI.TryGetValue(HEOHGKFFCKC.OMPKIALFHKL, out var value))
		{
			ODJCNLBFNJB.AEOAECHIEPL(value.NCBOCBMEAOA / value.HHGIIFIKHMI);
		}
		else
		{
			ODJCNLBFNJB.AEOAECHIEPL(0f);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public OHJJMFDGDOF(Transform IIHMKDNGOAA, POKAMNDNFBE EHPGHECMLNM)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		IHCBAFBFMCA = EHPGHECMLNM;
		MHCKECCEIAH.DCCGIKDBLPO(NDHJMEADGPD).onClick = EPOPCFGMODG;
		MHCKECCEIAH.DCCGIKDBLPO(NMLPJKFKOEG).onClick = ILMMGEBFOMP;
	}
}
