using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using GF2.Message;
using Lobby.World;
using LogEngine;
using RootMotion.FinalIK;
using UnityEngine;

public class NBNIDKMHOMD : Singleton<NBNIDKMHOMD>
{
	[CompilerGenerated]
	private sealed class AFLBINGIELC
	{
		public Transform parent;

		public uint gunId;

		public uint clothesId;

		public ELCLECKEIGP.BBPACABGNMM gameType;

		public string modelName;

		public Action<GameObject> onLoaded;

		internal void IHMJAHAGJHE(string path, UnityEngine.Object obj, object userData)
		{
			if (!(obj is GameObject gameObject))
			{
				return;
			}
			PBNPLGMKJHI CS_0024_003C_003E8__locals11 = new PBNPLGMKJHI();
			if (parent == null)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
				return;
			}
			gameObject.transform.SetParent(parent, worldPositionStays: false);
			KBEBLHEANKM.CKHENGIOEJI(gameObject.transform, KBEBLHEANKM.HFBHJCMDEBI);
			CS_0024_003C_003E8__locals11.animator = gameObject.GetComponent<Animator>();
			if (gunId != JADONKPCMIH)
			{
				ReplaceableModel component = gameObject.GetComponent<ReplaceableModel>();
				if (component != null)
				{
					OCPKOJOMJJE.AABFLHBICFC(component.gameObject, 0, DPAAPGDMIKK.NPLKIBKPGIP(clothesId, 0u, PKADNNLDGKN: true));
				}
			}
			CS_0024_003C_003E8__locals11.lodCustomGroup = gameObject.GetComponent<LODCustomGroup>();
			if (CS_0024_003C_003E8__locals11.lodCustomGroup != null)
			{
				CS_0024_003C_003E8__locals11.lodCustomGroup.MLMEEEDKBPA(DEGIKJNDPNE: true);
				CS_0024_003C_003E8__locals11.lodCustomGroup.FMIGCLBEFLP(0, BOGLNCMNGGG: false, EEDDFJCHJJD: false, () =>
				{
					if (!(CS_0024_003C_003E8__locals11.lodCustomGroup == null))
					{
						CS_0024_003C_003E8__locals11.lodCustomGroup.FOILKELLMPC(0);
						PDJIJCBFNHM.ILIFIPLCMDL(CS_0024_003C_003E8__locals11.lodCustomGroup);
						CIFHPLOINLI.LMJEEKKJPBE(CS_0024_003C_003E8__locals11.animator);
					}
				});
			}
			Collider[] componentsInChildren = gameObject.GetComponentsInChildren<Collider>();
			for (int num = 0; num < componentsInChildren.Length; num++)
			{
				componentsInChildren[num].enabled = false;
			}
			GrounderIK component2 = gameObject.GetComponent<GrounderIK>();
			if (component2 != null)
			{
				component2.enabled = false;
			}
			LegIK[] components = gameObject.GetComponents<LegIK>();
			foreach (LegIK legIK in components)
			{
				if (legIK != null)
				{
					legIK.enabled = false;
				}
			}
			CS_0024_003C_003E8__locals11.animator.applyRootMotion = false;
			string lJOKKHADJFE = LCEFBMCCALO(gameType, modelName);
			RuntimeAnimatorController runtimeAnimatorController = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<RuntimeAnimatorController>(lJOKKHADJFE);
			if (runtimeAnimatorController != null)
			{
				CS_0024_003C_003E8__locals11.animator.runtimeAnimatorController = runtimeAnimatorController;
			}
			gameObject.transform.localPosition = MJAAKLKJHND(gameType, gunId);
			gameObject.transform.localEulerAngles = DDOIKAPBMPE(gameType, gunId);
			onLoaded?.Invoke(gameObject);
		}

		public AFLBINGIELC()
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
	private sealed class PBNPLGMKJHI
	{
		public LODCustomGroup lodCustomGroup;

		public Animator animator;

		public PBNPLGMKJHI()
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

