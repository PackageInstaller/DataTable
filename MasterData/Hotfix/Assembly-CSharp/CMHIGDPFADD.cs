using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DynamicWorld;
using Google.Protobuf.Collections;
using Lobby.World;
using Lobby.World.Cameras;
using Lobby.World.Furniture;
using LogEngine;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.SceneManagement;

public class CMHIGDPFADD : NNKPNGPMLDC
{
	private enum LINJBHFNLEM
	{
		FirstStep,
		Step1,
		Step2,
		Step3,
		Step4,
		LastStep
	}

	[CompilerGenerated]
	private sealed class HOADLEAMFJH
	{
		public uint roomId;

		public Action callback;

		public HOADLEAMFJH()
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

		internal void CJJADFLKAOI()
		{
			LoggerHelper.Info("LobbySceneManager.LoadRoomById:" + roomId + " success");
			callback?.Invoke();
		}
	}

	[CompilerGenerated]
	private sealed class OHIAKIHKMEL
	{
		public CMHIGDPFADD _003C_003E4__this;

		public uint roomId;

		public OHIAKIHKMEL()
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
	private sealed class KGCKBBPCOEP
	{
		public LEHLFIHMDPK furnitureData;

		public OHIAKIHKMEL CS_0024_003C_003E8__locals1;

		public KGCKBBPCOEP()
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
	private sealed class MAKFLHFAGMA
	{
		public uint furnitureId;

		public KGCKBBPCOEP CS_0024_003C_003E8__locals2;

		internal void NPBIIDMEACM(GameObject furnitureGo)
		{
			furnitureGo.transform.SetParent(CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.ABGHMLAENDC);
			furnitureGo.JMHGAPHAOEO(ECACABAAFDJ: true);
			furnitureGo.transform.position = CS_0024_003C_003E8__locals2.furnitureData.KHIIAHDOGJN;
			furnitureGo.transform.localEulerAngles = CS_0024_003C_003E8__locals2.furnitureData.CAEKEIIOBAJ;
			FurnitureBinding component = furnitureGo.GetComponent<FurnitureBinding>();
			if (component != null)
			{
				component.DAEMAIHIPAL(CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.roomId, furnitureId, NNDKKKIIBOH: true);
			}
		}

		public MAKFLHFAGMA()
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

	public JLJFLDJLIGF ECMGFKMDJDM;

	public List<uint> FJFOIGBJBOF;

	private LINJBHFNLEM LMBGNPDGEGF;

	private Scene ODNLOFMFFOB;

	private LobbyHelper BPOHGHPBFNM;

	private bool GIIFILKPFMH;

	private GameObject MDFOCABKGMH;

	private bool HFOKPBKPODC;

	private bool GHPAMNGDCJM;

	private GameObject MKNEBOECPAG;

	private GameObject PBDKLOGAKMD;

	private GameObject LKIBLGCHIHI;

	private RotationConstraint IBCOPGINJLI;

	private Transform FBOHHOIFOGD;

	private Collider[] CHGMANKFDGL;

	private GameObject JLENIPNJEDM;

	private Transform ABGHMLAENDC;

	private LINJBHFNLEM LPPHKECEJED
	{
		get
		{
			return LMBGNPDGEGF;
		}
		set
		{
			LoggerHelper.Info($"Loading Step value = {value}");
			LMBGNPDGEGF = value;
		}
	}

	private void AIEDLIEOKEG(uint FGGOFDJBDKM, bool NMKBPEICFOB = true, Action JJKNCOLEFOO = null)
	{
		HOADLEAMFJH CS_0024_003C_003E8__locals6 = new HOADLEAMFJH();
		CS_0024_003C_003E8__locals6.roomId = FGGOFDJBDKM;
		CS_0024_003C_003E8__locals6.callback = JJKNCOLEFOO;
		LoggerHelper.Info("LobbySceneManager.LoadRoomById:" + CS_0024_003C_003E8__locals6.roomId + " begin");
		ECMGFKMDJDM.AIEDLIEOKEG(CS_0024_003C_003E8__locals6.roomId, () =>
		{
			LoggerHelper.Info("LobbySceneManager.LoadRoomById:" + CS_0024_003C_003E8__locals6.roomId + " success");
			CS_0024_003C_003E8__locals6.callback?.Invoke();
		}, GJBCKFKEPIM: false, CKPACDCCJFN: true);
	}

