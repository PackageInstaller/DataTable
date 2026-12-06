using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AVG3DSystem;
using CommonFrameWork;
using DG.Tweening;
using GF2.Message;
using GF2.UI;
using Lobby.World;
using LogEngine;
using SuperScrollView;
using UI._3DModel.FurnitureShowScene;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CJEECKCOALA : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public struct GIFIECIOHNA
	{
		public uint JFFHGMLMFFD;

		public uint HDMALLJCHOM;
	}

	public enum EFGHMMGEKOK
	{
		BuildRoom = 1,
		CleanPart
	}

	[CompilerGenerated]
	private sealed class DGFLBGPGBOO
	{
		public uint roomId;

		public DGFLBGPGBOO()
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

		internal void APFMGPFKEPF()
		{
			Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.RoomAllDynamicFurnitureLoaded, DFKMMPNMDGC);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.PLAKOPLDFLN(roomId);
		}
	}

	[CompilerGenerated]
	private sealed class ADLDDKLKDHE
	{
		public CJEECKCOALA _003C_003E4__this;

		public uint roomId;

		public ADLDDKLKDHE()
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

		internal void MHHADPKLIEC()
		{
			_003C_003E4__this.GDMPPKCOGAC(_003C_003E4__this.NJDLGIAADNE, OLNJLCGMCGL: false);
			_003C_003E4__this.NJDLGIAADNE = null;
			_003C_003E4__this.NJDNBOACFCK();
			_003C_003E4__this.KIBMEOJOHEF = false;
			_003C_003E4__this.GCNJGAJAKAJ = (int)roomId;
			if (roomId != 109 && _003C_003E4__this.APAOBDAILMD)
			{
				Singleton<FBMILMFLJFI>.Instance.FGHOGDJMLMJ(OPAIOHOAACK.Lobby);
				_003C_003E4__this.APAOBDAILMD = false;
			}
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.PLAKOPLDFLN(roomId);
		}
	}

	[CompilerGenerated]
	private sealed class IHICBPAAGKA
	{
		public DNJBEJGCEKM message;

		public CJEECKCOALA _003C_003E4__this;

		public IHICBPAAGKA()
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

		internal void OOEGBNGFMGO()
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.AEFKHIBNIHM.OBOONDNMPED<DIHHPLJBMMC>(false);
			NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById((uint)message.NGKDJOAJPGD);
			_003C_003E4__this.IFGAEMLHLFL.OPADFCOKLIM = new Vector3((float)dataById.NBGEMHEBIJO[0], (float)dataById.NBGEMHEBIJO[1], (float)dataById.NBGEMHEBIJO[2]);
			_003C_003E4__this.IFGAEMLHLFL.NHOLIFGCJGI = new Vector3((float)dataById.AFIFDOPFHNK[0], (float)dataById.AFIFDOPFHNK[1], (float)dataById.AFIFDOPFHNK[2]);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.BCHKHEDHPCK(_003C_003E4__this.IFGAEMLHLFL);
			_003C_003E4__this.KIBMEOJOHEF = true;
			_003C_003E4__this.PFBGJEBGPBC((uint)message.NGKDJOAJPGD, BOJOOIHEPLA: true);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.DMEFFBKPJNO(KGLHBNLBMMA: false);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FCHGPGONDMM(HAMJCPFIONN: false);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.AMMNNADFPOD(KGLHBNLBMMA: false);
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.4f, null, Ease.Linear, EECHJBEKAJE: false);
			_003C_003E4__this.GCNJGAJAKAJ = -1;
			_003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: true);
		}
	}

	[CompilerGenerated]
	private sealed class ACOMMAGKGNF
	{
		public NGGBAOMODNK roomData;

		public CJEECKCOALA _003C_003E4__this;

		internal void IKEFHLAPDDE(int errorCode)
		{
			if (errorCode == -1000001)
			{
				_003C_003E4__this.AGMMACCKCEI = false;
				string lABKAEMLGPH = HOMJKCMHFCE.OEFJKLGKDEC(800418, roomData.FCHEDIPLFHF.EFBNCCHMFCE);
				GJKELFNADJN.BEBHKHNHPJM lCHDHKPOFMB = new GJKELFNADJN.BEBHKHNHPJM
				{
					GOKAKGKOBEB = GJKELFNADJN.BFIKAEIDBMH.Building,
					LABKAEMLGPH = lABKAEMLGPH,
					JFPNLPHGMGC = _003C_003E4__this.BBINCNLMKKN
				};
				_003C_003E4__this.KNLOEPNJDIK.SetTrigger("FadeOut");
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyLoadingSPanel, lCHDHKPOFMB, 0u, KOOODOBOGBA.OFPKOLFGBEM.Default, null, () =>
				{
					_003C_003E4__this.GMLMLIMEJAI(NECKPKCEBJM: false, _003C_003E4__this.PLNDEKDFFBJ);
				});
				_003C_003E4__this.LNKJOCFHAKK = true;
				Singleton<MessageSystemEx>.Instance.SendMessage(301099u, null, _003C_003E4__this.JFFHGMLMFFD);
			}
		}

		public ACOMMAGKGNF()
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
	private sealed class OMPLFMBIDMA
	{
		public POAKFPDCHCF partData;

		public uint partId;

		public CJEECKCOALA _003C_003E4__this;

		internal void ACDGMFPMOCH(int errorCode)
		{
			if (errorCode == -1000001)
			{
				CGBMGEDJEOK.GIHGGCIHBLK(1020692);
				bool fKLGJMMHDNG = false;
				_003C_003E4__this.AGMMACCKCEI = false;
				_003C_003E4__this.PKDLOJGFJBH(partData);
				if (Singleton<KCCEOAPFOEH>.Instance.MLKJCANDMGC.MKBACBHADCP && Singleton<KCCEOAPFOEH>.Instance.MLKJCANDMGC.CGHFLKCLPIG != 0 && !Singleton<KCCEOAPFOEH>.Instance.APCHLAOOHJO)
				{
					fKLGJMMHDNG = true;
				}
				_003C_003E4__this.NFANGJBPCIE();
				_003C_003E4__this.ICJNOIMEEJK(partData, fKLGJMMHDNG);
				Singleton<EEDEOLNDCFF>.Instance.ALOPDGAHIGG();
				Singleton<MessageSystemEx>.Instance.SendMessage(301099u, null, partId);
			}
			_003C_003E4__this.NPEFOAMKMLA(partData, OLNJLCGMCGL: false);
		}

		public OMPLFMBIDMA()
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
	private sealed class CIENMBBLEMC
	{
		public int count;

		public bool isUpdate;

		public CJEECKCOALA _003C_003E4__this;

		public Action _003C_003E9__3;

		public Action<object> _003C_003E9__1;

		public Action<object> _003C_003E9__2;

		public Action _003C_003E9__0;

		internal void IGNBMPNOJDK(object data)
		{
			_003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: true);
			_003C_003E4__this.IPPHGLHMOEI();
			_003C_003E4__this.AGMMACCKCEI = true;
			Singleton<MessageSystemEx>.Instance.SendMessage(301104u, null);
		}

		internal void PFCPKKLOEEE(object data)
		{
			_003C_003E4__this.IPPHGLHMOEI();
			DKGFBKGAMBF.PMOJKNFGDMF pMOJKNFGDMF = new DKGFBKGAMBF.PMOJKNFGDMF();
			_003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: true);
			pMOJKNFGDMF.GABHIJJKEOE = () =>
			{
				_003C_003E4__this.AGMMACCKCEI = true;
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyLvUpDialog, pMOJKNFGDMF);
		}

		internal void PEJOMFAOCPE()
		{
			_003C_003E4__this.AGMMACCKCEI = true;
		}

		public CIENMBBLEMC()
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

		internal void CANHMJFFOGB()
		{
			count--;
			if (count > 0)
			{
				return;
			}
			if (isUpdate)
			{
				_003C_003E4__this.KNLOEPNJDIK.SetTrigger("FadeIn");
				_003C_003E4__this.JMNKAHAFJKC(1f, (object data) =>
				{
					_003C_003E4__this.IPPHGLHMOEI();
					DKGFBKGAMBF.PMOJKNFGDMF pMOJKNFGDMF = new DKGFBKGAMBF.PMOJKNFGDMF();
					_003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: true);
					pMOJKNFGDMF.GABHIJJKEOE = () =>
					{
						_003C_003E4__this.AGMMACCKCEI = true;
					};
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyLvUpDialog, pMOJKNFGDMF);
				});
			}
			else
			{
				_003C_003E4__this.KNLOEPNJDIK.SetTrigger("FadeIn");
				_003C_003E4__this.JMNKAHAFJKC(1f, (object data) =>
				{
					_003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: true);
					_003C_003E4__this.IPPHGLHMOEI();
					_003C_003E4__this.AGMMACCKCEI = true;
					Singleton<MessageSystemEx>.Instance.SendMessage(301104u, null);
				});
			}
		}
	}

	[CompilerGenerated]
	private sealed class DHCAILJEBIN
	{
		public HDPEHEPCJPD unlockData;

		public CJEECKCOALA _003C_003E4__this;

		public Action _003C_003E9__3;

		public Action<IMHOCDOPHBO> _003C_003E9__2;

		public DHCAILJEBIN()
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

		internal void EBMJDFPBGJF(IMHOCDOPHBO scene)
		{
			Singleton<FBMILMFLJFI>.Instance.FGHOGDJMLMJ(OPAIOHOAACK.FurnitureShow);
			MLMGIGHFJFG();
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.5f, () =>
			{
				_003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: true);
				_003C_003E4__this.APAOBDAILMD = true;
			});
		}

		internal void KJKCFKPCNME()
		{
			Singleton<FBMILMFLJFI>.Instance.HOJGBMLLGMN(OPAIOHOAACK.FurnitureShow, (IMHOCDOPHBO scene) =>
			{
				Singleton<FBMILMFLJFI>.Instance.FGHOGDJMLMJ(OPAIOHOAACK.FurnitureShow);
				MLMGIGHFJFG();
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.5f, () =>
				{
					_003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: true);
					_003C_003E4__this.APAOBDAILMD = true;
				});
			});
		}

		internal void MLMGIGHFJFG()
		{
			MonoSingleton<FurnitureShowHelper>.IMEHFOJFKKB.GMOEDEAPDJM.AGJEECCHOJB();
			MonoSingleton<FurnitureShowHelper>.IMEHFOJFKKB.FurnitureShowObjManager.MBOIPANNNOA(unlockData.CEFIFEKCNNL[0]);
		}

		internal void NAGAILNEPJJ()
		{
			_003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: true);
			_003C_003E4__this.APAOBDAILMD = true;
		}
	}

	[CompilerGenerated]
	private sealed class KGDFEIEMBOK
	{
		public CJEECKCOALA _003C_003E4__this;

		public HDPEHEPCJPD unlockData;

		internal void PKHBGIOFMOJ()
		{
			HDGNHKGCPEL CS_0024_003C_003E8__locals29 = new HDGNHKGCPEL();
			CS_0024_003C_003E8__locals29.CS_0024_003C_003E8__locals1 = this;
			CS_0024_003C_003E8__locals29.bedroomData = LKPKEOCIFAI.CNKNPJCJGFH.GetDataById(_003C_003E4__this.BDKOHIHGPBP);
			LoggerHelper.Info($"[BedroomUnlock] [EndReward],bedroomUnlockId = {_003C_003E4__this.BDKOHIHGPBP},check type = {CS_0024_003C_003E8__locals29.bedroomData.PAPJDGEPNMB}");
			if (CS_0024_003C_003E8__locals29.bedroomData.PAPJDGEPNMB == 1)
			{
				string lABKAEMLGPH = HOMJKCMHFCE.OEFJKLGKDEC(800418, unlockData.LOFOELMBDBM.EFBNCCHMFCE);
				GJKELFNADJN.BEBHKHNHPJM lCHDHKPOFMB = new GJKELFNADJN.BEBHKHNHPJM
				{
					GOKAKGKOBEB = GJKELFNADJN.BFIKAEIDBMH.Building,
					LABKAEMLGPH = lABKAEMLGPH,
					JFPNLPHGMGC = () =>
					{
						NEIAKHHMFFK CS_0024_003C_003E8__locals33 = new NEIAKHHMFFK();
						CS_0024_003C_003E8__locals33.CS_0024_003C_003E8__locals2 = CS_0024_003C_003E8__locals29;
						LoggerHelper.Info("[BedroomUnlock] [EndReward],CloseCallBack");
						CS_0024_003C_003E8__locals29.CS_0024_003C_003E8__locals1._003C_003E4__this.IPPHGLHMOEI();
						MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CustomEditMgr.ABLGEEGDFHK();
						CS_0024_003C_003E8__locals33.effectObj = Singleton<KCCEOAPFOEH>.Instance.CLDDHNFILFB(CS_0024_003C_003E8__locals29.bedroomData.IHCHOJFOAAJ);
						if (CS_0024_003C_003E8__locals33.effectObj == null)
						{
							CS_0024_003C_003E8__locals29.CS_0024_003C_003E8__locals1._003C_003E4__this.CBCIAGLNEJI(CS_0024_003C_003E8__locals29.bedroomData, PCECOFFHEPC: false);
						}
						else
						{
							CS_0024_003C_003E8__locals29.CS_0024_003C_003E8__locals1._003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: false);
							CS_0024_003C_003E8__locals29.CS_0024_003C_003E8__locals1._003C_003E4__this.KNLOEPNJDIK.SetTrigger("FadeOut");
							CS_0024_003C_003E8__locals29.CS_0024_003C_003E8__locals1._003C_003E4__this.JMNKAHAFJKC(1f, (object data) =>
							{
								CS_0024_003C_003E8__locals33.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: true);
								UnityEngine.Object.Destroy(CS_0024_003C_003E8__locals33.effectObj);
								CS_0024_003C_003E8__locals33.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.CBCIAGLNEJI(CS_0024_003C_003E8__locals33.CS_0024_003C_003E8__locals2.bedroomData, PCECOFFHEPC: true);
							});
						}
					},
					PAOCLGIHOGN = () =>
					{
						LoggerHelper.Info($"[BedroomUnlock] [StarDoingCallBack],bedroomUnlockId = {CS_0024_003C_003E8__locals29.CS_0024_003C_003E8__locals1._003C_003E4__this.BDKOHIHGPBP}");
						CS_0024_003C_003E8__locals29.CS_0024_003C_003E8__locals1._003C_003E4__this.GMLMLIMEJAI(NECKPKCEBJM: false, 0);
						CS_0024_003C_003E8__locals29.CS_0024_003C_003E8__locals1._003C_003E4__this.PPBPIOCJCFO(CS_0024_003C_003E8__locals29.CS_0024_003C_003E8__locals1._003C_003E4__this.BDKOHIHGPBP);
						foreach (uint item in CS_0024_003C_003E8__locals29.CS_0024_003C_003E8__locals1.unlockData.BFIBADGAMAD)
						{
							MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.GFJMAAEDKFA(item);
						}
						Singleton<KCCEOAPFOEH>.Instance.HPGDDMBJJPD(CS_0024_003C_003E8__locals29.bedroomData);
						uint pGKGENFFKAE2 = Singleton<KCCEOAPFOEH>.Instance.LMJAAFOOIML(CS_0024_003C_003E8__locals29.bedroomData);
						MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.FMAENCNIFIH(pGKGENFFKAE2);
						LoggerHelper.Info($"[BedroomUnlock] [EndDoingCallBack],bedroomUnlockId = {CS_0024_003C_003E8__locals29.CS_0024_003C_003E8__locals1._003C_003E4__this.BDKOHIHGPBP}");
					}
				};
				LoggerHelper.Info($"[BedroomUnlock] [OpenUILobbyLoadingSPanel],bedroomUnlockId = {_003C_003E4__this.BDKOHIHGPBP}");
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyLoadingSPanel, lCHDHKPOFMB, 0u, KOOODOBOGBA.OFPKOLFGBEM.Default, null, () =>
				{
				});
				return;
			}
			if (CS_0024_003C_003E8__locals29.bedroomData.PAPJDGEPNMB == 2)
			{
				CGBMGEDJEOK.GIHGGCIHBLK(1020692);
				bool fKLGJMMHDNG = false;
				_003C_003E4__this.AGMMACCKCEI = false;
				POAKFPDCHCF dataById = LKPKEOCIFAI.HBCIGLLEPJB.GetDataById(CS_0024_003C_003E8__locals29.bedroomData.EKPDJGAPIPA);
				_003C_003E4__this.PKDLOJGFJBH(dataById);
				if (Singleton<KCCEOAPFOEH>.Instance.MLKJCANDMGC.MKBACBHADCP && Singleton<KCCEOAPFOEH>.Instance.MLKJCANDMGC.CGHFLKCLPIG != 0 && !Singleton<KCCEOAPFOEH>.Instance.APCHLAOOHJO)
				{
					fKLGJMMHDNG = true;
				}
				_003C_003E4__this.ICJNOIMEEJK(dataById, fKLGJMMHDNG);
			}
			LoggerHelper.Info($"[BedroomUnlock] [NoUILobbyLoadingSPanel],bedroomUnlockId = {_003C_003E4__this.BDKOHIHGPBP}");
			_003C_003E4__this.GMLMLIMEJAI(NECKPKCEBJM: false, 0);
			_003C_003E4__this.PPBPIOCJCFO(_003C_003E4__this.BDKOHIHGPBP);
			foreach (uint item2 in unlockData.BFIBADGAMAD)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.GFJMAAEDKFA(item2);
			}
			Singleton<KCCEOAPFOEH>.Instance.HPGDDMBJJPD(CS_0024_003C_003E8__locals29.bedroomData);
			uint pGKGENFFKAE = Singleton<KCCEOAPFOEH>.Instance.LMJAAFOOIML(CS_0024_003C_003E8__locals29.bedroomData);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.FMAENCNIFIH(pGKGENFFKAE);
			_003C_003E4__this.IPPHGLHMOEI();
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CustomEditMgr.ABLGEEGDFHK();
			_003C_003E4__this.CBCIAGLNEJI(CS_0024_003C_003E8__locals29.bedroomData, PCECOFFHEPC: false);
		}

		internal void CDFLJNFNAMJ(int errorCode)
		{
			if (errorCode != -1000001)
			{
				return;
			}
			_003C_003E4__this.AGMMACCKCEI = false;
			if (unlockData.AGIAEBKPEIM.Count > 0)
			{
				PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(() =>
				{
					HDGNHKGCPEL CS_0024_003C_003E8__locals39 = new HDGNHKGCPEL();
					CS_0024_003C_003E8__locals39.CS_0024_003C_003E8__locals1 = this;
					CS_0024_003C_003E8__locals39.bedroomData = LKPKEOCIFAI.CNKNPJCJGFH.GetDataById(_003C_003E4__this.BDKOHIHGPBP);
					LoggerHelper.Info($"[BedroomUnlock] [EndReward],bedroomUnlockId = {_003C_003E4__this.BDKOHIHGPBP},check type = {CS_0024_003C_003E8__locals39.bedroomData.PAPJDGEPNMB}");
					if (CS_0024_003C_003E8__locals39.bedroomData.PAPJDGEPNMB == 1)
					{
						string lABKAEMLGPH = HOMJKCMHFCE.OEFJKLGKDEC(800418, unlockData.LOFOELMBDBM.EFBNCCHMFCE);
						GJKELFNADJN.BEBHKHNHPJM lCHDHKPOFMB = new GJKELFNADJN.BEBHKHNHPJM
						{
							GOKAKGKOBEB = GJKELFNADJN.BFIKAEIDBMH.Building,
							LABKAEMLGPH = lABKAEMLGPH,
							JFPNLPHGMGC = () =>
							{
								NEIAKHHMFFK CS_0024_003C_003E8__locals63 = new NEIAKHHMFFK();
								CS_0024_003C_003E8__locals63.CS_0024_003C_003E8__locals2 = CS_0024_003C_003E8__locals39;
								LoggerHelper.Info("[BedroomUnlock] [EndReward],CloseCallBack");
								CS_0024_003C_003E8__locals39.CS_0024_003C_003E8__locals1._003C_003E4__this.IPPHGLHMOEI();
								MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CustomEditMgr.ABLGEEGDFHK();
								CS_0024_003C_003E8__locals63.effectObj = Singleton<KCCEOAPFOEH>.Instance.CLDDHNFILFB(CS_0024_003C_003E8__locals39.bedroomData.IHCHOJFOAAJ);
								if (CS_0024_003C_003E8__locals63.effectObj == null)
								{
									CS_0024_003C_003E8__locals39.CS_0024_003C_003E8__locals1._003C_003E4__this.CBCIAGLNEJI(CS_0024_003C_003E8__locals39.bedroomData, PCECOFFHEPC: false);
								}
								else
								{
									CS_0024_003C_003E8__locals39.CS_0024_003C_003E8__locals1._003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: false);
									CS_0024_003C_003E8__locals39.CS_0024_003C_003E8__locals1._003C_003E4__this.KNLOEPNJDIK.SetTrigger("FadeOut");
									CS_0024_003C_003E8__locals39.CS_0024_003C_003E8__locals1._003C_003E4__this.JMNKAHAFJKC(1f, (object data) =>
									{
										CS_0024_003C_003E8__locals63.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: true);
										UnityEngine.Object.Destroy(CS_0024_003C_003E8__locals63.effectObj);
										CS_0024_003C_003E8__locals63.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.CBCIAGLNEJI(CS_0024_003C_003E8__locals63.CS_0024_003C_003E8__locals2.bedroomData, PCECOFFHEPC: true);
									});
								}
							},
							PAOCLGIHOGN = () =>
							{
								LoggerHelper.Info($"[BedroomUnlock] [StarDoingCallBack],bedroomUnlockId = {CS_0024_003C_003E8__locals39.CS_0024_003C_003E8__locals1._003C_003E4__this.BDKOHIHGPBP}");
								CS_0024_003C_003E8__locals39.CS_0024_003C_003E8__locals1._003C_003E4__this.GMLMLIMEJAI(NECKPKCEBJM: false, 0);
								CS_0024_003C_003E8__locals39.CS_0024_003C_003E8__locals1._003C_003E4__this.PPBPIOCJCFO(CS_0024_003C_003E8__locals39.CS_0024_003C_003E8__locals1._003C_003E4__this.BDKOHIHGPBP);
								foreach (uint item in CS_0024_003C_003E8__locals39.CS_0024_003C_003E8__locals1.unlockData.BFIBADGAMAD)
								{
									MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.GFJMAAEDKFA(item);
								}
								Singleton<KCCEOAPFOEH>.Instance.HPGDDMBJJPD(CS_0024_003C_003E8__locals39.bedroomData);
								uint pGKGENFFKAE2 = Singleton<KCCEOAPFOEH>.Instance.LMJAAFOOIML(CS_0024_003C_003E8__locals39.bedroomData);
								MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.FMAENCNIFIH(pGKGENFFKAE2);
								LoggerHelper.Info($"[BedroomUnlock] [EndDoingCallBack],bedroomUnlockId = {CS_0024_003C_003E8__locals39.CS_0024_003C_003E8__locals1._003C_003E4__this.BDKOHIHGPBP}");
							}
						};
						LoggerHelper.Info($"[BedroomUnlock] [OpenUILobbyLoadingSPanel],bedroomUnlockId = {_003C_003E4__this.BDKOHIHGPBP}");
						Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyLoadingSPanel, lCHDHKPOFMB, 0u, KOOODOBOGBA.OFPKOLFGBEM.Default, null, () =>
						{
						});
					}
					else
					{
						if (CS_0024_003C_003E8__locals39.bedroomData.PAPJDGEPNMB == 2)
						{
							CGBMGEDJEOK.GIHGGCIHBLK(1020692);
							bool fKLGJMMHDNG = false;
							_003C_003E4__this.AGMMACCKCEI = false;
							POAKFPDCHCF dataById = LKPKEOCIFAI.HBCIGLLEPJB.GetDataById(CS_0024_003C_003E8__locals39.bedroomData.EKPDJGAPIPA);
							_003C_003E4__this.PKDLOJGFJBH(dataById);
							if (Singleton<KCCEOAPFOEH>.Instance.MLKJCANDMGC.MKBACBHADCP && Singleton<KCCEOAPFOEH>.Instance.MLKJCANDMGC.CGHFLKCLPIG != 0 && !Singleton<KCCEOAPFOEH>.Instance.APCHLAOOHJO)
							{
								fKLGJMMHDNG = true;
							}
							_003C_003E4__this.ICJNOIMEEJK(dataById, fKLGJMMHDNG);
						}
						LoggerHelper.Info($"[BedroomUnlock] [NoUILobbyLoadingSPanel],bedroomUnlockId = {_003C_003E4__this.BDKOHIHGPBP}");
						_003C_003E4__this.GMLMLIMEJAI(NECKPKCEBJM: false, 0);
						_003C_003E4__this.PPBPIOCJCFO(_003C_003E4__this.BDKOHIHGPBP);
						foreach (uint item2 in unlockData.BFIBADGAMAD)
						{
							MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.GFJMAAEDKFA(item2);
						}
						Singleton<KCCEOAPFOEH>.Instance.HPGDDMBJJPD(CS_0024_003C_003E8__locals39.bedroomData);
						uint pGKGENFFKAE = Singleton<KCCEOAPFOEH>.Instance.LMJAAFOOIML(CS_0024_003C_003E8__locals39.bedroomData);
						MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.FMAENCNIFIH(pGKGENFFKAE);
						_003C_003E4__this.IPPHGLHMOEI();
						MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CustomEditMgr.ABLGEEGDFHK();
						_003C_003E4__this.CBCIAGLNEJI(CS_0024_003C_003E8__locals39.bedroomData, PCECOFFHEPC: false);
					}
				});
				Singleton<KOOODOBOGBA>.Instance.FFDLOOPMLEG(hEOHPEAKKPJ);
			}
			else if (unlockData.PAPJDGEPNMB == 3)
			{
				PBAGCMJFFDJ hEOHPEAKKPJ2 = new PBAGCMJFFDJ(() =>
				{
					HDGNHKGCPEL CS_0024_003C_003E8__locals59 = new HDGNHKGCPEL();
					CS_0024_003C_003E8__locals59.CS_0024_003C_003E8__locals1 = this;
					CS_0024_003C_003E8__locals59.bedroomData = LKPKEOCIFAI.CNKNPJCJGFH.GetDataById(_003C_003E4__this.BDKOHIHGPBP);
					LoggerHelper.Info($"[BedroomUnlock] [EndReward],bedroomUnlockId = {_003C_003E4__this.BDKOHIHGPBP},check type = {CS_0024_003C_003E8__locals59.bedroomData.PAPJDGEPNMB}");
					if (CS_0024_003C_003E8__locals59.bedroomData.PAPJDGEPNMB == 1)
					{
						string lABKAEMLGPH = HOMJKCMHFCE.OEFJKLGKDEC(800418, unlockData.LOFOELMBDBM.EFBNCCHMFCE);
						GJKELFNADJN.BEBHKHNHPJM lCHDHKPOFMB = new GJKELFNADJN.BEBHKHNHPJM
						{
							GOKAKGKOBEB = GJKELFNADJN.BFIKAEIDBMH.Building,
							LABKAEMLGPH = lABKAEMLGPH,
							JFPNLPHGMGC = () =>
							{
								NEIAKHHMFFK CS_0024_003C_003E8__locals67 = new NEIAKHHMFFK();
								CS_0024_003C_003E8__locals67.CS_0024_003C_003E8__locals2 = CS_0024_003C_003E8__locals59;
								LoggerHelper.Info("[BedroomUnlock] [EndReward],CloseCallBack");
								CS_0024_003C_003E8__locals59.CS_0024_003C_003E8__locals1._003C_003E4__this.IPPHGLHMOEI();
								MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CustomEditMgr.ABLGEEGDFHK();
								CS_0024_003C_003E8__locals67.effectObj = Singleton<KCCEOAPFOEH>.Instance.CLDDHNFILFB(CS_0024_003C_003E8__locals59.bedroomData.IHCHOJFOAAJ);
								if (CS_0024_003C_003E8__locals67.effectObj == null)
								{
									CS_0024_003C_003E8__locals59.CS_0024_003C_003E8__locals1._003C_003E4__this.CBCIAGLNEJI(CS_0024_003C_003E8__locals59.bedroomData, PCECOFFHEPC: false);
								}
								else
								{
									CS_0024_003C_003E8__locals59.CS_0024_003C_003E8__locals1._003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: false);
									CS_0024_003C_003E8__locals59.CS_0024_003C_003E8__locals1._003C_003E4__this.KNLOEPNJDIK.SetTrigger("FadeOut");
									CS_0024_003C_003E8__locals59.CS_0024_003C_003E8__locals1._003C_003E4__this.JMNKAHAFJKC(1f, (object data) =>
									{
										CS_0024_003C_003E8__locals67.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: true);
										UnityEngine.Object.Destroy(CS_0024_003C_003E8__locals67.effectObj);
										CS_0024_003C_003E8__locals67.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.CBCIAGLNEJI(CS_0024_003C_003E8__locals67.CS_0024_003C_003E8__locals2.bedroomData, PCECOFFHEPC: true);
									});
								}
							},
							PAOCLGIHOGN = () =>
							{
								LoggerHelper.Info($"[BedroomUnlock] [StarDoingCallBack],bedroomUnlockId = {CS_0024_003C_003E8__locals59.CS_0024_003C_003E8__locals1._003C_003E4__this.BDKOHIHGPBP}");
								CS_0024_003C_003E8__locals59.CS_0024_003C_003E8__locals1._003C_003E4__this.GMLMLIMEJAI(NECKPKCEBJM: false, 0);
								CS_0024_003C_003E8__locals59.CS_0024_003C_003E8__locals1._003C_003E4__this.PPBPIOCJCFO(CS_0024_003C_003E8__locals59.CS_0024_003C_003E8__locals1._003C_003E4__this.BDKOHIHGPBP);
								foreach (uint item3 in CS_0024_003C_003E8__locals59.CS_0024_003C_003E8__locals1.unlockData.BFIBADGAMAD)
								{
									MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.GFJMAAEDKFA(item3);
								}
								Singleton<KCCEOAPFOEH>.Instance.HPGDDMBJJPD(CS_0024_003C_003E8__locals59.bedroomData);
								uint pGKGENFFKAE2 = Singleton<KCCEOAPFOEH>.Instance.LMJAAFOOIML(CS_0024_003C_003E8__locals59.bedroomData);
								MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.FMAENCNIFIH(pGKGENFFKAE2);
								LoggerHelper.Info($"[BedroomUnlock] [EndDoingCallBack],bedroomUnlockId = {CS_0024_003C_003E8__locals59.CS_0024_003C_003E8__locals1._003C_003E4__this.BDKOHIHGPBP}");
							}
						};
						LoggerHelper.Info($"[BedroomUnlock] [OpenUILobbyLoadingSPanel],bedroomUnlockId = {_003C_003E4__this.BDKOHIHGPBP}");
						Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyLoadingSPanel, lCHDHKPOFMB, 0u, KOOODOBOGBA.OFPKOLFGBEM.Default, null, () =>
						{
						});
					}
					else
					{
						if (CS_0024_003C_003E8__locals59.bedroomData.PAPJDGEPNMB == 2)
						{
							CGBMGEDJEOK.GIHGGCIHBLK(1020692);
							bool fKLGJMMHDNG = false;
							_003C_003E4__this.AGMMACCKCEI = false;
							POAKFPDCHCF dataById = LKPKEOCIFAI.HBCIGLLEPJB.GetDataById(CS_0024_003C_003E8__locals59.bedroomData.EKPDJGAPIPA);
							_003C_003E4__this.PKDLOJGFJBH(dataById);
							if (Singleton<KCCEOAPFOEH>.Instance.MLKJCANDMGC.MKBACBHADCP && Singleton<KCCEOAPFOEH>.Instance.MLKJCANDMGC.CGHFLKCLPIG != 0 && !Singleton<KCCEOAPFOEH>.Instance.APCHLAOOHJO)
							{
								fKLGJMMHDNG = true;
							}
							_003C_003E4__this.ICJNOIMEEJK(dataById, fKLGJMMHDNG);
						}
						LoggerHelper.Info($"[BedroomUnlock] [NoUILobbyLoadingSPanel],bedroomUnlockId = {_003C_003E4__this.BDKOHIHGPBP}");
						_003C_003E4__this.GMLMLIMEJAI(NECKPKCEBJM: false, 0);
						_003C_003E4__this.PPBPIOCJCFO(_003C_003E4__this.BDKOHIHGPBP);
						foreach (uint item4 in unlockData.BFIBADGAMAD)
						{
							MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.GFJMAAEDKFA(item4);
						}
						Singleton<KCCEOAPFOEH>.Instance.HPGDDMBJJPD(CS_0024_003C_003E8__locals59.bedroomData);
						uint pGKGENFFKAE = Singleton<KCCEOAPFOEH>.Instance.LMJAAFOOIML(CS_0024_003C_003E8__locals59.bedroomData);
						MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.FMAENCNIFIH(pGKGENFFKAE);
						_003C_003E4__this.IPPHGLHMOEI();
						MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CustomEditMgr.ABLGEEGDFHK();
						_003C_003E4__this.CBCIAGLNEJI(CS_0024_003C_003E8__locals59.bedroomData, PCECOFFHEPC: false);
					}
				});
				Singleton<KOOODOBOGBA>.Instance.FFDLOOPMLEG(hEOHPEAKKPJ2);
			}
			else
			{
				PKHBGIOFMOJ();
			}
		}

		public KGDFEIEMBOK()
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
	private sealed class HDGNHKGCPEL
	{
		public HDPEHEPCJPD bedroomData;

		public KGDFEIEMBOK CS_0024_003C_003E8__locals1;

		internal void PLALPGEGKKD()
		{
			NEIAKHHMFFK CS_0024_003C_003E8__locals7 = new NEIAKHHMFFK();
			CS_0024_003C_003E8__locals7.CS_0024_003C_003E8__locals2 = this;
			LoggerHelper.Info("[BedroomUnlock] [EndReward],CloseCallBack");
			CS_0024_003C_003E8__locals1._003C_003E4__this.IPPHGLHMOEI();
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CustomEditMgr.ABLGEEGDFHK();
			CS_0024_003C_003E8__locals7.effectObj = Singleton<KCCEOAPFOEH>.Instance.CLDDHNFILFB(bedroomData.IHCHOJFOAAJ);
			if (CS_0024_003C_003E8__locals7.effectObj == null)
			{
				CS_0024_003C_003E8__locals1._003C_003E4__this.CBCIAGLNEJI(bedroomData, PCECOFFHEPC: false);
				return;
			}
			CS_0024_003C_003E8__locals1._003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: false);
			CS_0024_003C_003E8__locals1._003C_003E4__this.KNLOEPNJDIK.SetTrigger("FadeOut");
			CS_0024_003C_003E8__locals1._003C_003E4__this.JMNKAHAFJKC(1f, (object data) =>
			{
				CS_0024_003C_003E8__locals7.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: true);
				UnityEngine.Object.Destroy(CS_0024_003C_003E8__locals7.effectObj);
				CS_0024_003C_003E8__locals7.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.CBCIAGLNEJI(CS_0024_003C_003E8__locals7.CS_0024_003C_003E8__locals2.bedroomData, PCECOFFHEPC: true);
			});
		}

		public HDGNHKGCPEL()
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

		internal void MBGNPNAFAAO()
		{
			LoggerHelper.Info($"[BedroomUnlock] [StarDoingCallBack],bedroomUnlockId = {CS_0024_003C_003E8__locals1._003C_003E4__this.BDKOHIHGPBP}");
			CS_0024_003C_003E8__locals1._003C_003E4__this.GMLMLIMEJAI(NECKPKCEBJM: false, 0);
			CS_0024_003C_003E8__locals1._003C_003E4__this.PPBPIOCJCFO(CS_0024_003C_003E8__locals1._003C_003E4__this.BDKOHIHGPBP);
			foreach (uint item in CS_0024_003C_003E8__locals1.unlockData.BFIBADGAMAD)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.GFJMAAEDKFA(item);
			}
			Singleton<KCCEOAPFOEH>.Instance.HPGDDMBJJPD(bedroomData);
			uint pGKGENFFKAE = Singleton<KCCEOAPFOEH>.Instance.LMJAAFOOIML(bedroomData);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.FMAENCNIFIH(pGKGENFFKAE);
			LoggerHelper.Info($"[BedroomUnlock] [EndDoingCallBack],bedroomUnlockId = {CS_0024_003C_003E8__locals1._003C_003E4__this.BDKOHIHGPBP}");
		}
	}

	[CompilerGenerated]
	private sealed class NEIAKHHMFFK
	{
		public GameObject effectObj;

		public HDGNHKGCPEL CS_0024_003C_003E8__locals2;

		public NEIAKHHMFFK()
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

		internal void BODKOECAHAF(object data)
		{
			CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: true);
			UnityEngine.Object.Destroy(effectObj);
			CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.CBCIAGLNEJI(CS_0024_003C_003E8__locals2.bedroomData, PCECOFFHEPC: true);
		}
	}

	[CompilerGenerated]
	private sealed class PBEPHKCDAKD
	{
		public CJEECKCOALA _003C_003E4__this;

		public bool needShowUI;

		public HDPEHEPCJPD bedroomData;

		internal void FPKKNCBKDAA()
		{
			_003C_003E4__this.KONJABBBGFF(NMBFAHLNFFF: true);
		}

		public PBEPHKCDAKD()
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

		internal void LIDOFMPHLHM()
		{
			_003C_003E4__this.AGMMACCKCEI = true;
			if (needShowUI)
			{
				_003C_003E4__this.KNLOEPNJDIK.SetTrigger("FadeIn");
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(42255u, null, bedroomData.IHCHOJFOAAJ);
		}
	}

	public static uint DEDBEKFFLDI = 109u;

	private uint JFFHGMLMFFD;

	private uint HDMALLJCHOM;

	private bool JNOOKJGMNBC;

	private int PLNDEKDFFBJ = -1;

	private List<JLCGHOHHHDO> FOKBADJPIFG = new List<JLCGHOHHHDO>();

	private List<uint> BAPPMMNOIIL = new List<uint>();

	private AJKNCHEJGEA FIPHCMMAGEP;

	private Tweener ELIKKADPGFM;

	private MEILPKNECHC IFGAEMLHLFL;

	private bool KIBMEOJOHEF;

	private AJKNCHEJGEA HOPIHNJOMLO;

	private AJKNCHEJGEA BPPCJMDDCHE;

	private AJKNCHEJGEA ECOCJEELKJL;

	private AJKNCHEJGEA AECJOOOEIGP;

	private List<uint> PNEAPKGBLPO = new List<uint>();

	private bool LNKJOCFHAKK;

	private bool PGLINHKLCOA;

	private Text EBDCJPEMKJI;

	private Transform FDNICKBIGMP;

	private bool AGMMACCKCEI = true;

	private List<KOALNCOOKKG> LOJHDGOOAAH = new List<KOALNCOOKKG>();

	private List<string> LADOHPMCMBF = new List<string>();

	private int GCNJGAJAKAJ = -1;

	private POAKFPDCHCF NJDLGIAADNE;

	private static uint ICEOPPNKGKL;

	private uint BDKOHIHGPBP;

	private List<HDPEHEPCJPD> DOLMCPPBGBM = new List<HDPEHEPCJPD>();

	private List<HDPEHEPCJPD> JPBGJEKEIAN = new List<HDPEHEPCJPD>();

	private OIJMALOOPOB OGNKILDIBLM;

	private OIJMALOOPOB JDDNBACNBBK;

	private bool APAOBDAILMD;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private Text DCLHIBHKHKB;

	private Text MIFDJNKHAEC;

	private Text GFHDGNNDPCF;

	private Text IKMIHKKMLFG;

	private Text PHFCKFEONJG;

	private Text GAPBBEOBNKF;

	private Button NILJJOGEGOD;

	private GFButton MGPDJBDGGAP;

	private GFButton FBBNAPDKNMH;

	private GFButton GNPDMNBEOFB;

	private Button LALCJBFINAO;

	private GFButton GGMOOAPGDEF;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private RectTransform HCCCMKBBEIF;

	private Component HLCPHHNFPDO;

	private RectTransform PPJLLJAAKJN;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild EMDFAECEFCL;

	private ScrollListChild CAGOOGALKNF;

	private SuperGridScrollerController CMKMNMPAKDE;

	private RectTransform JEBAHJAENOD;

	private RectTransform FBICFJCACBD;

	private ScrollListChild ACNJBLLHKAP;

	private RectTransform PJDDKBPFDHA;

	private RectTransform BIADDINIJDP;

	private Image GCLAMIDCKEG;

	private RectTransform COLGLFMBKEK;

	private Image FOBCCEGPHCE;

	private Animator JKHFHNBPKDF;

	private RectTransform IDKFIJEKKMN;

	private RectTransform FDFIJELPFCN;

	private Text LDIMAGLOLCN;

	private RectTransform LFPEFNPMCEA;

	private Image FDDLDACIDGD;

	private Text PKFKHBDEMNG;

	private Animator BFLOENHMAJF;

	private Image DKBCBDCFAMD;

	private Image DCGKEPMOFJF;

	private RectTransform NFKIDPLLFGA;

	private RectTransform ENMINDNPMPG;

	private Image CFADIOFLMKN;

	private RectTransform CDPLACJGHCJ;

	private Text ACGNCFKMIPG;

	private RectTransform MBANKHMKGGN;

	private Text FAGCKBMDIDF;

	private Animator EGCOMLBMPLJ;

	private RectTransform LAJMPDNBNJG;

	private Animator GHACHNLNKFJ;

	private Animator KNLOEPNJDIK;

	private Image CAPPGFHFOHJ;

	private Animator EILLHMAANLB;

	private Text FFLCOKKJCNH;

	private RectTransform ECCOOGCBCEC;

	private RectTransform KGDNMNJLCGL;

	private RectTransform FHAMBCCADNF;

	private RectTransform DEJMMPCGOAM;

	private Component JGAEJPKCBME;

	private SuperGridScrollerController BNBIKOOBJNC;

	private RectTransform FKPGLACLAIK;

	private Component FEAMEJNNALG;

	private Component LFIKMMGOFBF;

	private RectTransform ICFOGKGLKPA;

	private GFButton NBKCOCLKFHG;

	private RectTransform HDNOCBKKKCH;

	private RectTransform LJNADICCCPC;

	private RectTransform FEBNFBODBPL;

	private Image NCJOPHPLAMD;

	private Text JNPILGNPHGO;

	private GFButton GMJHNFCHOAO;

	private GFButton PIELCPCFGNL;

	private ScrollListChild KPFKBPOOFCD;

	private Button EDCHJGDMODD;

	private RectTransform CFKLKJLFDND;

	private Image BPPGMBNAPJJ;

	private Image NDMGANGNDGC;

	private RectTransform PHBHMBMDALJ;

	private RectTransform PAKHELNKFIF;

	private RectTransform HJNCMLAJGGO;

	private Image PGNKIKAEEDB;

	private Image PDKHNKIFHAM;

	private void DAABGJDPAEM()
	{
		LKPKEOCIFAI.CNKNPJCJGFH.ForcePreLoadAll();
		foreach (HDPEHEPCJPD item in LKPKEOCIFAI.CNKNPJCJGFH.GetList())
		{
			if (item.PAPJDGEPNMB == 1)
			{
				DOLMCPPBGBM.Add(item);
			}
			else if (item.PAPJDGEPNMB == 2 || item.PAPJDGEPNMB == 3)
			{
				JPBGJEKEIAN.Add(item);
			}
		}
		DOLMCPPBGBM = DOLMCPPBGBM.OrderBy((HDPEHEPCJPD x) => x.IHCHOJFOAAJ).ToList();
		JPBGJEKEIAN = JPBGJEKEIAN.OrderBy((HDPEHEPCJPD x) => x.IHCHOJFOAAJ).ToList();
	}

	private void KPCMNMFFBOF(int JFDBEBMJNEE)
	{
		GMLMLIMEJAI(NECKPKCEBJM: false, JFDBEBMJNEE);
		GDMPPKCOGAC(NJDLGIAADNE, OLNJLCGMCGL: false);
		if (JFDBEBMJNEE == -1)
		{
			if (KIBMEOJOHEF)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.BCHKHEDHPCK(IFGAEMLHLFL);
			}
			NJDLGIAADNE = null;
		}
		else
		{
			POAKFPDCHCF dataById = LKPKEOCIFAI.HBCIGLLEPJB.GetDataById(BAPPMMNOIIL.get_Item(JFDBEBMJNEE));
			Transform gCHJIGEGKLP = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(dataById.MCKPDPHDGPE[0])?.HPNNKKAJCHP();
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.BCHKHEDHPCK(gCHJIGEGKLP);
			GMLMLIMEJAI(NECKPKCEBJM: true, JFDBEBMJNEE);
			NJDLGIAADNE = dataById;
			GDMPPKCOGAC(NJDLGIAADNE, OLNJLCGMCGL: true);
		}
	}

	private uint CEIMAECGFGF(uint ACLCIKLAFPD)
	{
		if (CDBAKAPKMHD(ACLCIKLAFPD) == EFGHMMGEKOK.BuildRoom)
		{
			return OBMBILDBBIC();
		}
		return PLIDJDCGEFE();
	}

	private void ENODPOPIAKN(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyRebuildQuestDialog);
	}

	private void CKABEEBNABE()
	{
		JKHFHNBPKDF.SetInteger("Switch", 2);
		GHACHNLNKFJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		KJHGAHFDKHG();
		NFANGJBPCIE();
		LNKJOCFHAKK = false;
	}

	private uint OBMBILDBBIC()
	{
		LKPKEOCIFAI.CNKNPJCJGFH.ForcePreLoadAll();
		List<HDPEHEPCJPD> list = LKPKEOCIFAI.CNKNPJCJGFH.GetList();
		list = list.OrderBy((HDPEHEPCJPD x) => x.BJHIGAPDGBP).ToList();
		foreach (HDPEHEPCJPD item in list)
		{
			int num = Singleton<KCCEOAPFOEH>.Instance.PBFBBPMKLLI(item.IHCHOJFOAAJ);
			if (item.PAPJDGEPNMB == 1 && num == 1)
			{
				return item.IHCHOJFOAAJ;
			}
		}
		uint result = 0u;
		foreach (HDPEHEPCJPD item2 in list)
		{
			if (item2.PAPJDGEPNMB == 1)
			{
				result = item2.IHCHOJFOAAJ;
				break;
			}
		}
		return result;
	}

	private void LAMFNDNEPNA(GameObject PJIBLJBPEAO)
	{
		KGDFEIEMBOK CS_0024_003C_003E8__locals56 = new KGDFEIEMBOK();
		CS_0024_003C_003E8__locals56._003C_003E4__this = this;
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		CS_0024_003C_003E8__locals56.unlockData = LKPKEOCIFAI.CNKNPJCJGFH.GetDataById(BDKOHIHGPBP);
		bool flag = false;
		string fCMKJABEDAA = "";
		foreach (KeyValuePair<uint, uint> item in CS_0024_003C_003E8__locals56.unlockData.FNCPCBDIIOM)
		{
			int num = Singleton<EEDEOLNDCFF>.Instance.DFIOKDOMPMO(item.Key, KAFGHMIAFED: true, 0L);
			if (item.Value > num)
			{
				flag = true;
				OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(item.Key);
				fCMKJABEDAA = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(225), oIJFLKHENML.LOFOELMBDBM.EFBNCCHMFCE);
				break;
			}
		}
		if (flag)
		{
			PDOCNHDPILG.DLPJCGHFIBL(fCMKJABEDAA);
			return;
		}
		Singleton<KCCEOAPFOEH>.Instance.PBCPADHEOKA(BDKOHIHGPBP, (int errorCode) =>
		{
			if (errorCode == -1000001)
			{
				CS_0024_003C_003E8__locals56._003C_003E4__this.AGMMACCKCEI = false;
				if (CS_0024_003C_003E8__locals56.unlockData.AGIAEBKPEIM.Count > 0)
				{
					PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(() =>
					{
						HDGNHKGCPEL CS_0024_003C_003E8__locals77 = new HDGNHKGCPEL();
						CS_0024_003C_003E8__locals77.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals56;
						CS_0024_003C_003E8__locals77.bedroomData = LKPKEOCIFAI.CNKNPJCJGFH.GetDataById(CS_0024_003C_003E8__locals56._003C_003E4__this.BDKOHIHGPBP);
						LoggerHelper.Info($"[BedroomUnlock] [EndReward],bedroomUnlockId = {CS_0024_003C_003E8__locals56._003C_003E4__this.BDKOHIHGPBP},check type = {CS_0024_003C_003E8__locals77.bedroomData.PAPJDGEPNMB}");
						if (CS_0024_003C_003E8__locals77.bedroomData.PAPJDGEPNMB == 1)
						{
							string lABKAEMLGPH = HOMJKCMHFCE.OEFJKLGKDEC(800418, CS_0024_003C_003E8__locals56.unlockData.LOFOELMBDBM.EFBNCCHMFCE);
							GJKELFNADJN.BEBHKHNHPJM lCHDHKPOFMB = new GJKELFNADJN.BEBHKHNHPJM
							{
								GOKAKGKOBEB = GJKELFNADJN.BFIKAEIDBMH.Building,
								LABKAEMLGPH = lABKAEMLGPH,
								JFPNLPHGMGC = () =>
								{
									NEIAKHHMFFK CS_0024_003C_003E8__locals101 = new NEIAKHHMFFK();
									CS_0024_003C_003E8__locals101.CS_0024_003C_003E8__locals2 = CS_0024_003C_003E8__locals77;
									LoggerHelper.Info("[BedroomUnlock] [EndReward],CloseCallBack");
									CS_0024_003C_003E8__locals77.CS_0024_003C_003E8__locals1._003C_003E4__this.IPPHGLHMOEI();
									MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CustomEditMgr.ABLGEEGDFHK();
									CS_0024_003C_003E8__locals101.effectObj = Singleton<KCCEOAPFOEH>.Instance.CLDDHNFILFB(CS_0024_003C_003E8__locals77.bedroomData.IHCHOJFOAAJ);
									if (CS_0024_003C_003E8__locals101.effectObj == null)
									{
										CS_0024_003C_003E8__locals77.CS_0024_003C_003E8__locals1._003C_003E4__this.CBCIAGLNEJI(CS_0024_003C_003E8__locals77.bedroomData, PCECOFFHEPC: false);
									}
									else
									{
										CS_0024_003C_003E8__locals77.CS_0024_003C_003E8__locals1._003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: false);
										CS_0024_003C_003E8__locals77.CS_0024_003C_003E8__locals1._003C_003E4__this.KNLOEPNJDIK.SetTrigger("FadeOut");
										CS_0024_003C_003E8__locals77.CS_0024_003C_003E8__locals1._003C_003E4__this.JMNKAHAFJKC(1f, (object data) =>
										{
											CS_0024_003C_003E8__locals101.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: true);
											UnityEngine.Object.Destroy(CS_0024_003C_003E8__locals101.effectObj);
											CS_0024_003C_003E8__locals101.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.CBCIAGLNEJI(CS_0024_003C_003E8__locals101.CS_0024_003C_003E8__locals2.bedroomData, PCECOFFHEPC: true);
										});
									}
								},
								PAOCLGIHOGN = () =>
								{
									LoggerHelper.Info($"[BedroomUnlock] [StarDoingCallBack],bedroomUnlockId = {CS_0024_003C_003E8__locals77.CS_0024_003C_003E8__locals1._003C_003E4__this.BDKOHIHGPBP}");
									CS_0024_003C_003E8__locals77.CS_0024_003C_003E8__locals1._003C_003E4__this.GMLMLIMEJAI(NECKPKCEBJM: false, 0);
									CS_0024_003C_003E8__locals77.CS_0024_003C_003E8__locals1._003C_003E4__this.PPBPIOCJCFO(CS_0024_003C_003E8__locals77.CS_0024_003C_003E8__locals1._003C_003E4__this.BDKOHIHGPBP);
									foreach (uint item2 in CS_0024_003C_003E8__locals77.CS_0024_003C_003E8__locals1.unlockData.BFIBADGAMAD)
									{
										MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.GFJMAAEDKFA(item2);
									}
									Singleton<KCCEOAPFOEH>.Instance.HPGDDMBJJPD(CS_0024_003C_003E8__locals77.bedroomData);
									uint pGKGENFFKAE2 = Singleton<KCCEOAPFOEH>.Instance.LMJAAFOOIML(CS_0024_003C_003E8__locals77.bedroomData);
									MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.FMAENCNIFIH(pGKGENFFKAE2);
									LoggerHelper.Info($"[BedroomUnlock] [EndDoingCallBack],bedroomUnlockId = {CS_0024_003C_003E8__locals77.CS_0024_003C_003E8__locals1._003C_003E4__this.BDKOHIHGPBP}");
								}
							};
							LoggerHelper.Info($"[BedroomUnlock] [OpenUILobbyLoadingSPanel],bedroomUnlockId = {CS_0024_003C_003E8__locals56._003C_003E4__this.BDKOHIHGPBP}");
							Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyLoadingSPanel, lCHDHKPOFMB, 0u, KOOODOBOGBA.OFPKOLFGBEM.Default, null, () =>
							{
							});
						}
						else
						{
							if (CS_0024_003C_003E8__locals77.bedroomData.PAPJDGEPNMB == 2)
							{
								CGBMGEDJEOK.GIHGGCIHBLK(1020692);
								bool fKLGJMMHDNG = false;
								CS_0024_003C_003E8__locals56._003C_003E4__this.AGMMACCKCEI = false;
								POAKFPDCHCF dataById = LKPKEOCIFAI.HBCIGLLEPJB.GetDataById(CS_0024_003C_003E8__locals77.bedroomData.EKPDJGAPIPA);
								CS_0024_003C_003E8__locals56._003C_003E4__this.PKDLOJGFJBH(dataById);
								if (Singleton<KCCEOAPFOEH>.Instance.MLKJCANDMGC.MKBACBHADCP && Singleton<KCCEOAPFOEH>.Instance.MLKJCANDMGC.CGHFLKCLPIG != 0 && !Singleton<KCCEOAPFOEH>.Instance.APCHLAOOHJO)
								{
									fKLGJMMHDNG = true;
								}
								CS_0024_003C_003E8__locals56._003C_003E4__this.ICJNOIMEEJK(dataById, fKLGJMMHDNG);
							}
							LoggerHelper.Info($"[BedroomUnlock] [NoUILobbyLoadingSPanel],bedroomUnlockId = {CS_0024_003C_003E8__locals56._003C_003E4__this.BDKOHIHGPBP}");
							CS_0024_003C_003E8__locals56._003C_003E4__this.GMLMLIMEJAI(NECKPKCEBJM: false, 0);
							CS_0024_003C_003E8__locals56._003C_003E4__this.PPBPIOCJCFO(CS_0024_003C_003E8__locals56._003C_003E4__this.BDKOHIHGPBP);
							foreach (uint item3 in CS_0024_003C_003E8__locals56.unlockData.BFIBADGAMAD)
							{
								MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.GFJMAAEDKFA(item3);
							}
							Singleton<KCCEOAPFOEH>.Instance.HPGDDMBJJPD(CS_0024_003C_003E8__locals77.bedroomData);
							uint pGKGENFFKAE = Singleton<KCCEOAPFOEH>.Instance.LMJAAFOOIML(CS_0024_003C_003E8__locals77.bedroomData);
							MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.FMAENCNIFIH(pGKGENFFKAE);
							CS_0024_003C_003E8__locals56._003C_003E4__this.IPPHGLHMOEI();
							MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CustomEditMgr.ABLGEEGDFHK();
							CS_0024_003C_003E8__locals56._003C_003E4__this.CBCIAGLNEJI(CS_0024_003C_003E8__locals77.bedroomData, PCECOFFHEPC: false);
						}
					});
					Singleton<KOOODOBOGBA>.Instance.FFDLOOPMLEG(hEOHPEAKKPJ);
				}
				else if (CS_0024_003C_003E8__locals56.unlockData.PAPJDGEPNMB == 3)
				{
					PBAGCMJFFDJ hEOHPEAKKPJ2 = new PBAGCMJFFDJ(() =>
					{
						HDGNHKGCPEL CS_0024_003C_003E8__locals97 = new HDGNHKGCPEL();
						CS_0024_003C_003E8__locals97.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals56;
						CS_0024_003C_003E8__locals97.bedroomData = LKPKEOCIFAI.CNKNPJCJGFH.GetDataById(CS_0024_003C_003E8__locals56._003C_003E4__this.BDKOHIHGPBP);
						LoggerHelper.Info($"[BedroomUnlock] [EndReward],bedroomUnlockId = {CS_0024_003C_003E8__locals56._003C_003E4__this.BDKOHIHGPBP},check type = {CS_0024_003C_003E8__locals97.bedroomData.PAPJDGEPNMB}");
						if (CS_0024_003C_003E8__locals97.bedroomData.PAPJDGEPNMB == 1)
						{
							string lABKAEMLGPH = HOMJKCMHFCE.OEFJKLGKDEC(800418, CS_0024_003C_003E8__locals56.unlockData.LOFOELMBDBM.EFBNCCHMFCE);
							GJKELFNADJN.BEBHKHNHPJM lCHDHKPOFMB = new GJKELFNADJN.BEBHKHNHPJM
							{
								GOKAKGKOBEB = GJKELFNADJN.BFIKAEIDBMH.Building,
								LABKAEMLGPH = lABKAEMLGPH,
								JFPNLPHGMGC = () =>
								{
									NEIAKHHMFFK CS_0024_003C_003E8__locals105 = new NEIAKHHMFFK();
									CS_0024_003C_003E8__locals105.CS_0024_003C_003E8__locals2 = CS_0024_003C_003E8__locals97;
									LoggerHelper.Info("[BedroomUnlock] [EndReward],CloseCallBack");
									CS_0024_003C_003E8__locals97.CS_0024_003C_003E8__locals1._003C_003E4__this.IPPHGLHMOEI();
									MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CustomEditMgr.ABLGEEGDFHK();
									CS_0024_003C_003E8__locals105.effectObj = Singleton<KCCEOAPFOEH>.Instance.CLDDHNFILFB(CS_0024_003C_003E8__locals97.bedroomData.IHCHOJFOAAJ);
									if (CS_0024_003C_003E8__locals105.effectObj == null)
									{
										CS_0024_003C_003E8__locals97.CS_0024_003C_003E8__locals1._003C_003E4__this.CBCIAGLNEJI(CS_0024_003C_003E8__locals97.bedroomData, PCECOFFHEPC: false);
									}
									else
									{
										CS_0024_003C_003E8__locals97.CS_0024_003C_003E8__locals1._003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: false);
										CS_0024_003C_003E8__locals97.CS_0024_003C_003E8__locals1._003C_003E4__this.KNLOEPNJDIK.SetTrigger("FadeOut");
										CS_0024_003C_003E8__locals97.CS_0024_003C_003E8__locals1._003C_003E4__this.JMNKAHAFJKC(1f, (object data) =>
										{
											CS_0024_003C_003E8__locals105.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: true);
											UnityEngine.Object.Destroy(CS_0024_003C_003E8__locals105.effectObj);
											CS_0024_003C_003E8__locals105.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.CBCIAGLNEJI(CS_0024_003C_003E8__locals105.CS_0024_003C_003E8__locals2.bedroomData, PCECOFFHEPC: true);
										});
									}
								},
								PAOCLGIHOGN = () =>
								{
									LoggerHelper.Info($"[BedroomUnlock] [StarDoingCallBack],bedroomUnlockId = {CS_0024_003C_003E8__locals97.CS_0024_003C_003E8__locals1._003C_003E4__this.BDKOHIHGPBP}");
									CS_0024_003C_003E8__locals97.CS_0024_003C_003E8__locals1._003C_003E4__this.GMLMLIMEJAI(NECKPKCEBJM: false, 0);
									CS_0024_003C_003E8__locals97.CS_0024_003C_003E8__locals1._003C_003E4__this.PPBPIOCJCFO(CS_0024_003C_003E8__locals97.CS_0024_003C_003E8__locals1._003C_003E4__this.BDKOHIHGPBP);
									foreach (uint item4 in CS_0024_003C_003E8__locals97.CS_0024_003C_003E8__locals1.unlockData.BFIBADGAMAD)
									{
										MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.GFJMAAEDKFA(item4);
									}
									Singleton<KCCEOAPFOEH>.Instance.HPGDDMBJJPD(CS_0024_003C_003E8__locals97.bedroomData);
									uint pGKGENFFKAE2 = Singleton<KCCEOAPFOEH>.Instance.LMJAAFOOIML(CS_0024_003C_003E8__locals97.bedroomData);
									MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.FMAENCNIFIH(pGKGENFFKAE2);
									LoggerHelper.Info($"[BedroomUnlock] [EndDoingCallBack],bedroomUnlockId = {CS_0024_003C_003E8__locals97.CS_0024_003C_003E8__locals1._003C_003E4__this.BDKOHIHGPBP}");
								}
							};
							LoggerHelper.Info($"[BedroomUnlock] [OpenUILobbyLoadingSPanel],bedroomUnlockId = {CS_0024_003C_003E8__locals56._003C_003E4__this.BDKOHIHGPBP}");
							Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyLoadingSPanel, lCHDHKPOFMB, 0u, KOOODOBOGBA.OFPKOLFGBEM.Default, null, () =>
							{
							});
						}
						else
						{
							if (CS_0024_003C_003E8__locals97.bedroomData.PAPJDGEPNMB == 2)
							{
								CGBMGEDJEOK.GIHGGCIHBLK(1020692);
								bool fKLGJMMHDNG = false;
								CS_0024_003C_003E8__locals56._003C_003E4__this.AGMMACCKCEI = false;
								POAKFPDCHCF dataById = LKPKEOCIFAI.HBCIGLLEPJB.GetDataById(CS_0024_003C_003E8__locals97.bedroomData.EKPDJGAPIPA);
								CS_0024_003C_003E8__locals56._003C_003E4__this.PKDLOJGFJBH(dataById);
								if (Singleton<KCCEOAPFOEH>.Instance.MLKJCANDMGC.MKBACBHADCP && Singleton<KCCEOAPFOEH>.Instance.MLKJCANDMGC.CGHFLKCLPIG != 0 && !Singleton<KCCEOAPFOEH>.Instance.APCHLAOOHJO)
								{
									fKLGJMMHDNG = true;
								}
								CS_0024_003C_003E8__locals56._003C_003E4__this.ICJNOIMEEJK(dataById, fKLGJMMHDNG);
							}
							LoggerHelper.Info($"[BedroomUnlock] [NoUILobbyLoadingSPanel],bedroomUnlockId = {CS_0024_003C_003E8__locals56._003C_003E4__this.BDKOHIHGPBP}");
							CS_0024_003C_003E8__locals56._003C_003E4__this.GMLMLIMEJAI(NECKPKCEBJM: false, 0);
							CS_0024_003C_003E8__locals56._003C_003E4__this.PPBPIOCJCFO(CS_0024_003C_003E8__locals56._003C_003E4__this.BDKOHIHGPBP);
							foreach (uint item5 in CS_0024_003C_003E8__locals56.unlockData.BFIBADGAMAD)
							{
								MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.GFJMAAEDKFA(item5);
							}
							Singleton<KCCEOAPFOEH>.Instance.HPGDDMBJJPD(CS_0024_003C_003E8__locals97.bedroomData);
							uint pGKGENFFKAE = Singleton<KCCEOAPFOEH>.Instance.LMJAAFOOIML(CS_0024_003C_003E8__locals97.bedroomData);
							MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.FMAENCNIFIH(pGKGENFFKAE);
							CS_0024_003C_003E8__locals56._003C_003E4__this.IPPHGLHMOEI();
							MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CustomEditMgr.ABLGEEGDFHK();
							CS_0024_003C_003E8__locals56._003C_003E4__this.CBCIAGLNEJI(CS_0024_003C_003E8__locals97.bedroomData, PCECOFFHEPC: false);
						}
					});
					Singleton<KOOODOBOGBA>.Instance.FFDLOOPMLEG(hEOHPEAKKPJ2);
				}
				else
				{
					CS_0024_003C_003E8__locals56.PKHBGIOFMOJ();
				}
			}
		});
	}

	private void BHEDIJKICLC(GameObject PJIBLJBPEAO)
	{
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		if (PLNDEKDFFBJ == -1)
		{
			ACOMMAGKGNF CS_0024_003C_003E8__locals33 = new ACOMMAGKGNF();
			CS_0024_003C_003E8__locals33._003C_003E4__this = this;
			CS_0024_003C_003E8__locals33.roomData = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(JFFHGMLMFFD);
			if (Singleton<EEDEOLNDCFF>.Instance.DFIOKDOMPMO(CS_0024_003C_003E8__locals33.roomData.HJIEKEMOAPE.First().Key, KAFGHMIAFED: true, 0L) < CS_0024_003C_003E8__locals33.roomData.HJIEKEMOAPE.First().Value)
			{
				OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(CS_0024_003C_003E8__locals33.roomData.HJIEKEMOAPE.First().Key);
				PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(225), oIJFLKHENML.LOFOELMBDBM.EFBNCCHMFCE));
				return;
			}
			Singleton<KCCEOAPFOEH>.Instance.KGEJCAEDAIK(JFFHGMLMFFD, (int errorCode) =>
			{
				if (errorCode == -1000001)
				{
					CS_0024_003C_003E8__locals33._003C_003E4__this.AGMMACCKCEI = false;
					string lABKAEMLGPH = HOMJKCMHFCE.OEFJKLGKDEC(800418, CS_0024_003C_003E8__locals33.roomData.FCHEDIPLFHF.EFBNCCHMFCE);
					GJKELFNADJN.BEBHKHNHPJM lCHDHKPOFMB = new GJKELFNADJN.BEBHKHNHPJM
					{
						GOKAKGKOBEB = GJKELFNADJN.BFIKAEIDBMH.Building,
						LABKAEMLGPH = lABKAEMLGPH,
						JFPNLPHGMGC = CS_0024_003C_003E8__locals33._003C_003E4__this.BBINCNLMKKN
					};
					CS_0024_003C_003E8__locals33._003C_003E4__this.KNLOEPNJDIK.SetTrigger("FadeOut");
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyLoadingSPanel, lCHDHKPOFMB, 0u, KOOODOBOGBA.OFPKOLFGBEM.Default, null, () =>
					{
						CS_0024_003C_003E8__locals33._003C_003E4__this.GMLMLIMEJAI(NECKPKCEBJM: false, CS_0024_003C_003E8__locals33._003C_003E4__this.PLNDEKDFFBJ);
					});
					CS_0024_003C_003E8__locals33._003C_003E4__this.LNKJOCFHAKK = true;
					Singleton<MessageSystemEx>.Instance.SendMessage(301099u, null, CS_0024_003C_003E8__locals33._003C_003E4__this.JFFHGMLMFFD);
				}
			});
			return;
		}
		OMPLFMBIDMA CS_0024_003C_003E8__locals31 = new OMPLFMBIDMA();
		CS_0024_003C_003E8__locals31._003C_003E4__this = this;
		CS_0024_003C_003E8__locals31.partId = BAPPMMNOIIL.get_Item(PLNDEKDFFBJ);
		CS_0024_003C_003E8__locals31.partData = LKPKEOCIFAI.HBCIGLLEPJB.GetDataById(CS_0024_003C_003E8__locals31.partId);
		if (Singleton<EEDEOLNDCFF>.Instance.DFIOKDOMPMO(CS_0024_003C_003E8__locals31.partData.HJIEKEMOAPE.First().Key, KAFGHMIAFED: true, 0L) < CS_0024_003C_003E8__locals31.partData.HJIEKEMOAPE.First().Value)
		{
			OIJFLKHENML oIJFLKHENML2 = HOMJKCMHFCE.OMFPOKKFHHO(CS_0024_003C_003E8__locals31.partData.HJIEKEMOAPE.First().Key);
			PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(225), oIJFLKHENML2.LOFOELMBDBM.EFBNCCHMFCE));
			return;
		}
		NPEFOAMKMLA(CS_0024_003C_003E8__locals31.partData, OLNJLCGMCGL: true);
		KJEMCOOPFLC(CS_0024_003C_003E8__locals31.partData);
		Singleton<KCCEOAPFOEH>.Instance.LCAOKHPOHFH(CS_0024_003C_003E8__locals31.partId, (int errorCode) =>
		{
			if (errorCode == -1000001)
			{
				CGBMGEDJEOK.GIHGGCIHBLK(1020692);
				bool fKLGJMMHDNG = false;
				CS_0024_003C_003E8__locals31._003C_003E4__this.AGMMACCKCEI = false;
				CS_0024_003C_003E8__locals31._003C_003E4__this.PKDLOJGFJBH(CS_0024_003C_003E8__locals31.partData);
				if (Singleton<KCCEOAPFOEH>.Instance.MLKJCANDMGC.MKBACBHADCP && Singleton<KCCEOAPFOEH>.Instance.MLKJCANDMGC.CGHFLKCLPIG != 0 && !Singleton<KCCEOAPFOEH>.Instance.APCHLAOOHJO)
				{
					fKLGJMMHDNG = true;
				}
				CS_0024_003C_003E8__locals31._003C_003E4__this.NFANGJBPCIE();
				CS_0024_003C_003E8__locals31._003C_003E4__this.ICJNOIMEEJK(CS_0024_003C_003E8__locals31.partData, fKLGJMMHDNG);
				Singleton<EEDEOLNDCFF>.Instance.ALOPDGAHIGG();
				Singleton<MessageSystemEx>.Instance.SendMessage(301099u, null, CS_0024_003C_003E8__locals31.partId);
			}
			CS_0024_003C_003E8__locals31._003C_003E4__this.NPEFOAMKMLA(CS_0024_003C_003E8__locals31.partData, OLNJLCGMCGL: false);
		});
	}

	private void KONJABBBGFF(bool NMBFAHLNFFF)
	{
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I8, but got I4
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			((long[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 3L;
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_0007: Stack underflow*/+ /*Error near IL_0007: Stack underflow*/;
			/*Error near IL_0007: Unknown opcode: 0xF5*/;
		}
		if ((int)/*Error near IL_0017: Stack underflow*/ <= -61)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_001c: Stack underflow*/ >= /*Error near IL_001c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_001d: Stack underflow*/* /*Error near IL_001d: Stack underflow*/;
		/*Error near IL_001d: Unknown opcode: 0xCB*/;
	}

	private void DLOFEACKEEJ()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = FFIHABJCMFF;
		MHCKECCEIAH.DCCGIKDBLPO(MGPDJBDGGAP).onClick = KPJGMDMKHHA;
		MHCKECCEIAH.DCCGIKDBLPO(GGMOOAPGDEF).onClick = FKKHFNPNKLA;
		MHCKECCEIAH.DCCGIKDBLPO(FBBNAPDKNMH).onClick = GCHKJDHENFN;
		MHCKECCEIAH.DCCGIKDBLPO(LALCJBFINAO).onClick = BHEDIJKICLC;
		MHCKECCEIAH.DCCGIKDBLPO(GMJHNFCHOAO).onClick = JNMPMGIKKFO;
		MHCKECCEIAH.DCCGIKDBLPO(PIELCPCFGNL).onClick = NNNAPHHLPBO;
		MHCKECCEIAH.DCCGIKDBLPO(EDCHJGDMODD).onClick = LAMFNDNEPNA;
		MHCKECCEIAH.DCCGIKDBLPO(NBKCOCLKFHG).onClick = ENODPOPIAKN;
		CMKMNMPAKDE.FNDPOPNPFMI = IDCKPAMIBAN;
		CMKMNMPAKDE.PLPAJEHLGFB = IEHPGLEKBFG;
		BNBIKOOBJNC.FNDPOPNPFMI = GEJBGAHBEJF;
		BNBIKOOBJNC.PLPAJEHLGFB = GGLEAPIDAMH;
	}

	private bool KIJNNENNMNJ()
	{
		NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(JFFHGMLMFFD);
		PKFKHBDEMNG.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.FCHEDIPLFHF);
		PPBPIOCJCFO(BDKOHIHGPBP);
		return true;
	}

	private void NFANGJBPCIE()
	{
		uint num = 0u;
		if (PLNDEKDFFBJ != -1)
		{
			num = BAPPMMNOIIL.get_Item(PLNDEKDFFBJ);
		}
		GIAEJLLODJM(BAPPMMNOIIL);
		if (PLNDEKDFFBJ != -1)
		{
			for (int i = 0; i < BAPPMMNOIIL.Count; i++)
			{
				if (num == BAPPMMNOIIL.get_Item(i))
				{
					PLNDEKDFFBJ = i;
					break;
				}
			}
		}
		CMKMNMPAKDE.OOBMAFNFHCM();
		CMKMNMPAKDE.EIIEDBELKHI(BAPPMMNOIIL);
		KJEEILOOPFC(PLNDEKDFFBJ);
		CMPPIKAGCKB(PLNDEKDFFBJ);
		PGLINHKLCOA = false;
	}

	private void NNNAPHHLPBO(GameObject PJIBLJBPEAO)
	{
		BDKOHIHGPBP = PLIDJDCGEFE();
		PPBPIOCJCFO(BDKOHIHGPBP);
	}

	private void GEJBGAHBEJF(LoopGridViewItem BPNAMLNEDMJ)
	{
		IILDMDPJFKK iMBDBDFDNLH = new IILDMDPJFKK(BPNAMLNEDMJ.transform);
		BPNAMLNEDMJ.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	[CompilerGenerated]
	private void LFLFFBNFPNC(object BPHHALPPCME)
	{
		DKBCBDCFAMD.fillAmount = Singleton<KCCEOAPFOEH>.Instance.FLFMMJELAOK();
		DCGKEPMOFJF.fillAmount = Singleton<KCCEOAPFOEH>.Instance.EEMIKCBIAPC();
		ELIKKADPGFM?.Kill();
		ELIKKADPGFM = DOTween.To(() => DCGKEPMOFJF.fillAmount, (float MDLJCPCEJCM) =>
		{
			DCGKEPMOFJF.fillAmount = MDLJCPCEJCM;
		}, DKBCBDCFAMD.fillAmount, 1.3f);
		ELIKKADPGFM.Play();
		if (!Singleton<KCCEOAPFOEH>.Instance.APCHLAOOHJO)
		{
			Singleton<KCCEOAPFOEH>.Instance.LCJPOLKJFEO();
		}
	}

	private void ONGDIJMOAOH()
	{
		BAPPMMNOIIL.Clear();
		if (LKPKEOCIFAI.KJDEDLLFFAM.GetDataById(JFFHGMLMFFD) != null && LKPKEOCIFAI.KJDEDLLFFAM.GetDataById(JFFHGMLMFFD).EKOGLCCPAPK.Count > 0)
		{
			BAPPMMNOIIL = LKPKEOCIFAI.KJDEDLLFFAM.GetDataById(JFFHGMLMFFD).EKOGLCCPAPK.ToList();
			GIAEJLLODJM(BAPPMMNOIIL);
		}
	}

	private void FJJIPMKLIHH()
	{
		bool jLDANEKNAAH = false;
		foreach (JLCGHOHHHDO item in FOKBADJPIFG)
		{
			if (item.MAIFJPCNBGP())
			{
				jLDANEKNAAH = true;
			}
		}
		LAJMPDNBNJG.KJKHOEOBEPE(jLDANEKNAAH);
		HJNCMLAJGGO.KJKHOEOBEPE(Singleton<KCCEOAPFOEH>.Instance.JDJONHKPFIB() > 0);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		MIFDJNKHAEC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num_1");
		GFHDGNNDPCF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextNumDot");
		IKMIHKKMLFG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_AddNum");
		PHFCKFEONJG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num_2");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		NILJJOGEGOD = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Item");
		MGPDJBDGGAP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_RoomChange");
		FBBNAPDKNMH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_RoomClean");
		GNPDMNBEOFB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_GrpLevelUpConsume");
		LALCJBFINAO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Clean");
		GGMOOAPGDEF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Reward");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		HLCPHHNFPDO = EBPOFLJGDIC.GMBACJEEACH<Component>("mObj_RedPoint_1");
		PPJLLJAAKJN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint_2");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		EMDFAECEFCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content_1");
		CAGOOGALKNF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpCurrency");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		JEBAHJAENOD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpAddNum");
		FBICFJCACBD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RoomChange");
		ACNJBLLHKAP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mList_RoomChange");
		PJDDKBPFDHA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpFinish");
		BIADDINIJDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLock");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		COLGLFMBKEK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpGoldConsume");
		FOBCCEGPHCE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Pic");
		JKHFHNBPKDF = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_RoomClean");
		IDKFIJEKKMN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Cleaned");
		FDFIJELPFCN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_MaxBreak");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		LFPEFNPMCEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Cleaning");
		FDDLDACIDGD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Item");
		PKFKHBDEMNG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name_1");
		BFLOENHMAJF = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimation_GrpLightMask");
		DKBCBDCFAMD = EBPOFLJGDIC.GMBACJEEACH<Image>("mBar_Lv");
		DCGKEPMOFJF = EBPOFLJGDIC.GMBACJEEACH<Image>("mBar_LvAdd");
		NFKIDPLLFGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpEmpty");
		ENMINDNPMPG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpState");
		CFADIOFLMKN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Mask");
		CDPLACJGHCJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpChrNum");
		ACGNCFKMIPG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv_1");
		MBANKHMKGGN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpChrNum_1");
		FAGCKBMDIDF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_AddNum_1");
		EGCOMLBMPLJ = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GrpChrNum");
		LAJMPDNBNJG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint_3");
		GHACHNLNKFJ = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_CleanTip");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		CAPPGFHFOHJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgDeco1");
		EILLHMAANLB = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GrpAddNum");
		FFLCOKKJCNH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_AddNum_2");
		ECCOOGCBCEC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRoomClean");
		KGDNMNJLCGL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRebuild");
		FHAMBCCADNF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Step1");
		DEJMMPCGOAM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Step2");
		JGAEJPKCBME = EBPOFLJGDIC.GMBACJEEACH<Component>("mTrans_GrpEmpty_1");
		BNBIKOOBJNC = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList_1");
		FKPGLACLAIK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpFurnishList");
		FEAMEJNNALG = EBPOFLJGDIC.GMBACJEEACH<Component>("mScrollListChild_Content_2");
		LFIKMMGOFBF = EBPOFLJGDIC.GMBACJEEACH<Component>("mAnimator_Dropdown");
		ICFOGKGLKPA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpQuest");
		NBKCOCLKFHG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Quest");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		LJNADICCCPC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpConsume1");
		FEBNFBODBPL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpConsume2");
		NCJOPHPLAMD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Item_1");
		JNPILGNPHGO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num_3");
		GMJHNFCHOAO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Step1");
		PIELCPCFGNL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Step2");
		KPFKBPOOFCD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content_3");
		EDCHJGDMODD = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnFurnish");
		CFKLKJLFDND = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRoomChangeTypeList");
		BPPGMBNAPJJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgLock");
		NDMGANGNDGC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgLock_1");
		PHBHMBMDALJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint_1");
		PAKHELNKFIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint_2");
		HJNCMLAJGGO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_QuestRedPoint");
		PGNKIKAEEDB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgRebuild");
		PDKHNKIFHAM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgClean");
	}

	private void IJCGCABPMKH(int DMPPOHIHHBJ)
	{
		KNLOEPNJDIK.SetTrigger("LvUp");
		JEBAHJAENOD.KJKHOEOBEPE(JLDANEKNAAH: true);
		IKMIHKKMLFG.text = $"+{DMPPOHIHHBJ}";
		HOPIHNJOMLO = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.5f, (object BPHHALPPCME) =>
		{
			BFLOENHMAJF.SetTrigger("FadeOut");
			HOPIHNJOMLO = null;
		});
		BPPCJMDDCHE = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.8f, (object BPHHALPPCME) =>
		{
			JEBAHJAENOD.KJKHOEOBEPE(JLDANEKNAAH: false);
			BPPCJMDDCHE = null;
		});
		if (PLNDEKDFFBJ == -1 || JFFHGMLMFFD == DEDBEKFFLDI)
		{
			return;
		}
		NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(JFFHGMLMFFD);
		POAKFPDCHCF dataById2 = LKPKEOCIFAI.HBCIGLLEPJB.GetDataById(BAPPMMNOIIL.get_Item(PLNDEKDFFBJ));
		if (dataById2.EHDGFHEKNMC == 0)
		{
			MBANKHMKGGN.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		MBANKHMKGGN.KJKHOEOBEPE(JLDANEKNAAH: true);
		FAGCKBMDIDF.text = HOMJKCMHFCE.OEFJKLGKDEC(800433, dataById.NAIMIILIFKG.EFBNCCHMFCE, dataById2.EHDGFHEKNMC);
		ECOCJEELKJL = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.6f, (object BPHHALPPCME) =>
		{
			EGCOMLBMPLJ.SetTrigger("FadeOut");
			ECOCJEELKJL = null;
		});
		AECJOOOEIGP = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.9f, (object BPHHALPPCME) =>
		{
			MBANKHMKGGN.KJKHOEOBEPE(JLDANEKNAAH: false);
			AECJOOOEIGP = null;
		});
	}

	protected override bool HCDKEKMLENA()
	{
		return AGMMACCKCEI;
	}

	private void CBCIAGLNEJI(HDPEHEPCJPD BNKOGPOBLLN, bool PCECOFFHEPC)
	{
		PBEPHKCDAKD CS_0024_003C_003E8__locals22 = new PBEPHKCDAKD();
		CS_0024_003C_003E8__locals22._003C_003E4__this = this;
		CS_0024_003C_003E8__locals22.needShowUI = PCECOFFHEPC;
		CS_0024_003C_003E8__locals22.bedroomData = BNKOGPOBLLN;
		LoggerHelper.Info($"[BedroomUnlock] [CheckOpenAvg],bedroomUnlockId = {CS_0024_003C_003E8__locals22.bedroomData.IHCHOJFOAAJ}，needShowUI = {CS_0024_003C_003E8__locals22.needShowUI}");
		if (CS_0024_003C_003E8__locals22.bedroomData.NACIJHEKJAI == 0 || CS_0024_003C_003E8__locals22.bedroomData.KMPINPBJDKF.Count != 6)
		{
			AGMMACCKCEI = true;
			Singleton<MessageSystemEx>.Instance.SendMessage(42255u, null, CS_0024_003C_003E8__locals22.bedroomData.IHCHOJFOAAJ);
			if (CS_0024_003C_003E8__locals22.needShowUI)
			{
				KNLOEPNJDIK.SetTrigger("FadeIn");
			}
			return;
		}
		BIMHIAPDNGO.PHBOCIGOKEC iKBICKDANDO = new BIMHIAPDNGO.PHBOCIGOKEC(new Vector3((float)CS_0024_003C_003E8__locals22.bedroomData.KMPINPBJDKF[0], (float)CS_0024_003C_003E8__locals22.bedroomData.KMPINPBJDKF[1], (float)CS_0024_003C_003E8__locals22.bedroomData.KMPINPBJDKF[2]), Quaternion.Euler((float)CS_0024_003C_003E8__locals22.bedroomData.KMPINPBJDKF[3], (float)CS_0024_003C_003E8__locals22.bedroomData.KMPINPBJDKF[4], (float)CS_0024_003C_003E8__locals22.bedroomData.KMPINPBJDKF[5]), new Vector3(1f, 1f, 1f));
		BIMHIAPDNGO bIMHIAPDNGO = new BIMHIAPDNGO(CS_0024_003C_003E8__locals22.bedroomData.NACIJHEKJAI, iKBICKDANDO);
		bIMHIAPDNGO.FOPAOAMGKIC = $"CleanBedRoom_{CS_0024_003C_003E8__locals22.bedroomData.IHCHOJFOAAJ}";
		bIMHIAPDNGO.PMKMNHMBHOP = true;
		bIMHIAPDNGO.HPPLELFEEAN = false;
		bIMHIAPDNGO.AOGMLPPEDNC(() =>
		{
			CS_0024_003C_003E8__locals22._003C_003E4__this.KONJABBBGFF(NMBFAHLNFFF: true);
		});
		bIMHIAPDNGO.JAGIHOMJNHF(() =>
		{
			CS_0024_003C_003E8__locals22._003C_003E4__this.AGMMACCKCEI = true;
			if (CS_0024_003C_003E8__locals22.needShowUI)
			{
				CS_0024_003C_003E8__locals22._003C_003E4__this.KNLOEPNJDIK.SetTrigger("FadeIn");
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(42255u, null, CS_0024_003C_003E8__locals22.bedroomData.IHCHOJFOAAJ);
		});
		bIMHIAPDNGO.KEJBAKJOBOF();
		KONJABBBGFF(NMBFAHLNFFF: false);
		AVG3DMainSystem.IMEHFOJFKKB.PLHHPCEHPML(bIMHIAPDNGO);
	}

	private void KJEMCOOPFLC(POAKFPDCHCF MMPKPAEKMHG)
	{
		GameObject gameObject = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.HLFGMILLKNJ();
		foreach (uint item in MMPKPAEKMHG.EMFLAKIJLKP)
		{
			KOALNCOOKKG kOALNCOOKKG = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(item);
			BoxCollider boxCollider = kOALNCOOKKG.IPLMDEILFHP();
			GameObject gameObject2 = kOALNCOOKKG.GBNCDMBLKMC();
			if (boxCollider != null && gameObject2 != null)
			{
				float num = Mathf.Max(boxCollider.size.x, boxCollider.size.y, boxCollider.size.z);
				if (Vector3.Distance(gameObject.transform.position, gameObject2.transform.position) <= num)
				{
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FFFPIHNNEOK(JFFHGMLMFFD);
					break;
				}
			}
		}
	}

	private void CBJECIAFCOO(HDPEHEPCJPD IMANAFKHDDF)
	{
		GMLMLIMEJAI(NECKPKCEBJM: false, -1);
		GDMPPKCOGAC(NJDLGIAADNE, OLNJLCGMCGL: false);
		NJDLGIAADNE = null;
		if (IMANAFKHDDF.EKPDJGAPIPA != 0)
		{
			NLHOIHDKDFA();
			POAKFPDCHCF dataById = LKPKEOCIFAI.HBCIGLLEPJB.GetDataById(IMANAFKHDDF.EKPDJGAPIPA);
			Transform gCHJIGEGKLP = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(dataById.MCKPDPHDGPE[0])?.HPNNKKAJCHP();
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.BCHKHEDHPCK(gCHJIGEGKLP);
			GMLMLIMEJAI(NECKPKCEBJM: true, IMANAFKHDDF.EKPDJGAPIPA);
			NJDLGIAADNE = dataById;
			GDMPPKCOGAC(NJDLGIAADNE, OLNJLCGMCGL: true);
			return;
		}
		if (IMANAFKHDDF.PAPJDGEPNMB == 3)
		{
			OEKIDGPEHCJ(IMANAFKHDDF);
			return;
		}
		NLHOIHDKDFA();
		string[] array = IMANAFKHDDF.JJNMKBFOFNL.Split(',');
		if (array.Length != 6)
		{
			Debug.LogError($"{IMANAFKHDDF.IHCHOJFOAAJ}的解锁表镜头字段错误，检查");
			return;
		}
		IFGAEMLHLFL.OPADFCOKLIM = new Vector3(array[0].PEJFEFKAJNC(), array[1].PEJFEFKAJNC(), array[2].PEJFEFKAJNC());
		IFGAEMLHLFL.NHOLIFGCJGI = new Vector3(array[3].PEJFEFKAJNC(), array[4].PEJFEFKAJNC(), array[5].PEJFEFKAJNC());
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.BCHKHEDHPCK(IFGAEMLHLFL, null, IMANAFKHDDF.LNCKHOIOCCK);
	}

	private void CMPPIKAGCKB(int JFDBEBMJNEE)
	{
		EILLHMAANLB.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (JFDBEBMJNEE != -1)
		{
			POAKFPDCHCF dataById = LKPKEOCIFAI.HBCIGLLEPJB.GetDataById(BAPPMMNOIIL.get_Item(JFDBEBMJNEE));
			if (!Singleton<KCCEOAPFOEH>.Instance.OOIACOFHJGD(dataById.EKOGLCCPAPK))
			{
				EILLHMAANLB.KJKHOEOBEPE(JLDANEKNAAH: true);
				FFLCOKKJCNH.text = $"+{dataById.GOLBJICPKEE}";
			}
		}
	}

	private void GMLMLIMEJAI(bool NECKPKCEBJM, uint CJJKMPMJOGB)
	{
		if (!NECKPKCEBJM)
		{
			foreach (uint item in PNEAPKGBLPO)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(item)?.PFFIJPJBPJM(EHFFMDCELCN: false);
			}
			PNEAPKGBLPO.Clear();
			return;
		}
		foreach (uint item2 in LKPKEOCIFAI.HBCIGLLEPJB.GetDataById(CJJKMPMJOGB).EMFLAKIJLKP)
		{
			KOALNCOOKKG kOALNCOOKKG = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(item2);
			if (kOALNCOOKKG != null)
			{
				PNEAPKGBLPO.Add(item2);
				kOALNCOOKKG.PFFIJPJBPJM(EHFFMDCELCN: true);
			}
		}
	}

	[CompilerGenerated]
	private void IKGFEGEOEGD(object BPHHALPPCME)
	{
		JEBAHJAENOD.KJKHOEOBEPE(JLDANEKNAAH: false);
		BPPCJMDDCHE = null;
	}

	[CompilerGenerated]
	private void GBDBMFPHDLE()
	{
		DLODMMBEMDK(NGADOECMJMP: true);
		APAOBDAILMD = false;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void GCHKJDHENFN(GameObject PJIBLJBPEAO)
	{
		LoopGridViewItem loopGridViewItem = CMKMNMPAKDE.LKJODPPBHEN(PLNDEKDFFBJ);
		if (loopGridViewItem != null)
		{
			(loopGridViewItem.DMLAAAJAFLL as PFFEPAHCOLI).GHFBIPNAGJM(JJBLGHEKMCD: true);
		}
		PLNDEKDFFBJ = -1;
		KPCMNMFFBOF(PLNDEKDFFBJ);
		KJEEILOOPFC(PLNDEKDFFBJ);
		CMPPIKAGCKB(PLNDEKDFFBJ);
	}

	private uint PLIDJDCGEFE()
	{
		LKPKEOCIFAI.CNKNPJCJGFH.ForcePreLoadAll();
		List<HDPEHEPCJPD> list = LKPKEOCIFAI.CNKNPJCJGFH.GetList();
		list = list.OrderBy((HDPEHEPCJPD x) => x.BJHIGAPDGBP).ToList();
		foreach (HDPEHEPCJPD item in list)
		{
			int num = Singleton<KCCEOAPFOEH>.Instance.PBFBBPMKLLI(item.IHCHOJFOAAJ);
			if (item.PAPJDGEPNMB == 2 && num == 1)
			{
				return item.IHCHOJFOAAJ;
			}
		}
		foreach (HDPEHEPCJPD item2 in list)
		{
			int num2 = Singleton<KCCEOAPFOEH>.Instance.PBFBBPMKLLI(item2.IHCHOJFOAAJ);
			if (item2.PAPJDGEPNMB == 3 && num2 == 1)
			{
				return item2.IHCHOJFOAAJ;
			}
		}
		uint num3 = 0u;
		foreach (HDPEHEPCJPD item3 in list)
		{
			if (item3.PAPJDGEPNMB == 2)
			{
				num3 = item3.IHCHOJFOAAJ;
				break;
			}
		}
		if (num3 != 0)
		{
			return num3;
		}
		foreach (HDPEHEPCJPD item4 in list)
		{
			if (item4.PAPJDGEPNMB == 3)
			{
				num3 = item4.IHCHOJFOAAJ;
				break;
			}
		}
		return num3;
	}

	private void FFIHABJCMFF(GameObject PJIBLJBPEAO)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	private void CDGGKHCGPDH()
	{
		JEBAHJAENOD.KJKHOEOBEPE(JLDANEKNAAH: false);
		IKMIHKKMLFG.text = "0";
		MBANKHMKGGN.KJKHOEOBEPE(JLDANEKNAAH: false);
		FAGCKBMDIDF.text = "";
	}

	private void NPEFOAMKMLA(POAKFPDCHCF MMPKPAEKMHG, bool OLNJLCGMCGL)
	{
		foreach (uint item in MMPKPAEKMHG.EMFLAKIJLKP)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(item).BICMPIPKKFC = OLNJLCGMCGL;
		}
	}

	private uint KIBPAMAOOBN()
	{
		LKPKEOCIFAI.CNKNPJCJGFH.ForcePreLoadAll();
		List<HDPEHEPCJPD> list = LKPKEOCIFAI.CNKNPJCJGFH.GetList();
		list = list.OrderBy((HDPEHEPCJPD x) => x.BJHIGAPDGBP).ToList();
		bool flag = true;
		foreach (HDPEHEPCJPD item in list)
		{
			if (Singleton<KCCEOAPFOEH>.Instance.PBFBBPMKLLI(item.IHCHOJFOAAJ) != 2)
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			return list.get_Item(0).IHCHOJFOAAJ;
		}
		bool flag2 = true;
		foreach (HDPEHEPCJPD item2 in list)
		{
			int num = Singleton<KCCEOAPFOEH>.Instance.PBFBBPMKLLI(item2.IHCHOJFOAAJ);
			if (item2.PAPJDGEPNMB != 1 && num != 2)
			{
				flag2 = false;
				break;
			}
		}
		if (flag2)
		{
			return list.get_Item(0).IHCHOJFOAAJ;
		}
		bool flag3 = true;
		foreach (HDPEHEPCJPD item3 in list)
		{
			int num2 = Singleton<KCCEOAPFOEH>.Instance.PBFBBPMKLLI(item3.IHCHOJFOAAJ);
			if (item3.PAPJDGEPNMB == 1 && num2 != 2)
			{
				flag3 = false;
				break;
			}
		}
		if (flag3)
		{
			return PLIDJDCGEFE();
		}
		return OBMBILDBBIC();
	}

	private void PJDJHAAOFLJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (JFFHGMLMFFD == DEDBEKFFLDI && BDKOHIHGPBP != 0)
		{
			HDPEHEPCJPD dataById = LKPKEOCIFAI.CNKNPJCJGFH.GetDataById(BDKOHIHGPBP);
			JGDOEFGGBDC(dataById);
			BNBIKOOBJNC.OOBMAFNFHCM();
		}
	}

	private void GGLEAPIDAMH(int JFDBEBMJNEE, LoopGridViewItem BPNAMLNEDMJ)
	{
		IILDMDPJFKK obj = BPNAMLNEDMJ.DMLAAAJAFLL as IILDMDPJFKK;
		HDPEHEPCJPD hDPEHEPCJPD = DOLMCPPBGBM.get_Item(JFDBEBMJNEE);
		obj.PKBKGFGNFBL(hDPEHEPCJPD, JFDBEBMJNEE, BFJOCJCCPOG);
		obj.GHFBIPNAGJM(BDKOHIHGPBP != hDPEHEPCJPD.BJHIGAPDGBP);
	}

	private void ECOEFPGGDJL()
	{
		IEFJJDIPBFP.JPCFHINBFMJ.LPGHBBNLIFA(MDBOOEDJLKF: true);
		MLMKNPCIAIB(5000u, PJDJHAAOFLJ);
		CDGGKHCGPDH();
		BFLFEDEBKHE();
	}

	private void NLHOIHDKDFA()
	{
		if (!APAOBDAILMD)
		{
			return;
		}
		DLODMMBEMDK(NGADOECMJMP: false);
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(0.5f, () =>
		{
			Singleton<FBMILMFLJFI>.Instance.FGHOGDJMLMJ(OPAIOHOAACK.Lobby);
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.5f, () =>
			{
				DLODMMBEMDK(NGADOECMJMP: true);
				APAOBDAILMD = false;
			}, Ease.Linear, EECHJBEKAJE: false);
		}, Ease.Linear, EECHJBEKAJE: false);
	}

	private void GIAEJLLODJM(List<uint> BAPPMMNOIIL)
	{
		BAPPMMNOIIL.Sort((uint a, uint b) =>
		{
			POAKFPDCHCF dataById = LKPKEOCIFAI.HBCIGLLEPJB.GetDataById(a);
			POAKFPDCHCF dataById2 = LKPKEOCIFAI.HBCIGLLEPJB.GetDataById(b);
			bool flag = Singleton<KCCEOAPFOEH>.Instance.OOIACOFHJGD(a);
			bool flag2 = Singleton<KCCEOAPFOEH>.Instance.OOIACOFHJGD(b);
			bool flag3 = dataById.DOOMPPCCIDO <= Singleton<KCCEOAPFOEH>.Instance.CBPPKGOOKKL;
			bool flag4 = dataById2.DOOMPPCCIDO <= Singleton<KCCEOAPFOEH>.Instance.CBPPKGOOKKL;
			if (flag != flag2)
			{
				if (!flag)
				{
					return -1;
				}
				return 1;
			}
			if (flag3 != flag4)
			{
				if (!flag3)
				{
					return 1;
				}
				return -1;
			}
			return (int)((dataById.NMNEGHKEJHB != dataById2.NMNEGHKEJHB) ? (dataById.NMNEGHKEJHB - dataById2.NMNEGHKEJHB) : (a - b));
		});
	}

	private void GMLMLIMEJAI(bool NECKPKCEBJM, int JFDBEBMJNEE)
	{
		if (!NECKPKCEBJM)
		{
			foreach (uint item in PNEAPKGBLPO)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(item)?.PFFIJPJBPJM(EHFFMDCELCN: false);
			}
			PNEAPKGBLPO.Clear();
			return;
		}
		foreach (uint item2 in LKPKEOCIFAI.HBCIGLLEPJB.GetDataById(BAPPMMNOIIL.get_Item(JFDBEBMJNEE)).EMFLAKIJLKP)
		{
			KOALNCOOKKG kOALNCOOKKG = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(item2);
			if (kOALNCOOKKG != null)
			{
				PNEAPKGBLPO.Add(item2);
				kOALNCOOKKG.PFFIJPJBPJM(EHFFMDCELCN: true);
			}
		}
	}

	private void CMPPIKAGCKB(HDPEHEPCJPD IMANAFKHDDF)
	{
		EILLHMAANLB.KJKHOEOBEPE(JLDANEKNAAH: false);
		HDPEHEPCJPD dataById = LKPKEOCIFAI.CNKNPJCJGFH.GetDataById(IMANAFKHDDF.BJHIGAPDGBP);
		if (dataById != null && dataById.GOLBJICPKEE != 0)
		{
			EILLHMAANLB.KJKHOEOBEPE(JLDANEKNAAH: true);
			FFLCOKKJCNH.text = $"+{dataById.GOLBJICPKEE}";
		}
	}

	public CJEECKCOALA(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = true;
		if (BLBAOLKJKLI.CEGOMBCLFEM == null)
		{
			JFFHGMLMFFD = 101u;
			HDMALLJCHOM = 0u;
		}
		else
		{
			GIFIECIOHNA gIFIECIOHNA = (GIFIECIOHNA)BLBAOLKJKLI.CEGOMBCLFEM;
			JFFHGMLMFFD = gIFIECIOHNA.JFFHGMLMFFD;
			HDMALLJCHOM = gIFIECIOHNA.HDMALLJCHOM;
		}
	}

	[CompilerGenerated]
	private void NAAPLLJOANB(object BPHHALPPCME)
	{
		BFLOENHMAJF.SetTrigger("FadeOut");
		HOPIHNJOMLO = null;
	}

	private void LFCMFHHKIBC(uint FGGOFDJBDKM)
	{
		ADLDDKLKDHE CS_0024_003C_003E8__locals13 = new ADLDDKLKDHE();
		CS_0024_003C_003E8__locals13._003C_003E4__this = this;
		CS_0024_003C_003E8__locals13.roomId = FGGOFDJBDKM;
		DLODMMBEMDK(NGADOECMJMP: false);
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(0.4f, () =>
		{
			CS_0024_003C_003E8__locals13._003C_003E4__this.GDMPPKCOGAC(CS_0024_003C_003E8__locals13._003C_003E4__this.NJDLGIAADNE, OLNJLCGMCGL: false);
			CS_0024_003C_003E8__locals13._003C_003E4__this.NJDLGIAADNE = null;
			CS_0024_003C_003E8__locals13._003C_003E4__this.NJDNBOACFCK();
			CS_0024_003C_003E8__locals13._003C_003E4__this.KIBMEOJOHEF = false;
			CS_0024_003C_003E8__locals13._003C_003E4__this.GCNJGAJAKAJ = (int)CS_0024_003C_003E8__locals13.roomId;
			if (CS_0024_003C_003E8__locals13.roomId != 109 && CS_0024_003C_003E8__locals13._003C_003E4__this.APAOBDAILMD)
			{
				Singleton<FBMILMFLJFI>.Instance.FGHOGDJMLMJ(OPAIOHOAACK.Lobby);
				CS_0024_003C_003E8__locals13._003C_003E4__this.APAOBDAILMD = false;
			}
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.PLAKOPLDFLN(CS_0024_003C_003E8__locals13.roomId);
		});
	}

	public static void GNFIKCFEJBJ(uint FGGOFDJBDKM)
	{
		DGFLBGPGBOO CS_0024_003C_003E8__locals3 = new DGFLBGPGBOO();
		CS_0024_003C_003E8__locals3.roomId = FGGOFDJBDKM;
		ICEOPPNKGKL = CS_0024_003C_003E8__locals3.roomId;
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(0.5f, () =>
		{
			Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.RoomAllDynamicFurnitureLoaded, DFKMMPNMDGC);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.PLAKOPLDFLN(CS_0024_003C_003E8__locals3.roomId);
		});
	}

	[CompilerGenerated]
	private void HJOLOICKACE(object BPHHALPPCME)
	{
		MBANKHMKGGN.KJKHOEOBEPE(JLDANEKNAAH: false);
		AECJOOOEIGP = null;
	}

	private void BFLFEDEBKHE()
	{
		MBIMMNFANBA(JNOOKJGMNBC);
		LKPKEOCIFAI.JIBMJKOPLEJ.ForcePreLoadAll();
		List<NGGBAOMODNK> list = LKPKEOCIFAI.JIBMJKOPLEJ.GetList();
		List<NGGBAOMODNK> list2 = new List<NGGBAOMODNK>();
		foreach (NGGBAOMODNK item in list)
		{
			bool flag = LobbyHelper.AJNNEDLFFAO(item.FDKMFJFIDEI);
			if ((item.DJGPIFCAILJ == 1) & flag)
			{
				list2.Add(item);
			}
			if ((item.DJGPIFCAILJ == 3) & flag)
			{
				list2.Add(item);
			}
		}
		list2.Sort((NGGBAOMODNK a, NGGBAOMODNK b) => (int)(a.EJOEJOKBFHH - b.EJOEJOKBFHH));
		foreach (NGGBAOMODNK item2 in list2)
		{
			JLCGHOHHHDO jLCGHOHHHDO = new JLCGHOHHHDO(ACNJBLLHKAP.GHHMGPGKEBD());
			jLCGHOHHHDO.PKBKGFGNFBL(item2, item2.EJOEJOKBFHH == JFFHGMLMFFD, GMJJJACJGCD);
			FOKBADJPIFG.Add(jLCGHOHHHDO);
		}
	}

	[CompilerGenerated]
	private void CKDHOHDNAPD(object DMLAAAJAFLL)
	{
		KNLOEPNJDIK.SetTrigger("FadeIn");
		AGMMACCKCEI = true;
		DLODMMBEMDK(NGADOECMJMP: true);
		IPPHGLHMOEI();
		Singleton<MessageSystemEx>.Instance.SendMessage(301105u, null);
	}

	private void BBINCNLMKKN()
	{
	}

	private void IDCKPAMIBAN(LoopGridViewItem BPNAMLNEDMJ)
	{
		PFFEPAHCOLI iMBDBDFDNLH = new PFFEPAHCOLI(BPNAMLNEDMJ.transform);
		BPNAMLNEDMJ.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private bool PFBGJEBGPBC(uint ANKNHHCEPNM, bool BOJOOIHEPLA = false)
	{
		JFFHGMLMFFD = ANKNHHCEPNM;
		IPPHGLHMOEI();
		if (JFFHGMLMFFD == DEDBEKFFLDI)
		{
			ICFOGKGLKPA.KJKHOEOBEPE(JLDANEKNAAH: true);
			HJNCMLAJGGO.KJKHOEOBEPE(Singleton<KCCEOAPFOEH>.Instance.JDJONHKPFIB() > 0);
			ECCOOGCBCEC.KJKHOEOBEPE(JLDANEKNAAH: false);
			KGDNMNJLCGL.KJKHOEOBEPE(JLDANEKNAAH: true);
			if (BDKOHIHGPBP == 0)
			{
				BDKOHIHGPBP = KIBPAMAOOBN();
			}
			NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(JFFHGMLMFFD);
			FOBCCEGPHCE.sprite = APCFNMEIDEM.FNKEFLJIMAK(dataById.OALJEBFEIHF);
			CAPPGFHFOHJ.sprite = APCFNMEIDEM.PCCIIJLMPLK(dataById.JLOJGFJFHBM);
			FJJIPMKLIHH();
			return KIJNNENNMNJ();
		}
		ICFOGKGLKPA.KJKHOEOBEPE(JLDANEKNAAH: false);
		ECCOOGCBCEC.KJKHOEOBEPE(JLDANEKNAAH: true);
		KGDNMNJLCGL.KJKHOEOBEPE(JLDANEKNAAH: false);
		NGGBAOMODNK dataById2 = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(JFFHGMLMFFD);
		ONGDIJMOAOH();
		DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(dataById2.FCHEDIPLFHF);
		PKFKHBDEMNG.text = JPKBLHJDOAI.MEKONCAOKFG(dataById2.FCHEDIPLFHF);
		FOBCCEGPHCE.sprite = APCFNMEIDEM.FNKEFLJIMAK(dataById2.OALJEBFEIHF);
		CAPPGFHFOHJ.sprite = APCFNMEIDEM.PCCIIJLMPLK(dataById2.JLOJGFJFHBM);
		HCCCMKBBEIF.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (dataById2.NDOHFEGLJOC || Singleton<KCCEOAPFOEH>.Instance.AOEHMNIPLBF(JFFHGMLMFFD))
		{
			JKHFHNBPKDF.SetInteger("Switch", 2);
			GHACHNLNKFJ.KJKHOEOBEPE(JLDANEKNAAH: false);
			PLNDEKDFFBJ = 0;
		}
		else if (dataById2.LBMALCOBPLO > Singleton<KCCEOAPFOEH>.Instance.CBPPKGOOKKL)
		{
			JKHFHNBPKDF.SetInteger("Switch", 0);
			if (dataById2.JINKPHMFNAN.Count > 0)
			{
				COLGLFMBKEK.KJKHOEOBEPE(JLDANEKNAAH: true);
				GCLAMIDCKEG.sprite = APCFNMEIDEM.JDOODAFMHIC(dataById2.JINKPHMFNAN.First().Key);
				ALECGJNLLNK.text = dataById2.JINKPHMFNAN.First().Value.ToString();
			}
			else
			{
				COLGLFMBKEK.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			GHACHNLNKFJ.KJKHOEOBEPE(JLDANEKNAAH: false);
			PLNDEKDFFBJ = -1;
		}
		else
		{
			JKHFHNBPKDF.SetInteger("Switch", 1);
			PLNDEKDFFBJ = -1;
			GHACHNLNKFJ.KJKHOEOBEPE(JLDANEKNAAH: false);
			if (dataById2.JINKPHMFNAN.Count > 0)
			{
				COLGLFMBKEK.KJKHOEOBEPE(JLDANEKNAAH: true);
				uint key = dataById2.JINKPHMFNAN.First().Key;
				int num = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(key, 0L);
				GCLAMIDCKEG.sprite = APCFNMEIDEM.JDOODAFMHIC(key);
				ALECGJNLLNK.text = dataById2.JINKPHMFNAN.First().Value.ToString();
				if (num >= dataById2.JINKPHMFNAN.First().Value)
				{
					ALECGJNLLNK.color = BJELBPNBMGF.JPDCCPKBBJJ("403D38");
					GHACHNLNKFJ.KJKHOEOBEPE(JLDANEKNAAH: true);
				}
				else
				{
					ALECGJNLLNK.color = OGHFECDKBND.PKGCJACBLPD;
				}
				string jOKMLKMJMFD = "Main/Lobby/Clean/Room/" + dataById2.FDKMFJFIDEI;
				HCCCMKBBEIF.KJKHOEOBEPE(Singleton<EDKIFPKEJCF>.Instance.HIIEBPJCGFN(jOKMLKMJMFD));
			}
		}
		if (BOJOOIHEPLA)
		{
			PLNDEKDFFBJ = -1;
		}
		else if (HDMALLJCHOM != 0)
		{
			for (int i = 0; i < BAPPMMNOIIL.Count; i++)
			{
				if (LKPKEOCIFAI.HBCIGLLEPJB.GetDataById(BAPPMMNOIIL.get_Item(i)).EMFLAKIJLKP.Contains(HDMALLJCHOM))
				{
					PLNDEKDFFBJ = i;
					break;
				}
			}
		}
		NFKIDPLLFGA.KJKHOEOBEPE(BAPPMMNOIIL.Count <= 0);
		FBBNAPDKNMH.KJKHOEOBEPE(BAPPMMNOIIL.Count > 0);
		ENMINDNPMPG.KJKHOEOBEPE(BAPPMMNOIIL.Count > 0);
		CMKMNMPAKDE.NDHGHLJMJKB = BAPPMMNOIIL.Count;
		CMKMNMPAKDE.OOBMAFNFHCM();
		CMKMNMPAKDE.EIIEDBELKHI(BAPPMMNOIIL);
		CMKMNMPAKDE.CHMBEHKCGJE(PLNDEKDFFBJ);
		FJJIPMKLIHH();
		KPCMNMFFBOF(PLNDEKDFFBJ);
		KJEEILOOPFC(PLNDEKDFFBJ);
		CMPPIKAGCKB(PLNDEKDFFBJ);
		return true;
	}

	private void BFJOCJCCPOG(IILDMDPJFKK BPNAMLNEDMJ)
	{
		BDKOHIHGPBP = BPNAMLNEDMJ.IMANAFKHDDF.BJHIGAPDGBP;
		BNBIKOOBJNC.OOBMAFNFHCM();
		CBJECIAFCOO(BPNAMLNEDMJ.IMANAFKHDDF);
		JGDOEFGGBDC(BPNAMLNEDMJ.IMANAFKHDDF);
		CMPPIKAGCKB(BPNAMLNEDMJ.IMANAFKHDDF);
	}

	private EFGHMMGEKOK CDBAKAPKMHD(uint ACLCIKLAFPD)
	{
		HDPEHEPCJPD dataById = LKPKEOCIFAI.CNKNPJCJGFH.GetDataById(ACLCIKLAFPD);
		if (dataById == null || dataById.PAPJDGEPNMB == 1)
		{
			return EFGHMMGEKOK.BuildRoom;
		}
		return EFGHMMGEKOK.CleanPart;
	}

	[CompilerGenerated]
	private void FAPAJMIKHIC()
	{
		Singleton<FBMILMFLJFI>.Instance.FGHOGDJMLMJ(OPAIOHOAACK.Lobby);
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.5f, () =>
		{
			DLODMMBEMDK(NGADOECMJMP: true);
			APAOBDAILMD = false;
		}, Ease.Linear, EECHJBEKAJE: false);
	}

	private void MBIMMNFANBA(bool IDJOLHPECMD)
	{
		CFKLKJLFDND.KJKHOEOBEPE(IDJOLHPECMD);
	}

	private void PKDLOJGFJBH(POAKFPDCHCF MMPKPAEKMHG)
	{
		foreach (uint item in MMPKPAEKMHG.EMFLAKIJLKP)
		{
			KOALNCOOKKG kOALNCOOKKG = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(item);
			if (kOALNCOOKKG != null)
			{
				LOJHDGOOAAH.Add(kOALNCOOKKG);
			}
		}
		if (MMPKPAEKMHG.COLAKCDFLMJ == null || MMPKPAEKMHG.COLAKCDFLMJ.Count <= 0)
		{
			return;
		}
		foreach (string item2 in MMPKPAEKMHG.COLAKCDFLMJ)
		{
			LADOHPMCMBF.Add(item2);
		}
	}

	private void KPJGMDMKHHA(GameObject PJIBLJBPEAO)
	{
		JNOOKJGMNBC = !JNOOKJGMNBC;
		MBIMMNFANBA(JNOOKJGMNBC);
	}

	private void ACHLDIEBPPP(int JFDBEBMJNEE)
	{
		LoopGridViewItem loopGridViewItem = CMKMNMPAKDE.LKJODPPBHEN(PLNDEKDFFBJ);
		if (loopGridViewItem != null)
		{
			(loopGridViewItem.DMLAAAJAFLL as PFFEPAHCOLI).GHFBIPNAGJM(JJBLGHEKMCD: true);
		}
		PLNDEKDFFBJ = JFDBEBMJNEE;
		LoopGridViewItem loopGridViewItem2 = CMKMNMPAKDE.LKJODPPBHEN(PLNDEKDFFBJ);
		if (loopGridViewItem2 != null)
		{
			(loopGridViewItem2.DMLAAAJAFLL as PFFEPAHCOLI).GHFBIPNAGJM(JJBLGHEKMCD: false);
		}
		KPCMNMFFBOF(PLNDEKDFFBJ);
		KJEEILOOPFC(PLNDEKDFFBJ);
		CMPPIKAGCKB(PLNDEKDFFBJ);
	}

	private void IEHPGLEKBFG(int JFDBEBMJNEE, LoopGridViewItem BPNAMLNEDMJ)
	{
		PFFEPAHCOLI obj = BPNAMLNEDMJ.DMLAAAJAFLL as PFFEPAHCOLI;
		POAKFPDCHCF dataById = LKPKEOCIFAI.HBCIGLLEPJB.GetDataById(BAPPMMNOIIL.get_Item(JFDBEBMJNEE));
		obj.PKBKGFGNFBL(dataById, JFDBEBMJNEE, ACHLDIEBPPP);
		obj.GHFBIPNAGJM(JFDBEBMJNEE != PLNDEKDFFBJ);
	}

	private void ICJNOIMEEJK(POAKFPDCHCF MMPKPAEKMHG, bool FKLGJMMHDNG)
	{
		CIENMBBLEMC CS_0024_003C_003E8__locals16 = new CIENMBBLEMC();
		CS_0024_003C_003E8__locals16.isUpdate = FKLGJMMHDNG;
		CS_0024_003C_003E8__locals16._003C_003E4__this = this;
		DLODMMBEMDK(NGADOECMJMP: false);
		KNLOEPNJDIK.SetTrigger("FadeOut");
		CS_0024_003C_003E8__locals16.count = MMPKPAEKMHG.EMFLAKIJLKP.Count;
		foreach (uint item in MMPKPAEKMHG.EMFLAKIJLKP)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(item).DLFMFHKOPDO.LMLELCEIMCF(() =>
			{
				CS_0024_003C_003E8__locals16.count--;
				if (CS_0024_003C_003E8__locals16.count <= 0)
				{
					if (CS_0024_003C_003E8__locals16.isUpdate)
					{
						CS_0024_003C_003E8__locals16._003C_003E4__this.KNLOEPNJDIK.SetTrigger("FadeIn");
						CS_0024_003C_003E8__locals16._003C_003E4__this.JMNKAHAFJKC(1f, (object data) =>
						{
							CS_0024_003C_003E8__locals16._003C_003E4__this.IPPHGLHMOEI();
							DKGFBKGAMBF.PMOJKNFGDMF pMOJKNFGDMF = new DKGFBKGAMBF.PMOJKNFGDMF();
							CS_0024_003C_003E8__locals16._003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: true);
							pMOJKNFGDMF.GABHIJJKEOE = () =>
							{
								CS_0024_003C_003E8__locals16._003C_003E4__this.AGMMACCKCEI = true;
							};
							Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyLvUpDialog, pMOJKNFGDMF);
						});
					}
					else
					{
						CS_0024_003C_003E8__locals16._003C_003E4__this.KNLOEPNJDIK.SetTrigger("FadeIn");
						CS_0024_003C_003E8__locals16._003C_003E4__this.JMNKAHAFJKC(1f, (object data) =>
						{
							CS_0024_003C_003E8__locals16._003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: true);
							CS_0024_003C_003E8__locals16._003C_003E4__this.IPPHGLHMOEI();
							CS_0024_003C_003E8__locals16._003C_003E4__this.AGMMACCKCEI = true;
							Singleton<MessageSystemEx>.Instance.SendMessage(301104u, null);
						});
					}
				}
			});
		}
	}

	private void IPPHGLHMOEI()
	{
		if (JFFHGMLMFFD == DEDBEKFFLDI)
		{
			IEFJJDIPBFP.JPCFHINBFMJ.AEPHPDAIKNC("91073,91074");
		}
		else
		{
			IEFJJDIPBFP.JPCFHINBFMJ.AEPHPDAIKNC("202");
		}
		EDFHCMEEOFN();
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		IPPHGLHMOEI();
		FJJIPMKLIHH();
		if (LNKJOCFHAKK)
		{
			CKABEEBNABE();
		}
		if (PGLINHKLCOA)
		{
			NFANGJBPCIE();
		}
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.DMEFFBKPJNO(KGLHBNLBMMA: false);
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FCHGPGONDMM(HAMJCPFIONN: false);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.AMMNNADFPOD(KGLHBNLBMMA: false);
		PFBGJEBGPBC(JFFHGMLMFFD);
	}

	private void KJHGAHFDKHG()
	{
		DLODMMBEMDK(NGADOECMJMP: false);
		CGBMGEDJEOK.GIHGGCIHBLK(1020691);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.ICDJMJGGENH(JFFHGMLMFFD, () =>
		{
		});
		JMNKAHAFJKC(2f, (object DMLAAAJAFLL) =>
		{
			KNLOEPNJDIK.SetTrigger("FadeIn");
			AGMMACCKCEI = true;
			DLODMMBEMDK(NGADOECMJMP: true);
			IPPHGLHMOEI();
			Singleton<MessageSystemEx>.Instance.SendMessage(301105u, null);
		});
	}

	private void KJEEILOOPFC(int JFDBEBMJNEE)
	{
		FBBNAPDKNMH.interactable = JFDBEBMJNEE != -1;
		if (JFDBEBMJNEE == -1)
		{
			NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(JFFHGMLMFFD);
			CDPLACJGHCJ.KJKHOEOBEPE(JLDANEKNAAH: false);
			if (dataById.NDOHFEGLJOC || Singleton<KCCEOAPFOEH>.Instance.AOEHMNIPLBF(JFFHGMLMFFD))
			{
				LFPEFNPMCEA.KJKHOEOBEPE(JLDANEKNAAH: false);
				IDKFIJEKKMN.KJKHOEOBEPE(JLDANEKNAAH: true);
				FDFIJELPFCN.KJKHOEOBEPE(JLDANEKNAAH: false);
				return;
			}
			if (dataById.LBMALCOBPLO > Singleton<KCCEOAPFOEH>.Instance.CBPPKGOOKKL)
			{
				LFPEFNPMCEA.KJKHOEOBEPE(JLDANEKNAAH: false);
				IDKFIJEKKMN.KJKHOEOBEPE(JLDANEKNAAH: false);
				FDFIJELPFCN.KJKHOEOBEPE(JLDANEKNAAH: true);
				LDIMAGLOLCN.text = HOMJKCMHFCE.OEFJKLGKDEC(800409, dataById.LBMALCOBPLO);
				return;
			}
			LFPEFNPMCEA.KJKHOEOBEPE(JLDANEKNAAH: true);
			EDCHJGDMODD.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
			LALCJBFINAO.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
			LJNADICCCPC.KJKHOEOBEPE(JLDANEKNAAH: true);
			FEBNFBODBPL.KJKHOEOBEPE(JLDANEKNAAH: false);
			EBDCJPEMKJI.text = HOMJKCMHFCE.OEFJKLGKDEC(800405);
			string jOKMLKMJMFD = "Main/Lobby/Clean/Room/" + dataById.FDKMFJFIDEI;
			FDNICKBIGMP.KJKHOEOBEPE(Singleton<EDKIFPKEJCF>.Instance.HIIEBPJCGFN(jOKMLKMJMFD));
			IDKFIJEKKMN.KJKHOEOBEPE(JLDANEKNAAH: false);
			FDFIJELPFCN.KJKHOEOBEPE(JLDANEKNAAH: false);
			if (dataById.JINKPHMFNAN.Count > 0)
			{
				uint key = dataById.JINKPHMFNAN.First().Key;
				int num = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(key, 0L);
				FDDLDACIDGD.sprite = APCFNMEIDEM.JDOODAFMHIC(key);
				MIFDJNKHAEC.text = dataById.JINKPHMFNAN.First().Value.ToString();
				if (num >= dataById.JINKPHMFNAN.First().Value)
				{
					MIFDJNKHAEC.color = OGHFECDKBND.BEKAIPOCDPC;
				}
				else
				{
					MIFDJNKHAEC.color = OGHFECDKBND.PKGCJACBLPD;
				}
			}
			return;
		}
		POAKFPDCHCF dataById2 = LKPKEOCIFAI.HBCIGLLEPJB.GetDataById(BAPPMMNOIIL.get_Item(JFDBEBMJNEE));
		CDPLACJGHCJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (!Singleton<KCCEOAPFOEH>.Instance.AOEHMNIPLBF(dataById2.FDDMBOMMIPI) || dataById2.LBMALCOBPLO > Singleton<KCCEOAPFOEH>.Instance.CBPPKGOOKKL)
		{
			LFPEFNPMCEA.KJKHOEOBEPE(JLDANEKNAAH: false);
			IDKFIJEKKMN.KJKHOEOBEPE(JLDANEKNAAH: false);
			FDFIJELPFCN.KJKHOEOBEPE(JLDANEKNAAH: true);
			if (Singleton<KCCEOAPFOEH>.Instance.AOEHMNIPLBF(dataById2.FDDMBOMMIPI))
			{
				LDIMAGLOLCN.text = HOMJKCMHFCE.OEFJKLGKDEC(800409, dataById2.LBMALCOBPLO);
			}
			else
			{
				LDIMAGLOLCN.text = HOMJKCMHFCE.OEFJKLGKDEC(800422);
			}
			return;
		}
		if (Singleton<KCCEOAPFOEH>.Instance.OOIACOFHJGD(dataById2.EKOGLCCPAPK))
		{
			LFPEFNPMCEA.KJKHOEOBEPE(JLDANEKNAAH: false);
			IDKFIJEKKMN.KJKHOEOBEPE(JLDANEKNAAH: true);
			FDFIJELPFCN.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		LFPEFNPMCEA.KJKHOEOBEPE(JLDANEKNAAH: true);
		EDCHJGDMODD.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
		LALCJBFINAO.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
		LJNADICCCPC.KJKHOEOBEPE(JLDANEKNAAH: true);
		FEBNFBODBPL.KJKHOEOBEPE(JLDANEKNAAH: false);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(dataById2.EMFLAKIJLKP[0]);
		LEHLFIHMDPK dataById3 = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(dataById2.EMFLAKIJLKP[0]);
		if (dataById3 != null && JKMBECCFDJK.CDHEEBAMEAN(dataById3.DGHOJHOFNFP))
		{
			EBDCJPEMKJI.text = HOMJKCMHFCE.OEFJKLGKDEC(800405);
		}
		else
		{
			EBDCJPEMKJI.text = HOMJKCMHFCE.OEFJKLGKDEC(800434);
		}
		FDNICKBIGMP.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (dataById2.FEDNBMLDFPE == 1)
		{
			string jOKMLKMJMFD2 = "Main/Lobby/Clean/Part/" + dataById2.MCFFCOHPAJP;
			FDNICKBIGMP.KJKHOEOBEPE(Singleton<EDKIFPKEJCF>.Instance.HIIEBPJCGFN(jOKMLKMJMFD2));
		}
		IDKFIJEKKMN.KJKHOEOBEPE(JLDANEKNAAH: false);
		FDFIJELPFCN.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (dataById2.JINKPHMFNAN.Count > 0)
		{
			uint key2 = dataById2.JINKPHMFNAN.First().Key;
			int num2 = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(key2, 0L);
			FDDLDACIDGD.sprite = APCFNMEIDEM.JDOODAFMHIC(key2);
			MIFDJNKHAEC.text = dataById2.JINKPHMFNAN.First().Value.ToString();
			if (num2 >= dataById2.JINKPHMFNAN.First().Value)
			{
				MIFDJNKHAEC.color = OGHFECDKBND.BEKAIPOCDPC;
			}
			else
			{
				MIFDJNKHAEC.color = OGHFECDKBND.PKGCJACBLPD;
			}
		}
		if (dataById2.EHDGFHEKNMC != 0)
		{
			CDPLACJGHCJ.KJKHOEOBEPE(JLDANEKNAAH: true);
			NGGBAOMODNK dataById4 = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(JFFHGMLMFFD);
			ACGNCFKMIPG.text = HOMJKCMHFCE.OEFJKLGKDEC(800433, dataById4.NAIMIILIFKG.EFBNCCHMFCE, dataById2.EHDGFHEKNMC);
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		foreach (JLCGHOHHHDO item in FOKBADJPIFG)
		{
			item.MHEEICBDOEE();
		}
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.AMMNNADFPOD(KGLHBNLBMMA: true);
		HOPIHNJOMLO?.OFCHJEBIIKP();
		HOPIHNJOMLO = null;
		BPPCJMDDCHE?.OFCHJEBIIKP();
		BPPCJMDDCHE = null;
		ECOCJEELKJL?.OFCHJEBIIKP();
		ECOCJEELKJL = null;
		AECJOOOEIGP?.OFCHJEBIIKP();
		AECJOOOEIGP = null;
		GMLMLIMEJAI(NECKPKCEBJM: false, PLNDEKDFFBJ);
		GDMPPKCOGAC(NJDLGIAADNE, OLNJLCGMCGL: false);
		NJDLGIAADNE = null;
		NJDNBOACFCK();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.DMEFFBKPJNO(KGLHBNLBMMA: true);
	}

	private static void DFKMMPNMDGC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		_ = (uint)DKMPBDOFJNA.NGKDJOAJPGD;
		if (ICEOPPNKGKL == (uint)DKMPBDOFJNA.NGKDJOAJPGD)
		{
			GIFIECIOHNA gIFIECIOHNA = new GIFIECIOHNA
			{
				JFFHGMLMFFD = (uint)DKMPBDOFJNA.NGKDJOAJPGD
			};
			Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.RoomAllDynamicFurnitureLoaded, DFKMMPNMDGC);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyCleanPanel, gIFIECIOHNA, 0u, KOOODOBOGBA.OFPKOLFGBEM.Default, null, () =>
			{
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.5f);
			});
		}
	}

	[CompilerGenerated]
	private void NPKPDLGDFKD(float MDLJCPCEJCM)
	{
		DCGKEPMOFJF.fillAmount = MDLJCPCEJCM;
	}

	[CompilerGenerated]
	private float KGMOLKFDANF()
	{
		return DCGKEPMOFJF.fillAmount;
	}

	private void DKNJIDKCLPP(HDPEHEPCJPD IMANAFKHDDF)
	{
		DHCAILJEBIN CS_0024_003C_003E8__locals6 = new DHCAILJEBIN();
		CS_0024_003C_003E8__locals6.unlockData = IMANAFKHDDF;
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		if (APAOBDAILMD)
		{
			CS_0024_003C_003E8__locals6.MLMGIGHFJFG();
			return;
		}
		DLODMMBEMDK(NGADOECMJMP: false);
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(0.1f, () =>
		{
			Singleton<FBMILMFLJFI>.Instance.HOJGBMLLGMN(OPAIOHOAACK.FurnitureShow, (IMHOCDOPHBO scene) =>
			{
				Singleton<FBMILMFLJFI>.Instance.FGHOGDJMLMJ(OPAIOHOAACK.FurnitureShow);
				CS_0024_003C_003E8__locals6.MLMGIGHFJFG();
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.5f, () =>
				{
					CS_0024_003C_003E8__locals6._003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: true);
					CS_0024_003C_003E8__locals6._003C_003E4__this.APAOBDAILMD = true;
				});
			});
		}, Ease.Linear, EECHJBEKAJE: false);
	}

	private void JNMPMGIKKFO(GameObject PJIBLJBPEAO)
	{
		BDKOHIHGPBP = OBMBILDBBIC();
		PPBPIOCJCFO(BDKOHIHGPBP);
	}

	private void FKKHFNPNKLA(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyLvRewardDialog);
	}

	private void PPBPIOCJCFO(uint ACLCIKLAFPD)
	{
		EFGHMMGEKOK eFGHMMGEKOK = CDBAKAPKMHD(ACLCIKLAFPD);
		GMJHNFCHOAO.interactable = eFGHMMGEKOK != EFGHMMGEKOK.BuildRoom;
		PIELCPCFGNL.interactable = eFGHMMGEKOK != EFGHMMGEKOK.CleanPart;
		bool flag = true;
		foreach (HDPEHEPCJPD item in DOLMCPPBGBM)
		{
			if (Singleton<KCCEOAPFOEH>.Instance.PBFBBPMKLLI(item.IHCHOJFOAAJ) < 2)
			{
				flag = false;
				break;
			}
		}
		BPPGMBNAPJJ.KJKHOEOBEPE(!flag);
		PHBHMBMDALJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		PAKHELNKFIF.KJKHOEOBEPE(JLDANEKNAAH: false);
		foreach (HDPEHEPCJPD item2 in DOLMCPPBGBM)
		{
			if (Singleton<KCCEOAPFOEH>.Instance.HOKFAFIOLLN(item2))
			{
				PHBHMBMDALJ.KJKHOEOBEPE(JLDANEKNAAH: true);
				break;
			}
		}
		foreach (HDPEHEPCJPD item3 in JPBGJEKEIAN)
		{
			if (Singleton<KCCEOAPFOEH>.Instance.HOKFAFIOLLN(item3))
			{
				PAKHELNKFIF.KJKHOEOBEPE(JLDANEKNAAH: true);
				break;
			}
		}
		switch (eFGHMMGEKOK)
		{
		case EFGHMMGEKOK.BuildRoom:
			BNBIKOOBJNC.KJKHOEOBEPE(JLDANEKNAAH: true);
			FKPGLACLAIK.KJKHOEOBEPE(JLDANEKNAAH: false);
			if (DOLMCPPBGBM.Count > 0)
			{
				BNBIKOOBJNC.FHFAPLPACHG(DOLMCPPBGBM.Count);
				BNBIKOOBJNC.OOBMAFNFHCM();
				HDPEHEPCJPD dataById3 = LKPKEOCIFAI.CNKNPJCJGFH.GetDataById(BDKOHIHGPBP);
				CBJECIAFCOO(dataById3);
				JGDOEFGGBDC(dataById3);
				CMPPIKAGCKB(dataById3);
			}
			else
			{
				BNBIKOOBJNC.KJKHOEOBEPE(JLDANEKNAAH: false);
				NFKIDPLLFGA.KJKHOEOBEPE(JLDANEKNAAH: true);
				LFPEFNPMCEA.KJKHOEOBEPE(JLDANEKNAAH: false);
				IDKFIJEKKMN.KJKHOEOBEPE(JLDANEKNAAH: false);
				FDFIJELPFCN.KJKHOEOBEPE(JLDANEKNAAH: false);
				HDPEHEPCJPD dataById4 = LKPKEOCIFAI.CNKNPJCJGFH.GetDataById(BDKOHIHGPBP);
				CBJECIAFCOO(dataById4);
			}
			break;
		case EFGHMMGEKOK.CleanPart:
		{
			BNBIKOOBJNC.KJKHOEOBEPE(JLDANEKNAAH: false);
			FKPGLACLAIK.KJKHOEOBEPE(JLDANEKNAAH: true);
			List<HDPEHEPCJPD> list = new List<HDPEHEPCJPD>();
			List<HDPEHEPCJPD> list2 = new List<HDPEHEPCJPD>();
			foreach (HDPEHEPCJPD item4 in JPBGJEKEIAN)
			{
				if (item4.PAPJDGEPNMB == 2)
				{
					list.Add(item4);
				}
				if (item4.PAPJDGEPNMB == 3)
				{
					list2.Add(item4);
				}
			}
			KPFKBPOOFCD.PNIJEOPHBEE();
			if (JPBGJEKEIAN.Count > 0)
			{
				if (list.Count > 0)
				{
					OGNKILDIBLM = new OIJMALOOPOB(KPFKBPOOFCD.JBJILGPFMHJ());
					OGNKILDIBLM.LFNJNOGKFKN(list, JOCFIDOCHIJ);
					OGNKILDIBLM.GHFBIPNAGJM(BDKOHIHGPBP);
				}
				if (list2.Count > 0)
				{
					JDDNBACNBBK = new OIJMALOOPOB(KPFKBPOOFCD.JBJILGPFMHJ());
					JDDNBACNBBK.OCBPADPJAJH(list2, JOCFIDOCHIJ);
					JDDNBACNBBK.GHFBIPNAGJM(BDKOHIHGPBP);
				}
				HDPEHEPCJPD dataById = LKPKEOCIFAI.CNKNPJCJGFH.GetDataById(BDKOHIHGPBP);
				CBJECIAFCOO(dataById);
				JGDOEFGGBDC(dataById);
				CMPPIKAGCKB(dataById);
			}
			else
			{
				FKPGLACLAIK.KJKHOEOBEPE(JLDANEKNAAH: false);
				NFKIDPLLFGA.KJKHOEOBEPE(JLDANEKNAAH: true);
				LFPEFNPMCEA.KJKHOEOBEPE(JLDANEKNAAH: false);
				IDKFIJEKKMN.KJKHOEOBEPE(JLDANEKNAAH: false);
				FDFIJELPFCN.KJKHOEOBEPE(JLDANEKNAAH: false);
				HDPEHEPCJPD dataById2 = LKPKEOCIFAI.CNKNPJCJGFH.GetDataById(BDKOHIHGPBP);
				CBJECIAFCOO(dataById2);
			}
			break;
		}
		}
	}

	private void JOCFIDOCHIJ(HDPEHEPCJPD DMLAAAJAFLL)
	{
		BDKOHIHGPBP = DMLAAAJAFLL.BJHIGAPDGBP;
		OGNKILDIBLM.GHFBIPNAGJM(BDKOHIHGPBP);
		JDDNBACNBBK.GHFBIPNAGJM(BDKOHIHGPBP);
		CBJECIAFCOO(DMLAAAJAFLL);
		JGDOEFGGBDC(DMLAAAJAFLL);
		CMPPIKAGCKB(DMLAAAJAFLL);
	}

	private void GDMPPKCOGAC(POAKFPDCHCF MMPKPAEKMHG, bool OLNJLCGMCGL)
	{
		if (MMPKPAEKMHG == null)
		{
			return;
		}
		foreach (uint item in MMPKPAEKMHG.EMFLAKIJLKP)
		{
			KOALNCOOKKG kOALNCOOKKG = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(item);
			if (kOALNCOOKKG != null)
			{
				kOALNCOOKKG.JFPOGAGGFHP = OLNJLCGMCGL;
			}
			else
			{
				Debug.LogError("注意检查，可能有家具LookAt标记位设置错误");
			}
		}
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UILobbyCleanPanel);
	}

	[CompilerGenerated]
	private void NAOKOMGGCIA(object BPHHALPPCME)
	{
		EGCOMLBMPLJ.SetTrigger("FadeOut");
		ECOCJEELKJL = null;
	}

	private void KFFLIKNLFBL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		IHICBPAAGKA CS_0024_003C_003E8__locals12 = new IHICBPAAGKA();
		CS_0024_003C_003E8__locals12.message = DKMPBDOFJNA;
		CS_0024_003C_003E8__locals12._003C_003E4__this = this;
		uint num = (uint)CS_0024_003C_003E8__locals12.message.NGKDJOAJPGD;
		if (GCNJGAJAKAJ == (int)num)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.MNMGCPLPKFL(() =>
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.AEFKHIBNIHM.OBOONDNMPED<DIHHPLJBMMC>(false);
				NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById((uint)CS_0024_003C_003E8__locals12.message.NGKDJOAJPGD);
				CS_0024_003C_003E8__locals12._003C_003E4__this.IFGAEMLHLFL.OPADFCOKLIM = new Vector3((float)dataById.NBGEMHEBIJO[0], (float)dataById.NBGEMHEBIJO[1], (float)dataById.NBGEMHEBIJO[2]);
				CS_0024_003C_003E8__locals12._003C_003E4__this.IFGAEMLHLFL.NHOLIFGCJGI = new Vector3((float)dataById.AFIFDOPFHNK[0], (float)dataById.AFIFDOPFHNK[1], (float)dataById.AFIFDOPFHNK[2]);
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.BCHKHEDHPCK(CS_0024_003C_003E8__locals12._003C_003E4__this.IFGAEMLHLFL);
				CS_0024_003C_003E8__locals12._003C_003E4__this.KIBMEOJOHEF = true;
				CS_0024_003C_003E8__locals12._003C_003E4__this.PFBGJEBGPBC((uint)CS_0024_003C_003E8__locals12.message.NGKDJOAJPGD, BOJOOIHEPLA: true);
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.DMEFFBKPJNO(KGLHBNLBMMA: false);
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FCHGPGONDMM(HAMJCPFIONN: false);
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.AMMNNADFPOD(KGLHBNLBMMA: false);
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.4f, null, Ease.Linear, EECHJBEKAJE: false);
				CS_0024_003C_003E8__locals12._003C_003E4__this.GCNJGAJAKAJ = -1;
				CS_0024_003C_003E8__locals12._003C_003E4__this.DLODMMBEMDK(NGADOECMJMP: true);
			});
		}
	}

	private void OEKIDGPEHCJ(HDPEHEPCJPD IMANAFKHDDF)
	{
		DKNJIDKCLPP(IMANAFKHDDF);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(JFFHGMLMFFD);
		Vector3 nOKKGPADENC = new Vector3((float)dataById.NBGEMHEBIJO[0], (float)dataById.NBGEMHEBIJO[1], (float)dataById.NBGEMHEBIJO[2]);
		Vector3 kKJALPIDBAM = new Vector3((float)dataById.AFIFDOPFHNK[0], (float)dataById.AFIFDOPFHNK[1], (float)dataById.AFIFDOPFHNK[2]);
		IFGAEMLHLFL = new MEILPKNECHC(nOKKGPADENC, kKJALPIDBAM);
		KIBMEOJOHEF = true;
		EBDCJPEMKJI = LALCJBFINAO.transform.Find("Root/Text_Name").GetComponent<Text>();
		FDNICKBIGMP = LALCJBFINAO.transform.Find("Root/Trans_RedPoint").GetComponent<Transform>();
		DLOFEACKEEJ();
		ECOEFPGGDJL();
		DAABGJDPAEM();
		MLMKNPCIAIB(BEPKGMHGKDF.RoomAllDynamicFurnitureLoaded, KFFLIKNLFBL);
	}

	private void EDFHCMEEOFN()
	{
		var (num, num2) = Singleton<KCCEOAPFOEH>.Instance.EBJJGKIFCPO();
		GAPBBEOBNKF.text = HOMJKCMHFCE.OEFJKLGKDEC(810103) + $"{Singleton<KCCEOAPFOEH>.Instance.CBPPKGOOKKL:D2}";
		if (Singleton<KCCEOAPFOEH>.Instance.CBPPKGOOKKL >= Singleton<KCCEOAPFOEH>.Instance.MBMKNNBPBHF)
		{
			PHFCKFEONJG.text = $"{num}/{num2}";
			DCGKEPMOFJF.fillAmount = 1f;
			DKBCBDCFAMD.fillAmount = 1f;
			return;
		}
		LKPKEOCIFAI.MPKPFICCHGL.GetDataById(Singleton<KCCEOAPFOEH>.Instance.CBPPKGOOKKL + 1);
		PHFCKFEONJG.text = $"{num}/{num2}";
		if (Singleton<KCCEOAPFOEH>.Instance.MLKJCANDMGC.MKBACBHADCP && Singleton<KCCEOAPFOEH>.Instance.MLKJCANDMGC.CGHFLKCLPIG == 0)
		{
			FIPHCMMAGEP?.OFCHJEBIIKP();
			FIPHCMMAGEP = null;
			IJCGCABPMKH((int)Singleton<KCCEOAPFOEH>.Instance.MLKJCANDMGC.HPCMNLKNIBB);
			FIPHCMMAGEP = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.2f, (object BPHHALPPCME) =>
			{
				DKBCBDCFAMD.fillAmount = Singleton<KCCEOAPFOEH>.Instance.FLFMMJELAOK();
				DCGKEPMOFJF.fillAmount = Singleton<KCCEOAPFOEH>.Instance.EEMIKCBIAPC();
				ELIKKADPGFM?.Kill();
				ELIKKADPGFM = DOTween.To(() => DCGKEPMOFJF.fillAmount, (float MDLJCPCEJCM) =>
				{
					DCGKEPMOFJF.fillAmount = MDLJCPCEJCM;
				}, DKBCBDCFAMD.fillAmount, 1.3f);
				ELIKKADPGFM.Play();
				if (!Singleton<KCCEOAPFOEH>.Instance.APCHLAOOHJO)
				{
					Singleton<KCCEOAPFOEH>.Instance.LCJPOLKJFEO();
				}
			});
			Singleton<EEDEOLNDCFF>.Instance.IDIMJIDMOAO(LKPKEOCIFAI.IHMIGPPBMCB.GACFAGOIICM);
		}
		else
		{
			DCGKEPMOFJF.fillAmount = Singleton<KCCEOAPFOEH>.Instance.FLFMMJELAOK();
			DKBCBDCFAMD.fillAmount = Singleton<KCCEOAPFOEH>.Instance.FLFMMJELAOK();
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		FIPHCMMAGEP?.OFCHJEBIIKP();
		FIPHCMMAGEP = null;
	}

	[CompilerGenerated]
	private void DGCDEPBOBHJ()
	{
		GMLMLIMEJAI(NECKPKCEBJM: false, PLNDEKDFFBJ);
	}

	private void GMJJJACJGCD(JLCGHOHHHDO HFBEOOCEFIF)
	{
		if (HFBEOOCEFIF.GIBHKPEOFJK.FDKMFJFIDEI == 109 && !Singleton<KCCEOAPFOEH>.Instance.FAJHABCJMKC())
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(806018));
			return;
		}
		JNOOKJGMNBC = false;
		MBIMMNFANBA(JNOOKJGMNBC);
		foreach (JLCGHOHHHDO item in FOKBADJPIFG)
		{
			item.LCJFCPLCCDI = false;
		}
		HFBEOOCEFIF.LCJFCPLCCDI = true;
		LFCMFHHKIBC(HFBEOOCEFIF.GIBHKPEOFJK.EJOEJOKBFHH);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void JGDOEFGGBDC(HDPEHEPCJPD IMANAFKHDDF)
	{
		LFPEFNPMCEA.KJKHOEOBEPE(JLDANEKNAAH: false);
		IDKFIJEKKMN.KJKHOEOBEPE(JLDANEKNAAH: false);
		FDFIJELPFCN.KJKHOEOBEPE(JLDANEKNAAH: false);
		CDPLACJGHCJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		switch (Singleton<KCCEOAPFOEH>.Instance.PBFBBPMKLLI(IMANAFKHDDF.IHCHOJFOAAJ))
		{
		case 2:
			IDKFIJEKKMN.KJKHOEOBEPE(JLDANEKNAAH: true);
			return;
		case 0:
		{
			FDFIJELPFCN.KJKHOEOBEPE(JLDANEKNAAH: true);
			HDPEHEPCJPD dataById = LKPKEOCIFAI.CNKNPJCJGFH.GetDataById(IMANAFKHDDF.ALIEKLKFKJL[0]);
			LDIMAGLOLCN.text = HOMJKCMHFCE.OEFJKLGKDEC(806008, dataById.LOFOELMBDBM.EFBNCCHMFCE);
			return;
		}
		}
		LFPEFNPMCEA.KJKHOEOBEPE(JLDANEKNAAH: true);
		EDCHJGDMODD.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
		LALCJBFINAO.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
		LJNADICCCPC.KJKHOEOBEPE(JLDANEKNAAH: false);
		FEBNFBODBPL.KJKHOEOBEPE(JLDANEKNAAH: false);
		bool jLDANEKNAAH = Singleton<KCCEOAPFOEH>.Instance.HOKFAFIOLLN(IMANAFKHDDF);
		EDCHJGDMODD.transform.Find("Root/Trans_RedPoint").KJKHOEOBEPE(jLDANEKNAAH);
		int num = 0;
		List<uint> list = new List<uint>();
		foreach (KeyValuePair<uint, uint> item in IMANAFKHDDF.FNCPCBDIIOM)
		{
			list.Add(item.Key);
		}
		list = list.OrderBy((uint x) => x).ToList();
		foreach (uint item2 in list)
		{
			num++;
			LJNADICCCPC.KJKHOEOBEPE(num >= 1);
			FEBNFBODBPL.KJKHOEOBEPE(num >= 2);
			if (num == 1)
			{
				uint num2 = item2;
				int num3 = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(num2, 0L);
				FDDLDACIDGD.sprite = APCFNMEIDEM.JDOODAFMHIC(num2);
				MIFDJNKHAEC.text = IMANAFKHDDF.FNCPCBDIIOM[item2].ToString();
				if (num3 >= IMANAFKHDDF.FNCPCBDIIOM[item2])
				{
					MIFDJNKHAEC.color = OGHFECDKBND.BEKAIPOCDPC;
				}
				else
				{
					MIFDJNKHAEC.color = OGHFECDKBND.PKGCJACBLPD;
				}
			}
			if (num == 2)
			{
				uint num4 = item2;
				int num5 = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(num4, 0L);
				NCJOPHPLAMD.sprite = APCFNMEIDEM.JDOODAFMHIC(num4);
				JNPILGNPHGO.text = IMANAFKHDDF.FNCPCBDIIOM[item2].ToString();
				if (num5 >= IMANAFKHDDF.FNCPCBDIIOM[item2])
				{
					JNPILGNPHGO.color = OGHFECDKBND.BEKAIPOCDPC;
				}
				else
				{
					JNPILGNPHGO.color = OGHFECDKBND.PKGCJACBLPD;
				}
			}
		}
	}

	private void NJDNBOACFCK()
	{
		foreach (KOALNCOOKKG item in LOJHDGOOAAH)
		{
			item.DDADKNNALBM();
			if (item.FCPGFIFHLFO == 10401)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.MKDIAKHFBIM();
			}
			if (item.FCPGFIFHLFO == 10211)
			{
				item.LPGHBBNLIFA(item.NGDDIIBGNLA, NNDKKKIIBOH: true);
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ADJEOKOGJNC();
			}
		}
		foreach (string item2 in LADOHPMCMBF)
		{
			string[] array = item2.Split(';');
			int num = -1;
			KOALNCOOKKG oEFJHNCGODM = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(array[0].KBPCOLMMOPB());
			ICINGNDDFEK dataById = LKPKEOCIFAI.NCAHBHGBAKJ.GetDataById(array[1].KBPCOLMMOPB());
			if (dataById == null || dataById.NDOJOCLFNJM.Count <= 0)
			{
				continue;
			}
			foreach (uint item3 in dataById.NDOJOCLFNJM)
			{
				HDBDOJNLIMC dataById2 = LKPKEOCIFAI.OFGCGHJPACJ.GetDataById(item3);
				if (dataById2.CJNEODFGAGP == array[2].KBPCOLMMOPB())
				{
					num = (int)dataById2.NDOJOCLFNJM;
					break;
				}
			}
			if (num > 0)
			{
				Singleton<ELCLECKEIGP>.Instance.ODGIMAOGHOD(JFFHGMLMFFD, oEFJHNCGODM, (uint)num, array[3].KBPCOLMMOPB());
			}
		}
		LOJHDGOOAAH.Clear();
		LADOHPMCMBF.Clear();
	}
}
