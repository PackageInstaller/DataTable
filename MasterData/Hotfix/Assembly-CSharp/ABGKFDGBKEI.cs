using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using Lobby.World;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ABGKFDGBKEI : NNAPBEDHDPI
{
	[CompilerGenerated]
	private sealed class LMPKBDINCML
	{
		public ABGKFDGBKEI _003C_003E4__this;

		public int version;

		public uint roomId;

		public uint themeId;

		public int themeGroupId;

		public bool isCustomizeEdit;

		internal void LOLLHFMKOPP()
		{
			if (_003C_003E4__this.GKLDKCNGFIK || version != _003C_003E4__this.IPFLHDKGMKE)
			{
				return;
			}
			ANPEJKABBJA aNPEJKABBJA = BNBIEELLEML.MNCMHKPLCMO(Singleton<ELCLECKEIGP>.Instance.MLHEDPBAPIM());
			if (!aNPEJKABBJA.JHBJIBCCILG.TryGetValue(roomId, out var value))
			{
				value = new FOGKDJMNAMG();
				aNPEJKABBJA.JHBJIBCCILG.Add(roomId, value);
			}
			value.GPENOCLDAFF.Clear();
			if (themeId != 0 && _003C_003E4__this.FKMNJGEBECJ.TryGetValue(themeId, out var value2))
			{
				foreach (Tuple<uint, CONDFODNIPL> item in value2)
				{
					if (Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(item.Item1))
					{
						value.GPENOCLDAFF[item.Item1] = item.Item2.CBNANIEIDMO;
					}
				}
			}
			_003C_003E4__this.GKLDKCNGFIK = true;
			_003C_003E4__this.HLHIDGAOMKO.interactable = false;
			FPMEMJGMAJF fPMEMJGMAJF = (int code) =>
			{
				if (version == _003C_003E4__this.IPFLHDKGMKE)
				{
					_003C_003E4__this.GKLDKCNGFIK = false;
					_003C_003E4__this.HLHIDGAOMKO.interactable = true;
					if (code == -1000001)
					{
						_003C_003E4__this.MINONJIAHMF = Singleton<ELCLECKEIGP>.Instance.AOIFEFKKPFO(roomId);
						_003C_003E4__this.JJJPAPLCBGB = themeGroupId;
						_003C_003E4__this.LBBBEADMJKD = (int)themeId;
						foreach (HFDKBKOALCO item2 in _003C_003E4__this.HFJJNDHFPAO)
						{
							item2.BCJNIIDNMEI = _003C_003E4__this.BCBDHOEKGFE(item2.LCHBIFICKIB);
						}
						foreach (List<HFDKBKOALCO> value3 in _003C_003E4__this.NEOILGCFCIO.Values)
						{
							foreach (HFDKBKOALCO item3 in value3)
							{
								item3.BCJNIIDNMEI = _003C_003E4__this.BCBDHOEKGFE(item3.LCHBIFICKIB);
							}
						}
						_003C_003E4__this.BJKJLDGBGOL();
					}
				}
			};
			try
			{
				if (isCustomizeEdit)
				{
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CustomEditMgr.ELHIKJDIPJP(value.GPENOCLDAFF, null, fPMEMJGMAJF);
				}
				else
				{
					Singleton<ELCLECKEIGP>.Instance.KFOACCOJONM(aNPEJKABBJA, fPMEMJGMAJF);
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("[LobbyEdit] Failed to save theme: " + ex);
				fPMEMJGMAJF(-1000002);
			}
		}

		internal void AGDMDLOBCEL(int code)
		{
			if (version != _003C_003E4__this.IPFLHDKGMKE)
			{
				return;
			}
			_003C_003E4__this.GKLDKCNGFIK = false;
			_003C_003E4__this.HLHIDGAOMKO.interactable = true;
			if (code != -1000001)
			{
				return;
			}
			_003C_003E4__this.MINONJIAHMF = Singleton<ELCLECKEIGP>.Instance.AOIFEFKKPFO(roomId);
			_003C_003E4__this.JJJPAPLCBGB = themeGroupId;
			_003C_003E4__this.LBBBEADMJKD = (int)themeId;
			foreach (HFDKBKOALCO item in _003C_003E4__this.HFJJNDHFPAO)
			{
				item.BCJNIIDNMEI = _003C_003E4__this.BCBDHOEKGFE(item.LCHBIFICKIB);
			}
			foreach (List<HFDKBKOALCO> value in _003C_003E4__this.NEOILGCFCIO.Values)
			{
				foreach (HFDKBKOALCO item2 in value)
				{
					item2.BCJNIIDNMEI = _003C_003E4__this.BCBDHOEKGFE(item2.LCHBIFICKIB);
				}
			}
			_003C_003E4__this.BJKJLDGBGOL();
		}

		public LMPKBDINCML()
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

		internal void KCEDOFOOAGA(object obj)
		{
			LOLLHFMKOPP();
		}
	}

	[CompilerGenerated]
	private sealed class CJEABPGEDMN
	{
		public ABGKFDGBKEI _003C_003E4__this;

		public HFDKBKOALCO themeData;

		internal void IDIPLIPMGPB(bool doNotChangeScene)
		{
			_003C_003E4__this.EDHIAJGMANG();
			if (doNotChangeScene)
			{
				if (themeData.LCHBIFICKIB == 0)
				{
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.OMNMHBJHDPF(_003C_003E4__this.HHEPPGBKIHC);
				}
				else if (_003C_003E4__this.FKMNJGEBECJ.ContainsKey(themeData.LCHBIFICKIB))
				{
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.OMNMHBJHDPF(_003C_003E4__this.HHEPPGBKIHC);
					foreach (Tuple<uint, CONDFODNIPL> item in _003C_003E4__this.FKMNJGEBECJ.get_Item(themeData.LCHBIFICKIB))
					{
						if (Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(item.Item1))
						{
							MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.HGHLFDPBKGO(item.Item1, item.Item2.HNIDJCFPKDO);
						}
					}
				}
			}
			if (_003C_003E4__this.LHANCOPHFFE)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CustomEditMgr.LHFEAMGLIGG(themeData.LCHBIFICKIB, CKPAPHCMEBP: false, CEFDHKJFFEE: true);
			}
		}

		public CJEABPGEDMN()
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
	private sealed class FOKBJMDHDKD
	{
		public ABGKFDGBKEI _003C_003E4__this;

		public LDLDDKKCPLH storeData;

		public uint storeId;

		public bool isColor;

		internal void CPEIODDHFDI(GameObject go)
		{
			Singleton<ELCLECKEIGP>.Instance.MBMBOKOMPKM(storeId, _003C_003E4__this.BAGGKFHJPBG ? storeData.LCHJEDDDPLP : storeData.OLMPICICJNA, isColor);
		}

		internal void MAPGHLBHFJP(GameObject go)
		{
			_003C_003E4__this.LHCKNFDBEMK(storeData, KAAOJHDMIDH: true);
		}

		public FOKBJMDHDKD()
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

		internal void HMKLIEGLHFA(GameObject go)
		{
			_003C_003E4__this.LHCKNFDBEMK(storeData, KAAOJHDMIDH: false);
		}
	}

	[CompilerGenerated]
	private sealed class JACMMHDJGPO
	{
		public ABGKFDGBKEI _003C_003E4__this;

		public Action action;

		public Action<bool> _003C_003E9__1;

		public JACMMHDJGPO()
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

		internal void LBBKNBCOABI(object obj)
		{
			Singleton<ELCLECKEIGP>.Instance.BEPALJMGHDG();
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.LANPFADCPIO(_003C_003E4__this.HHEPPGBKIHC, (bool b) =>
			{
				if (b)
				{
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.IFMEGGNPICA(_003C_003E4__this.HHEPPGBKIHC);
				}
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CustomEditMgr.CEDPMEGJPOA();
				action?.Invoke();
			});
		}

		internal void MEJDGEAABNC(bool b)
		{
			if (b)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.IFMEGGNPICA(_003C_003E4__this.HHEPPGBKIHC);
			}
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CustomEditMgr.CEDPMEGJPOA();
			action?.Invoke();
		}
	}

	private List<uint> DKGFCGLDINK = new List<uint>();

	private Dictionary<uint, List<Tuple<uint, CONDFODNIPL>>> FKMNJGEBECJ = new Dictionary<uint, List<Tuple<uint, CONDFODNIPL>>>();

	private List<HFDKBKOALCO> HFJJNDHFPAO = new List<HFDKBKOALCO>();

	private Dictionary<uint, List<HFDKBKOALCO>> NEOILGCFCIO = new Dictionary<uint, List<HFDKBKOALCO>>();

	private List<HNNBNFCNGEC> OEPMCHEDJNB = new List<HNNBNFCNGEC>();

	private HFDKBKOALCO GKEJJPCPBNP;

	private int CIJLHHNOLOJ = -1;

	private int JJJPAPLCBGB;

	private int LBBBEADMJKD;

	private int CICBADOEOAB;

	private FOGKDJMNAMG OFMHFBJAEHE;

	private ANPEJKABBJA MNOFKPKJPHF;

	private HNNBNFCNGEC MFEAFPHOOBD;

	private HNNBNFCNGEC KBFMGPHIMGP;

	private ComScreenItemV2 LMMAHFOCJKI;

	private EBGLLDNOAOO JLMCNMMPLAL;

	private bool BAGGKFHJPBG = true;

	private bool GKLDKCNGFIK;

	private int IPFLHDKGMKE;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private SuperGridScrollerController CMKMNMPAKDE;

	private RectTransform EDNCKFJDEKP;

	private RectTransform GNMDEMAPHGN;

	private RectTransform FIKFAJNENJN;

	private RectTransform JNPAMFPAPFB;

	private GFButton PLBJEPNIECL;

	private Text OHNPNPGEJAH;

	private GFButton HNCECJCGPHD;

	private Image LMOJAIEHJMC;

	private Text OFHLAAHNBDO;

	private GFButton GHDMDAPFCCB;

	private Image EDHJLBNGGBG;

	private Text NECEGBGMNMF;

	private Text MBKFGBHFBAO;

	private Button HLHIDGAOMKO;

	private Button NDJEPKAHFBG;

	private RectTransform NGAHDLCHJLE;

	private RectTransform CMKLGAFEKJI;

	private Image EAOPPNEGODN;

	private RectTransform MKHIDAGGAKH;

	private Text NFBNCIJCLKJ;

	private void FKHCAEOLGDE(uint LCHBIFICKIB)
	{
		MKHIDAGGAKH.KJKHOEOBEPE(CIJLHHNOLOJ >= 0);
		HJANPNAEDHB hJANPNAEDHB = BCBDHOEKGFE(LCHBIFICKIB);
		GNMDEMAPHGN.KJKHOEOBEPE(hJANPNAEDHB == HJANPNAEDHB.Current);
		HLHIDGAOMKO.transform.parent.KJKHOEOBEPE(hJANPNAEDHB == HJANPNAEDHB.HaveGot || hJANPNAEDHB == HJANPNAEDHB.NewGot || hJANPNAEDHB == HJANPNAEDHB.None);
		NGAHDLCHJLE.KJKHOEOBEPE(JLDANEKNAAH: false);
		NDJEPKAHFBG.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
		FIKFAJNENJN.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (hJANPNAEDHB != HJANPNAEDHB.Locked)
		{
			return;
		}
		CICEIHNEBKK dataById = LKPKEOCIFAI.KPOFKNJGCFK.GetDataById(LCHBIFICKIB);
		if (dataById == null)
		{
			return;
		}
		bool pOGJDLICPKC = false;
		if (dataById.APLNPAKBEMJ != 0)
		{
			dataById = LKPKEOCIFAI.KPOFKNJGCFK.GetDataById(dataById.APLNPAKBEMJ);
			pOGJDLICPKC = true;
		}
		uint num = dataById.BBHADLCJJBB;
		if (num != 0)
		{
			FIKFAJNENJN.KJKHOEOBEPE(JLDANEKNAAH: true);
			JELKHJJEHDL(num, pOGJDLICPKC);
			return;
		}
		List<uint> list = Singleton<EEDEOLNDCFF>.Instance.DHGCAGKBNJA(dataById.OANPEGLCBNJ);
		if (list.Count > 0)
		{
			EBGLLDNOAOO dataById2 = LKPKEOCIFAI.HGAJPGMJEGH.GetDataById(list.get_Item(0));
			if (dataById2.MJAMDLBELGC)
			{
				NDJEPKAHFBG.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
				JLMCNMMPLAL = dataById2;
				NDJEPKAHFBG.GetComponent<UITemplate>().Texts[0].text = dataById2.FGEANDDHBBM.EFBNCCHMFCE;
			}
			else
			{
				NGAHDLCHJLE.KJKHOEOBEPE(JLDANEKNAAH: true);
				NFBNCIJCLKJ.text = dataById2.FGEANDDHBBM.EFBNCCHMFCE;
			}
		}
		else
		{
			NGAHDLCHJLE.KJKHOEOBEPE(JLDANEKNAAH: true);
			NFBNCIJCLKJ.text = HOMJKCMHFCE.OEFJKLGKDEC(810049);
		}
	}

	private void EDHIAJGMANG()
	{
		if (CICBADOEOAB > 0)
		{
			CICEIHNEBKK dataById = LKPKEOCIFAI.KPOFKNJGCFK.GetDataById(CICBADOEOAB);
			if (dataById != null && dataById.CFEBFEBCGPF.Length >= 3)
			{
				MEILPKNECHC gCHJIGEGKLP = new MEILPKNECHC(new Vector3((float)dataById.CFEBFEBCGPF[0], (float)dataById.CFEBFEBCGPF[1], (float)dataById.CFEBFEBCGPF[2]), new Vector3((float)dataById.AFIFDOPFHNK[0], (float)dataById.AFIFDOPFHNK[1], (float)dataById.AFIFDOPFHNK[2]), DEAJCGFKOEH: true);
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.BCHKHEDHPCK(gCHJIGEGKLP);
			}
		}
		else
		{
			NGGBAOMODNK dataById2 = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(HHEPPGBKIHC);
			MEILPKNECHC gCHJIGEGKLP2 = new MEILPKNECHC(new Vector3((float)dataById2.NBGEMHEBIJO[0], (float)dataById2.NBGEMHEBIJO[1], (float)dataById2.NBGEMHEBIJO[2]), new Vector3((float)dataById2.AFIFDOPFHNK[0], (float)dataById2.AFIFDOPFHNK[1], (float)dataById2.AFIFDOPFHNK[2]), DEAJCGFKOEH: true);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.BCHKHEDHPCK(gCHJIGEGKLP2);
		}
	}

	private void JELKHJJEHDL(uint KMAEHLLIODO, bool POGJDLICPKC)
	{
		FOKBJMDHDKD CS_0024_003C_003E8__locals23 = new FOKBJMDHDKD();
		CS_0024_003C_003E8__locals23._003C_003E4__this = this;
		CS_0024_003C_003E8__locals23.storeId = KMAEHLLIODO;
		CS_0024_003C_003E8__locals23.isColor = POGJDLICPKC;
		uint iHCHOJFOAAJ = CS_0024_003C_003E8__locals23.storeId;
		if (CS_0024_003C_003E8__locals23.isColor)
		{
			LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE(CS_0024_003C_003E8__locals23.storeId);
			if (lDLDDKKCPLH == null || !lDLDDKKCPLH.KGDOJPLMHGN())
			{
				iHCHOJFOAAJ = Singleton<ELCLECKEIGP>.Instance.LLGAEHOKBEM(CS_0024_003C_003E8__locals23.storeId);
			}
		}
		CS_0024_003C_003E8__locals23.storeData = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE(iHCHOJFOAAJ);
		if (CS_0024_003C_003E8__locals23.storeData == null || !CS_0024_003C_003E8__locals23.storeData.KGDOJPLMHGN())
		{
			NGAHDLCHJLE.KJKHOEOBEPE(JLDANEKNAAH: true);
			NFBNCIJCLKJ.text = HOMJKCMHFCE.OEFJKLGKDEC(810049);
			FIKFAJNENJN.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		bool flag = CS_0024_003C_003E8__locals23.storeData.ECCLNGMKJJM != 0 && CS_0024_003C_003E8__locals23.storeData.NHNJCNKMKBO != 0;
		JNPAMFPAPFB.KJKHOEOBEPE(flag);
		if (flag)
		{
			PLBJEPNIECL.HNHNMLLJGOI((GameObject go) =>
			{
				CS_0024_003C_003E8__locals23._003C_003E4__this.LHCKNFDBEMK(CS_0024_003C_003E8__locals23.storeData, KAAOJHDMIDH: true);
			});
			HNCECJCGPHD.HNHNMLLJGOI((GameObject go) =>
			{
				CS_0024_003C_003E8__locals23._003C_003E4__this.LHCKNFDBEMK(CS_0024_003C_003E8__locals23.storeData, KAAOJHDMIDH: false);
			});
			LHCKNFDBEMK(CS_0024_003C_003E8__locals23.storeData, KAAOJHDMIDH: true);
		}
		else
		{
			LKOHMMFMMDH(CS_0024_003C_003E8__locals23.storeData, MLHDOIKFABN: true);
		}
		GHDMDAPFCCB.HNHNMLLJGOI((GameObject go) =>
		{
			Singleton<ELCLECKEIGP>.Instance.MBMBOKOMPKM(CS_0024_003C_003E8__locals23.storeId, CS_0024_003C_003E8__locals23._003C_003E4__this.BAGGKFHJPBG ? CS_0024_003C_003E8__locals23.storeData.LCHJEDDDPLP : CS_0024_003C_003E8__locals23.storeData.OLMPICICJNA, CS_0024_003C_003E8__locals23.isColor);
		});
	}

	public override void BNMIMODLHDJ()
	{
		IPFLHDKGMKE++;
		GKLDKCNGFIK = false;
		IIOABMACGMK.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
		GDMICNMGBPM?.AGHHMENBCAK(IDJOLHPECMD: false);
		GKEJJPCPBNP = null;
		CMKMNMPAKDE.FNDPOPNPFMI = null;
		CMKMNMPAKDE.PLPAJEHLGFB = null;
		Singleton<MessageSystemEx>.Instance.RemoveListener(1383u, BEELJPFHPGB);
	}

	private void ELHGJPEPNOB(bool DADFFIFAJIG = true)
	{
		PBILKBKPBKH dataById = LKPKEOCIFAI.IBHAFNNGKBP.GetDataById(HHEPPGBKIHC);
		if (dataById == null)
		{
			return;
		}
		DKGFCGLDINK.Clear();
		NEOILGCFCIO.Clear();
		FKMNJGEBECJ.Clear();
		foreach (uint item in dataById.GLDNBCBEKBC)
		{
			if (!Singleton<ELCLECKEIGP>.Instance.PNLOKIMEJNL(item))
			{
				continue;
			}
			CICEIHNEBKK dataById2 = LKPKEOCIFAI.KPOFKNJGCFK.GetDataById(item);
			if (dataById2 == null)
			{
				continue;
			}
			if (dataById2.APLNPAKBEMJ != 0)
			{
				HFDKBKOALCO hFDKBKOALCO = new HFDKBKOALCO();
				hFDKBKOALCO.LCHBIFICKIB = dataById2.EJAINCBCOHJ;
				hFDKBKOALCO.GACBPHNNOBL = dataById2.APLNPAKBEMJ;
				hFDKBKOALCO.PBNCGLHEMIF = dataById2.EDCONHJIDOF;
				hFDKBKOALCO.PNAOOMGJDNM = dataById2.NMNFFGBAGHG;
				if (!NEOILGCFCIO.ContainsKey(dataById2.APLNPAKBEMJ))
				{
					NEOILGCFCIO.set_Item(dataById2.APLNPAKBEMJ, new List<HFDKBKOALCO>());
				}
				NEOILGCFCIO.get_Item(dataById2.APLNPAKBEMJ).Add(hFDKBKOALCO);
			}
			else if (!DKGFCGLDINK.Contains(item))
			{
				DKGFCGLDINK.Add(item);
			}
			if (!FKMNJGEBECJ.ContainsKey(item))
			{
				FKMNJGEBECJ.Add(item, new List<Tuple<uint, CONDFODNIPL>>());
			}
			foreach (uint item2 in dataById2.ANIKJFPGFHO)
			{
				CONDFODNIPL dataById3 = LKPKEOCIFAI.HENHKMNDKJH.GetDataById(item2);
				if (dataById3 == null)
				{
					continue;
				}
				MJKGILDKGDH dataById4 = LKPKEOCIFAI.DNLBEKCAKKN.GetDataById(dataById3.LEJCBAAFINL);
				if (dataById4 == null)
				{
					continue;
				}
				foreach (uint item3 in dataById4.HGDCIDANMCL)
				{
					FKMNJGEBECJ.get_Item(item).Add(Tuple.Create(item3, dataById3));
				}
			}
			foreach (uint item4 in dataById2.NLALHJPFMHC)
			{
				IHDMGCPOKLN dataById5 = LKPKEOCIFAI.IGOLFCOGOJG.GetDataById(item4);
				if (dataById5 == null)
				{
					continue;
				}
				BDFCAFEJNNF dataById6 = LKPKEOCIFAI.EIFIJOAHBNO.GetDataById(dataById5.MEENMNCCEFJ);
				if (dataById6 == null)
				{
					continue;
				}
				foreach (uint item5 in dataById6.ONFNKGIOIAH)
				{
					LEHLFIHMDPK dataById7 = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(item5);
					NCKCOELMFJL dataById8 = LKPKEOCIFAI.NBGBAELAJDE.GetDataById(dataById7.LEJCBAAFINL);
					if (dataById8 == null)
					{
						continue;
					}
					foreach (uint item6 in dataById8.CBNANIEIDMO)
					{
						CONDFODNIPL dataById9 = LKPKEOCIFAI.HENHKMNDKJH.GetDataById(item6);
						if (dataById9.EBGDFPKGDBA == item4 && dataById9.EJAINCBCOHJ == item)
						{
							FKMNJGEBECJ.get_Item(item).Add(Tuple.Create(item5, dataById9));
							break;
						}
					}
				}
			}
			if (!LHANCOPHFFE)
			{
				continue;
			}
			foreach (uint item7 in dataById2.MHADLBCPOEN)
			{
				BDFCAFEJNNF dataById10 = LKPKEOCIFAI.EIFIJOAHBNO.GetDataById(item7);
				if (dataById10 == null)
				{
					continue;
				}
				foreach (uint item8 in dataById10.ONFNKGIOIAH)
				{
					LEHLFIHMDPK dataById11 = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(item8);
					NCKCOELMFJL dataById12 = LKPKEOCIFAI.NBGBAELAJDE.GetDataById(dataById11.LEJCBAAFINL);
					if (dataById12 == null)
					{
						continue;
					}
					foreach (uint item9 in dataById12.CBNANIEIDMO)
					{
						CONDFODNIPL dataById13 = LKPKEOCIFAI.HENHKMNDKJH.GetDataById(item9);
						if (dataById13.EBGDFPKGDBA == item7 && dataById13.EJAINCBCOHJ == item)
						{
							FKMNJGEBECJ.get_Item(item).Add(Tuple.Create(item8, dataById13));
							break;
						}
					}
				}
			}
		}
		DKGFCGLDINK.Insert(0, 0u);
		int num = Singleton<ELCLECKEIGP>.Instance.JHEPOFMBINP(HHEPPGBKIHC);
		if (num == -1)
		{
			JJJPAPLCBGB = -1;
			LBBBEADMJKD = -1;
		}
		else
		{
			CICEIHNEBKK dataById14 = LKPKEOCIFAI.KPOFKNJGCFK.GetDataById(num, ignoreEmpty: true);
			if (dataById14 != null)
			{
				if (dataById14.APLNPAKBEMJ != 0)
				{
					JJJPAPLCBGB = (int)dataById14.APLNPAKBEMJ;
					LBBBEADMJKD = num;
				}
				else
				{
					JJJPAPLCBGB = num;
					LBBBEADMJKD = num;
				}
			}
			else
			{
				JJJPAPLCBGB = 0;
				LBBBEADMJKD = 0;
			}
		}
		foreach (KeyValuePair<uint, List<HFDKBKOALCO>> item10 in NEOILGCFCIO)
		{
			foreach (HFDKBKOALCO item11 in item10.Value)
			{
				item11.BCJNIIDNMEI = BCBDHOEKGFE(item11.LCHBIFICKIB);
			}
		}
		HFJJNDHFPAO.Clear();
		foreach (uint item12 in DKGFCGLDINK)
		{
			HFDKBKOALCO hFDKBKOALCO2 = new HFDKBKOALCO();
			hFDKBKOALCO2.LCHBIFICKIB = item12;
			hFDKBKOALCO2.GACBPHNNOBL = item12;
			hFDKBKOALCO2.BCJNIIDNMEI = BCBDHOEKGFE(item12);
			if (item12 != 0)
			{
				CICEIHNEBKK dataById15 = LKPKEOCIFAI.KPOFKNJGCFK.GetDataById(item12);
				hFDKBKOALCO2.PNAOOMGJDNM = dataById15.NMNFFGBAGHG;
			}
			else
			{
				hFDKBKOALCO2.PNAOOMGJDNM = 99u;
			}
			HFJJNDHFPAO.Add(hFDKBKOALCO2);
		}
		HFJJNDHFPAO.Sort(checked((HFDKBKOALCO a, HFDKBKOALCO b) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
			{
				_ = /*Error near IL_0003: Stack underflow*/* /*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0xFD*/;
			}
			/*Error near IL_0051: Read out of bounds.*/;
		}));
		int num2 = (DADFFIFAJIG ? JJJPAPLCBGB : CICBADOEOAB);
		CIJLHHNOLOJ = -1;
		for (int num3 = 0; num3 < HFJJNDHFPAO.Count; num3++)
		{
			if (num2 == HFJJNDHFPAO.get_Item(num3).LCHBIFICKIB)
			{
				CIJLHHNOLOJ = num3;
				break;
			}
		}
		MKHIDAGGAKH.KJKHOEOBEPE(CIJLHHNOLOJ >= 0);
		if (CIJLHHNOLOJ == -1)
		{
			MFEAFPHOOBD = null;
			CICBADOEOAB = -1;
			GKEJJPCPBNP = null;
			GDMICNMGBPM.AGHHMENBCAK(IDJOLHPECMD: false);
			EDHIAJGMANG();
		}
	}

	public void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		HNNBNFCNGEC hNNBNFCNGEC = OIAPNLFMIFI.DMLAAAJAFLL as HNNBNFCNGEC;
		HFDKBKOALCO hFDKBKOALCO = HFJJNDHFPAO.get_Item(JFDBEBMJNEE);
		bool oCGFPIIHEIM = NEOILGCFCIO.ContainsKey(hFDKBKOALCO.LCHBIFICKIB);
		hNNBNFCNGEC.PKBKGFGNFBL(hFDKBKOALCO, JFDBEBMJNEE, oCGFPIIHEIM, FGIMPNOPDIN);
		OEPMCHEDJNB.Add(hNNBNFCNGEC);
		if (CIJLHHNOLOJ == JFDBEBMJNEE)
		{
			FGIMPNOPDIN(hNNBNFCNGEC);
		}
	}

	public override void IOAHPGBIFOF(uint FGGOFDJBDKM, KLPCHEMNJHA EMFLAKIJLKP = null, bool FGMHKHLKFEA = false)
	{
		base.IOAHPGBIFOF(FGGOFDJBDKM, EMFLAKIJLKP, FGMHKHLKFEA);
		HJOMJBKODMC();
		ELHGJPEPNOB();
		BJKJLDGBGOL();
	}

	private void LHCKNFDBEMK(LDLDDKKCPLH FDNGKGCIFJB, bool KAAOJHDMIDH)
	{
		LMOJAIEHJMC.sprite = APCFNMEIDEM.JDOODAFMHIC(FDNGKGCIFJB.LCHJEDDDPLP);
		OFHLAAHNBDO.text = FDNGKGCIFJB.DHOAIKPCDIK();
		OFHLAAHNBDO.color = (FDNGKGCIFJB.JOPFAHLGKHJ ? BJELBPNBMGF.JPDCCPKBBJJ("ffce9f") : Color.white);
		CMKLGAFEKJI.KJKHOEOBEPE(FDNGKGCIFJB.OLMPICICJNA != 0);
		if (FDNGKGCIFJB.OLMPICICJNA != 0)
		{
			EAOPPNEGODN.sprite = APCFNMEIDEM.JDOODAFMHIC(FDNGKGCIFJB.OLMPICICJNA);
			OHNPNPGEJAH.text = FDNGKGCIFJB.MBPJGOAIBLE();
		}
		else
		{
			OHNPNPGEJAH.text = FDNGKGCIFJB.MDMAIPBEIOH();
		}
		OHNPNPGEJAH.color = (FDNGKGCIFJB.OBEKMJGNOBK ? BJELBPNBMGF.JPDCCPKBBJJ("ffce9f") : Color.white);
		PLBJEPNIECL.interactable = !KAAOJHDMIDH;
		HNCECJCGPHD.interactable = KAAOJHDMIDH;
		LKOHMMFMMDH(FDNGKGCIFJB, !KAAOJHDMIDH);
	}

	private void FEBNMCNHLEL(GameObject PJIBLJBPEAO)
	{
		if (JLMCNMMPLAL != null)
		{
			int iHCHOJFOAAJ = Convert.ToInt32(JLMCNMMPLAL.EAHFEBDIEJH);
			Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(iHCHOJFOAAJ);
		}
	}

	public override void FIJNILJIAJB()
	{
		base.FIJNILJIAJB();
		ELHGJPEPNOB();
		BJKJLDGBGOL();
	}

	private void FDDFHOOEEJK(GameObject PJIBLJBPEAO)
	{
		LMPKBDINCML CS_0024_003C_003E8__locals10 = new LMPKBDINCML();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		if (!GKLDKCNGFIK && GKEJJPCPBNP != null)
		{
			CS_0024_003C_003E8__locals10.roomId = HHEPPGBKIHC;
			CS_0024_003C_003E8__locals10.themeId = GKEJJPCPBNP.LCHBIFICKIB;
			CS_0024_003C_003E8__locals10.themeGroupId = CICBADOEOAB;
			CS_0024_003C_003E8__locals10.version = IPFLHDKGMKE;
			CS_0024_003C_003E8__locals10.isCustomizeEdit = LHANCOPHFFE;
			string fCMKJABEDAA = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(810105), HOMJKCMHFCE.OEFJKLGKDEC(810036));
			if (CS_0024_003C_003E8__locals10.isCustomizeEdit)
			{
				fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(810172);
			}
			else if (CS_0024_003C_003E8__locals10.themeId != 0)
			{
				CICEIHNEBKK dataById = LKPKEOCIFAI.KPOFKNJGCFK.GetDataById(CS_0024_003C_003E8__locals10.themeId);
				fCMKJABEDAA = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(810105), dataById.PDPCNIKKCKL.EFBNCCHMFCE);
			}
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(208), fCMKJABEDAA, null, (object obj) =>
			{
				CS_0024_003C_003E8__locals10.LOLLHFMKOPP();
			});
		}
	}

	private void BJKJLDGBGOL()
	{
		OEPMCHEDJNB.Clear();
		CMKMNMPAKDE.NDHGHLJMJKB = HFJJNDHFPAO.Count;
		CMKMNMPAKDE.OOBMAFNFHCM();
	}

	public void MHEEICBDOEE()
	{
		IPFLHDKGMKE++;
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}

	public override void FJCKNDEFDKB()
	{
		IPFLHDKGMKE++;
		GKLDKCNGFIK = false;
		HLHIDGAOMKO.interactable = true;
		IIOABMACGMK.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	private void OJPEADHFGKK()
	{
		Dictionary<uint, uint> oFPNBJBKEOG = Singleton<ELCLECKEIGP>.Instance.OFPNBJBKEOG;
		if (GKEJJPCPBNP.LCHBIFICKIB != 0 && FKMNJGEBECJ.ContainsKey(GKEJJPCPBNP.LCHBIFICKIB) && FKMNJGEBECJ.get_Item(GKEJJPCPBNP.LCHBIFICKIB).Count > 0)
		{
			oFPNBJBKEOG.Clear();
			foreach (KOALNCOOKKG item in MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.FCNNFCGKCED(HHEPPGBKIHC))
			{
				oFPNBJBKEOG.set_Item(item.FCPGFIFHLFO, 0u);
			}
			{
				foreach (Tuple<uint, CONDFODNIPL> item2 in FKMNJGEBECJ.get_Item(GKEJJPCPBNP.LCHBIFICKIB))
				{
					if (Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(item2.Item1))
					{
						oFPNBJBKEOG.set_Item(item2.Item1, item2.Item2.CBNANIEIDMO);
					}
				}
				return;
			}
		}
		foreach (uint item3 in oFPNBJBKEOG.Keys.ToList())
		{
			oFPNBJBKEOG.set_Item(item3, 0u);
		}
		foreach (KOALNCOOKKG item4 in MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.FCNNFCGKCED(HHEPPGBKIHC))
		{
			oFPNBJBKEOG.set_Item(item4.FCPGFIFHLFO, 0u);
		}
	}

	public override void OOBMAFNFHCM(bool DADFFIFAJIG)
	{
		ELHGJPEPNOB(DADFFIFAJIG);
		BJKJLDGBGOL();
	}

	private void OCLHNBNGJHA(CGPBBPIFECB OIAPNLFMIFI)
	{
		if (!GKLDKCNGFIK)
		{
			GBKKLMIAFOA(OIAPNLFMIFI.JOKKGFPNIKB);
		}
	}

	private void FGIMPNOPDIN(HNNBNFCNGEC OIAPNLFMIFI)
	{
		if (GKLDKCNGFIK)
		{
			return;
		}
		if (MFEAFPHOOBD != null)
		{
			MFEAFPHOOBD.NKKEJDKGIKJ(GFDABLKFBKG: false);
		}
		MFEAFPHOOBD = OIAPNLFMIFI;
		CIJLHHNOLOJ = OIAPNLFMIFI.COACHGFPJNP;
		CICBADOEOAB = (int)OIAPNLFMIFI.KJKIJKKKNGC;
		MFEAFPHOOBD.NKKEJDKGIKJ(GFDABLKFBKG: true);
		MMEOCABKLAJ(OIAPNLFMIFI.JOKKGFPNIKB);
		if (OIAPNLFMIFI.JOKKGFPNIKB.BCJNIIDNMEI == HJANPNAEDHB.Current)
		{
			if (KBFMGPHIMGP != null)
			{
				KBFMGPHIMGP.PJHOINANEMP(BHODFOBJPKL: false);
			}
			KBFMGPHIMGP = OIAPNLFMIFI;
			KBFMGPHIMGP.PJHOINANEMP(BHODFOBJPKL: true);
		}
		if (OIAPNLFMIFI.JOKKGFPNIKB.BCJNIIDNMEI == HJANPNAEDHB.NewGot)
		{
			Singleton<ELCLECKEIGP>.Instance.MFEGBIMLEBB(OIAPNLFMIFI.KJKIJKKKNGC);
			OIAPNLFMIFI.JOKKGFPNIKB.BCJNIIDNMEI = HJANPNAEDHB.HaveGot;
			OIAPNLFMIFI.EGCABCJFMEL(OAONPMIMEJA: false);
		}
		bool flag = true;
		if (OIAPNLFMIFI.KJKIJKKKNGC != 0 && FKMNJGEBECJ.ContainsKey(OIAPNLFMIFI.KJKIJKKKNGC) && !LHANCOPHFFE)
		{
			foreach (Tuple<uint, CONDFODNIPL> item in FKMNJGEBECJ.get_Item(OIAPNLFMIFI.KJKIJKKKNGC))
			{
				if (!Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(item.Item1))
				{
					flag = false;
					break;
				}
			}
		}
		EDNCKFJDEKP.KJKHOEOBEPE(!flag);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void BEELJPFHPGB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!GKLDKCNGFIK && LobbyHelper.CPNLJKGNMAK())
		{
			ELHGJPEPNOB(DADFFIFAJIG: false);
			BJKJLDGBGOL();
		}
	}

	private void LKOHMMFMMDH(LDLDDKKCPLH FDNGKGCIFJB, bool MLHDOIKFABN)
	{
		BAGGKFHJPBG = MLHDOIKFABN;
		if (MLHDOIKFABN)
		{
			if (FDNGKGCIFJB.LCHJEDDDPLP == 0)
			{
				EDHJLBNGGBG.KJKHOEOBEPE(JLDANEKNAAH: false);
				NECEGBGMNMF.text = FDNGKGCIFJB.NPAELKKBLIA();
				NECEGBGMNMF.color = Color.white;
				MBKFGBHFBAO.KJKHOEOBEPE(FDNGKGCIFJB.JOPFAHLGKHJ);
				MBKFGBHFBAO.text = FDNGKGCIFJB.KPMPIFBHACK();
			}
			else
			{
				EDHJLBNGGBG.KJKHOEOBEPE(JLDANEKNAAH: true);
				EDHJLBNGGBG.sprite = APCFNMEIDEM.JDOODAFMHIC(FDNGKGCIFJB.LCHJEDDDPLP);
				NECEGBGMNMF.text = FDNGKGCIFJB.DHOAIKPCDIK();
				bool flag = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(FDNGKGCIFJB.LCHJEDDDPLP, 0L) >= FDNGKGCIFJB.LJIKGLFJAPD;
				NECEGBGMNMF.color = (flag ? Color.white : BJELBPNBMGF.JPDCCPKBBJJ("ff5e41"));
				MBKFGBHFBAO.KJKHOEOBEPE(FDNGKGCIFJB.JOPFAHLGKHJ);
				MBKFGBHFBAO.text = FDNGKGCIFJB.KPMPIFBHACK();
			}
		}
		else if (FDNGKGCIFJB.OLMPICICJNA == 0)
		{
			EDHJLBNGGBG.KJKHOEOBEPE(JLDANEKNAAH: false);
			NECEGBGMNMF.text = FDNGKGCIFJB.MDMAIPBEIOH();
			NECEGBGMNMF.color = Color.white;
			MBKFGBHFBAO.KJKHOEOBEPE(FDNGKGCIFJB.OBEKMJGNOBK);
			MBKFGBHFBAO.text = FDNGKGCIFJB.OMBCFOGBHMF();
		}
		else
		{
			EDHJLBNGGBG.KJKHOEOBEPE(JLDANEKNAAH: true);
			EDHJLBNGGBG.sprite = APCFNMEIDEM.JDOODAFMHIC(FDNGKGCIFJB.OLMPICICJNA);
			NECEGBGMNMF.text = FDNGKGCIFJB.MBPJGOAIBLE();
			bool flag2 = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(FDNGKGCIFJB.OLMPICICJNA, 0L) >= FDNGKGCIFJB.PEADMHHFIIH;
			NECEGBGMNMF.color = (flag2 ? Color.white : BJELBPNBMGF.JPDCCPKBBJJ("ff5e41"));
			MBKFGBHFBAO.KJKHOEOBEPE(FDNGKGCIFJB.OBEKMJGNOBK);
			MBKFGBHFBAO.text = FDNGKGCIFJB.OMBCFOGBHMF();
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		EDNCKFJDEKP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TextHint");
		GNMDEMAPHGN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Received");
		FIKFAJNENJN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpStore");
		JNPAMFPAPFB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSwitch");
		PLBJEPNIECL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Money");
		OHNPNPGEJAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CostNum1");
		HNCECJCGPHD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Cost");
		LMOJAIEHJMC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgIcon");
		OFHLAAHNBDO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CostNum2");
		GHDMDAPFCCB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Buy");
		EDHJLBNGGBG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgIcon_Now");
		NECEGBGMNMF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CostNowNum");
		MBKFGBHFBAO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BeforeNum");
		HLHIDGAOMKO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnExchange");
		NDJEPKAHFBG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnActivity");
		NGAHDLCHJLE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Locked");
		CMKLGAFEKJI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpIcon");
		EAOPPNEGODN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgIcon1");
		MKHIDAGGAKH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAction");
		NFBNCIJCLKJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LockName");
	}

	public override void DCBHBOOGEOM()
	{
		ELHGJPEPNOB(DADFFIFAJIG: false);
		BJKJLDGBGOL();
	}

	public HJANPNAEDHB BCBDHOEKGFE(uint LCHBIFICKIB)
	{
		if (LBBBEADMJKD == LCHBIFICKIB)
		{
			return HJANPNAEDHB.Current;
		}
		if (LCHBIFICKIB == 0)
		{
			return HJANPNAEDHB.None;
		}
		if (FKMNJGEBECJ.ContainsKey(LCHBIFICKIB))
		{
			bool flag = true;
			foreach (Tuple<uint, CONDFODNIPL> item in FKMNJGEBECJ.get_Item(LCHBIFICKIB))
			{
				if (item.Item2.HFECNFHCGGM != 0)
				{
					if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(item.Item2.HFECNFHCGGM, 0L) <= 0)
					{
						flag = false;
						break;
					}
				}
				else if (item.Item2.PDMKPKOJOFD != 0)
				{
					IHDMGCPOKLN dataById = LKPKEOCIFAI.IGOLFCOGOJG.GetDataById(item.Item2.PDMKPKOJOFD);
					if (dataById != null && Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById.HFECNFHCGGM, 0L) <= 0)
					{
						flag = false;
						break;
					}
				}
			}
			if (LHANCOPHFFE)
			{
				CICEIHNEBKK dataById2 = LKPKEOCIFAI.KPOFKNJGCFK.GetDataById(LCHBIFICKIB);
				if (dataById2 != null && dataById2.DBBILEEFMPI != 0)
				{
					DOCDMBPHLAF dataById3 = LKPKEOCIFAI.IDMBAGBLMNC.GetDataById(dataById2.DBBILEEFMPI);
					if (dataById3 != null)
					{
						Dictionary<uint, int> dictionary = new Dictionary<uint, int>();
						foreach (uint item2 in dataById3.BJHIGAPDGBP)
						{
							MFLBMHINIFA dataById4 = LKPKEOCIFAI.MOOIJAEABAI.GetDataById(item2);
							LEHLFIHMDPK dataById5 = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(dataById4.EMFLAKIJLKP);
							if (dictionary.ContainsKey(dataById5.CICBJAGANKJ))
							{
								dictionary.get_Item(dataById5.CICBJAGANKJ)++;
							}
							else
							{
								dictionary.set_Item(dataById5.CICBJAGANKJ, 1);
							}
						}
						foreach (KeyValuePair<uint, int> item3 in dictionary)
						{
							if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(item3.Key, 0L) < item3.Value)
							{
								flag = false;
								break;
							}
						}
					}
				}
			}
			if (!flag)
			{
				return HJANPNAEDHB.Locked;
			}
			if (!Singleton<ELCLECKEIGP>.Instance.JMPNNDHBLIK(LCHBIFICKIB))
			{
				return HJANPNAEDHB.HaveGot;
			}
			return HJANPNAEDHB.NewGot;
		}
		return HJANPNAEDHB.None;
	}

	public override bool KKHFEJIEAJB(Action EKKHGACDHMG = null)
	{
		JACMMHDJGPO CS_0024_003C_003E8__locals5 = new JACMMHDJGPO();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.action = EKKHGACDHMG;
		if (GKLDKCNGFIK)
		{
			return false;
		}
		if (GKEJJPCPBNP != null && GKEJJPCPBNP.BCJNIIDNMEI != HJANPNAEDHB.Current)
		{
			int iPHIGCPAMGO = ((GKEJJPCPBNP.BCJNIIDNMEI == HJANPNAEDHB.Locked) ? 810145 : 810173);
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC(iPHIGCPAMGO), null, (object obj) =>
			{
				Singleton<ELCLECKEIGP>.Instance.BEPALJMGHDG();
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.LANPFADCPIO(CS_0024_003C_003E8__locals5._003C_003E4__this.HHEPPGBKIHC, (bool b) =>
				{
					if (b)
					{
						MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.IFMEGGNPICA(CS_0024_003C_003E8__locals5._003C_003E4__this.HHEPPGBKIHC);
					}
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CustomEditMgr.CEDPMEGJPOA();
					CS_0024_003C_003E8__locals5.action?.Invoke();
				});
			});
			return false;
		}
		return true;
	}

	private void MMEOCABKLAJ(HFDKBKOALCO LBKFJFPKLDN)
	{
		GDMICNMGBPM.AGHHMENBCAK(IDJOLHPECMD: false);
		if (NEOILGCFCIO.ContainsKey(LBKFJFPKLDN.LCHBIFICKIB))
		{
			GDMICNMGBPM.AGHHMENBCAK(IDJOLHPECMD: true);
			foreach (HFDKBKOALCO item in NEOILGCFCIO.get_Item(LBKFJFPKLDN.LCHBIFICKIB))
			{
				item.BCJNIIDNMEI = BCBDHOEKGFE(item.LCHBIFICKIB);
			}
			GDMICNMGBPM.BDEEKCHOPID(LBKFJFPKLDN, NEOILGCFCIO.get_Item(LBKFJFPKLDN.LCHBIFICKIB), LBBBEADMJKD, OCLHNBNGJHA);
		}
		else
		{
			GBKKLMIAFOA(LBKFJFPKLDN);
		}
	}

	public void KFPHNKPNIPP(LoopGridViewItem FJBGLHBOJJI)
	{
		HNNBNFCNGEC iMBDBDFDNLH = new HNNBNFCNGEC(FJBGLHBOJJI.HEBBAPGFALO);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	public ABGKFDGBKEI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		HLHIDGAOMKO.HNHNMLLJGOI(FDDFHOOEEJK);
		NDJEPKAHFBG.HNHNMLLJGOI(FEBNMCNHLEL);
	}

	private void HJOMJBKODMC()
	{
		CMKMNMPAKDE.FNDPOPNPFMI = KFPHNKPNIPP;
		CMKMNMPAKDE.PLPAJEHLGFB = IBKHNIKNMJB;
		Singleton<MessageSystemEx>.Instance.AddListener(1383u, BEELJPFHPGB);
	}

	private void GBKKLMIAFOA(HFDKBKOALCO LBKFJFPKLDN)
	{
		CJEABPGEDMN CS_0024_003C_003E8__locals14 = new CJEABPGEDMN();
		CS_0024_003C_003E8__locals14._003C_003E4__this = this;
		CS_0024_003C_003E8__locals14.themeData = LBKFJFPKLDN;
		if (GKLDKCNGFIK)
		{
			return;
		}
		GKEJJPCPBNP = CS_0024_003C_003E8__locals14.themeData;
		FKHCAEOLGDE(CS_0024_003C_003E8__locals14.themeData.LCHBIFICKIB);
		OJPEADHFGKK();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.LANPFADCPIO(HHEPPGBKIHC, (bool doNotChangeScene) =>
		{
			CS_0024_003C_003E8__locals14._003C_003E4__this.EDHIAJGMANG();
			if (doNotChangeScene)
			{
				if (CS_0024_003C_003E8__locals14.themeData.LCHBIFICKIB == 0)
				{
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.OMNMHBJHDPF(CS_0024_003C_003E8__locals14._003C_003E4__this.HHEPPGBKIHC);
				}
				else if (CS_0024_003C_003E8__locals14._003C_003E4__this.FKMNJGEBECJ.ContainsKey(CS_0024_003C_003E8__locals14.themeData.LCHBIFICKIB))
				{
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.OMNMHBJHDPF(CS_0024_003C_003E8__locals14._003C_003E4__this.HHEPPGBKIHC);
					foreach (Tuple<uint, CONDFODNIPL> item in CS_0024_003C_003E8__locals14._003C_003E4__this.FKMNJGEBECJ.get_Item(CS_0024_003C_003E8__locals14.themeData.LCHBIFICKIB))
					{
						if (Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(item.Item1))
						{
							MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.HGHLFDPBKGO(item.Item1, item.Item2.HNIDJCFPKDO);
						}
					}
				}
			}
			if (CS_0024_003C_003E8__locals14._003C_003E4__this.LHANCOPHFFE)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CustomEditMgr.LHFEAMGLIGG(CS_0024_003C_003E8__locals14.themeData.LCHBIFICKIB, CKPAPHCMEBP: false, CEFDHKJFFEE: true);
			}
		});
	}
}