	public override int CNPBKPOBKKB()
	{
		base.CNPBKPOBKKB();
		switch (LPPHKECEJED)
		{
		case LINJBHFNLEM.FirstStep:
			KBACKJDACKL();
			return 30;
		case LINJBHFNLEM.Step1:
			JMBKNGKJEBM();
			return 45;
		case LINJBHFNLEM.Step2:
		{
			for (int i = 0; i < FJFOIGBJBOF.Count; i++)
			{
				AIEDLIEOKEG(FJFOIGBJBOF.get_Item(i));
				NIHLPBDJHFN(FJFOIGBJBOF.get_Item(i));
			}
			LPPHKECEJED++;
			return 50;
		}
		case LINJBHFNLEM.Step3:
			LPPHKECEJED++;
			return 60;
		case LINJBHFNLEM.Step4:
		{
			GameObject gameObject = new GameObject("InitCompoundAnim");
			gameObject.GGIKAPJFCNL<CompoundAnimMono>();
			gameObject.transform.SetParent(MKNEBOECPAG.transform);
			LPPHKECEJED++;
			return 70;
		}
		case LINJBHFNLEM.LastStep:
			Cursor.visible = true;
			return 100;
		default:
			LPPHKECEJED = LINJBHFNLEM.FirstStep;
			return base.CNPBKPOBKKB();
		}
	}

	protected override void GDFIIIIBNKO()
	{
		base.GDFIIIIBNKO();
		string name = DMLAAAJAFLL.IGCJFEMAFAG.Split(FOLNGIKNDAM.NPALCHGPCEG).FirstOrDefault();
		ODNLOFMFFOB = SceneManager.GetSceneByName(name);
		List<GameObject> list = new List<GameObject>();
		ODNLOFMFFOB.GetRootGameObjects(list);
		SceneManager.SetActiveScene(ODNLOFMFFOB);
		foreach (GameObject item in list)
		{
			switch (item.name)
			{
			case "_ArtNode":
				MKNEBOECPAG = item;
				break;
			case "_PostEffect":
				PBDKLOGAKMD = item;
				break;
			case "_LightSetting":
			{
				LKIBLGCHIHI = item;
				GameObject gameObject = item.transform.Find("main_light_fillface")?.gameObject;
				if (gameObject != null)
				{
					IBCOPGINJLI = gameObject.GGIKAPJFCNL<RotationConstraint>();
					IBCOPGINJLI.constraintActive = false;
				}
				FBOHHOIFOGD = LKIBLGCHIHI.transform.Find("main_light_fillface");
				Transform transform = LKIBLGCHIHI.transform.Find("SunSet_char_switch");
				CHGMANKFDGL = transform.GetComponentsInChildren<Collider>();
				break;
			}
			}
		}
		BPOHGHPBFNM = new GameObject("[LobbyHelper]").AddComponent<LobbyHelper>();
		ECMGFKMDJDM = BPOHGHPBFNM.LobbySceneManager.ECMGFKMDJDM;
		ABGHMLAENDC = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.transform.Find("[DynamicFurniture]");
	}

	private bool ELCFKDAPBGK(Transform IEELGIJIDAL, Collider[] KFMKIKCJELO)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Stack underflow*/;
		/*Error near IL_0003: Invalid branch target*/;
	}

	protected override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		BPOHGHPBFNM.AFPJBABPMGM();
		ENFOKJHHGFG.BJOKFLCBFGL();
		if (MDFOCABKGMH != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(MDFOCABKGMH);
			MDFOCABKGMH = null;
		}
		if (JLENIPNJEDM != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(JLENIPNJEDM);
		}
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GCOIBHGFMOC();
	}

	private void KBACKJDACKL()
	{
		if (!GIIFILKPFMH)
		{
			GIIFILKPFMH = true;
			Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(NEHNHAKBBHB.MBELAKBIKOC, JOBMGNOBDBF);
		}
	}

	private void NIHLPBDJHFN(uint FGGOFDJBDKM)
	{
		OHIAKIHKMEL oHIAKIHKMEL = new OHIAKIHKMEL();
		oHIAKIHKMEL._003C_003E4__this = this;
		oHIAKIHKMEL.roomId = FGGOFDJBDKM;
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.AGKFOALJKCC.GetDataById(oHIAKIHKMEL.roomId)?.HGDCIDANMCL;
		if (repeatedField == null)
		{
			return;
		}
		List<LEHLFIHMDPK> list = new List<LEHLFIHMDPK>();
		for (int i = 0; i < repeatedField.Count; i++)
		{
			LEHLFIHMDPK dataById = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(repeatedField[i]);
			if (dataById.JOFIAMOEKMI == 2)
			{
				list.Add(dataById);
			}
		}
		using List<LEHLFIHMDPK>.Enumerator enumerator = list.GetEnumerator();
		while (enumerator.MoveNext())
		{
			KGCKBBPCOEP kGCKBBPCOEP = new KGCKBBPCOEP();
			kGCKBBPCOEP.CS_0024_003C_003E8__locals1 = oHIAKIHKMEL;
			kGCKBBPCOEP.furnitureData = enumerator.Current;
			MAKFLHFAGMA CS_0024_003C_003E8__locals10 = new MAKFLHFAGMA();
			CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals2 = kGCKBBPCOEP;
			CS_0024_003C_003E8__locals10.furnitureId = CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals2.furnitureData.ONFNKGIOIAH;
			if (MFOJJCADFLK.FNGCCMMKDEK(CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals2.furnitureData.KBBFODEPNLK))
			{
				continue;
			}
			Singleton<JIHMNDGPNMF>.Instance.OJLLFBELLFB(CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals2.furnitureData.KBBFODEPNLK, (GameObject furnitureGo) =>
			{
				furnitureGo.transform.SetParent(CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.ABGHMLAENDC);
				furnitureGo.JMHGAPHAOEO(ECACABAAFDJ: true);
				furnitureGo.transform.position = CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals2.furnitureData.KHIIAHDOGJN;
				furnitureGo.transform.localEulerAngles = CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals2.furnitureData.CAEKEIIOBAJ;
				FurnitureBinding component = furnitureGo.GetComponent<FurnitureBinding>();
				if (component != null)
				{
					component.DAEMAIHIPAL(CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.roomId, CS_0024_003C_003E8__locals10.furnitureId, NNDKKKIIBOH: true);
				}
			});
		}
	}

