using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Lobby.World;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MOPGJFBBCPI
{
	private class JPDLJNFEKLM
	{
		public int JNMBCMFDCOD;

		public int HGBEFBNFAFI;

		public int OIGJJPIEEEC;

		public int MBACHBGPDGK;

		public int HDKJLNBLHAO;

		public Dictionary<uint, uint> OFDFHMCJLJE = new Dictionary<uint, uint>();

		public int MOAPPNEMJEO => Mathf.Max(0, JNMBCMFDCOD - HGBEFBNFAFI - OIGJJPIEEEC - MBACHBGPDGK);
	}

	[CompilerGenerated]
	private sealed class APCOBIGHADI
	{
		public MOPGJFBBCPI _003C_003E4__this;

		public CNMMKFNGAMN handmadeData;

		public uint handmadeItemId;

		public uint targetCode;

		public JPDLJNFEKLM handmadeNumSet;

		public ELCLECKEIGP.POPDFBCHMBE type;

		public JNJGMKLLICE sample;

		public Action<JKJKJPEBPNI> _003C_003E9__3;

		public Action _003C_003E9__6;

		internal void HFHNFBHCKDO()
		{
			CNMMKFNGAMN dataById = LKPKEOCIFAI.AKBPJDNDBLC.GetDataById(handmadeItemId);
			if (dataById == null || Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(dataById.OIAPNLFMIFI, MDNIILLFDAD: false, 0L) <= 0)
			{
				return;
			}
			EHHOIKPPCHM hMMAMFGIOOA = Singleton<OCOKBDONLOK>.Instance.GLHIMIIJCPH(handmadeItemId, _003C_003E4__this.ILEKFOPKPNK);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyOrnamentChangeDialog, new KGHFDNJDFGA.NGNIEJMMAJH
			{
				HMMAMFGIOOA = hMMAMFGIOOA,
				EKNGGLBKLLF = (JKJKJPEBPNI selectItem) =>
				{
					if (selectItem != null)
					{
						if (selectItem.OONGCLNHDEF != null)
						{
							ALPGMFELLNJ.COIJHPEFCPJ.DENNMIOOFHH oIAPNLFMIFI = new ALPGMFELLNJ.COIJHPEFCPJ.DENNMIOOFHH
							{
								IDCDOBMGOKG = selectItem.OONGCLNHDEF.FGGOFDJBDKM,
								EEKPIJAHOFK = selectItem.OONGCLNHDEF.FGCKOBMEKBH
							};
							Singleton<JAFOLEPKFME>.Instance.BIBJADDAENJ(oIAPNLFMIFI);
						}
						else if (selectItem.GFPGKNCAMCO != null)
						{
							FFOKLPLMDBJ fFOKLPLMDBJ = Singleton<ELCLECKEIGP>.Instance.PEJCGLEIAJI(selectItem.GFPGKNCAMCO.NDOJOCLFNJM);
							if (fFOKLPLMDBJ != null)
							{
								Singleton<JAFOLEPKFME>.Instance.GHELDCDKOHB(fFOKLPLMDBJ);
							}
						}
						else if (selectItem.GOGLPAPGJHL != null)
						{
							JNJGMKLLICE jNJGMKLLICE = Singleton<ELCLECKEIGP>.Instance.PIKIHLEAHAE(selectItem.GOGLPAPGJHL.NDOJOCLFNJM);
							if (jNJGMKLLICE != null)
							{
								Singleton<JAFOLEPKFME>.Instance.EBKKIKEMKBE(jNJGMKLLICE);
							}
						}
						else if (selectItem.EINHBLHMABM != null)
						{
							Singleton<JAFOLEPKFME>.Instance?.COKECCCMNEA(selectItem.EINHBLHMABM.KGKGMBEKGAO);
							MonoSingleton<LobbyHelper>.IMEHFOJFKKB?.ADJEOKOGJNC();
						}
						if (targetCode != 0)
						{
							GIDAIDHJBFI.HGJOMHCOLPO.set_Item(targetCode, GIDAIDHJBFI.CPLCFENBPGG(targetCode) + 1);
							GIDAIDHJBFI.IFJAPFKFFPI.Add(GIDAIDHJBFI.AHCLGAMHKIG(targetCode));
						}
						_003C_003E4__this.IAMAOIKPIGO();
						Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<GIDAIDHJBFI>(LODPNJFOIBN.UILobbyProjectImportDialog)?.HDLEOHFHKHH();
						Singleton<MessageSystemEx>.Instance.SendMessage(41803u);
						PDOCNHDPILG.MEHAAEBGLAJ(823049);
					}
				},
				NCAECGHGNMO = _003C_003E4__this.ILEKFOPKPNK,
				GCBGFNMMGJC = true
			});
		}

		internal void HNMGLCMHEEG(JKJKJPEBPNI selectItem)
		{
			if (selectItem == null)
			{
				return;
			}
			if (selectItem.OONGCLNHDEF != null)
			{
				ALPGMFELLNJ.COIJHPEFCPJ.DENNMIOOFHH oIAPNLFMIFI = new ALPGMFELLNJ.COIJHPEFCPJ.DENNMIOOFHH
				{
					IDCDOBMGOKG = selectItem.OONGCLNHDEF.FGGOFDJBDKM,
					EEKPIJAHOFK = selectItem.OONGCLNHDEF.FGCKOBMEKBH
				};
				Singleton<JAFOLEPKFME>.Instance.BIBJADDAENJ(oIAPNLFMIFI);
			}
			else if (selectItem.GFPGKNCAMCO != null)
			{
				FFOKLPLMDBJ fFOKLPLMDBJ = Singleton<ELCLECKEIGP>.Instance.PEJCGLEIAJI(selectItem.GFPGKNCAMCO.NDOJOCLFNJM);
				if (fFOKLPLMDBJ != null)
				{
					Singleton<JAFOLEPKFME>.Instance.GHELDCDKOHB(fFOKLPLMDBJ);
				}
			}
			else if (selectItem.GOGLPAPGJHL != null)
			{
				JNJGMKLLICE jNJGMKLLICE = Singleton<ELCLECKEIGP>.Instance.PIKIHLEAHAE(selectItem.GOGLPAPGJHL.NDOJOCLFNJM);
				if (jNJGMKLLICE != null)
				{
					Singleton<JAFOLEPKFME>.Instance.EBKKIKEMKBE(jNJGMKLLICE);
				}
			}
			else if (selectItem.EINHBLHMABM != null)
			{
				Singleton<JAFOLEPKFME>.Instance?.COKECCCMNEA(selectItem.EINHBLHMABM.KGKGMBEKGAO);
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB?.ADJEOKOGJNC();
			}
			if (targetCode != 0)
			{
				GIDAIDHJBFI.HGJOMHCOLPO.set_Item(targetCode, GIDAIDHJBFI.CPLCFENBPGG(targetCode) + 1);
				GIDAIDHJBFI.IFJAPFKFFPI.Add(GIDAIDHJBFI.AHCLGAMHKIG(targetCode));
			}
			_003C_003E4__this.IAMAOIKPIGO();
			Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<GIDAIDHJBFI>(LODPNJFOIBN.UILobbyProjectImportDialog)?.HDLEOHFHKHH();
			Singleton<MessageSystemEx>.Instance.SendMessage(41803u);
			PDOCNHDPILG.MEHAAEBGLAJ(823049);
		}

		internal void JAGJLJLKMOJ()
		{
			_003C_003E4__this.BGFJDPJKJDF(0u, handmadeData?.BBHADLCJJBB ?? 0, LGKMAACCKOO.HandmadeItem);
		}

		internal void NDDMBOPKDKJ()
		{
			PDOCNHDPILG.MEHAAEBGLAJ(823049);
			_003C_003E4__this.IAMAOIKPIGO();
			if (targetCode != 0)
			{
				if (GIDAIDHJBFI.KOIFBCNJMHK(targetCode))
				{
					GIDAIDHJBFI.JJLHPMKOBMP.set_Item(targetCode, 1);
				}
				else
				{
					GIDAIDHJBFI.GKDCHDAEGIC.set_Item(targetCode, 1);
				}
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(41803u);
			LoggerHelper.Info("[UILobbyProjectImportContentItem] _OnOrnamentChangeSelect: ornament replaced successfully");
		}

		public APCOBIGHADI()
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
	private sealed class DFKHKLFKBDF
	{
		public LEHLFIHMDPK fData;

		internal void DIGFOAGKIKK()
		{
			PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(802234), fData.JOAPNCJEPOL.EFBNCCHMFCE));
		}

		public DFKHKLFKBDF()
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
	private sealed class ICDMIJMLKHG
	{
		public EHHOIKPPCHM handmadeItemData;

		public APCOBIGHADI CS_0024_003C_003E8__locals1;

		public ICDMIJMLKHG()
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

		internal void EAOKGFPEIKP()
		{
			KMHBKOLBANI CS_0024_003C_003E8__locals17 = new KMHBKOLBANI();
			CS_0024_003C_003E8__locals17.CS_0024_003C_003E8__locals2 = this;
			CNMMKFNGAMN dataById = LKPKEOCIFAI.AKBPJDNDBLC.GetDataById(CS_0024_003C_003E8__locals1.handmadeItemId);
			if (dataById == null || Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(dataById.OIAPNLFMIFI, MDNIILLFDAD: false, 0L) <= 0)
			{
				return;
			}
			CS_0024_003C_003E8__locals17.roomMgr = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyOrnamentChangeDialog, new KGHFDNJDFGA.NGNIEJMMAJH
			{
				HMMAMFGIOOA = handmadeItemData,
				EKNGGLBKLLF = (JKJKJPEBPNI selectItem) =>
				{
					if (selectItem == null)
					{
						LoggerHelper.Info("[UILobbyProjectImportContentItem] _OnOrnamentChangeSelect: selectItem is null");
					}
					else if (CS_0024_003C_003E8__locals17.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.handmadeNumSet.OFDFHMCJLJE.Count == 0)
					{
						LoggerHelper.Info("[UILobbyProjectImportContentItem] handmade 没有需要替换的点位");
					}
					else
					{
						KeyValuePair<uint, uint> keyValuePair = CS_0024_003C_003E8__locals17.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.handmadeNumSet.OFDFHMCJLJE.First();
						uint key = keyValuePair.Key;
						uint value = keyValuePair.Value;
						JNJGMKLLICE jNJGMKLLICE = new JNJGMKLLICE();
						jNJGMKLLICE.KADCAENJOCG(value);
						if (CS_0024_003C_003E8__locals17.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.type != ELCLECKEIGP.POPDFBCHMBE.Exhibition)
						{
							JPHIEDAEGFF jPHIEDAEGFF = CS_0024_003C_003E8__locals17.roomMgr?.JBFBJMNODFO(key);
							if (jPHIEDAEGFF != null)
							{
								CS_0024_003C_003E8__locals17.roomMgr.GCPEAJFMMLN(jPHIEDAEGFF, CS_0024_003C_003E8__locals17.CS_0024_003C_003E8__locals2.handmadeItemData, jPHIEDAEGFF.DBNGLMKAAJJ);
							}
							else
							{
								CS_0024_003C_003E8__locals17.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.FKCMCNJMOMK(jNJGMKLLICE.IDCDOBMGOKG, key, CS_0024_003C_003E8__locals17.CS_0024_003C_003E8__locals2.handmadeItemData);
							}
						}
						CS_0024_003C_003E8__locals17.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.BGIGLPMNICK(CS_0024_003C_003E8__locals17.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.type, selectItem, jNJGMKLLICE, key, () =>
						{
							PDOCNHDPILG.MEHAAEBGLAJ(823049);
							CS_0024_003C_003E8__locals17.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.IAMAOIKPIGO();
							if (CS_0024_003C_003E8__locals17.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.targetCode != 0)
							{
								if (GIDAIDHJBFI.KOIFBCNJMHK(CS_0024_003C_003E8__locals17.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.targetCode))
								{
									GIDAIDHJBFI.JJLHPMKOBMP.set_Item(CS_0024_003C_003E8__locals17.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.targetCode, 1);
								}
								else
								{
									GIDAIDHJBFI.GKDCHDAEGIC.set_Item(CS_0024_003C_003E8__locals17.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.targetCode, 1);
								}
							}
							Singleton<MessageSystemEx>.Instance.SendMessage(41803u);
							LoggerHelper.Info("[UILobbyProjectImportContentItem] _OnOrnamentChangeSelect: ornament replaced successfully");
						});
						LoggerHelper.Info("[UILobbyProjectImportContentItem] _OnOrnamentChangeSelect: try ornament replaced ... ");
					}
				},
				NCAECGHGNMO = CS_0024_003C_003E8__locals1.sample.IDCDOBMGOKG,
				GCBGFNMMGJC = true
			});
		}
	}

	[CompilerGenerated]
	private sealed class KMHBKOLBANI
	{
		public AFNAEDFAIAI roomMgr;

		public ICDMIJMLKHG CS_0024_003C_003E8__locals2;

		internal void NAKEJHDHJOO(JKJKJPEBPNI selectItem)
		{
			if (selectItem == null)
			{
				LoggerHelper.Info("[UILobbyProjectImportContentItem] _OnOrnamentChangeSelect: selectItem is null");
				return;
			}
			if (CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.handmadeNumSet.OFDFHMCJLJE.Count == 0)
			{
				LoggerHelper.Info("[UILobbyProjectImportContentItem] handmade 没有需要替换的点位");
				return;
			}
			KeyValuePair<uint, uint> keyValuePair = CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.handmadeNumSet.OFDFHMCJLJE.First();
			uint key = keyValuePair.Key;
			uint value = keyValuePair.Value;
			JNJGMKLLICE jNJGMKLLICE = new JNJGMKLLICE();
			jNJGMKLLICE.KADCAENJOCG(value);
			if (CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.type != ELCLECKEIGP.POPDFBCHMBE.Exhibition)
			{
				JPHIEDAEGFF jPHIEDAEGFF = roomMgr?.JBFBJMNODFO(key);
				if (jPHIEDAEGFF != null)
				{
					roomMgr.GCPEAJFMMLN(jPHIEDAEGFF, CS_0024_003C_003E8__locals2.handmadeItemData, jPHIEDAEGFF.DBNGLMKAAJJ);
				}
				else
				{
					CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.FKCMCNJMOMK(jNJGMKLLICE.IDCDOBMGOKG, key, CS_0024_003C_003E8__locals2.handmadeItemData);
				}
			}
			CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.BGIGLPMNICK(CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.type, selectItem, jNJGMKLLICE, key, () =>
			{
				PDOCNHDPILG.MEHAAEBGLAJ(823049);
				CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.IAMAOIKPIGO();
				if (CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.targetCode != 0)
				{
					if (GIDAIDHJBFI.KOIFBCNJMHK(CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.targetCode))
					{
						GIDAIDHJBFI.JJLHPMKOBMP.set_Item(CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.targetCode, 1);
					}
					else
					{
						GIDAIDHJBFI.GKDCHDAEGIC.set_Item(CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.targetCode, 1);
					}
				}
				Singleton<MessageSystemEx>.Instance.SendMessage(41803u);
				LoggerHelper.Info("[UILobbyProjectImportContentItem] _OnOrnamentChangeSelect: ornament replaced successfully");
			});
			LoggerHelper.Info("[UILobbyProjectImportContentItem] _OnOrnamentChangeSelect: try ornament replaced ... ");
		}

		public KMHBKOLBANI()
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
	private sealed class OEFHPOBJMMJ
	{
		public LEHLFIHMDPK parentFData;

		internal void MGAEKCDDBAC()
		{
			PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(802234), parentFData.JOAPNCJEPOL.EFBNCCHMFCE));
		}

		public OEFHPOBJMMJ()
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
	private sealed class HJOKDDGGAGN
	{
		public MOPGJFBBCPI _003C_003E4__this;

		public uint furnitureId;

		public uint subIdOrCount;

		public uint furnitureOutfitId;

		internal void PBAIMEPNAEB()
		{
			PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(802233), _003C_003E4__this.MMOPGDOOPKM(subIdOrCount)));
		}

		internal void FPNCBNKDOFJ()
		{
			if (furnitureOutfitId != 0)
			{
				PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(802234), _003C_003E4__this.NGIBMCGHICO(furnitureOutfitId)));
			}
			else
			{
				PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(802234), _003C_003E4__this.GEFAELHPGOC(furnitureId, ELCLECKEIGP.PPLMNCFPKGC(furnitureId))));
			}
		}

		internal void CCILMKEMELK()
		{
			uint num = ELCLECKEIGP.BNFCCKMOAOF(furnitureId);
			if (!Singleton<KCCEOAPFOEH>.Instance.AOEHMNIPLBF(num))
			{
				NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(num);
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(800239, dataById.NAIMIILIFKG.EFBNCCHMFCE));
			}
			else if (Singleton<ELCLECKEIGP>.Instance.JNLDCHLOGLB())
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(802040));
			}
			else
			{
				CJEECKCOALA.GIFIECIOHNA gIFIECIOHNA = new CJEECKCOALA.GIFIECIOHNA
				{
					JFFHGMLMFFD = num,
					HDMALLJCHOM = furnitureId
				};
				Singleton<FBMILMFLJFI>.Instance.EHJJNAKOAOB(LODPNJFOIBN.UILobbyCleanPanel, gIFIECIOHNA, num);
			}
		}

		public HJOKDDGGAGN()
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
	private sealed class MPIHCBKOCFD
	{
		public LEHLFIHMDPK furnitureData;

		public HJOKDDGGAGN CS_0024_003C_003E8__locals1;

		internal void NCCCBDAPEIP()
		{
			CS_0024_003C_003E8__locals1._003C_003E4__this.BGFJDPJKJDF(CS_0024_003C_003E8__locals1.furnitureId, furnitureData.BBHADLCJJBB, LGKMAACCKOO.LobbyFurniture);
		}

		internal void DNGNGKANAIL()
		{
			PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(802234), furnitureData.JOAPNCJEPOL.EFBNCCHMFCE));
		}

		public MPIHCBKOCFD()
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
	private sealed class PODPNHOEIJF
	{
		public uint storeId;

		public uint priceType;

		public bool isColor;

		public CICEIHNEBKK themeData;

		internal void NADIOCMANDM()
		{
			Singleton<ELCLECKEIGP>.Instance.MBMBOKOMPKM(storeId, priceType, isColor);
		}

		internal void EGBHGEFDIFK()
		{
			PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(802234), themeData?.FFDHEHBMLEA?.EFBNCCHMFCE ?? ""));
		}

		public PODPNHOEIJF()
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
	private sealed class PBIPOBCLHIB
	{
		public uint capturedThemeId;

		public HJOKDDGGAGN CS_0024_003C_003E8__locals2;

		public PBIPOBCLHIB()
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

		internal void MBFHBNOGOGC()
		{
			if (capturedThemeId != 0)
			{
				CICEIHNEBKK dataById = LKPKEOCIFAI.KPOFKNJGCFK.GetDataById(capturedThemeId);
				PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(802234), dataById?.FFDHEHBMLEA?.EFBNCCHMFCE ?? ""));
			}
			else
			{
				PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(802234), CS_0024_003C_003E8__locals2._003C_003E4__this.KALNHGJOJMF(CS_0024_003C_003E8__locals2.subIdOrCount)));
			}
		}
	}

	[CompilerGenerated]
	private sealed class DHIFGFBEFBH
	{
		public MOPGJFBBCPI _003C_003E4__this;

		public uint furnitureId;

		public uint storeId;

		public LGKMAACCKOO itemType;

		public bool showAllValidPrice;

		internal void BANLIBNIBNE()
		{
			_003C_003E4__this.BGFJDPJKJDF(furnitureId, storeId, itemType, showAllValidPrice);
		}

		public DHIFGFBEFBH()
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

	private readonly int BDMONFBEOJO = Animator.StringToHash("Selected");

	private bool IDDJBBAKIBJ;

	private bool NPAOGFIAJIO;

	private bool DPPFCHJHLML;

	private bool OOGGLIHKAFE;

	private bool KHOBGCPEBAF;

	private bool OEDLBAHOGDB;

	private bool CCPONMNMFOB;

	private Action EGLALKOOAON;

	private Action KNAIGCBJANK;

	private Action IGFNMHLMLHL;

	private uint ILEKFOPKPNK;

	private bool ILBHBELPGNP;

	private static readonly Action JJIKHINGCFG = () =>
	{
	};

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text ALECGJNLLNK;

	private Text BJPIAGJNFNL;

	private GFButton NIKAACJAFBJ;

	private GFButton NENOAFNDENM;

	private GFButton MFOACPGPPMN;

	private RectTransform HCCCMKBBEIF;

	private RectTransform KOHOCCKLHCJ;

	private RectTransform MBMCIEDOFJP;

	private RectTransform HDNOCBKKKCH;

	private RectTransform GICDFPPFEMJ;

	private Animator ENCCFEDPOCM;

	private RectTransform IHPLCLABJPD;

	private RectTransform EGHJOHCIOIB;

	private Button DDEOABANBJP;

	public bool MOJEFDDALPO => OOGGLIHKAFE;

	private void IAMAOIKPIGO()
	{
		Singleton<JAFOLEPKFME>.Instance.FOECHHPCAFN();
	}

	private void CMCIDBOAFJB(bool NNJKAFHMILJ, bool BDFELJPFBNB = true)
	{
		KOHOCCKLHCJ.KJKHOEOBEPE(NNJKAFHMILJ);
		GICDFPPFEMJ.KJKHOEOBEPE(NNJKAFHMILJ & BDFELJPFBNB);
		MBMCIEDOFJP.KJKHOEOBEPE(!NNJKAFHMILJ);
	}

	public string FCBPCHBEODO(uint FCPGFIFHLFO)
	{
		LKPKEOCIFAI.EIFIJOAHBNO.ForcePreLoadAll();
		for (int i = 0; i < LKPKEOCIFAI.EIFIJOAHBNO.Count; i++)
		{
			BDFCAFEJNNF dataByIndex = LKPKEOCIFAI.EIFIJOAHBNO.GetDataByIndex(i);
			if (dataByIndex.ONFNKGIOIAH.Contains(FCPGFIFHLFO))
			{
				return dataByIndex.CCHMABBEFBC.EFBNCCHMFCE;
			}
		}
		return string.Empty;
	}

	private void AGHFFAOLCJC(int MBJFDNPFFDM, int OAOGNLALFOE)
	{
		ALECGJNLLNK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(802240), MBJFDNPFFDM, OAOGNLALFOE);
	}

	public (int, int) PKBKGFGNFBL(ELCLECKEIGP.POPDFBCHMBE PAPJDGEPNMB, uint KIDDJNFEBPH, int BLCLOBPBEPG, uint PKAMHGBFIGN = 0u, uint GGEOGMCOIEK = 0u, uint MEEGAMLHBND = 0u, uint FCPGFIFHLFO = 0u, List<uint> PNGGKDBLDFB = null, bool PPKJGPHDGAL = false, bool BCMPGLDKLNO = false, int PLLJABFAOLP = -1)
	{
		ILBHBELPGNP = PPKJGPHDGAL;
		CCPONMNMFOB = BCMPGLDKLNO;
		PMMFKNPHHJP();
		string text = "";
		int val = KGBMKOBJPKC(PAPJDGEPNMB, KIDDJNFEBPH, out var OLLDALMLMJI, PKAMHGBFIGN, GGEOGMCOIEK, PNGGKDBLDFB, FCPGFIFHLFO);
		if (PLLJABFAOLP >= 0)
		{
			val = PLLJABFAOLP;
		}
		if (IDDJBBAKIBJ)
		{
			val = 0;
		}
		val = Math.Min(val, BLCLOBPBEPG);
		AGHFFAOLCJC(val, BLCLOBPBEPG);
		uint IJEHGAEGIOK = 0u;
		bool flag = false;
		bool flag2 = PLLJABFAOLP >= 0;
		switch (PAPJDGEPNMB)
		{
		case ELCLECKEIGP.POPDFBCHMBE.HandMade:
		case ELCLECKEIGP.POPDFBCHMBE.Exhibition:
			(flag, text) = NEIFMDFFJIG(PNGGKDBLDFB, BLCLOBPBEPG, OLLDALMLMJI, PAPJDGEPNMB);
			break;
		case ELCLECKEIGP.POPDFBCHMBE.Furniture:
		{
			CONDFODNIPL dataById = LKPKEOCIFAI.HENHKMNDKJH.GetDataById(MEEGAMLHBND, ignoreEmpty: true);
			flag = KIDDJNFEBPH == 0 || GGEOGMCOIEK == 0 || val < BLCLOBPBEPG;
			if (flag && KIDDJNFEBPH == 0 && FCPGFIFHLFO != 0)
			{
				LEHLFIHMDPK dataById2 = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(FCPGFIFHLFO);
				if (dataById2 != null && dataById2.ICHENGEAMGJ != 0 && dataById2.CICBJAGANKJ != 0)
				{
					flag = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById2.CICBJAGANKJ, 0L) <= 0;
				}
			}
			if (!flag && KIDDJNFEBPH != 0 && !flag2)
			{
				if (FCPGFIFHLFO != 0)
				{
					LEHLFIHMDPK dataById3 = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(FCPGFIFHLFO);
					if (dataById3 != null && dataById3.ICHENGEAMGJ != 0 && dataById3.CICBJAGANKJ != 0)
					{
						int num2 = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById3.CICBJAGANKJ, 0L);
						int num3 = Singleton<ELCLECKEIGP>.Instance.MFIELALHFNE(FCPGFIFHLFO, ILEKFOPKPNK);
						flag = Math.Max(0, num2 - num3) <= 0;
					}
				}
				else if (KIDDJNFEBPH == 1 && PKAMHGBFIGN != 0)
				{
					flag = HLDPIBGDCKG(PKAMHGBFIGN) <= 0;
				}
			}
			NPAOGFIAJIO = flag;
			KDFMFBPNKJE(KIDDJNFEBPH, PKAMHGBFIGN, MEEGAMLHBND, FCPGFIFHLFO, dataById, ref IJEHGAEGIOK);
			break;
		}
		case ELCLECKEIGP.POPDFBCHMBE.Photo:
			flag = !Singleton<JOLLHDEEDJL>.Instance.HOGPHLBEOEC(KIDDJNFEBPH);
			NPAOGFIAJIO = false;
			EGLALKOOAON = JJIKHINGCFG;
			KNAIGCBJANK = DEEBODEDACP;
			break;
		case ELCLECKEIGP.POPDFBCHMBE.ExhibitionWallPaper:
			flag = val < BLCLOBPBEPG;
			NPAOGFIAJIO = false;
			EGLALKOOAON = JJIKHINGCFG;
			KNAIGCBJANK = DEEBODEDACP;
			break;
		case ELCLECKEIGP.POPDFBCHMBE.StickerTotal:
		{
			flag = val < BLCLOBPBEPG;
			NPAOGFIAJIO = false;
			EGLALKOOAON = JJIKHINGCFG;
			int num = CKGOHEAIACG.FAECAPLECFI(ILEKFOPKPNK, KIDDJNFEBPH, BJAHLDECLLD: false);
			if (flag && num > val)
			{
				KNAIGCBJANK = EBDHBLEPFOB;
			}
			else
			{
				KNAIGCBJANK = DEEBODEDACP;
			}
			break;
		}
		default:
			NPAOGFIAJIO = false;
			EGLALKOOAON = JJIKHINGCFG;
			KNAIGCBJANK = DEEBODEDACP;
			break;
		}
		if (string.IsNullOrEmpty(text))
		{
			text = IIHMHLHNKBO(PAPJDGEPNMB, KIDDJNFEBPH, PKAMHGBFIGN, MEEGAMLHBND, FCPGFIFHLFO, IJEHGAEGIOK);
		}
		DPDJAIOHBHO(text);
		MBMCIEDOFJP.KJKHOEOBEPE(!flag);
		CMCIDBOAFJB(flag);
		KHOBGCPEBAF = flag;
		OOGGLIHKAFE = flag;
		if (IDDJBBAKIBJ)
		{
			val = 0;
			CMCIDBOAFJB(NNJKAFHMILJ: false);
			KHOBGCPEBAF = false;
		}
		IFNDIHHLDGD();
		GBBFIMIHGKC();
		return (val, BLCLOBPBEPG);
	}

	public string GEFAELHPGOC(uint FCPGFIFHLFO, uint KHPNKILPMDN)
	{
		LEHLFIHMDPK dataById = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(FCPGFIFHLFO);
		if (dataById == null)
		{
			return "";
		}
		bool flag = dataById.ICHENGEAMGJ != 0;
		if (KHPNKILPMDN != 0)
		{
			return dataById.JOAPNCJEPOL.EFBNCCHMFCE;
		}
		string empty = string.Empty;
		IOFINNGBLAP dataById2 = LKPKEOCIFAI.ADAJHHOHGNK.GetDataById(dataById.LEJCBAAFINL, ignoreEmpty: true);
		if (dataById2 != null)
		{
			empty = dataById2.LMDHNAECLDI.EFBNCCHMFCE;
		}
		else
		{
			empty = FCBPCHBEODO(FCPGFIFHLFO);
			if (MFOJJCADFLK.FNGCCMMKDEK(empty))
			{
				empty = dataById.JOAPNCJEPOL.EFBNCCHMFCE;
			}
		}
		if (!flag)
		{
			return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(802247), empty);
		}
		return empty;
	}

	[CompilerGenerated]
	private void AKMKPOCBPFB(GameObject BPHHALPPCME)
	{
		KNAIGCBJANK?.Invoke();
	}

	public void FKCMCNJMOMK(uint FGGOFDJBDKM, uint MAPBNAFHLBB, EHHOIKPPCHM BBCIAKKJAGH)
	{
		List<KOALNCOOKKG> list = MonoSingleton<LobbyHelper>.IMEHFOJFKKB?.FurnitureMgr?.INPKPAIDFMK(FGGOFDJBDKM);
		if (list == null)
		{
			LoggerHelper.Error("furnitureEntities is null");
			return;
		}
		foreach (KOALNCOOKKG item in list)
		{
			if (item == null || item.OEGPPIBHOMI.LIHMGAABBDM == 0)
			{
				continue;
			}
			ICINGNDDFEK dataById = LKPKEOCIFAI.NCAHBHGBAKJ.GetDataById(item.OEGPPIBHOMI.LIHMGAABBDM);
			if (dataById == null || dataById.NDOJOCLFNJM.Count <= 0)
			{
				continue;
			}
			foreach (uint item2 in dataById.NDOJOCLFNJM)
			{
				if (item2 == MAPBNAFHLBB)
				{
					HDBDOJNLIMC dataById2 = LKPKEOCIFAI.OFGCGHJPACJ.GetDataById(item2);
					if (dataById2.AFIBIPACKNA == 1 || dataById2.AFIBIPACKNA == 2)
					{
						Transform transform = item.CBAOPPPPHLO(LKPKEOCIFAI.OFGCGHJPACJ.GetDataById(MAPBNAFHLBB)?.CJNEODFGAGP ?? 0);
						MonoSingleton<LobbyHelper>.IMEHFOJFKKB?.RoomMgr?.GHNNMNBIHLN(FGGOFDJBDKM, MAPBNAFHLBB, BBCIAKKJAGH, transform.position);
					}
				}
			}
		}
	}

	public void HOPDIPMFOEO(uint FGGOFDJBDKM)
	{
		ILEKFOPKPNK = FGGOFDJBDKM;
	}

	private void IMCDHJIMNNJ(uint FCPGFIFHLFO, uint KMAEHLLIODO, LGKMAACCKOO CDIPFANGEPI, bool KJLALOAAHME, Action NKOMJIHIELI)
	{
		DHIFGFBEFBH CS_0024_003C_003E8__locals11 = new DHIFGFBEFBH();
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		CS_0024_003C_003E8__locals11.furnitureId = FCPGFIFHLFO;
		CS_0024_003C_003E8__locals11.storeId = KMAEHLLIODO;
		CS_0024_003C_003E8__locals11.itemType = CDIPFANGEPI;
		CS_0024_003C_003E8__locals11.showAllValidPrice = KJLALOAAHME;
		LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE(CS_0024_003C_003E8__locals11.storeId);
		if (lDLDDKKCPLH == null || !lDLDDKKCPLH.KGDOJPLMHGN())
		{
			NPAOGFIAJIO = false;
		}
		CIDOACFHBGK(() =>
		{
			CS_0024_003C_003E8__locals11._003C_003E4__this.BGFJDPJKJDF(CS_0024_003C_003E8__locals11.furnitureId, CS_0024_003C_003E8__locals11.storeId, CS_0024_003C_003E8__locals11.itemType, CS_0024_003C_003E8__locals11.showAllValidPrice);
		});
		PGMICLOJNPP(NKOMJIHIELI);
	}

	public MOPGJFBBCPI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		ButtonEventTriggerListener.GMBACJEEACH(NENOAFNDENM).onClick = (GameObject BPHHALPPCME) =>
		{
			KNAIGCBJANK?.Invoke();
		};
		ButtonEventTriggerListener.GMBACJEEACH(MFOACPGPPMN).onClick = (GameObject BPHHALPPCME) =>
		{
			EGLALKOOAON?.Invoke();
		};
		ButtonEventTriggerListener.GMBACJEEACH(DDEOABANBJP).onClick = (GameObject BPHHALPPCME) =>
		{
			IGFNMHLMLHL?.Invoke();
		};
	}

	public string NGIBMCGHICO(uint ANMNDKFBGLL)
	{
		CONDFODNIPL dataById = LKPKEOCIFAI.HENHKMNDKJH.GetDataById(ANMNDKFBGLL, ignoreEmpty: true);
		if (dataById == null)
		{
			return "";
		}
		uint num = dataById.CICBJAGANKJ;
		LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(dataById.BBHADLCJJBB);
		if (lDLDDKKCPLH != null)
		{
			num = (uint)lDLDDKKCPLH.HNBNOGKEIIL.get_Item(0).IMJMMNPMIEH;
		}
		else
		{
			IHDMGCPOKLN dataById2 = LKPKEOCIFAI.IGOLFCOGOJG.GetDataById(dataById?.EBGDFPKGDBA ?? 0, ignoreEmpty: true);
			if (dataById2 != null)
			{
				num = dataById2.CICBJAGANKJ;
			}
		}
		IOFINNGBLAP iOFINNGBLAP = ((num != 0) ? Singleton<ELCLECKEIGP>.Instance.AFBIAIEONAN(num) : null);
		string text = ((iOFINNGBLAP != null) ? iOFINNGBLAP.LMDHNAECLDI.EFBNCCHMFCE : dataById.LMDHNAECLDI.EFBNCCHMFCE);
		string text2 = lDLDDKKCPLH?.LOFOELMBDBM ?? "";
		if (MFOJJCADFLK.FNGCCMMKDEK(text2))
		{
			text2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num)?.LOFOELMBDBM?.EFBNCCHMFCE ?? "";
		}
		return string.Format(text + " " + text2);
	}

	public string MMOPGDOOPKM(uint CJJKMPMJOGB)
	{
		return LKPKEOCIFAI.HBCIGLLEPJB.GetDataById(CJJKMPMJOGB)?.OKJLOMCJKKH?.EFBNCCHMFCE ?? "";
	}

	public void JCHNOIJONAF(bool JMIBAFKJDJF)
	{
		IIOABMACGMK.KJKHOEOBEPE(JMIBAFKJDJF);
		OHFINPJHGHO();
	}

	private void LOIBFELKMBB(List<uint> PNGGKDBLDFB, out JPDLJNFEKLM OLLDALMLMJI)
	{
		OLLDALMLMJI = new JPDLJNFEKLM();
		if (PNGGKDBLDFB.Count <= 0)
		{
			return;
		}
		uint num = PNGGKDBLDFB.get_Item(0);
		uint num2;
		if (GIDAIDHJBFI.EKHJNMNELMB(num))
		{
			num2 = GIDAIDHJBFI.AHCLGAMHKIG(num);
		}
		else
		{
			JNJGMKLLICE jNJGMKLLICE = new JNJGMKLLICE();
			jNJGMKLLICE.KADCAENJOCG(num);
			num2 = jNJGMKLLICE.HFECNFHCGGM;
			foreach (uint item in PNGGKDBLDFB)
			{
				jNJGMKLLICE.KADCAENJOCG(item);
				OLLDALMLMJI.OFDFHMCJLJE.set_Item(jNJGMKLLICE.NDOJOCLFNJM, item);
			}
		}
		EHHOIKPPCHM eHHOIKPPCHM = Singleton<OCOKBDONLOK>.Instance.AHFJGHKCOEB(num2);
		CNMMKFNGAMN dataById = LKPKEOCIFAI.AKBPJDNDBLC.GetDataById(num2);
		OLLDALMLMJI.JNMBCMFDCOD = ((dataById != null) ? Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(dataById.OIAPNLFMIFI, MDNIILLFDAD: false, 0L) : 0);
		if (eHHOIKPPCHM == null || OLLDALMLMJI.JNMBCMFDCOD <= 0)
		{
			return;
		}
		JNJGMKLLICE jNJGMKLLICE2 = new JNJGMKLLICE();
		foreach (uint item2 in Singleton<JAFOLEPKFME>.Instance.HGCPNCBCDID)
		{
			jNJGMKLLICE2.KADCAENJOCG(item2);
			if (jNJGMKLLICE2.HFECNFHCGGM == num2 && ILEKFOPKPNK != 102)
			{
				OLLDALMLMJI.HGBEFBNFAFI++;
				if (OLLDALMLMJI.OFDFHMCJLJE.ContainsKey(jNJGMKLLICE2.NDOJOCLFNJM))
				{
					OLLDALMLMJI.HDKJLNBLHAO++;
					OLLDALMLMJI.OFDFHMCJLJE.Remove(jNJGMKLLICE2.NDOJOCLFNJM);
				}
			}
		}
		foreach (uint item3 in Singleton<JAFOLEPKFME>.Instance.AHECBGOILFI)
		{
			jNJGMKLLICE2.KADCAENJOCG(item3);
			if (jNJGMKLLICE2.HFECNFHCGGM == num2 && jNJGMKLLICE2.IDCDOBMGOKG != ILEKFOPKPNK)
			{
				OLLDALMLMJI.OIGJJPIEEEC++;
				if (OLLDALMLMJI.OFDFHMCJLJE.ContainsKey(jNJGMKLLICE2.NDOJOCLFNJM))
				{
					OLLDALMLMJI.HDKJLNBLHAO++;
					OLLDALMLMJI.OFDFHMCJLJE.Remove(jNJGMKLLICE2.NDOJOCLFNJM);
				}
			}
		}
		FFOKLPLMDBJ fFOKLPLMDBJ = new FFOKLPLMDBJ();
		foreach (NKONNFBHNPD item4 in Singleton<JAFOLEPKFME>.Instance.PCPOGGFAINE)
		{
			fFOKLPLMDBJ.KADCAENJOCG(item4);
			if (fFOKLPLMDBJ.HFECNFHCGGM == num2 && fFOKLPLMDBJ.IDCDOBMGOKG != ILEKFOPKPNK)
			{
				OLLDALMLMJI.MBACHBGPDGK++;
				if (OLLDALMLMJI.OFDFHMCJLJE.ContainsKey(fFOKLPLMDBJ.NDOJOCLFNJM))
				{
					OLLDALMLMJI.HDKJLNBLHAO++;
					OLLDALMLMJI.OFDFHMCJLJE.Remove(fFOKLPLMDBJ.NDOJOCLFNJM);
				}
			}
		}
		foreach (KeyValuePair<uint, Dictionary<uint, HGOCGFLJGEH>> item5 in Singleton<ELCLECKEIGP>.Instance.DAFNBMLAGDC())
		{
			if (item5.Key == ILEKFOPKPNK)
			{
				continue;
			}
			foreach (HGOCGFLJGEH value in item5.Value.Values)
			{
				if (value.DIFPDBHBDAA != 0 && value.DIFPDBHBDAA == num2)
				{
					OLLDALMLMJI.MBACHBGPDGK++;
				}
			}
		}
	}

	private int HLDPIBGDCKG(uint LCHBIFICKIB)
	{
		uint num = 0u;
		CICEIHNEBKK dataById = LKPKEOCIFAI.KPOFKNJGCFK.GetDataById(LCHBIFICKIB);
		if (dataById == null)
		{
			return 0;
		}
		if (dataById.DBBILEEFMPI != 0)
		{
			num = dataById.DBBILEEFMPI;
		}
		else
		{
			CICEIHNEBKK dataById2 = LKPKEOCIFAI.KPOFKNJGCFK.GetDataById(dataById.APLNPAKBEMJ);
			if (dataById2 == null)
			{
				return 0;
			}
			num = dataById2.DBBILEEFMPI;
		}
		DOCDMBPHLAF dataById3 = LKPKEOCIFAI.IDMBAGBLMNC.GetDataById(num);
		if (dataById3 == null)
		{
			return 0;
		}
		int num2 = 0;
		foreach (uint item in dataById3.BJHIGAPDGBP)
		{
			MFLBMHINIFA dataById4 = LKPKEOCIFAI.MOOIJAEABAI.GetDataById(item);
			LEHLFIHMDPK dataById5 = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(dataById4.EMFLAKIJLKP);
			if (dataById5 != null && dataById5.ICHENGEAMGJ != 0 && dataById5.CICBJAGANKJ != 0)
			{
				int num3 = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById5.CICBJAGANKJ, 0L);
				int num4 = Singleton<ELCLECKEIGP>.Instance.MFIELALHFNE(dataById4.EMFLAKIJLKP, ILEKFOPKPNK);
				if (Math.Max(0, num3 - num4) > 0)
				{
					num2++;
				}
			}
		}
		if (num2 > 0 && Singleton<ELCLECKEIGP>.Instance.DEHAMMLHEHA(LCHBIFICKIB) && !Singleton<ELCLECKEIGP>.Instance.ANHALOINFEN(LCHBIFICKIB))
		{
			return 0;
		}
		return num2;
	}

	private void IFNDIHHLDGD()
	{
		bool jLDANEKNAAH = !IDDJBBAKIBJ && OEDLBAHOGDB && DPPFCHJHLML;
		bool jLDANEKNAAH2 = !IDDJBBAKIBJ && OEDLBAHOGDB && NPAOGFIAJIO && !DPPFCHJHLML;
		EGHJOHCIOIB.KJKHOEOBEPE(jLDANEKNAAH);
		IHPLCLABJPD.KJKHOEOBEPE(jLDANEKNAAH2);
	}

	public void BGIGLPMNICK(ELCLECKEIGP.POPDFBCHMBE PAPJDGEPNMB, JKJKJPEBPNI CJMLJBGOFMJ, JNJGMKLLICE EGJCGNPDDHK, uint EIPOPFLBKEK, Action JJKNCOLEFOO)
	{
		bool flag = PAPJDGEPNMB == ELCLECKEIGP.POPDFBCHMBE.Exhibition;
		if (CJMLJBGOFMJ != null)
		{
			if (CJMLJBGOFMJ.GOGLPAPGJHL != null)
			{
				JNJGMKLLICE jNJGMKLLICE = Singleton<ELCLECKEIGP>.Instance.PIKIHLEAHAE(CJMLJBGOFMJ.GOGLPAPGJHL.NDOJOCLFNJM);
				if (jNJGMKLLICE != null)
				{
					if (jNJGMKLLICE.IDCDOBMGOKG == EGJCGNPDDHK.IDCDOBMGOKG)
					{
						MonoSingleton<LobbyHelper>.IMEHFOJFKKB?.RoomMgr?.OADCPPEGPMP(jNJGMKLLICE.IDCDOBMGOKG, CJMLJBGOFMJ.GOGLPAPGJHL.NDOJOCLFNJM);
					}
					JNJGMKLLICE jNJGMKLLICE2 = Singleton<ELCLECKEIGP>.Instance.PIKIHLEAHAE(EIPOPFLBKEK);
					if (jNJGMKLLICE2 != null)
					{
						Singleton<JAFOLEPKFME>.Instance.EBKKIKEMKBE(jNJGMKLLICE2);
					}
					FFOKLPLMDBJ fFOKLPLMDBJ = Singleton<ELCLECKEIGP>.Instance.PEJCGLEIAJI(EIPOPFLBKEK);
					if (fFOKLPLMDBJ != null)
					{
						Singleton<JAFOLEPKFME>.Instance.GHELDCDKOHB(fFOKLPLMDBJ);
					}
					if (flag)
					{
						Singleton<JAFOLEPKFME>.Instance.GLFGOPOJCNA(EGJCGNPDDHK.EJNJEKKMDMC, jNJGMKLLICE.EJNJEKKMDMC);
					}
					else
					{
						Singleton<JAFOLEPKFME>.Instance.MPCCGLAKFJH(EGJCGNPDDHK, jNJGMKLLICE.EJNJEKKMDMC);
					}
				}
			}
			else if (CJMLJBGOFMJ.EINHBLHMABM != null)
			{
				Singleton<JAFOLEPKFME>.Instance?.COKECCCMNEA(CJMLJBGOFMJ.EINHBLHMABM.KGKGMBEKGAO);
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB?.ADJEOKOGJNC();
				if (flag)
				{
					Singleton<JAFOLEPKFME>.Instance?.GLFGOPOJCNA(EGJCGNPDDHK.EJNJEKKMDMC, 0u, CJMLJBGOFMJ.EINHBLHMABM.KGKGMBEKGAO);
				}
				else
				{
					Singleton<JAFOLEPKFME>.Instance?.MPCCGLAKFJH(EGJCGNPDDHK, 0u, CJMLJBGOFMJ.EINHBLHMABM.KGKGMBEKGAO);
				}
			}
			else if (CJMLJBGOFMJ.GFPGKNCAMCO != null)
			{
				FFOKLPLMDBJ fFOKLPLMDBJ2 = Singleton<ELCLECKEIGP>.Instance.PEJCGLEIAJI(CJMLJBGOFMJ.GFPGKNCAMCO.NDOJOCLFNJM);
				if (fFOKLPLMDBJ2 != null)
				{
					if (fFOKLPLMDBJ2.IDCDOBMGOKG == EGJCGNPDDHK.IDCDOBMGOKG)
					{
						MonoSingleton<LobbyHelper>.IMEHFOJFKKB?.RoomMgr?.OADCPPEGPMP(fFOKLPLMDBJ2.IDCDOBMGOKG, CJMLJBGOFMJ.GFPGKNCAMCO.NDOJOCLFNJM);
					}
					Singleton<JAFOLEPKFME>.Instance.GHELDCDKOHB(fFOKLPLMDBJ2);
					JNJGMKLLICE jNJGMKLLICE3 = Singleton<ELCLECKEIGP>.Instance.PIKIHLEAHAE(EIPOPFLBKEK);
					if (jNJGMKLLICE3 != null)
					{
						Singleton<JAFOLEPKFME>.Instance.EBKKIKEMKBE(jNJGMKLLICE3);
					}
					FFOKLPLMDBJ fFOKLPLMDBJ3 = Singleton<ELCLECKEIGP>.Instance.PEJCGLEIAJI(EIPOPFLBKEK);
					if (fFOKLPLMDBJ3 != null)
					{
						Singleton<JAFOLEPKFME>.Instance.GHELDCDKOHB(fFOKLPLMDBJ3);
					}
					FFOKLPLMDBJ fFOKLPLMDBJ4 = MonoSingleton<LobbyHelper>.IMEHFOJFKKB?.RoomMgr?.IPBDOAJPGCC(EIPOPFLBKEK, CJMLJBGOFMJ.GFPGKNCAMCO.OEEJMMKLOLE);
					if (fFOKLPLMDBJ4 != null)
					{
						Singleton<JAFOLEPKFME>.Instance.GDFBNAMINCO(fFOKLPLMDBJ4);
					}
				}
			}
			else if (CJMLJBGOFMJ.OONGCLNHDEF != null)
			{
				ALPGMFELLNJ.COIJHPEFCPJ.DENNMIOOFHH dENNMIOOFHH = new ALPGMFELLNJ.COIJHPEFCPJ.DENNMIOOFHH();
				dENNMIOOFHH.IDCDOBMGOKG = CJMLJBGOFMJ.OONGCLNHDEF.FGGOFDJBDKM;
				dENNMIOOFHH.EEKPIJAHOFK = CJMLJBGOFMJ.OONGCLNHDEF.FGCKOBMEKBH;
				Singleton<JAFOLEPKFME>.Instance.BIBJADDAENJ(dENNMIOOFHH);
				JNJGMKLLICE jNJGMKLLICE4 = Singleton<ELCLECKEIGP>.Instance.PIKIHLEAHAE(EIPOPFLBKEK);
				if (jNJGMKLLICE4 != null)
				{
					Singleton<JAFOLEPKFME>.Instance.EBKKIKEMKBE(jNJGMKLLICE4);
				}
				FFOKLPLMDBJ fFOKLPLMDBJ5 = Singleton<ELCLECKEIGP>.Instance.PEJCGLEIAJI(EIPOPFLBKEK);
				if (fFOKLPLMDBJ5 != null)
				{
					Singleton<JAFOLEPKFME>.Instance.GHELDCDKOHB(fFOKLPLMDBJ5);
				}
				JPHIEDAEGFF jPHIEDAEGFF = MonoSingleton<LobbyHelper>.IMEHFOJFKKB?.RoomMgr?.JBFBJMNODFO(EIPOPFLBKEK);
				if (jPHIEDAEGFF != null && jPHIEDAEGFF.OJCCFPONFAC.OEEJMMKLOLE != 0)
				{
					FFOKLPLMDBJ oIAPNLFMIFI = MonoSingleton<LobbyHelper>.IMEHFOJFKKB?.RoomMgr?.IPBDOAJPGCC(EIPOPFLBKEK, jPHIEDAEGFF.OJCCFPONFAC.OEEJMMKLOLE);
					Singleton<JAFOLEPKFME>.Instance.GDFBNAMINCO(oIAPNLFMIFI);
				}
				else if (flag)
				{
					Singleton<JAFOLEPKFME>.Instance.GLFGOPOJCNA(EGJCGNPDDHK.EJNJEKKMDMC);
				}
				else
				{
					JNJGMKLLICE oIAPNLFMIFI2 = MonoSingleton<LobbyHelper>.IMEHFOJFKKB?.RoomMgr?.ICJDNNAOHBD(EIPOPFLBKEK);
					Singleton<JAFOLEPKFME>.Instance.MPCCGLAKFJH(oIAPNLFMIFI2);
				}
			}
		}
		else
		{
			JNJGMKLLICE jNJGMKLLICE5 = Singleton<ELCLECKEIGP>.Instance.PIKIHLEAHAE(EIPOPFLBKEK);
			if (jNJGMKLLICE5 != null)
			{
				Singleton<JAFOLEPKFME>.Instance.EBKKIKEMKBE(jNJGMKLLICE5);
			}
			FFOKLPLMDBJ fFOKLPLMDBJ6 = Singleton<ELCLECKEIGP>.Instance.PEJCGLEIAJI(EIPOPFLBKEK);
			if (fFOKLPLMDBJ6 != null)
			{
				Singleton<JAFOLEPKFME>.Instance.GHELDCDKOHB(fFOKLPLMDBJ6);
			}
			if (flag)
			{
				Singleton<JAFOLEPKFME>.Instance.GLFGOPOJCNA(EGJCGNPDDHK.EJNJEKKMDMC);
			}
			else
			{
				Singleton<JAFOLEPKFME>.Instance.MPCCGLAKFJH(EGJCGNPDDHK);
			}
		}
		CDCENFMPOGC(EGJCGNPDDHK.IDCDOBMGOKG, JJKNCOLEFOO);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		BJPIAGJNFNL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name_Goto");
		NIKAACJAFBJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_LobbyProjectImportContentItem");
		NENOAFNDENM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnHint");
		MFOACPGPPMN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Goto");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		KOHOCCKLHCJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnHint");
		MBMCIEDOFJP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Normal");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		GICDFPPFEMJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgHint");
		ENCCFEDPOCM = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_LobbyProjectImportContentItem");
		IHPLCLABJPD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Goto");
		EGHJOHCIOIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Change");
		DDEOABANBJP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Change");
	}

	private void KDFMFBPNKJE(uint KIDDJNFEBPH, uint PKAMHGBFIGN, uint MEEGAMLHBND, uint FCPGFIFHLFO, CONDFODNIPL NJOKENDKNJG, ref uint IJEHGAEGIOK)
	{
		HJOKDDGGAGN CS_0024_003C_003E8__locals42 = new HJOKDDGGAGN();
		CS_0024_003C_003E8__locals42._003C_003E4__this = this;
		CS_0024_003C_003E8__locals42.furnitureId = FCPGFIFHLFO;
		CS_0024_003C_003E8__locals42.subIdOrCount = PKAMHGBFIGN;
		CS_0024_003C_003E8__locals42.furnitureOutfitId = MEEGAMLHBND;
		switch (KIDDJNFEBPH)
		{
		case 0u:
		{
			MPIHCBKOCFD CS_0024_003C_003E8__locals50 = new MPIHCBKOCFD();
			CS_0024_003C_003E8__locals50.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals42;
			CS_0024_003C_003E8__locals50.furnitureData = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(CS_0024_003C_003E8__locals50.CS_0024_003C_003E8__locals1.furnitureId);
			if (CS_0024_003C_003E8__locals50.furnitureData != null && CS_0024_003C_003E8__locals50.furnitureData.ICHENGEAMGJ != 0)
			{
				ABDLOMMOLAJ(HOMJKCMHFCE.OEFJKLGKDEC(802236));
				if (CS_0024_003C_003E8__locals50.furnitureData.BBHADLCJJBB != 0)
				{
					CIDOACFHBGK(() =>
					{
						CS_0024_003C_003E8__locals50.CS_0024_003C_003E8__locals1._003C_003E4__this.BGFJDPJKJDF(CS_0024_003C_003E8__locals50.CS_0024_003C_003E8__locals1.furnitureId, CS_0024_003C_003E8__locals50.furnitureData.BBHADLCJJBB, LGKMAACCKOO.LobbyFurniture);
					});
				}
				else
				{
					NPAOGFIAJIO = false;
					CIDOACFHBGK(() =>
					{
					});
				}
				PGMICLOJNPP(() =>
				{
					PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(802234), CS_0024_003C_003E8__locals50.furnitureData.JOAPNCJEPOL.EFBNCCHMFCE));
				});
				break;
			}
			ABDLOMMOLAJ(HOMJKCMHFCE.OEFJKLGKDEC(802235));
			CIDOACFHBGK(() =>
			{
				uint num3 = ELCLECKEIGP.BNFCCKMOAOF(CS_0024_003C_003E8__locals50.CS_0024_003C_003E8__locals1.furnitureId);
				if (!Singleton<KCCEOAPFOEH>.Instance.AOEHMNIPLBF(num3))
				{
					NGGBAOMODNK dataById3 = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(num3);
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(800239, dataById3.NAIMIILIFKG.EFBNCCHMFCE));
				}
				else if (Singleton<ELCLECKEIGP>.Instance.JNLDCHLOGLB())
				{
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(802040));
				}
				else
				{
					CJEECKCOALA.GIFIECIOHNA gIFIECIOHNA = new CJEECKCOALA.GIFIECIOHNA
					{
						JFFHGMLMFFD = num3,
						HDMALLJCHOM = CS_0024_003C_003E8__locals50.CS_0024_003C_003E8__locals1.furnitureId
					};
					Singleton<FBMILMFLJFI>.Instance.EHJJNAKOAOB(LODPNJFOIBN.UILobbyCleanPanel, gIFIECIOHNA, num3);
				}
			});
			PGMICLOJNPP(() =>
			{
				PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(802233), CS_0024_003C_003E8__locals50.CS_0024_003C_003E8__locals1._003C_003E4__this.MMOPGDOOPKM(CS_0024_003C_003E8__locals50.CS_0024_003C_003E8__locals1.subIdOrCount)));
			});
			break;
		}
		case 1u:
		{
			PODPNHOEIJF CS_0024_003C_003E8__locals58 = new PODPNHOEIJF();
			ABDLOMMOLAJ(HOMJKCMHFCE.OEFJKLGKDEC(802236));
			IJEHGAEGIOK = CS_0024_003C_003E8__locals42.subIdOrCount;
			CS_0024_003C_003E8__locals58.themeData = LKPKEOCIFAI.KPOFKNJGCFK.GetDataById(IJEHGAEGIOK);
			CS_0024_003C_003E8__locals58.storeId = CS_0024_003C_003E8__locals58.themeData?.BBHADLCJJBB ?? 0;
			LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE(CS_0024_003C_003E8__locals58.storeId);
			CS_0024_003C_003E8__locals58.priceType = lDLDDKKCPLH?.LCHJEDDDPLP ?? 0;
			CS_0024_003C_003E8__locals58.isColor = (CS_0024_003C_003E8__locals58.themeData?.APLNPAKBEMJ ?? 0) != 0;
			CICEIHNEBKK cICEIHNEBKK = null;
			if (CS_0024_003C_003E8__locals58.isColor)
			{
				cICEIHNEBKK = LKPKEOCIFAI.KPOFKNJGCFK.GetDataById(CS_0024_003C_003E8__locals58.themeData.APLNPAKBEMJ);
				CS_0024_003C_003E8__locals58.storeId = cICEIHNEBKK?.BBHADLCJJBB ?? 0;
				lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE(CS_0024_003C_003E8__locals58.storeId);
				CS_0024_003C_003E8__locals58.priceType = lDLDDKKCPLH?.LCHJEDDDPLP ?? 0;
			}
			if (lDLDDKKCPLH == null)
			{
				NPAOGFIAJIO = false;
			}
			else
			{
				bool flag = lDLDDKKCPLH.KGDOJPLMHGN();
				if (CS_0024_003C_003E8__locals58.isColor && cICEIHNEBKK != null)
				{
					bool flag2 = true;
					foreach (uint item in cICEIHNEBKK.EJPAFNHIGIC)
					{
						LDLDDKKCPLH lDLDDKKCPLH2 = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE(item);
						if (lDLDDKKCPLH2 != null && lDLDDKKCPLH2.KGDOJPLMHGN())
						{
							flag2 = false;
							break;
						}
					}
					NPAOGFIAJIO = !flag2;
				}
				else if (!flag)
				{
					NPAOGFIAJIO = false;
				}
			}
			CIDOACFHBGK(() =>
			{
				Singleton<ELCLECKEIGP>.Instance.MBMBOKOMPKM(CS_0024_003C_003E8__locals58.storeId, CS_0024_003C_003E8__locals58.priceType, CS_0024_003C_003E8__locals58.isColor);
			});
			PGMICLOJNPP(() =>
			{
				PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(802234), CS_0024_003C_003E8__locals58.themeData?.FFDHEHBMLEA?.EFBNCCHMFCE ?? ""));
			});
			break;
		}
		case 2u:
		{
			PBIPOBCLHIB CS_0024_003C_003E8__locals54 = new PBIPOBCLHIB();
			CS_0024_003C_003E8__locals54.CS_0024_003C_003E8__locals2 = CS_0024_003C_003E8__locals42;
			ABDLOMMOLAJ(HOMJKCMHFCE.OEFJKLGKDEC(802236));
			uint num2 = CS_0024_003C_003E8__locals54.CS_0024_003C_003E8__locals2.subIdOrCount;
			uint kMAEHLLIODO = NJOKENDKNJG.BBHADLCJJBB;
			HALIBMEIGFH dataById = LKPKEOCIFAI.IHHMNNLBKKK.GetDataById(num2);
			if (dataById != null && dataById.CBNANIEIDMO.Count > 1)
			{
				foreach (uint item2 in dataById.CBNANIEIDMO)
				{
					CONDFODNIPL dataById2 = LKPKEOCIFAI.HENHKMNDKJH.GetDataById(item2);
					if (dataById2.EJAINCBCOHJ != 0)
					{
						IJEHGAEGIOK = dataById2.EJAINCBCOHJ;
						break;
					}
				}
			}
			if (IJEHGAEGIOK != 0)
			{
				kMAEHLLIODO = LKPKEOCIFAI.KPOFKNJGCFK.GetDataById(IJEHGAEGIOK)?.BBHADLCJJBB ?? 0;
			}
			LGKMAACCKOO cDIPFANGEPI = ((IJEHGAEGIOK != 0) ? LGKMAACCKOO.LobbyFurnitureSuit : LGKMAACCKOO.LobbyFurniture);
			CS_0024_003C_003E8__locals54.capturedThemeId = IJEHGAEGIOK;
			IMCDHJIMNNJ(CS_0024_003C_003E8__locals54.CS_0024_003C_003E8__locals2.furnitureId, kMAEHLLIODO, cDIPFANGEPI, CS_0024_003C_003E8__locals54.capturedThemeId == 0, () =>
			{
				if (CS_0024_003C_003E8__locals54.capturedThemeId != 0)
				{
					CICEIHNEBKK dataById3 = LKPKEOCIFAI.KPOFKNJGCFK.GetDataById(CS_0024_003C_003E8__locals54.capturedThemeId);
					PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(802234), dataById3?.FFDHEHBMLEA?.EFBNCCHMFCE ?? ""));
				}
				else
				{
					PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(802234), CS_0024_003C_003E8__locals54.CS_0024_003C_003E8__locals2._003C_003E4__this.KALNHGJOJMF(CS_0024_003C_003E8__locals54.CS_0024_003C_003E8__locals2.subIdOrCount)));
				}
			});
			break;
		}
		case 3u:
		{
			ABDLOMMOLAJ(HOMJKCMHFCE.OEFJKLGKDEC(802236));
			uint num = NJOKENDKNJG?.BBHADLCJJBB ?? 0;
			if (num == 0)
			{
				num = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(CS_0024_003C_003E8__locals42.furnitureId).BBHADLCJJBB;
			}
			IMCDHJIMNNJ(CS_0024_003C_003E8__locals42.furnitureId, num, LGKMAACCKOO.LobbyFurniture, KJLALOAAHME: true, () =>
			{
				if (CS_0024_003C_003E8__locals42.furnitureOutfitId != 0)
				{
					PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(802234), CS_0024_003C_003E8__locals42._003C_003E4__this.NGIBMCGHICO(CS_0024_003C_003E8__locals42.furnitureOutfitId)));
				}
				else
				{
					PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(802234), CS_0024_003C_003E8__locals42._003C_003E4__this.GEFAELHPGOC(CS_0024_003C_003E8__locals42.furnitureId, ELCLECKEIGP.PPLMNCFPKGC(CS_0024_003C_003E8__locals42.furnitureId))));
				}
			});
			break;
		}
		}
	}

	private void ABDLOMMOLAJ(string EFBNCCHMFCE)
	{
		BJPIAGJNFNL.text = EFBNCCHMFCE;
	}

	public void JBBKKCLMIIL(bool HAGLNLAFGNA)
	{
		IDDJBBAKIBJ = HAGLNLAFGNA;
	}

	public void CDCENFMPOGC(uint FGGOFDJBDKM, Action JJKNCOLEFOO)
	{
		if (!Singleton<KCCEOAPFOEH>.Instance.AOEHMNIPLBF(FGGOFDJBDKM))
		{
			PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(810064), LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(FGGOFDJBDKM)?.NAIMIILIFKG?.EFBNCCHMFCE ?? ""));
		}
		else
		{
			Singleton<JAFOLEPKFME>.Instance.JIMDLBGOBOB(FGGOFDJBDKM, KPOADNAGJPC: true, JJKNCOLEFOO);
		}
	}

	private void CCADLENELII(Action JJKNCOLEFOO)
	{
		IGFNMHLMLHL = JJKNCOLEFOO;
	}

	private void PMMFKNPHHJP()
	{
		NPAOGFIAJIO = false;
		DPPFCHJHLML = false;
		KHOBGCPEBAF = false;
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	private int KGBMKOBJPKC(ELCLECKEIGP.POPDFBCHMBE PAPJDGEPNMB, uint KIDDJNFEBPH, out JPDLJNFEKLM OLLDALMLMJI, uint CENHJMAEOJF = 0u, uint GGEOGMCOIEK = 0u, List<uint> PNGGKDBLDFB = null, uint FCPGFIFHLFO = 0u)
	{
		OLLDALMLMJI = new JPDLJNFEKLM();
		uint num = (((PNGGKDBLDFB?.Count ?? 0) > 0) ? PNGGKDBLDFB.get_Item(0) : 0u);
		switch (PAPJDGEPNMB)
		{
		case ELCLECKEIGP.POPDFBCHMBE.HandMade:
		case ELCLECKEIGP.POPDFBCHMBE.Exhibition:
			LOIBFELKMBB(PNGGKDBLDFB, out OLLDALMLMJI);
			if (num != 0 && GIDAIDHJBFI.GFEHCIGFCBH(num))
			{
				return GIDAIDHJBFI.CPLCFENBPGG(num);
			}
			return Math.Max(0, OLLDALMLMJI.JNMBCMFDCOD - OLLDALMLMJI.HGBEFBNFAFI - OLLDALMLMJI.OIGJJPIEEEC - OLLDALMLMJI.MBACHBGPDGK) + OLLDALMLMJI.HDKJLNBLHAO;
		case ELCLECKEIGP.POPDFBCHMBE.ExhibitionWallPaper:
			if (!Singleton<BJMKLHLNMJL>.Instance.PKDFMFKJBBC(133u, KIDDJNFEBPH))
			{
				return 0;
			}
			return 1;
		case ELCLECKEIGP.POPDFBCHMBE.Photo:
			if (!LKPKEOCIFAI.JBDODGGDMAE.GetDataById(1L).BJHIGAPDGBP.Contains(KIDDJNFEBPH) || !Singleton<AccountNetCmdHandler>.Instance.CFDEADGEOLG(KIDDJNFEBPH))
			{
				return 0;
			}
			return 1;
		case ELCLECKEIGP.POPDFBCHMBE.StickerTotal:
			return (int)CENHJMAEOJF;
		case ELCLECKEIGP.POPDFBCHMBE.Furniture:
			if (KIDDJNFEBPH != 0 && GGEOGMCOIEK != 0)
			{
				if (FCPGFIFHLFO != 0)
				{
					LEHLFIHMDPK dataById = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(FCPGFIFHLFO);
					if (dataById != null && dataById.ICHENGEAMGJ != 0 && dataById.CICBJAGANKJ != 0)
					{
						int num2 = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById.CICBJAGANKJ, 0L);
						int num3 = Singleton<ELCLECKEIGP>.Instance.MFIELALHFNE(FCPGFIFHLFO, ILEKFOPKPNK);
						return Math.Max(0, num2 - num3);
					}
				}
				else if (KIDDJNFEBPH == 1 && CENHJMAEOJF != 0)
				{
					if (HLDPIBGDCKG(CENHJMAEOJF) <= 0)
					{
						return 0;
					}
					return 1;
				}
				return 1;
			}
			if (FCPGFIFHLFO != 0)
			{
				LEHLFIHMDPK dataById2 = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(FCPGFIFHLFO);
				if (dataById2 != null && dataById2.ICHENGEAMGJ != 0 && dataById2.CICBJAGANKJ != 0)
				{
					int num4 = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById2.CICBJAGANKJ, 0L);
					int num5 = Singleton<ELCLECKEIGP>.Instance.MFIELALHFNE(FCPGFIFHLFO, ILEKFOPKPNK);
					return Math.Max(0, num4 - num5);
				}
			}
			else if (KIDDJNFEBPH == 1 && CENHJMAEOJF != 0)
			{
				if (HLDPIBGDCKG(CENHJMAEOJF) <= 0)
				{
					return 0;
				}
				return 1;
			}
			break;
		}
		return 0;
	}

	private (bool isLack, string name) NEIFMDFFJIG(List<uint> PNGGKDBLDFB, int BLCLOBPBEPG, JPDLJNFEKLM OLLDALMLMJI, ELCLECKEIGP.POPDFBCHMBE PAPJDGEPNMB)
	{
		APCOBIGHADI CS_0024_003C_003E8__locals68 = new APCOBIGHADI();
		CS_0024_003C_003E8__locals68._003C_003E4__this = this;
		CS_0024_003C_003E8__locals68.handmadeNumSet = OLLDALMLMJI;
		CS_0024_003C_003E8__locals68.type = PAPJDGEPNMB;
		if (PNGGKDBLDFB.Count <= 0)
		{
			return (isLack: true, name: string.Empty);
		}
		CS_0024_003C_003E8__locals68.sample = null;
		CS_0024_003C_003E8__locals68.targetCode = PNGGKDBLDFB.get_Item(0);
		bool flag = GIDAIDHJBFI.EKHJNMNELMB(CS_0024_003C_003E8__locals68.targetCode);
		uint num;
		if (flag)
		{
			CS_0024_003C_003E8__locals68.handmadeItemId = GIDAIDHJBFI.LCEHHEKEEDI(CS_0024_003C_003E8__locals68.targetCode);
			num = 0u;
			CS_0024_003C_003E8__locals68.sample = new JNJGMKLLICE();
		}
		else
		{
			CS_0024_003C_003E8__locals68.sample = new JNJGMKLLICE();
			CS_0024_003C_003E8__locals68.sample.KADCAENJOCG(CS_0024_003C_003E8__locals68.targetCode);
			CS_0024_003C_003E8__locals68.handmadeItemId = CS_0024_003C_003E8__locals68.sample.HFECNFHCGGM;
			num = CS_0024_003C_003E8__locals68.sample.HGDCIDANMCL;
		}
		CS_0024_003C_003E8__locals68.handmadeData = LKPKEOCIFAI.AKBPJDNDBLC.GetDataById(CS_0024_003C_003E8__locals68.handmadeItemId);
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(CS_0024_003C_003E8__locals68.handmadeData?.OIAPNLFMIFI ?? 0);
		bool flag2 = false;
		if (GIDAIDHJBFI.EKHJNMNELMB(CS_0024_003C_003E8__locals68.targetCode))
		{
			uint dIFPDBHBDAA = GIDAIDHJBFI.AHCLGAMHKIG(CS_0024_003C_003E8__locals68.targetCode);
			flag2 = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(ELCLECKEIGP.CHHIPDJJENF(dIFPDBHBDAA), MDNIILLFDAD: false, 0L) < BLCLOBPBEPG;
		}
		else
		{
			flag2 = CS_0024_003C_003E8__locals68.handmadeNumSet.JNMBCMFDCOD < BLCLOBPBEPG;
		}
		if (flag2)
		{
			CNMMKFNGAMN cNMMKFNGAMN = CS_0024_003C_003E8__locals68.handmadeData;
			NPAOGFIAJIO = cNMMKFNGAMN != null && cNMMKFNGAMN.BBHADLCJJBB != 0;
			ABDLOMMOLAJ(HOMJKCMHFCE.OEFJKLGKDEC(802236));
			CIDOACFHBGK(() =>
			{
				CS_0024_003C_003E8__locals68._003C_003E4__this.BGFJDPJKJDF(0u, CS_0024_003C_003E8__locals68.handmadeData?.BBHADLCJJBB ?? 0, LGKMAACCKOO.HandmadeItem);
			});
			KNAIGCBJANK = DEEBODEDACP;
			return (isLack: true, name: dataById?.LOFOELMBDBM?.EFBNCCHMFCE ?? "");
		}
		uint FCPGFIFHLFO = num;
		if (flag && FCPGFIFHLFO == 0)
		{
			GIDAIDHJBFI.NCAAAHHOJFC(CS_0024_003C_003E8__locals68.handmadeItemId, out FCPGFIFHLFO);
		}
		if (FCPGFIFHLFO != 0)
		{
			DFKHKLFKBDF CS_0024_003C_003E8__locals51 = new DFKHKLFKBDF();
			CS_0024_003C_003E8__locals51.fData = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(FCPGFIFHLFO);
			if (CS_0024_003C_003E8__locals51.fData != null && !((CS_0024_003C_003E8__locals51.fData.ICHENGEAMGJ == 0) ? Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(FCPGFIFHLFO) : (CS_0024_003C_003E8__locals51.fData.CICBJAGANKJ != 0 && Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(CS_0024_003C_003E8__locals51.fData.CICBJAGANKJ, 0L) > 0)))
			{
				NPAOGFIAJIO = false;
				KNAIGCBJANK = () =>
				{
					PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(802234), CS_0024_003C_003E8__locals51.fData.JOAPNCJEPOL.EFBNCCHMFCE));
				};
				return (isLack: true, name: dataById?.LOFOELMBDBM?.EFBNCCHMFCE ?? "");
			}
		}
		int num2 = (flag ? PNGGKDBLDFB.Count : CS_0024_003C_003E8__locals68.handmadeNumSet.OFDFHMCJLJE.Count);
		int num3 = (flag ? GIDAIDHJBFI.CPLCFENBPGG(CS_0024_003C_003E8__locals68.targetCode) : CS_0024_003C_003E8__locals68.handmadeNumSet.MOAPPNEMJEO);
		bool flag3 = num2 > 0 && num3 < num2;
		if (flag3 && CS_0024_003C_003E8__locals68.handmadeData != null)
		{
			if (flag)
			{
				if (ILBHBELPGNP)
				{
					NPAOGFIAJIO = false;
					DPPFCHJHLML = true;
				}
				KNAIGCBJANK = EBDHBLEPFOB;
				CCADLENELII(() =>
				{
					CNMMKFNGAMN dataById2 = LKPKEOCIFAI.AKBPJDNDBLC.GetDataById(CS_0024_003C_003E8__locals68.handmadeItemId);
					if (dataById2 != null && Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(dataById2.OIAPNLFMIFI, MDNIILLFDAD: false, 0L) > 0)
					{
						EHHOIKPPCHM hMMAMFGIOOA = Singleton<OCOKBDONLOK>.Instance.GLHIMIIJCPH(CS_0024_003C_003E8__locals68.handmadeItemId, CS_0024_003C_003E8__locals68._003C_003E4__this.ILEKFOPKPNK);
						Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyOrnamentChangeDialog, new KGHFDNJDFGA.NGNIEJMMAJH
						{
							HMMAMFGIOOA = hMMAMFGIOOA,
							EKNGGLBKLLF = (JKJKJPEBPNI selectItem) =>
							{
								if (selectItem != null)
								{
									if (selectItem.OONGCLNHDEF != null)
									{
										ALPGMFELLNJ.COIJHPEFCPJ.DENNMIOOFHH oIAPNLFMIFI = new ALPGMFELLNJ.COIJHPEFCPJ.DENNMIOOFHH
										{
											IDCDOBMGOKG = selectItem.OONGCLNHDEF.FGGOFDJBDKM,
											EEKPIJAHOFK = selectItem.OONGCLNHDEF.FGCKOBMEKBH
										};
										Singleton<JAFOLEPKFME>.Instance.BIBJADDAENJ(oIAPNLFMIFI);
									}
									else if (selectItem.GFPGKNCAMCO != null)
									{
										FFOKLPLMDBJ fFOKLPLMDBJ = Singleton<ELCLECKEIGP>.Instance.PEJCGLEIAJI(selectItem.GFPGKNCAMCO.NDOJOCLFNJM);
										if (fFOKLPLMDBJ != null)
										{
											Singleton<JAFOLEPKFME>.Instance.GHELDCDKOHB(fFOKLPLMDBJ);
										}
									}
									else if (selectItem.GOGLPAPGJHL != null)
									{
										JNJGMKLLICE jNJGMKLLICE = Singleton<ELCLECKEIGP>.Instance.PIKIHLEAHAE(selectItem.GOGLPAPGJHL.NDOJOCLFNJM);
										if (jNJGMKLLICE != null)
										{
											Singleton<JAFOLEPKFME>.Instance.EBKKIKEMKBE(jNJGMKLLICE);
										}
									}
									else if (selectItem.EINHBLHMABM != null)
									{
										Singleton<JAFOLEPKFME>.Instance?.COKECCCMNEA(selectItem.EINHBLHMABM.KGKGMBEKGAO);
										MonoSingleton<LobbyHelper>.IMEHFOJFKKB?.ADJEOKOGJNC();
									}
									if (CS_0024_003C_003E8__locals68.targetCode != 0)
									{
										GIDAIDHJBFI.HGJOMHCOLPO.set_Item(CS_0024_003C_003E8__locals68.targetCode, GIDAIDHJBFI.CPLCFENBPGG(CS_0024_003C_003E8__locals68.targetCode) + 1);
										GIDAIDHJBFI.IFJAPFKFFPI.Add(GIDAIDHJBFI.AHCLGAMHKIG(CS_0024_003C_003E8__locals68.targetCode));
									}
									CS_0024_003C_003E8__locals68._003C_003E4__this.IAMAOIKPIGO();
									Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<GIDAIDHJBFI>(LODPNJFOIBN.UILobbyProjectImportDialog)?.HDLEOHFHKHH();
									Singleton<MessageSystemEx>.Instance.SendMessage(41803u);
									PDOCNHDPILG.MEHAAEBGLAJ(823049);
								}
							},
							NCAECGHGNMO = CS_0024_003C_003E8__locals68._003C_003E4__this.ILEKFOPKPNK,
							GCBGFNMMGJC = true
						});
					}
				});
			}
			else if (ILBHBELPGNP && CS_0024_003C_003E8__locals68.handmadeNumSet.OFDFHMCJLJE.Count > 0 && CS_0024_003C_003E8__locals68.handmadeNumSet.MOAPPNEMJEO < CS_0024_003C_003E8__locals68.handmadeNumSet.OFDFHMCJLJE.Count)
			{
				ICDMIJMLKHG CS_0024_003C_003E8__locals62 = new ICDMIJMLKHG();
				CS_0024_003C_003E8__locals62.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals68;
				CS_0024_003C_003E8__locals62.handmadeItemData = Singleton<OCOKBDONLOK>.Instance.AHFJGHKCOEB(CS_0024_003C_003E8__locals62.CS_0024_003C_003E8__locals1.handmadeItemId);
				NPAOGFIAJIO = false;
				DPPFCHJHLML = true;
				KNAIGCBJANK = EBDHBLEPFOB;
				CCADLENELII(() =>
				{
					KMHBKOLBANI CS_0024_003C_003E8__locals83 = new KMHBKOLBANI();
					CS_0024_003C_003E8__locals83.CS_0024_003C_003E8__locals2 = CS_0024_003C_003E8__locals62;
					CNMMKFNGAMN dataById2 = LKPKEOCIFAI.AKBPJDNDBLC.GetDataById(CS_0024_003C_003E8__locals62.CS_0024_003C_003E8__locals1.handmadeItemId);
					if (dataById2 != null && Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(dataById2.OIAPNLFMIFI, MDNIILLFDAD: false, 0L) > 0)
					{
						CS_0024_003C_003E8__locals83.roomMgr = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr;
						Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyOrnamentChangeDialog, new KGHFDNJDFGA.NGNIEJMMAJH
						{
							HMMAMFGIOOA = CS_0024_003C_003E8__locals62.handmadeItemData,
							EKNGGLBKLLF = (JKJKJPEBPNI selectItem) =>
							{
								if (selectItem == null)
								{
									LoggerHelper.Info("[UILobbyProjectImportContentItem] _OnOrnamentChangeSelect: selectItem is null");
								}
								else if (CS_0024_003C_003E8__locals83.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.handmadeNumSet.OFDFHMCJLJE.Count == 0)
								{
									LoggerHelper.Info("[UILobbyProjectImportContentItem] handmade 没有需要替换的点位");
								}
								else
								{
									KeyValuePair<uint, uint> keyValuePair = CS_0024_003C_003E8__locals83.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.handmadeNumSet.OFDFHMCJLJE.First();
									uint key = keyValuePair.Key;
									uint value = keyValuePair.Value;
									JNJGMKLLICE jNJGMKLLICE = new JNJGMKLLICE();
									jNJGMKLLICE.KADCAENJOCG(value);
									if (CS_0024_003C_003E8__locals83.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.type != ELCLECKEIGP.POPDFBCHMBE.Exhibition)
									{
										JPHIEDAEGFF jPHIEDAEGFF = CS_0024_003C_003E8__locals83.roomMgr?.JBFBJMNODFO(key);
										if (jPHIEDAEGFF != null)
										{
											CS_0024_003C_003E8__locals83.roomMgr.GCPEAJFMMLN(jPHIEDAEGFF, CS_0024_003C_003E8__locals83.CS_0024_003C_003E8__locals2.handmadeItemData, jPHIEDAEGFF.DBNGLMKAAJJ);
										}
										else
										{
											CS_0024_003C_003E8__locals83.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.FKCMCNJMOMK(jNJGMKLLICE.IDCDOBMGOKG, key, CS_0024_003C_003E8__locals83.CS_0024_003C_003E8__locals2.handmadeItemData);
										}
									}
									CS_0024_003C_003E8__locals83.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.BGIGLPMNICK(CS_0024_003C_003E8__locals83.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.type, selectItem, jNJGMKLLICE, key, () =>
									{
										PDOCNHDPILG.MEHAAEBGLAJ(823049);
										CS_0024_003C_003E8__locals83.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.IAMAOIKPIGO();
										if (CS_0024_003C_003E8__locals83.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.targetCode != 0)
										{
											if (GIDAIDHJBFI.KOIFBCNJMHK(CS_0024_003C_003E8__locals83.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.targetCode))
											{
												GIDAIDHJBFI.JJLHPMKOBMP.set_Item(CS_0024_003C_003E8__locals83.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.targetCode, 1);
											}
											else
											{
												GIDAIDHJBFI.GKDCHDAEGIC.set_Item(CS_0024_003C_003E8__locals83.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.targetCode, 1);
											}
										}
										Singleton<MessageSystemEx>.Instance.SendMessage(41803u);
										LoggerHelper.Info("[UILobbyProjectImportContentItem] _OnOrnamentChangeSelect: ornament replaced successfully");
									});
									LoggerHelper.Info("[UILobbyProjectImportContentItem] _OnOrnamentChangeSelect: try ornament replaced ... ");
								}
							},
							NCAECGHGNMO = CS_0024_003C_003E8__locals62.CS_0024_003C_003E8__locals1.sample.IDCDOBMGOKG,
							GCBGFNMMGJC = true
						});
					}
				});
			}
		}
		if (!flag3 && flag && GIDAIDHJBFI.PGJOJGCIBLB(CS_0024_003C_003E8__locals68.handmadeItemId, out var EDJANKAELHB) && EDJANKAELHB != 0)
		{
			OEFHPOBJMMJ CS_0024_003C_003E8__locals63 = new OEFHPOBJMMJ();
			CS_0024_003C_003E8__locals63.parentFData = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(EDJANKAELHB);
			if (CS_0024_003C_003E8__locals63.parentFData != null && !((CS_0024_003C_003E8__locals63.parentFData.ICHENGEAMGJ == 0) ? Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(EDJANKAELHB) : (CS_0024_003C_003E8__locals63.parentFData.CICBJAGANKJ != 0 && Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(CS_0024_003C_003E8__locals63.parentFData.CICBJAGANKJ, 0L) > 0)))
			{
				NPAOGFIAJIO = false;
				KNAIGCBJANK = () =>
				{
					PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(802234), CS_0024_003C_003E8__locals63.parentFData.JOAPNCJEPOL.EFBNCCHMFCE));
				};
				return (isLack: true, name: dataById?.LOFOELMBDBM?.EFBNCCHMFCE ?? "");
			}
		}
		return (isLack: flag3, name: dataById?.LOFOELMBDBM?.EFBNCCHMFCE ?? "");
	}

	private void DPDJAIOHBHO(string LOFOELMBDBM)
	{
		DCLHIBHKHKB.text = LOFOELMBDBM;
	}

	public void OHFINPJHGHO()
	{
		IFNDIHHLDGD();
		GBBFIMIHGKC();
	}

	private void BGFJDPJKJDF(uint FCPGFIFHLFO, uint KMAEHLLIODO, LGKMAACCKOO CDIPFANGEPI, bool KJLALOAAHME = true, bool LMGINPCJAEN = true)
	{
		LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE(KMAEHLLIODO);
		if (lDLDDKKCPLH != null)
		{
			if (FCPGFIFHLFO != 0)
			{
				uint num = ELCLECKEIGP.PPLMNCFPKGC(FCPGFIFHLFO);
				bool pOGJDLICPKC = (LKPKEOCIFAI.KPOFKNJGCFK.GetDataById(num)?.APLNPAKBEMJ ?? 0) != 0;
				Singleton<ELCLECKEIGP>.Instance.MBMBOKOMPKM(KMAEHLLIODO, lDLDDKKCPLH.LCHJEDDDPLP, pOGJDLICPKC);
			}
			else
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreChrSkinBuyDialog, new DPAHFGLAJGK.KMCOJAJKKKK(KMAEHLLIODO, lDLDDKKCPLH.LCHJEDDDPLP, CDIPFANGEPI)
				{
					LMGINPCJAEN = LMGINPCJAEN,
					KJLALOAAHME = KJLALOAAHME,
					DMJGDBFFNEC = true
				});
			}
		}
	}

	private static void EBDHBLEPFOB()
	{
		PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(810183));
	}

	public string KALNHGJOJMF(uint GDMIIBJCHPI)
	{
		IHDMGCPOKLN dataById = LKPKEOCIFAI.IGOLFCOGOJG.GetDataById(GDMIIBJCHPI);
		return LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(dataById.CICBJAGANKJ)?.LOFOELMBDBM?.EFBNCCHMFCE ?? "";
	}

	[CompilerGenerated]
	private void KHIGFELGJJJ(GameObject BPHHALPPCME)
	{
		IGFNMHLMLHL?.Invoke();
	}

	private static void DEEBODEDACP()
	{
		PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(40112));
	}

	public void LIGEKHLIBHL(bool HAGLNLAFGNA)
	{
		OEDLBAHOGDB = HAGLNLAFGNA;
		IFNDIHHLDGD();
	}

	private string IIHMHLHNKBO(ELCLECKEIGP.POPDFBCHMBE PAPJDGEPNMB, uint KIDDJNFEBPH, uint PKAMHGBFIGN, uint MEEGAMLHBND, uint FCPGFIFHLFO, uint IJEHGAEGIOK)
	{
		switch (PAPJDGEPNMB)
		{
		case ELCLECKEIGP.POPDFBCHMBE.ExhibitionWallPaper:
			return LKPKEOCIFAI.KLEDGHPGDFA.GetDataById(KIDDJNFEBPH)?.LOFOELMBDBM?.EFBNCCHMFCE ?? "";
		case ELCLECKEIGP.POPDFBCHMBE.Photo:
			return LKPKEOCIFAI.CGBMHPKFHMB.GetDataById(KIDDJNFEBPH)?.LOFOELMBDBM?.EFBNCCHMFCE ?? "";
		case ELCLECKEIGP.POPDFBCHMBE.StickerTotal:
			if (CCPONMNMFOB)
			{
				IHLIMPKMAMA dataById2 = LKPKEOCIFAI.JHDPPJJBEMI.GetDataById(KIDDJNFEBPH);
				uint num = ((dataById2 != null && dataById2.PAPJDGEPNMB == 3) ? dataById2.CICBJAGANKJ : (dataById2?.IGODHGLMPKI ?? 0));
				return LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num)?.LOFOELMBDBM?.EFBNCCHMFCE ?? HOMJKCMHFCE.OEFJKLGKDEC(802227);
			}
			return LKPKEOCIFAI.NJEKINPNADM.GetDataById(KIDDJNFEBPH)?.NBEKPDPHAOP?.EFBNCCHMFCE ?? HOMJKCMHFCE.OEFJKLGKDEC(802227);
		case ELCLECKEIGP.POPDFBCHMBE.Furniture:
			switch (KIDDJNFEBPH)
			{
			case 0u:
			{
				LEHLFIHMDPK dataById = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(FCPGFIFHLFO);
				if (dataById != null && dataById.ICHENGEAMGJ != 0)
				{
					return dataById.JOAPNCJEPOL.EFBNCCHMFCE;
				}
				return MMOPGDOOPKM(PKAMHGBFIGN);
			}
			case 1u:
				return ELCLECKEIGP.MMFLCMAPILB(PKAMHGBFIGN);
			case 2u:
				if (IJEHGAEGIOK != 0)
				{
					return LKPKEOCIFAI.KPOFKNJGCFK.GetDataById(IJEHGAEGIOK)?.FFDHEHBMLEA?.EFBNCCHMFCE ?? "";
				}
				return NGIBMCGHICO(MEEGAMLHBND);
			case 3u:
				if (MEEGAMLHBND != 0)
				{
					return NGIBMCGHICO(MEEGAMLHBND);
				}
				return GEFAELHPGOC(FCPGFIFHLFO, ELCLECKEIGP.PPLMNCFPKGC(FCPGFIFHLFO));
			default:
				return "";
			}
		default:
			_ = 3;
			break;
		case ELCLECKEIGP.POPDFBCHMBE.HandMade:
			break;
		}
		return "";
	}

	private void GBBFIMIHGKC()
	{
		ENCCFEDPOCM.SetBool(BDMONFBEOJO, !KHOBGCPEBAF);
	}

	private void CIDOACFHBGK(Action JJKNCOLEFOO)
	{
		EGLALKOOAON = JJKNCOLEFOO;
	}

	public (int, int) DAEMAIHIPAL(uint BBPOMKOCLFP, uint JFDMLLBJPEB, uint GGEOGMCOIEK, uint ANMNDKFBGLL, uint FCPGFIFHLFO, bool PPKJGPHDGAL, int BLCLOBPBEPG = 1, int PLLJABFAOLP = -1)
	{
		return PKBKGFGNFBL(ELCLECKEIGP.POPDFBCHMBE.Furniture, BBPOMKOCLFP, BLCLOBPBEPG, JFDMLLBJPEB, GGEOGMCOIEK, ANMNDKFBGLL, FCPGFIFHLFO, null, PPKJGPHDGAL, BCMPGLDKLNO: false, PLLJABFAOLP);
	}

	private void PGMICLOJNPP(Action JJKNCOLEFOO)
	{
		KNAIGCBJANK = JJKNCOLEFOO;
	}

	[CompilerGenerated]
	private void BLCDDCONKMC(GameObject BPHHALPPCME)
	{
		EGLALKOOAON?.Invoke();
	}
}
