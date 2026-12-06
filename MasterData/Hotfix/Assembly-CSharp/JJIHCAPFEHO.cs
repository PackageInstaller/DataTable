using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Framework.Model;
using GF2.Timeline;
using LogEngine;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using UnityEngine.UI;

public static class JJIHCAPFEHO
{
	[CompilerGenerated]
	private sealed class LFJCAFJJCKD
	{
		public Action<bool> onStop;

		public PlayableDirector director;

		internal void PPGJNDJMJJG(bool isSkip)
		{
			onStop?.Invoke(isSkip);
			if (director != null)
			{
				director.Stop();
				if (director.playableAsset != null)
				{
					foreach (PlayableBinding output in director.playableAsset.outputs)
					{
						director.SetGenericBinding(output.sourceObject, null);
					}
				}
				if (director.playableGraph.IsValid())
				{
					director.playableGraph.Destroy();
				}
				director.playableAsset = null;
			}
			if (IFONOONFFFM.DHJHGPKPPKI())
			{
				Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object o) =>
				{
					_ = 3;
					/*Error near IL_0001: Unknown opcode: 0xCB*/;
				});
			}
		}

		public LFJCAFJJCKD()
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
	private sealed class PLJPJIBDDMP
	{
		public Action<bool> onStop;

		public Transform bossSpawnRoot;

		public GameObject obj;

		public GameObject skipCanvasPrefab;

		public GameObject timelineNode;

		public PlayableDirector director;

		public AJKNCHEJGEA safeProtectTimer;

		public Action<bool> cleanUpTimeline;

		internal void CDNDLBPCBCK(bool isSkip)
		{
			onStop?.Invoke(isSkip);
			bossSpawnRoot.gameObject.SetActive(value: false);
			UnityEngine.Object.Destroy(obj);
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(skipCanvasPrefab);
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(timelineNode);
			director = null;
			Singleton<KOOODOBOGBA>.Instance.GCMPDPMGDHN(16, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
			safeProtectTimer?.OFCHJEBIIKP();
			safeProtectTimer?.CMDIPCEEPHO();
			safeProtectTimer = null;
		}

		internal void LCIJBOAGLEI()
		{
			cleanUpTimeline(obj: true);
		}

		public PLJPJIBDDMP()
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

		internal void JJDLPNJBOAF(object d)
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0x77*/;
		}

		internal void IMFNFBBOAHK(PlayableDirector d)
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0x77*/;
		}
	}

	[CompilerGenerated]
	private sealed class CIFNPOCIIEL
	{
		public GameObject itemGameObject;

		internal bool HIEGPFMGACB(char c, int i)
		{
			if (c == 'P' && i + 1 < itemGameObject.name.Length && char.IsDigit(itemGameObject.name.get_Chars(i + 1)) && i - 1 >= 0)
			{
				return itemGameObject.name.get_Chars(i - 1) == '_';
			}
			return false;
		}

		public CIFNPOCIIEL()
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

	private const string KMCIOKJGOGL = "Boss_Animation";

	private const string PCAEGLIJPJO = "Load Effect Track";

	public static void DNLNIPPENFN(GameObject LLJMDMEOLKJ)
	{
		DormMeshInfo dormMeshInfo = LLJMDMEOLKJ?.GetComponent<DormMeshInfo>();
		if (!(dormMeshInfo != null))
		{
			return;
		}
		if (dormMeshInfo.DormNodes != null && dormMeshInfo.DormNodes.Count > 0)
		{
			foreach (Transform dormNode in dormMeshInfo.DormNodes)
			{
				if (dormNode != null && dormNode.gameObject != null && !DFKNNHKDNHA(dormNode.gameObject))
				{
					dormNode.gameObject.SetActive(value: true);
				}
			}
		}
		if (dormMeshInfo.FightNodes == null || dormMeshInfo.FightNodes.Count <= 0)
		{
			return;
		}
		foreach (Transform fightNode in dormMeshInfo.FightNodes)
		{
			if (fightNode != null && fightNode.gameObject != null && !DFKNNHKDNHA(fightNode.gameObject))
			{
				fightNode.gameObject.SetActive(value: false);
			}
		}
	}

	public static GameObject JGNCEDFAIHC(GameObject IOJPEFJHEJM, HGMCBKNLAEM EGPCDADEGAM, int CLNHKOKMOEG = 1)
	{
		if (IOJPEFJHEJM == null || IOJPEFJHEJM.GetComponent<LODCustomGroup>() == null)
		{
			return null;
		}
		LODCustomGroup component = IOJPEFJHEJM.GetComponent<LODCustomGroup>();
		Renderer[] array = component.GLLIKLGKAGO(CLNHKOKMOEG);
		if (array != null && array.Length != 0)
		{
			string value = EGPCDADEGAM.AGBMLGIJPOO();
			GameObject gameObject = null;
			Renderer[] array2 = array;
			foreach (Renderer renderer in array2)
			{
				if (!(renderer.gameObject == null))
				{
					string name = renderer.gameObject.name;
					if (name.Contains(value))
					{
						return renderer.gameObject;
					}
					if (gameObject == null && renderer.gameObject.transform.parent == component.transform && name.IndexOf("WL_lod", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						gameObject = renderer.gameObject;
					}
				}
			}
			return gameObject;
		}
		return null;
	}

	public static CEAEFDODDFO MNKPJLOHFJL(IMIPKEGHHMP FEDDJPKOJIM)
	{
		return new CEAEFDODDFO
		{
			LMDNLBCMGBO = FEDDJPKOJIM.FHLLOFEAJDN,
			GEHDGIPELJC = NJGGFEKFFDH(FEDDJPKOJIM.OIPFDKCAJGA),
			BJHIGAPDGBP = (uint)FEDDJPKOJIM.MCGAGLHLLPG,
			CBLHHMLLKCE = (uint)FEDDJPKOJIM.CBLHHMLLKCE
		};
	}

	public static string GMIIOPPJHPB(uint NLCJHAFHLMG, uint PPGCGCIKIIF)
	{
		if (NLCJHAFHLMG != 0)
		{
			OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(NLCJHAFHLMG);
			if (dataById != null && !string.IsNullOrEmpty(dataById.BDHHNGMPHHN))
			{
				return dataById.BDHHNGMPHHN;
			}
		}
		HBNAENDIDKG dataById2 = LKPKEOCIFAI.BFDPMJGGGML.GetDataById(PPGCGCIKIIF, ignoreEmpty: true);
		HBNAENDIDKG hBNAENDIDKG = dataById2?.HBEGGIDJPLC;
		if (hBNAENDIDKG != null && !string.IsNullOrEmpty(hBNAENDIDKG.FPGEFLMBLHH))
		{
			return hBNAENDIDKG.FPGEFLMBLHH;
		}
		CKHHAGIJBNH dataById3 = LKPKEOCIFAI.HKFCIPKNHAN.GetDataById(PPGCGCIKIIF, ignoreEmpty: true);
		if (dataById3 != null && !string.IsNullOrEmpty(dataById3.GCDGBIDJMIJ))
		{
			return dataById3.GCDGBIDJMIJ;
		}
		JHMIMLKHPKI dataById4 = LKPKEOCIFAI.JBGGGIEDFMJ.GetDataById(PPGCGCIKIIF, ignoreEmpty: true);
		if (dataById4 != null && !string.IsNullOrEmpty(dataById4.MBBKLEFGMDD))
		{
			return dataById4.MBBKLEFGMDD;
		}
		LoggerHelper.Error($"技能Timeline未获取到动画角色名，costumeId:{NLCJHAFHLMG}，modelCode:{PPGCGCIKIIF}，" + $"普通模型:{dataById2 != null}，战斗替换模型:{hBNAENDIDKG != null}，" + $"多部件主体模型:{dataById3 != null}，子部件模型:{dataById4 != null}");
		return string.Empty;
	}

	public static bool DFKNNHKDNHA(GameObject ELHJALOELPM)
	{
		CIFNPOCIIEL CS_0024_003C_003E8__locals5 = new CIFNPOCIIEL();
		CS_0024_003C_003E8__locals5.itemGameObject = ELHJALOELPM;
		return CS_0024_003C_003E8__locals5.itemGameObject.name.Where((char c, int i) => c == 'P' && i + 1 < CS_0024_003C_003E8__locals5.itemGameObject.name.Length && char.IsDigit(CS_0024_003C_003E8__locals5.itemGameObject.name.get_Chars(i + 1)) && i - 1 >= 0 && CS_0024_003C_003E8__locals5.itemGameObject.name.get_Chars(i - 1) == '_').Any();
	}

	public static uint NJGGFEKFFDH(uint KKEKLOFIBOE)
	{
		if (KKEKLOFIBOE >= 100)
		{
			return KKEKLOFIBOE % 100 - 1;
		}
		return KKEKLOFIBOE;
	}

	public static void LOCKPLMFPIJ(uint PAKJNBLLJEJ)
	{
		DOIAAKIFOEE.ILMFFJFLHIB(PAKJNBLLJEJ);
	}

	public static bool DIIHFBKGBKE(uint PAKJNBLLJEJ)
	{
		return !DOIAAKIFOEE.MCJGKDMHHNJ(PAKJNBLLJEJ);
	}

	public static bool CMLIJGLFKAI(JLHMKBPLDGB KOGLKMKNMPB, string DHMDGHJLEGJ, string EFGBOBEHCGC, Action<PlayableDirector> GIINMGPHJHD, Action<bool> KCBLHDCPMJG, bool OIDKCNNNIPI = true)
	{
		GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.EBNFHPIIMIE(DHMDGHJLEGJ, EFGBOBEHCGC) as GameObject;
		if (gameObject == null)
		{
			Debug.LogError("多部件Boss表演异常 模型" + EFGBOBEHCGC + " 加载BossPerform预设" + EFGBOBEHCGC + "失败！");
			return false;
		}
		gameObject.SetActive(value: true);
		NewBossShow componentInChildren = gameObject.GetComponentInChildren<NewBossShow>(includeInactive: true);
		if (componentInChildren != null)
		{
			componentInChildren.enemyParentData = KOGLKMKNMPB.HLHFOFNDINC;
		}
		Transform transform = gameObject.transform;
		PlayableDirector componentInChildren2 = transform.GetComponentInChildren<PlayableDirector>(includeInactive: true);
		if (componentInChildren2 == null)
		{
			Debug.LogError("Boss表演异常 Timeline预设" + transform.name + " 上找不到 PlayableDirector");
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
			return false;
		}
		if (componentInChildren2.playableAsset == null)
		{
			Debug.LogError("Boss表演异常 Timeline预设" + transform.name + " 组件 PlayableDirector 上的 Playable 为空");
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
			return false;
		}
		MultiPartRoleShowPlayer componentInChildren3 = gameObject.GetComponentInChildren<MultiPartRoleShowPlayer>(includeInactive: true);
		if (componentInChildren3 != null && componentInChildren3.FHPMLKMMEDF(KOGLKMKNMPB))
		{
			if (componentInChildren3.IsAttachModelRoot)
			{
				GameObject gameObject2 = KOGLKMKNMPB.JEMOHMDKCNI.JLJJLHALGAD as GameObject;
				if (gameObject2 != null)
				{
					transform.SetParent(gameObject2.transform, worldPositionStays: false);
				}
			}
			componentInChildren3.EMAPJLHBLCC();
			LCHBCOAOJBG(transform, gameObject, componentInChildren2, GIINMGPHJHD, KCBLHDCPMJG, OIDKCNNNIPI);
			return true;
		}
		return false;
	}

	public static GameObject JAFLKLEDPLA(HCMEGELGGDA IOJPEFJHEJM)
	{
		HGDAPNHKOBM hGDAPNHKOBM = IOJPEFJHEJM.JEMOHMDKCNI.CIENNEBFEHB;
		if (hGDAPNHKOBM != null)
		{
			HGDAPNHKOBM hGDAPNHKOBM2 = hGDAPNHKOBM.DJLBNPHAHOE();
			hGDAPNHKOBM2.HGNEHDNOFMH = 4u;
			GameObject gameObject = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FLIJFAFOMKP(new OHMJJOBIMHE(hGDAPNHKOBM2, IOJPEFJHEJM.GEHDGIPELJC, IOJPEFJHEJM.GOOJKACKHMK));
			Animator component = gameObject.GetComponent<Animator>();
			KHFGAOGDAHG(IOJPEFJHEJM, hGDAPNHKOBM2, component);
			LODCustomGroup component2 = component.GetComponent<LODCustomGroup>();
			if (component2 != null)
			{
				component2.FMIGCLBEFLP(1, BOGLNCMNGGG: false);
				component2.MLMEEEDKBPA();
				component2.FOILKELLMPC(1);
			}
			gameObject.SetActive(value: true);
			gameObject.name = hGDAPNHKOBM.OIHEGFCFBPG + "_Mirage";
			return gameObject;
		}
		return null;
	}

	public static void IALPOGIKMDL(uint PAKJNBLLJEJ)
	{
		DOIAAKIFOEE.IALPOGIKMDL(PAKJNBLLJEJ);
	}

	public static GameObject IJMJDNOBGLK(GameObject IOJPEFJHEJM, int CLNHKOKMOEG = 1)
	{
		if (IOJPEFJHEJM == null || IOJPEFJHEJM.GetComponent<LODCustomGroup>() == null)
		{
			return null;
		}
		Renderer[] array = IOJPEFJHEJM.GetComponent<LODCustomGroup>().GLLIKLGKAGO(CLNHKOKMOEG);
		if (array != null && array.Length != 0)
		{
			GameObject gameObject = null;
			Renderer[] array2 = array;
			foreach (Renderer renderer in array2)
			{
				if (!(renderer.gameObject == null))
				{
					string name = renderer.gameObject.name;
					if (gameObject == null && renderer.gameObject.transform.parent?.parent?.name == "Weapon" && name.IndexOf("WL_lod", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						gameObject = renderer.gameObject;
					}
				}
			}
			return gameObject;
		}
		return null;
	}

	public static bool DPKCMOCMNLC(GameObject FPGEFLMBLHH, string EFGBOBEHCGC, KIGIFPPMDJM MHOMGIADNBB, Action<PlayableDirector> GIINMGPHJHD, Action<bool> KCBLHDCPMJG, bool OIDKCNNNIPI = true, Transform OGPPOMCKFOF = null)
	{
		LFJCAFJJCKD CS_0024_003C_003E8__locals18 = new LFJCAFJJCKD();
		CS_0024_003C_003E8__locals18.onStop = KCBLHDCPMJG;
		HBNAENDIDKG hBNAENDIDKG = LKPKEOCIFAI.BFDPMJGGGML.GetDataById(MHOMGIADNBB.MPFHIJHNEIP).HBEGGIDJPLC;
		GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.JOHKHPHPKGK(hBNAENDIDKG.FPGEFLMBLHH, EFGBOBEHCGC) as GameObject;
		if (gameObject == null)
		{
			Debug.LogError("Boss表演异常 模型" + FPGEFLMBLHH.name + " 加载BossPerform预设" + EFGBOBEHCGC + "失败！");
			return false;
		}
		gameObject.SetActive(value: true);
		Transform transform = gameObject.transform;
		if (OGPPOMCKFOF != null)
		{
			transform.SetParent(OGPPOMCKFOF, worldPositionStays: false);
			transform.position = FPGEFLMBLHH.transform.position;
			transform.rotation = FPGEFLMBLHH.transform.rotation;
			transform.localScale = Vector3.Scale(transform.localScale, FPGEFLMBLHH.transform.localScale);
		}
		else
		{
			transform.SetParent(FPGEFLMBLHH.transform, worldPositionStays: false);
		}
		CS_0024_003C_003E8__locals18.director = transform.GetComponentInChildren<PlayableDirector>(includeInactive: true);
		if (CS_0024_003C_003E8__locals18.director == null)
		{
			Debug.LogError("Boss表演异常 Timeline预设" + transform.name + " 上找不到 PlayableDirector");
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
			return false;
		}
		if (CS_0024_003C_003E8__locals18.director.playableAsset == null)
		{
			Debug.LogError("Boss表演异常 Timeline预设" + transform.name + " 组件 PlayableDirector 上的 Playable 为空");
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
			return false;
		}
		Animator component = FPGEFLMBLHH.GetComponent<Animator>();
		if (component == null)
		{
			Debug.LogError("Boss表演异常 模型" + FPGEFLMBLHH.name + " 找不到 Animator");
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
			return false;
		}
		NewBossShow componentInChildren = gameObject.GetComponentInChildren<NewBossShow>(includeInactive: true);
		if (componentInChildren != null)
		{
			componentInChildren.enemyData = MHOMGIADNBB;
		}
		ModelLgpBehaviour component2 = FPGEFLMBLHH.GetComponent<ModelLgpBehaviour>();
		bool flag = false;
		foreach (PlayableBinding output in CS_0024_003C_003E8__locals18.director.playableAsset.outputs)
		{
			if (output.sourceObject is AnimationTrack && output.streamName.Equals("Boss_Animation"))
			{
				flag = true;
				CS_0024_003C_003E8__locals18.director.SetGenericBinding(output.sourceObject, component);
				break;
			}
		}
		foreach (PlayableBinding output2 in CS_0024_003C_003E8__locals18.director.playableAsset.outputs)
		{
			if (output2.sourceObject is LoadEffectTrack && output2.streamName.Equals("Load Effect Track"))
			{
				CS_0024_003C_003E8__locals18.director.SetGenericBinding(output2.sourceObject, component2);
			}
		}
		Action<bool> kCBLHDCPMJG = (bool isSkip) =>
		{
			CS_0024_003C_003E8__locals18.onStop?.Invoke(isSkip);
			if (CS_0024_003C_003E8__locals18.director != null)
			{
				CS_0024_003C_003E8__locals18.director.Stop();
				if (CS_0024_003C_003E8__locals18.director.playableAsset != null)
				{
					foreach (PlayableBinding output3 in CS_0024_003C_003E8__locals18.director.playableAsset.outputs)
					{
						CS_0024_003C_003E8__locals18.director.SetGenericBinding(output3.sourceObject, null);
					}
				}
				if (CS_0024_003C_003E8__locals18.director.playableGraph.IsValid())
				{
					CS_0024_003C_003E8__locals18.director.playableGraph.Destroy();
				}
				CS_0024_003C_003E8__locals18.director.playableAsset = null;
			}
			if (IFONOONFFFM.DHJHGPKPPKI())
			{
				Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object o) =>
				{
					_ = 3;
					/*Error near IL_0001: Unknown opcode: 0xCB*/;
				});
			}
		};
		LCHBCOAOJBG(transform, gameObject, CS_0024_003C_003E8__locals18.director, GIINMGPHJHD, kCBLHDCPMJG, OIDKCNNNIPI);
		return true;
	}

	private static void LCHBCOAOJBG(Transform NLMIECOOBEP, GameObject ILGLGHCEBCL, PlayableDirector DGHDEHALJAN, Action<PlayableDirector> GIINMGPHJHD, Action<bool> KCBLHDCPMJG, bool OIDKCNNNIPI)
	{
		PLJPJIBDDMP CS_0024_003C_003E8__locals25 = new PLJPJIBDDMP();
		CS_0024_003C_003E8__locals25.onStop = KCBLHDCPMJG;
		CS_0024_003C_003E8__locals25.bossSpawnRoot = NLMIECOOBEP;
		CS_0024_003C_003E8__locals25.timelineNode = ILGLGHCEBCL;
		CS_0024_003C_003E8__locals25.director = DGHDEHALJAN;
		CS_0024_003C_003E8__locals25.bossSpawnRoot.gameObject.SetActive(value: true);
		GIINMGPHJHD?.Invoke(CS_0024_003C_003E8__locals25.director);
		CS_0024_003C_003E8__locals25.skipCanvasPrefab = Singleton<JIHMNDGPNMF>.Instance.EDLCGCOJHEO("Combat/SkipCanvas.prefab", MOAEJIFDJCF: false);
		CS_0024_003C_003E8__locals25.obj = UnityEngine.Object.Instantiate(CS_0024_003C_003E8__locals25.skipCanvasPrefab);
		SkipShowCtrl component = CS_0024_003C_003E8__locals25.obj.GetComponent<SkipShowCtrl>();
		Text component2 = component.mTips.GetComponent<Text>();
		component.UseSkip = OIDKCNNNIPI;
		if (component2 != null)
		{
			component2.text = "";
		}
		CS_0024_003C_003E8__locals25.safeProtectTimer = null;
		CS_0024_003C_003E8__locals25.cleanUpTimeline = (bool isSkip) =>
		{
			CS_0024_003C_003E8__locals25.onStop?.Invoke(isSkip);
			CS_0024_003C_003E8__locals25.bossSpawnRoot.gameObject.SetActive(value: false);
			UnityEngine.Object.Destroy(CS_0024_003C_003E8__locals25.obj);
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(CS_0024_003C_003E8__locals25.skipCanvasPrefab);
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(CS_0024_003C_003E8__locals25.timelineNode);
			CS_0024_003C_003E8__locals25.director = null;
			Singleton<KOOODOBOGBA>.Instance.GCMPDPMGDHN(16, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
			CS_0024_003C_003E8__locals25.safeProtectTimer?.OFCHJEBIIKP();
			CS_0024_003C_003E8__locals25.safeProtectTimer?.CMDIPCEEPHO();
			CS_0024_003C_003E8__locals25.safeProtectTimer = null;
		};
		if (OIDKCNNNIPI)
		{
			component.onSkip = () =>
			{
				CS_0024_003C_003E8__locals25.cleanUpTimeline(obj: true);
			};
		}
		CS_0024_003C_003E8__locals25.director.stopped += (PlayableDirector d) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0x77*/;
		};
		int num = 2;
		CS_0024_003C_003E8__locals25.safeProtectTimer = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL((float)CS_0024_003C_003E8__locals25.director.duration + (float)num, (object d) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0x77*/;
		});
	}

	private static void KHFGAOGDAHG(HCMEGELGGDA IOJPEFJHEJM, HGDAPNHKOBM FMMAKAFCODO, Animator JODIKCJCEIP)
	{
		bool flag = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.BDAKCEJPGGK.FMHDOCKNKHF;
		bool gKBBIJKAJJF = IOJPEFJHEJM.ECJOAFDJGDC();
		HGMCBKNLAEM eGPCDADEGAM = IOJPEFJHEJM.GOOJKACKHMK;
		string text = Singleton<JIHMNDGPNMF>.Instance.OKLEOMICCGO(FMMAKAFCODO, eGPCDADEGAM, flag, gKBBIJKAJJF);
		RuntimeAnimatorController runtimeAnimatorController = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<RuntimeAnimatorController>(text);
		bool flag2 = false;
		if ((runtimeAnimatorController == null) & flag)
		{
			LoggerHelper.Error("找不到角色动画控制器: " + text + "，尝试使用Tools/Animator/下的工具进行生成动画！已临时替换为不生成的动画控制器！");
			flag2 = true;
			text = Singleton<JIHMNDGPNMF>.Instance.OKLEOMICCGO(FMMAKAFCODO, eGPCDADEGAM, HMGCGPEGJNL: false, gKBBIJKAJJF);
			runtimeAnimatorController = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<RuntimeAnimatorController>(text);
		}
		if (runtimeAnimatorController != null)
		{
			JODIKCJCEIP.runtimeAnimatorController = runtimeAnimatorController;
			if (!flag2)
			{
				Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.BDAKCEJPGGK.AHDDONHNGMP(JODIKCJCEIP, text);
			}
		}
	}

	public static void MDOGAKEHJKF(GEDOJPFMCMG DJKCIMOBOCM, ref List<GEDOJPFMCMG> OJKAHIPDOGA)
	{
		JLHMKBPLDGB jLHMKBPLDGB = null;
		if (DJKCIMOBOCM is OAPGPFCGHPA oAPGPFCGHPA)
		{
			jLHMKBPLDGB = oAPGPFCGHPA.MJKGBIBNEHC;
		}
		else if (DJKCIMOBOCM is JLHMKBPLDGB jLHMKBPLDGB2)
		{
			jLHMKBPLDGB = jLHMKBPLDGB2;
		}
		if (jLHMKBPLDGB == null)
		{
			return;
		}
		OJKAHIPDOGA.Add(jLHMKBPLDGB);
		foreach (GIINKEMJOJA item in jLHMKBPLDGB.BONNJGHCNBD)
		{
			OJKAHIPDOGA.Add((GEDOJPFMCMG)item);
		}
	}

	public static bool BKEPKKNAGPO(bool BNAHFCALABP, uint PAKJNBLLJEJ)
	{
		if (!DebugCenter.Instance.SkipUltraSkill && DOIAAKIFOEE.HGEDHNGPIBG(PAKJNBLLJEJ))
		{
			return !BNAHFCALABP;
		}
		return true;
	}
}