	private void JMBKNGKJEBM()
	{
		LKPKEOCIFAI.JIBMJKOPLEJ.ForcePreLoadAll();
		List<NGGBAOMODNK> list = LKPKEOCIFAI.JIBMJKOPLEJ.GetList();
		List<AimoDynamicWorldSubSceneParams> list2 = new List<AimoDynamicWorldSubSceneParams>();
		for (int i = 0; i < list.Count; i++)
		{
			NGGBAOMODNK nGGBAOMODNK = list.get_Item(i);
			string text = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.MPDFJBEHBOF(nGGBAOMODNK.FDKMFJFIDEI);
			if (!MFOJJCADFLK.FNGCCMMKDEK(text) && Singleton<AHLDGDCHIPA>.Instance.AJNDINDCNLL(text))
			{
				list2.Add(new AimoDynamicWorldSubSceneParams
				{
					path = text,
					roomId = nGGBAOMODNK.FDKMFJFIDEI
				});
			}
		}
		PFGFDCINJIC eABKAOABJKM = new PFGFDCINJIC
		{
			INAOKBCHBJF = list2.ToArray(),
			NKAPEHMHMDB = Camera.main,
			GCMJDPMOHGA = MKNEBOECPAG
		};
		ECMGFKMDJDM.JMBKNGKJEBM(eABKAOABJKM);
		FJFOIGBJBOF = ECMGFKMDJDM.BBOAPCNCBEE.Keys.OrderBy((uint result) => result).ToList();
		LPPHKECEJED++;
	}

	protected override void DHEEPDDFIEI(bool KGLHBNLBMMA)
	{
		base.DHEEPDDFIEI(KGLHBNLBMMA);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (CHGMANKFDGL != null && FBOHHOIFOGD != null)
		{
			Transform transform = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LBOBFOJNCCN();
			if (transform != null)
			{
				if (ELCFKDAPBGK(transform, CHGMANKFDGL))
				{
					FBOHHOIFOGD.KJKHOEOBEPE(JLDANEKNAAH: false);
				}
				else
				{
					FBOHHOIFOGD.KJKHOEOBEPE(JLDANEKNAAH: true);
				}
			}
		}
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
		}
	}

	private void JOBMGNOBDBF(string AJHOHMNKFJH, UnityEngine.Object MHKAFCPGLBK, object KBPOAHCNKOE)
	{
		MDFOCABKGMH = MHKAFCPGLBK as GameObject;
		BPOHGHPBFNM.CameraMgr.CCKNOJOIDKN(MDFOCABKGMH.GetComponent<LobbyCameraNode>());
		if (BPOHGHPBFNM.CameraMgr.IDIFDAKBCOE != null && IBCOPGINJLI != null)
		{
			for (int i = 0; i < IBCOPGINJLI.sourceCount; i++)
			{
				IBCOPGINJLI.RemoveSource(0);
			}
			IBCOPGINJLI.AddSource(new ConstraintSource
			{
				sourceTransform = BPOHGHPBFNM.CameraMgr.IDIFDAKBCOE.transform,
				weight = 1f
			});
			IBCOPGINJLI.rotationOffset = IBCOPGINJLI.rotationAtRest;
			IBCOPGINJLI.constraintActive = true;
			IBCOPGINJLI.rotationAxis = Axis.Y;
		}
		LPPHKECEJED++;
	}

	public override void OGOCLLGKOKB()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ < ((int[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		GIIFILKPFMH = false;
		HFOKPBKPODC = false;
		GHPAMNGDCJM = false;
	}
}