		internal void GKCFBCJHAII()
		{
			if (!(lodCustomGroup == null))
			{
				lodCustomGroup.FOILKELLMPC(0);
				PDJIJCBFNHM.ILIFIPLCMDL(lodCustomGroup);
				CIFHPLOINLI.LMJEEKKJPBE(animator);
			}
		}
	}

	[CompilerGenerated]
	private sealed class GEPDIEMOBFH
	{
		public JEGPBOODPDA gameManager;

		public GEPDIEMOBFH()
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

		internal unsafe void JDCAFLDKPMP()
		{
			LENDADINDLN CS_0024_003C_003E8__locals3 = new LENDADINDLN();
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.AEFKHIBNIHM.OBOONDNMPED<CEFCAHJJAIO>();
			LGLMMKLNLPD();
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.CKHJMCOHGNI(NMBFAHLNFFF: false);
			CS_0024_003C_003E8__locals3.callback = () =>
			{
				//IL_0002: Invalid comparison between Unknown and I4
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				if ((int)/*Error near IL_0004: Stack underflow*/ != *(sbyte*)4)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0009: Stack underflow*/ < /*Error near IL_0009: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000b: Stack underflow*/ > /*Error near IL_000b: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				checked
				{
					_ = /*Error near IL_000d: Stack underflow*/+ unchecked(/*Error near IL_000c: Stack underflow*/ - /*Error near IL_000c: Stack underflow*/);
					/*Error near IL_000d: Unknown opcode: 0xE7*/;
				}
			};
			if (gameManager.GGPKDNJFKHM == IHGPNMHCOND.Spectate)
			{
				gameManager.IDAINAPMENK(() =>
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(HONPPNLECMP.BeginCountdown, null, CS_0024_003C_003E8__locals3.callback);
				});
			}
			else
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(HONPPNLECMP.BeginCountdown, null, CS_0024_003C_003E8__locals3.callback);
			}
		}
	}

	[CompilerGenerated]
	private sealed class LENDADINDLN
	{
		public Action callback;

		internal void OIPNJBLAAOC()
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(HONPPNLECMP.BeginCountdown, null, callback);
		}

		public LENDADINDLN()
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

	public ELCLECKEIGP.BBPACABGNMM NCOMDIFMKLO;

	public static uint JADONKPCMIH = 999u;

	public static DFEGBMGKMLP JHJBAOOLLJJ => LKPKEOCIFAI.GFADLEJGFHI;

	private static IList<uint> PEHEMLPOEBA(ELCLECKEIGP.BBPACABGNMM NLJONKNPIAL)
	{
		switch (NLJONKNPIAL)
		{
		case ELCLECKEIGP.BBPACABGNMM.Bench:
			return JHJBAOOLLJJ.IPKABNIPMHB;
		case ELCLECKEIGP.BBPACABGNMM.Punch:
			return JHJBAOOLLJJ.ADPDDNMBKJJ;
		case ELCLECKEIGP.BBPACABGNMM.Treadmill:
			return JHJBAOOLLJJ.EJGKLDOFDBA;
		default:
			LoggerHelper.Error("健身房游戏类型意外错误");
			return null;
		}
	}

	public void MPHGMDIGINK()
	{
		ADJENFNNAEC(JMIBAFKJDJF: false);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.FFDJACMGAHP(Singleton<ELCLECKEIGP>.Instance.DGOPIFCFJHB(), BLHNJHGKCPH: true);
	}

	public static Vector3 DDOIKAPBMPE(ELCLECKEIGP.BBPACABGNMM NLJONKNPIAL, uint GLMHFKJLMDP)
	{
		NFFLLALBLHM dataById = LKPKEOCIFAI.JCJCJBGHKCD.GetDataById(GLMHFKJLMDP);
		switch (NLJONKNPIAL)
		{
		case ELCLECKEIGP.BBPACABGNMM.Punch:
			return new Vector3((float)dataById.DMAFLIIPMAC[0], (float)dataById.DMAFLIIPMAC[1], (float)dataById.DMAFLIIPMAC[2]);
		case ELCLECKEIGP.BBPACABGNMM.Bench:
			return new Vector3((float)dataById.EHIOOBOMMOK[0], (float)dataById.EHIOOBOMMOK[1], (float)dataById.EHIOOBOMMOK[2]);
		case ELCLECKEIGP.BBPACABGNMM.Treadmill:
			return new Vector3((float)dataById.NDILBGJEEDJ[0], (float)dataById.NDILBGJEEDJ[1], (float)dataById.NDILBGJEEDJ[2]);
		default:
			LoggerHelper.Error("健身房游戏类型意外错误");
			return Vector3.zero;
		}
	}

	public static string LCEFBMCCALO(ELCLECKEIGP.BBPACABGNMM NLJONKNPIAL, string DHMDGHJLEGJ)
	{
		switch (NLJONKNPIAL)
		{
		case ELCLECKEIGP.BBPACABGNMM.Punch:
			return "Assets/ArtsResource/MNgame/MNgame_punch/Char/" + DHMDGHJLEGJ + "/" + DHMDGHJLEGJ + "_Animator.overrideController";
		case ELCLECKEIGP.BBPACABGNMM.Bench:
			return "Assets/ArtsResource/MNgame/MNgame_bench/Char/" + DHMDGHJLEGJ + "/" + DHMDGHJLEGJ + "_Animator.overrideController";
		case ELCLECKEIGP.BBPACABGNMM.Treadmill:
			return "Assets/ArtsResource/MNgame/MNgame_threadmill/Char/" + DHMDGHJLEGJ + "/" + DHMDGHJLEGJ + "_Animator.overrideController";
		default:
			LoggerHelper.Error("健身房游戏类型意外错误");
			return null;
		}
	}

	public static void CMGBJAIPCCG(ELCLECKEIGP.BBPACABGNMM NLJONKNPIAL, uint GLMHFKJLMDP, uint JACONMNICNN, Transform NMMILDIJDLE, Action<GameObject> FIDMNMMCLJI)
	{
		AFLBINGIELC CS_0024_003C_003E8__locals33 = new AFLBINGIELC();
		CS_0024_003C_003E8__locals33.parent = NMMILDIJDLE;
		CS_0024_003C_003E8__locals33.gunId = GLMHFKJLMDP;
		CS_0024_003C_003E8__locals33.clothesId = JACONMNICNN;
		CS_0024_003C_003E8__locals33.gameType = NLJONKNPIAL;
		CS_0024_003C_003E8__locals33.onLoaded = FIDMNMMCLJI;
		CS_0024_003C_003E8__locals33.modelName = "";
		string text = "";
		if (CS_0024_003C_003E8__locals33.gunId == JADONKPCMIH)
		{
			CS_0024_003C_003E8__locals33.modelName = ((Singleton<AccountNetCmdHandler>.Instance.INKHHLBJPNH() == CKAPHICAFCE.Male) ? "CommanderMale" : "CommanderFemale");
			text = "Assets/ConfigPrefab/LobbyModel/" + CS_0024_003C_003E8__locals33.modelName + "/" + CS_0024_003C_003E8__locals33.modelName + ".prefab";
		}
		else
		{
			CS_0024_003C_003E8__locals33.modelName = CEGFKGLBGCG(CS_0024_003C_003E8__locals33.clothesId);
			text = "Assets/ConfigPrefab/BarrackModel/Character/" + CS_0024_003C_003E8__locals33.modelName + "/" + CS_0024_003C_003E8__locals33.modelName + ".prefab";
		}
		Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(text, (string path, UnityEngine.Object obj, object userData) =>
		{
			if (obj is GameObject gameObject)
			{
				PBNPLGMKJHI CS_0024_003C_003E8__locals37 = new PBNPLGMKJHI();
				if (CS_0024_003C_003E8__locals33.parent == null)
				{
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
				}
				else
				{
					gameObject.transform.SetParent(CS_0024_003C_003E8__locals33.parent, worldPositionStays: false);
					KBEBLHEANKM.CKHENGIOEJI(gameObject.transform, KBEBLHEANKM.HFBHJCMDEBI);
					CS_0024_003C_003E8__locals37.animator = gameObject.GetComponent<Animator>();
					if (CS_0024_003C_003E8__locals33.gunId != JADONKPCMIH)
					{
						ReplaceableModel component = gameObject.GetComponent<ReplaceableModel>();
						if (component != null)
						{
							OCPKOJOMJJE.AABFLHBICFC(component.gameObject, 0, DPAAPGDMIKK.NPLKIBKPGIP(CS_0024_003C_003E8__locals33.clothesId, 0u, PKADNNLDGKN: true));
						}
					}
					CS_0024_003C_003E8__locals37.lodCustomGroup = gameObject.GetComponent<LODCustomGroup>();
					if (CS_0024_003C_003E8__locals37.lodCustomGroup != null)
					{
						CS_0024_003C_003E8__locals37.lodCustomGroup.MLMEEEDKBPA(DEGIKJNDPNE: true);
						CS_0024_003C_003E8__locals37.lodCustomGroup.FMIGCLBEFLP(0, BOGLNCMNGGG: false, EEDDFJCHJJD: false, () =>
						{
							if (!(CS_0024_003C_003E8__locals37.lodCustomGroup == null))
							{
								CS_0024_003C_003E8__locals37.lodCustomGroup.FOILKELLMPC(0);
								PDJIJCBFNHM.ILIFIPLCMDL(CS_0024_003C_003E8__locals37.lodCustomGroup);
								CIFHPLOINLI.LMJEEKKJPBE(CS_0024_003C_003E8__locals37.animator);
							}
						});
					}
					Collider[] componentsInChildren = gameObject.GetComponentsInChildren<Collider>();
					for (int num = 0; num < componentsInChildren.Length; num++)
					{
						componentsInChildren[num].enabled = false;
					}
					GrounderIK component2 = gameObject.GetComponent<GrounderIK>();
					if (component2 != null)
					{
						component2.enabled = false;
					}
					LegIK[] components = gameObject.GetComponents<LegIK>();
					foreach (LegIK legIK in components)
					{
						if (legIK != null)
						{
							legIK.enabled = false;
						}
					}
					CS_0024_003C_003E8__locals37.animator.applyRootMotion = false;
					string lJOKKHADJFE = LCEFBMCCALO(CS_0024_003C_003E8__locals33.gameType, CS_0024_003C_003E8__locals33.modelName);
					RuntimeAnimatorController runtimeAnimatorController = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<RuntimeAnimatorController>(lJOKKHADJFE);
					if (runtimeAnimatorController != null)
					{
						CS_0024_003C_003E8__locals37.animator.runtimeAnimatorController = runtimeAnimatorController;
					}
					gameObject.transform.localPosition = MJAAKLKJHND(CS_0024_003C_003E8__locals33.gameType, CS_0024_003C_003E8__locals33.gunId);
					gameObject.transform.localEulerAngles = DDOIKAPBMPE(CS_0024_003C_003E8__locals33.gameType, CS_0024_003C_003E8__locals33.gunId);
					CS_0024_003C_003E8__locals33.onLoaded?.Invoke(gameObject);
				}
			}
		});
	}

	public static Vector3 MJAAKLKJHND(ELCLECKEIGP.BBPACABGNMM NLJONKNPIAL, uint GLMHFKJLMDP)
	{
		NFFLLALBLHM dataById = LKPKEOCIFAI.JCJCJBGHKCD.GetDataById(GLMHFKJLMDP);
		switch (NLJONKNPIAL)
		{
		case ELCLECKEIGP.BBPACABGNMM.Punch:
			return new Vector3((float)dataById.JMDPPEIOJFD[0], (float)dataById.JMDPPEIOJFD[1], (float)dataById.JMDPPEIOJFD[2]);
		case ELCLECKEIGP.BBPACABGNMM.Bench:
			return new Vector3((float)dataById.LFDNDGIALEL[0], (float)dataById.LFDNDGIALEL[1], (float)dataById.LFDNDGIALEL[2]);
		case ELCLECKEIGP.BBPACABGNMM.Treadmill:
			return new Vector3((float)dataById.GIJAMMFAIMK[0], (float)dataById.GIJAMMFAIMK[1], (float)dataById.GIJAMMFAIMK[2]);
		default:
			LoggerHelper.Error("健身房游戏类型意外错误");
			return Vector3.zero;
		}
	}

	private static GameObject ANEOFKCIAEF(Transform NMMILDIJDLE, DEKMCBGGKNC CIFGCLAPDHI)
	{
		GameObject gameObject = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(JHJBAOOLLJJ.AMHNIOOLJNI);
		if (gameObject == null)
		{
			LoggerHelper.Error("健身房跑步机平台Cube加载失败");
			return new GameObject("NullTreadmillPlatformCubeGo");
		}
		switch (CIFGCLAPDHI)
		{
		case DEKMCBGGKNC.P1:
			gameObject.transform.position = new Vector3((float)JHJBAOOLLJJ.NNKKMKEFCGD[0], (float)JHJBAOOLLJJ.NNKKMKEFCGD[1], (float)JHJBAOOLLJJ.NNKKMKEFCGD[2]);
			gameObject.transform.localEulerAngles = new Vector3((float)JHJBAOOLLJJ.HGOHLPPOBPA[0], (float)JHJBAOOLLJJ.HGOHLPPOBPA[1], (float)JHJBAOOLLJJ.HGOHLPPOBPA[2]);
			break;
		case DEKMCBGGKNC.P2:
			gameObject.transform.position = new Vector3((float)JHJBAOOLLJJ.CMDEJGIAGID[0], (float)JHJBAOOLLJJ.CMDEJGIAGID[1], (float)JHJBAOOLLJJ.CMDEJGIAGID[2]);
			gameObject.transform.localEulerAngles = new Vector3((float)JHJBAOOLLJJ.HENCMAKLMLC[0], (float)JHJBAOOLLJJ.HENCMAKLMLC[1], (float)JHJBAOOLLJJ.HENCMAKLMLC[2]);
			break;
		}
		gameObject.transform.SetParent(NMMILDIJDLE);
		return gameObject;
	}

	public static void ABJHICLFNEM()
	{
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(0f, null, Ease.Linear, EECHJBEKAJE: false, BFGGLOHJBIB: false);
	}

	private void ADJENFNNAEC(bool JMIBAFKJDJF)
	{
		IList<uint> list = PEHEMLPOEBA(NCOMDIFMKLO);
		if (list != null)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.GHOFNBAKNFO(list, !JMIBAFKJDJF);
		}
	}

	public JEGPBOODPDA EAIDHPFKKLK()
	{
		return EAIDHPFKKLK(NCOMDIFMKLO);
	}

	public static GameObject GEDLEHMGMEM(string LOFOELMBDBM)
	{
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD("Assets/ArtsResource/Effect/Effect_sum/Aimo_Lobby/Lobby_GymGame/" + LOFOELMBDBM + ".prefab");
	}

	public unsafe static void OEECHHOMKMC(JEGPBOODPDA EEGFGMPPFMK)
	{
		GEPDIEMOBFH CS_0024_003C_003E8__locals7 = new GEPDIEMOBFH();
		CS_0024_003C_003E8__locals7.gameManager = EEGFGMPPFMK;
		CGBMGEDJEOK.GIHGGCIHBLK((CS_0024_003C_003E8__locals7.gameManager.NCOMDIFMKLO == ELCLECKEIGP.BBPACABGNMM.Bench) ? 30227 : 30226);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.IDNGBGCMLIL(ICFJNIIILKJ.DisableMove);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FCHGPGONDMM(HAMJCPFIONN: false);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.DMEFFBKPJNO(KGLHBNLBMMA: false);
		CS_0024_003C_003E8__locals7.gameManager.JLJPLNKNJLE = HNHIDOKIEJN.Countdown;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGymMainPanel, null, 0u, KOOODOBOGBA.OFPKOLFGBEM.Default, null, () =>
		{
			LENDADINDLN CS_0024_003C_003E8__locals9 = new LENDADINDLN();
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.AEFKHIBNIHM.OBOONDNMPED<CEFCAHJJAIO>();
			LGLMMKLNLPD();
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.CKHJMCOHGNI(NMBFAHLNFFF: false);
			CS_0024_003C_003E8__locals9.callback = () =>
			{
				//IL_0002: Invalid comparison between Unknown and I4
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				if ((int)/*Error near IL_0004: Stack underflow*/ != *(sbyte*)4)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0009: Stack underflow*/ < /*Error near IL_0009: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000b: Stack underflow*/ > /*Error near IL_000b: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				checked
				{
					_ = /*Error near IL_000d: Stack underflow*/+ unchecked(/*Error near IL_000c: Stack underflow*/ - /*Error near IL_000c: Stack underflow*/);
					/*Error near IL_000d: Unknown opcode: 0xE7*/;
				}
			};
			if (CS_0024_003C_003E8__locals7.gameManager.GGPKDNJFKHM == IHGPNMHCOND.Spectate)
			{
				CS_0024_003C_003E8__locals7.gameManager.IDAINAPMENK(() =>
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(HONPPNLECMP.BeginCountdown, null, CS_0024_003C_003E8__locals9.callback);
				});
			}
			else
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(HONPPNLECMP.BeginCountdown, null, CS_0024_003C_003E8__locals9.callback);
			}
		});
	}

	public static void KBECHKOOGKI(IHGPNMHCOND FBEMKFCFKCF, uint NAJIIMOICOE)
	{
		JEGPBOODPDA jEGPBOODPDA;
		if (FBEMKFCFKCF == IHGPNMHCOND.PvE)
		{
			MJMMGICIOHO dataById = LKPKEOCIFAI.CKGGLKEHLCH.GetDataById(NAJIIMOICOE);
			jEGPBOODPDA = Singleton<NBNIDKMHOMD>.Instance.EAIDHPFKKLK((ELCLECKEIGP.BBPACABGNMM)dataById.FCMKJABEDAA);
		}
		else
		{
			IPGHLHANMKG dataById2 = LKPKEOCIFAI.HPFLCALNDPE.GetDataById(NAJIIMOICOE);
			jEGPBOODPDA = Singleton<NBNIDKMHOMD>.Instance.EAIDHPFKKLK((ELCLECKEIGP.BBPACABGNMM)dataById2.FCMKJABEDAA);
		}
		jEGPBOODPDA?.PDIIIKCIFBB(FBEMKFCFKCF, NAJIIMOICOE);
	}

	public static string CEGFKGLBGCG(uint JCLIANGLPBP)
	{
		return HOMJKCMHFCE.NMLFEMACNPN(LKPKEOCIFAI.CJPJOENAHLN.GetDataById(JCLIANGLPBP).DHHOFLAJEIH).FPGEFLMBLHH;
	}

	public static void LGLMMKLNLPD(float LDFDKFBCNIF = 0f)
	{
		if (LDFDKFBCNIF > 0f)
		{
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(LDFDKFBCNIF, (object o) =>
			{
				LGLMMKLNLPD();
			});
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.5f);
		}
	}

	public static GameObject EEFILFIGFMP(ELCLECKEIGP.BBPACABGNMM NLJONKNPIAL, Transform NMMILDIJDLE, DEKMCBGGKNC CIFGCLAPDHI)
	{
		switch (NLJONKNPIAL)
		{
		case ELCLECKEIGP.BBPACABGNMM.Punch:
			return POPJEHBIKKL(NMMILDIJDLE);
		case ELCLECKEIGP.BBPACABGNMM.Bench:
			return OLFGNKAHECC(NMMILDIJDLE, CIFGCLAPDHI);
		case ELCLECKEIGP.BBPACABGNMM.Treadmill:
			return ANEOFKCIAEF(NMMILDIJDLE, CIFGCLAPDHI);
		default:
			LoggerHelper.Error("健身房游戏类型意外错误");
			return null;
		}
	}

	private static GameObject OLFGNKAHECC(Transform NMMILDIJDLE, DEKMCBGGKNC CIFGCLAPDHI)
	{
		GameObject gameObject = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(JHJBAOOLLJJ.IGLBEOAAEJE);
		if (gameObject == null)
		{
			LoggerHelper.Error("健身房卧推平台Cube加载失败");
			return new GameObject("NullBenchPlatformCubeGo");
		}
		switch (CIFGCLAPDHI)
		{
		case DEKMCBGGKNC.P1:
			gameObject.transform.position = new Vector3((float)JHJBAOOLLJJ.PBGHLIODALC[0], (float)JHJBAOOLLJJ.PBGHLIODALC[1], (float)JHJBAOOLLJJ.PBGHLIODALC[2]);
			gameObject.transform.localEulerAngles = new Vector3((float)JHJBAOOLLJJ.FOGAAFGDMLD[0], (float)JHJBAOOLLJJ.FOGAAFGDMLD[1], (float)JHJBAOOLLJJ.FOGAAFGDMLD[2]);
			break;
		case DEKMCBGGKNC.P2:
			gameObject.transform.position = new Vector3((float)JHJBAOOLLJJ.LMPDEGPKLBH[0], (float)JHJBAOOLLJJ.LMPDEGPKLBH[1], (float)JHJBAOOLLJJ.LMPDEGPKLBH[2]);
			gameObject.transform.localEulerAngles = new Vector3((float)JHJBAOOLLJJ.JIEHKIIMCBH[0], (float)JHJBAOOLLJJ.JIEHKIIMCBH[1], (float)JHJBAOOLLJJ.JIEHKIIMCBH[2]);
			break;
		}
		gameObject.transform.SetParent(NMMILDIJDLE);
		return gameObject;
	}

	public void HIKIPANDFNI()
	{
		ADJENFNNAEC(JMIBAFKJDJF: true);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.FFDJACMGAHP(Singleton<ELCLECKEIGP>.Instance.DGOPIFCFJHB(), BLHNJHGKCPH: false);
	}

	private static GameObject POPJEHBIKKL(Transform NMMILDIJDLE)
	{
		GameObject gameObject = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(JHJBAOOLLJJ.FKFACINIFLK);
		if (gameObject == null)
		{
			LoggerHelper.Error("健身房跑步机平台Cube加载失败");
			return new GameObject("NullPunchPlatformCubeGo");
		}
		gameObject.transform.position = new Vector3((float)JHJBAOOLLJJ.PCBJCEDHHAP[0], (float)JHJBAOOLLJJ.PCBJCEDHHAP[1], (float)JHJBAOOLLJJ.PCBJCEDHHAP[2]);
		gameObject.transform.localEulerAngles = new Vector3((float)JHJBAOOLLJJ.GIDNIDMJJCP[0], (float)JHJBAOOLLJJ.GIDNIDMJJCP[1], (float)JHJBAOOLLJJ.GIDNIDMJJCP[2]);
		gameObject.transform.SetParent(NMMILDIJDLE);
		return gameObject;
	}

	public JEGPBOODPDA EAIDHPFKKLK(ELCLECKEIGP.BBPACABGNMM NLJONKNPIAL)
	{
		switch (NLJONKNPIAL)
		{
		case ELCLECKEIGP.BBPACABGNMM.Empty:
			LoggerHelper.Error("当前健身房游戏不存在，需要正确初始化游戏");
			return null;
		case ELCLECKEIGP.BBPACABGNMM.Punch:
			return MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FitnessPunchGameManager;
		case ELCLECKEIGP.BBPACABGNMM.Bench:
			return MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FitnessBenchGameManager;
		case ELCLECKEIGP.BBPACABGNMM.Treadmill:
			return MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FitnessTreadmillGameManager;
		default:
			LoggerHelper.Error("健身房游戏类型意外错误");
			return null;
		}
	}
}
