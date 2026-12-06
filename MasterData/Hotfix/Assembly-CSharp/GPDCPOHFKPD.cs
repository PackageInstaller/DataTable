using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Cinemachine;
using CommonFrameWork;
using CriTimeline.Atom;
using CriWare.CriTimeline.Atom;
using Framework.Model;
using GF2.Message;
using Google.Protobuf.Collections;
using Lobby.World;
using LogEngine;
using RootMotion.FinalIK;
using UI._3DModel.FacilityBarrack;
using UI._3DModel.FacilityBarrack.FacilityLoungeModelInteract;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public class GPDCPOHFKPD : PAKFDMOIIFN
{
	public enum BOKKMCDEGPI
	{
		None,
		Loading,
		Loaded
	}

	[CompilerGenerated]
	private sealed class PLFDNNEPCAE
	{
		public GPDCPOHFKPD _003C_003E4__this;

		public JNBNFCGDENC compoundAnimGunData;

		internal void PPPJPHLKEEL()
		{
			_003C_003E4__this.HAGJLBGLNBN(compoundAnimGunData);
		}

		public PLFDNNEPCAE()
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
	private sealed class JNMGIGOMOJO
	{
		public GameObject itemGameObject;

		public JNMGIGOMOJO()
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

		internal bool HIEGPFMGACB(char c, int i)
		{
			if (c == 'P' && i + 1 < itemGameObject.name.Length && char.IsDigit(itemGameObject.name.get_Chars(i + 1)) && i - 1 >= 0)
			{
				return itemGameObject.name.get_Chars(i - 1) == '_';
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class HPIIJJAJMFL
	{
		public GPDCPOHFKPD _003C_003E4__this;

		public Action completeCallback;

		public HPIIJJAJMFL()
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
	private sealed class BGHLLIMNFOI
	{
		public int loadNum;

		public HPIIJJAJMFL CS_0024_003C_003E8__locals1;

		public BGHLLIMNFOI()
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
	private sealed class LKDKNKGGPID
	{
		public string timelineName;

		public BGHLLIMNFOI CS_0024_003C_003E8__locals2;

		internal void AGMOMFDJHCN(GameObject go)
		{
			CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.DCAKHMADAHG.Remove(timelineName);
			int num = CS_0024_003C_003E8__locals2.loadNum;
			CS_0024_003C_003E8__locals2.loadNum = num - 1;
			if (CS_0024_003C_003E8__locals2.loadNum <= 0)
			{
				CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.completeCallback?.Invoke();
			}
		}

		public LKDKNKGGPID()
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
	private sealed class CHCMPHKFJKF
	{
		public Action<GameObject> loadedCallback;

		public GPDCPOHFKPD _003C_003E4__this;

		public OOEDOMCFFAM clothesData;

		public string timelineName;

		public HNPPBHHFKFE actionListData;

		public CHCMPHKFJKF()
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

		internal void ICLINEAIHOI(GameObject timeline)
		{
			if (timeline != null)
			{
				if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB == null || MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr == null || MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.INBIMCAGHBC == null)
				{
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(timeline);
					loadedCallback?.Invoke(timeline);
					return;
				}
				BMMDFPOMILL.EAFKFOIONPD(timeline, _003C_003E4__this.LCGJGHODNLB, _003C_003E4__this.EKOGLCCPAPK);
				timeline.KJKHOEOBEPE(JLDANEKNAAH: true);
				_003C_003E4__this.HHNHMLAPPBC.set_Item(timeline, (timeline.transform.position, timeline.transform.eulerAngles));
				timeline.transform.SetParent(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.INBIMCAGHBC.transform);
				_003C_003E4__this.BLGKDGFPHIF.set_Item(clothesData.KLDKNABOGDF + "|" + timelineName, timeline);
				_003C_003E4__this.LAPCIFELIHL.set_Item(timeline, new List<GameObject>());
				int childCount = timeline.transform.childCount;
				for (int i = 0; i < childCount; i++)
				{
					Transform child = timeline.transform.GetChild(i);
					if (child.gameObject.activeSelf)
					{
						_003C_003E4__this.LAPCIFELIHL.get_Item(timeline).Add(child.gameObject);
					}
				}
				PlayableDirector component = timeline.GetComponent<PlayableDirector>();
				if (component != null)
				{
					component.playOnAwake = false;
					component.extrapolationMode = DirectorWrapMode.Loop;
					BNBIEELLEML.IBMIDNOOKLF(component, _003C_003E4__this.BFKLAAAEFGI, "", clothesData, _003C_003E4__this.IBGDGGIAMCG);
					BNBIEELLEML.KHIIIPDKHIF(component, _003C_003E4__this.MNDOONEGLHL, clothesData);
					if (!timelineName.Contains("_Walk_0_Loop"))
					{
						_003C_003E4__this.DHOLMGMKLFO(component, actionListData);
					}
					foreach (PlayableBinding output in component.playableAsset.outputs)
					{
						UnityEngine.Object sourceObject = output.sourceObject;
						if ((object)sourceObject == null)
						{
							continue;
						}
						if (!(sourceObject is CriAtomTriggerTrack criAtomTriggerTrack))
						{
							if (sourceObject is CriAtomTrack criAtomTrack)
							{
								CriAtomTrack criAtomTrack2 = criAtomTrack;
								_003C_003E4__this.JIGBNIEIGBK(criAtomTrack2.GetClips());
							}
						}
						else
						{
							CriAtomTriggerTrack criAtomTriggerTrack2 = criAtomTriggerTrack;
							_003C_003E4__this.JIGBNIEIGBK(criAtomTriggerTrack2.GetClips());
						}
					}
					component.RebuildGraph();
					component.time = 0.0;
					component.Evaluate();
					component.Stop();
				}
			}
			loadedCallback?.Invoke(timeline);
		}
	}

	[CompilerGenerated]
	private sealed class KNHGCDFOFIP
	{
		public GPDCPOHFKPD _003C_003E4__this;

		public Action endCallback;

		internal void FECCICPLPEK(object obj)
		{
			_003C_003E4__this.LJNPMIJKJDJ = endCallback;
		}

		public KNHGCDFOFIP()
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

	public new CPEHLOJBOFN PAPJDGEPNMB = CPEHLOJBOFN.BarrackGun;

	public DMJKOKHDICF CLLJHNBMIFP;

	[CompilerGenerated]
	private uint IANECJPHJLK__BackingField;

	[CompilerGenerated]
	private uint EHBJCDJHGBE__BackingField;

	[CompilerGenerated]
	private uint PIACFMJBPNO__BackingField;

	private List<BMBAMAFMGMP> MKKCLGLFEAO = new List<BMBAMAFMGMP>
	{
		BMBAMAFMGMP.Caffe,
		BMBAMAFMGMP.Kitchen,
		BMBAMAFMGMP.AVG,
		BMBAMAFMGMP.ASMR,
		BMBAMAFMGMP.Welcome,
		BMBAMAFMGMP.SkinParts
	};

	private Vector3 MFKDONCKANN;

	private Quaternion BLBBKIIACNL;

	private Vector3 NKCJAABFMBL;

	private BOKKMCDEGPI ICLFCLHIFJD;

	private BMBAMAFMGMP EJEONCJOJLL;

	private bool AOFIBMKIOKC;

	private Dictionary<uint, List<KAHHGCIBCOG>> LPGIBLAJCNN = new Dictionary<uint, List<KAHHGCIBCOG>>();

	private EOICOPLMKAL BHADJBBLBDL;

	private PNHHNAFLGMA BNEDBPPLCBJ;

	private GunEffectSetting MODIIMMIKEJ;

	private bool JCFOCGPCCEN;

	private uint AILIPPHAHAO;

	private List<NOIEPNFADMM> KFDHAKFCKNK = new List<NOIEPNFADMM>();

	private KIFAHDCJPML NKOHIGAFPGB;

	private KOALNCOOKKG OIPOOHIJEAF;

	private Transform MJAEGBINCMP;

	private CapsuleCollider FGHGAABMICG;

	private Action<GPDCPOHFKPD> DEGNLNFOHCB;

	private bool IHJEJNMJJNJ;

	private HBNAENDIDKG KHOJLNOKLNH;

	private bool NHPGGJGCDPL;

	private HBNAENDIDKG EFOGPDJANHI;

	private bool NHPAGFJHKNO;

	public LODCustomGroup MJJHHHAMIGO;

	private Action NGEGPLLHCIJ;

	private Dictionary<PLEBJPNGJDC, ADGOOKJEIPP> CAJLNGOHDOC = new Dictionary<PLEBJPNGJDC, ADGOOKJEIPP>();

	private ReplaceableModel HKMPOODINGH;

	private ModelLgpBehaviour MNDOONEGLHL;

	private Animator BFKLAAAEFGI;

	private MorphController AKMIMAMAKBF;

	private RuntimeAnimatorController OINGEAGOEFI;

	private KAMKPIPINNP NNEFAAMIPBB;

	private EBIOPCOGKMC BGIDGMOGDCC;

	private LookAtIKFixerLobby FBNFDGIHABG;

	private LookAtIK HOEFAEAPJFN;

	private Vector3 EHPCICEEDEA;

	private DKBJPIPBDLG BFHNLCDMBIK;

	private bool BNLEHDAPPBM = true;

	private KAHHGCIBCOG PBNDLCFPLGE;

	public uint HBEHIPAIAFG;

	private int KJICMCOELFD = 1;

	private bool DEMMAJOEILK;

	private HashSet<string> DCAKHMADAHG = new HashSet<string>();

	private Dictionary<string, GameObject> BLGKDGFPHIF = new Dictionary<string, GameObject>();

	private Dictionary<GameObject, (Vector3 position, Vector3 rotate)> HHNHMLAPPBC = new Dictionary<GameObject, (Vector3, Vector3)>();

	private Dictionary<GameObject, List<GameObject>> LAPCIFELIHL = new Dictionary<GameObject, List<GameObject>>();

	public DPDLFJPGOEA PNABJLJHOHJ;

	public HNPPBHHFKFE EBCMAMLOPAA;

	private int CHCIBBKDBAG;

	private CinemachineSmoothPath KBCMIACAJNE;

	private CinemachineDollyCart FPAJCCPMJNF;

	[CompilerGenerated]
	private PlayableDirector IFKCGPMJKCH__BackingField;

	private Vector3 FIPCOAKGPOD;

	private AJKNCHEJGEA OCPHOMEAMML;

	private string PGEPHIAANLM = "Lobby_{0}_LongIdle_0_Loop";

	private string LKGJBDNOFHK = "Lobby_{0}_Idle_0_Loop";

	private ELFHGMIKNKC FANBGGFJCEK;

	private bool ABJJKIICMJL;

	private string NAAGNDHKJGD = "LongIdle_0_Loop";

	private List<AnimationClip> IBGDGGIAMCG = new List<AnimationClip>();

	private GameObject EBBJDFKBOCK;

	private const string OIILIPKJGHG = "DynamicAnimationTrack";

	private BIMHIAPDNGO PFKCAJDHJNF;

	public static bool PMLEGPCJOEM;

	private bool OGEMBCJNGLE;

	private Action LJNPMIJKJDJ;

	private AJKNCHEJGEA KOBGAKNOKKK;

	private bool GGAMHBKJOHO;

	public Vector3 BMPKMJAHGJB
	{
		get
		{
			return MFKDONCKANN;
		}
		set
		{
			if (LLJMDMEOLKJ != null)
			{
				PPJGFEAOAKE.localPosition = value;
			}
			MFKDONCKANN = value;
		}
	}

	public Quaternion MBBACMGANGM
	{
		get
		{
			return BLBBKIIACNL;
		}
		set
		{
			if (LLJMDMEOLKJ != null)
			{
				PPJGFEAOAKE.localRotation = value;
			}
			BLBBKIIACNL = value;
			NKCJAABFMBL = value.eulerAngles;
		}
	}

	public Vector3 OCKGNPNIJON
	{
		get
		{
			return NKCJAABFMBL;
		}
		set
		{
			if (LLJMDMEOLKJ != null)
			{
				PPJGFEAOAKE.localEulerAngles = value;
			}
			NKCJAABFMBL = value;
			BLBBKIIACNL = Quaternion.Euler(value);
		}
	}

	public BMBAMAFMGMP CJGMPBIJDOL => EJEONCJOJLL;

	public bool BFNOJBBAEOP => JCFOCGPCCEN;

	public uint IDCDOBMGOKG
	{
		[CompilerGenerated]
		get
		{
			return IANECJPHJLK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IANECJPHJLK__BackingField = value;
		}
	}

	public uint LCGJGHODNLB
	{
		[CompilerGenerated]
		get
		{
			return EHBJCDJHGBE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EHBJCDJHGBE__BackingField = value;
		}
	}

	public uint EKOGLCCPAPK
	{
		[CompilerGenerated]
		get
		{
			return PIACFMJBPNO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PIACFMJBPNO__BackingField = value;
		}
	}

	public HBNAENDIDKG EDFDBDADAGA
	{
		get
		{
			if (OGEMBCJNGLE)
			{
				return KHOJLNOKLNH;
			}
			if (KHOJLNOKLNH == null)
			{
				OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(LCGJGHODNLB);
				if (dataById != null)
				{
					KHOJLNOKLNH = HOMJKCMHFCE.NMLFEMACNPN(dataById.DHHOFLAJEIH);
				}
			}
			return KHOJLNOKLNH;
		}
	}

	public override bool HKIAHPPIIPP => ICLFCLHIFJD == BOKKMCDEGPI.Loaded;

	public Animator LGFMNPMFJMC => BFKLAAAEFGI;

	public PlayableDirector DJCLJPCHIPH
	{
		[CompilerGenerated]
		get
		{
			return IFKCGPMJKCH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IFKCGPMJKCH__BackingField = value;
		}
	}

	public List<AnimationClip> AMDALEJMMON => IBGDGGIAMCG;

	public bool OKPKMGEMDLE => OGEMBCJNGLE;

	private void JDHFILKBKEC()
	{
		if (CJGMPBIJDOL == BMBAMAFMGMP.Path && FPAJCCPMJNF != null)
		{
			bool flag = EBCMAMLOPAA.NEOJDFCDHBN != 0;
			float position = FPAJCCPMJNF.m_Position;
			float pathLength = FPAJCCPMJNF.m_Path.PathLength;
			float num = (flag ? position : (pathLength - position));
			float num2 = 0.5f;
			if (num < num2)
			{
				float t = (num2 - num) / num2;
				PPJGFEAOAKE.rotation = Quaternion.Lerp(PPJGFEAOAKE.rotation, Quaternion.Euler(FIPCOAKGPOD), t);
			}
		}
	}

	public void IMOBCLPONBH()
	{
		GGAMHBKJOHO = false;
	}

	public void EHKALJHHFHO()
	{
		if (ICLFCLHIFJD != BOKKMCDEGPI.Loaded)
		{
			return;
		}
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.PLNJAEOPHFE(BLBILKKLAHE(), IDCDOBMGOKG);
		if (null != LLJMDMEOLKJ)
		{
			WeaponAssembler component = LLJMDMEOLKJ.GetComponent<WeaponAssembler>();
			if (null != component)
			{
				component.GCOIBHGFMOC();
			}
			LODCustomGroup component2 = LLJMDMEOLKJ.GetComponent<LODCustomGroup>();
			if (null != component2)
			{
				component2.GCOIBHGFMOC();
			}
			if (HKMPOODINGH != null)
			{
				HKMPOODINGH.GCOIBHGFMOC();
			}
		}
		if (MODIIMMIKEJ != null)
		{
			MODIIMMIKEJ.GCOIBHGFMOC();
			MODIIMMIKEJ = null;
		}
		CJFIKHPDBNM();
		IDGAAPLLMEB();
		base.BGEOHDGJPOC();
		KCDFBNONKDC();
		if (OINGEAGOEFI != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(OINGEAGOEFI);
			OINGEAGOEFI = null;
		}
		NNEFAAMIPBB = null;
		DEMMAJOEILK = false;
		MLKGNDMPJPF();
		KOBGAKNOKKK?.OFCHJEBIIKP();
		KOBGAKNOKKK = null;
		JKNLCCHOOPB(BMBAMAFMGMP.Lobby);
		GameObject gameObject = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.LMFLLHKJHOB(GHOANJEJADK);
		if (gameObject != null)
		{
			PlayableDirector component3 = gameObject.GetComponent<PlayableDirector>();
			if (component3 != null)
			{
				component3.Stop();
			}
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
			Dictionary<uint, List<GPDCPOHFKPD>> dictionary = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.OLAKIHFDNGD();
			List<uint> list = new List<uint>();
			if (dictionary != null)
			{
				foreach (KeyValuePair<uint, List<GPDCPOHFKPD>> item in dictionary)
				{
					for (int i = 0; i < item.Value.Count; i++)
					{
						if (item.Value.get_Item(i).GHOANJEJADK == GHOANJEJADK)
						{
							list.Add(item.Value.get_Item(i).IDCDOBMGOKG);
						}
					}
				}
			}
			for (int j = 0; j < list.Count; j++)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.MFKKCPLCKEK(GHOANJEJADK, list.get_Item(j), gameObject.name);
			}
		}
		foreach (AnimationClip item2 in IBGDGGIAMCG)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(item2);
		}
		if (OINGEAGOEFI != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(OINGEAGOEFI);
		}
		IBGDGGIAMCG.Clear();
		ICLFCLHIFJD = BOKKMCDEGPI.None;
	}

	public void BLIGDLFDFCN(bool OMMCDCHEIBA)
	{
		OGEMBCJNGLE = OMMCDCHEIBA;
	}

	public void FNKJMDKEGNP(Vector3 OPADFCOKLIM, Quaternion LLKOLAIIBDB)
	{
		COJFCEDAOPN();
		BMPKMJAHGJB = OPADFCOKLIM;
		MBBACMGANGM = LLKOLAIIBDB;
	}

	public void KFADJHHFCPD(Action<GPDCPOHFKPD> OLFNFBHBBGC)
	{
		DEGNLNFOHCB = OLFNFBHBBGC;
	}

	[CompilerGenerated]
	private void AGCEBMNHADN()
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid field token*/;
	}

	public void ONGHDFONOGE(bool IICBFEDAKPH)
	{
		NHPAGFJHKNO = IICBFEDAKPH;
	}

	public void NKFIAPEPOBP(uint GHBFIPLHELO)
	{
		AILIPPHAHAO = GHBFIPLHELO;
		KIFAHDCJPML dataById = LKPKEOCIFAI.GCCFAOAADKO.GetDataById(GHBFIPLHELO);
		if (dataById == null)
		{
			return;
		}
		NKOHIGAFPGB = dataById;
		KOALNCOOKKG kOALNCOOKKG = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(dataById.PMCABJDFNDH);
		if (kOALNCOOKKG != null)
		{
			OIPOOHIJEAF = kOALNCOOKKG;
			Transform transform = kOALNCOOKKG.GBNCDMBLKMC().transform;
			Vector3 iMBDBDFDNLH = transform.TransformPoint(HJFIHDFHLNM.NFDAGKBGOFP(dataById));
			iMBDBDFDNLH += HJFIHDFHLNM.JALAHGAEDAE(dataById, GHOANJEJADK);
			Vector3 forward = transform.TransformDirection((Quaternion.Euler(HJFIHDFHLNM.JHBLCFGLNKI(dataById)) * Vector3.forward).normalized);
			if (LLJMDMEOLKJ == null || EJEONCJOJLL == BMBAMAFMGMP.Lobby)
			{
				BMPKMJAHGJB = iMBDBDFDNLH;
				MBBACMGANGM = Quaternion.LookRotation(forward);
			}
			BNEDBPPLCBJ?.FNMCIBMKENJ(NKOHIGAFPGB);
			if (LLJMDMEOLKJ != null && ICLFCLHIFJD == BOKKMCDEGPI.Loaded)
			{
				ALLGKDKICCJ();
			}
		}
	}

	private void FNMCIBMKENJ(uint GHBFIPLHELO)
	{
		HBEHIPAIAFG = 0u;
		KIFAHDCJPML dataById = LKPKEOCIFAI.GCCFAOAADKO.GetDataById(GHBFIPLHELO);
		if (dataById == null)
		{
			return;
		}
		LPGIBLAJCNN.TryGetValue(dataById.NEFOGMJNOGK, out var value);
		if (value != null && value.Count > 0)
		{
			if (value.Count == 1)
			{
				HBEHIPAIAFG = value.get_Item(0).ELICMKOKKFL;
				PBNDLCFPLGE = value.get_Item(0);
			}
			else
			{
				int[] array = new int[value.Count];
				for (int i = 0; i < value.Count; i++)
				{
					KAHHGCIBCOG kAHHGCIBCOG = value.get_Item(i);
					array[i] = (int)kAHHGCIBCOG.HKBKMKOIBMD;
				}
				int num = KBEBLHEANKM.OCPPCANHMNG(array);
				if (GHOANJEJADK == 1017 && !MonoSingleton<LobbyHelper>.IMEHFOJFKKB.TutorialManager.LMJOHLCNKHD)
				{
					for (int j = 0; j < value.Count; j++)
					{
						if (value.get_Item(j).FIPEMHKGJEO == 201)
						{
							num = j;
							break;
						}
					}
				}
				if (num < value.Count)
				{
					KAHHGCIBCOG kAHHGCIBCOG2 = value.get_Item(num);
					HBEHIPAIAFG = kAHHGCIBCOG2.ELICMKOKKFL;
					PBNDLCFPLGE = kAHHGCIBCOG2;
				}
			}
		}
		if (EJEONCJOJLL == BMBAMAFMGMP.Path || EJEONCJOJLL == BMBAMAFMGMP.IdleAnim)
		{
			HBEHIPAIAFG = EBCMAMLOPAA.ELICMKOKKFL;
		}
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Party && Singleton<FHBNACNALEO>.Instance.HLGOHOAPMCK.TryGetValue(GHOANJEJADK, out var value2))
		{
			HBEHIPAIAFG = value2;
		}
	}

	public void LHPBNJMNOCH(string MCIGEDGMPKK, Action ECEEOMFCHKE)
	{
		KNHGCDFOFIP CS_0024_003C_003E8__locals4 = new KNHGCDFOFIP();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		CS_0024_003C_003E8__locals4.endCallback = ECEEOMFCHKE;
		GGAMHBKJOHO = true;
		MLKGNDMPJPF();
		OIKPHGEEEAP(MCIGEDGMPKK);
		KOBGAKNOKKK?.OFCHJEBIIKP();
		KOBGAKNOKKK = null;
		KOBGAKNOKKK = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.3f, (object obj) =>
		{
			CS_0024_003C_003E8__locals4._003C_003E4__this.LJNPMIJKJDJ = CS_0024_003C_003E8__locals4.endCallback;
		});
	}

	private void CEOAIAGKGJL()
	{
		if (!IHJEJNMJJNJ)
		{
			Singleton<MessageSystemEx>.Instance.AddListener(41600u, KODEPHGMOIH);
			IHJEJNMJJNJ = true;
		}
	}

	private void PNJBMPOLOAJ(string HDMDHPJBBHP, HNPPBHHFKFE JJCCBOMLIHD, Action<GameObject> GOKBOFNGLMK = null)
	{
		CHCMPHKFJKF CS_0024_003C_003E8__locals27 = new CHCMPHKFJKF();
		CS_0024_003C_003E8__locals27.loadedCallback = GOKBOFNGLMK;
		CS_0024_003C_003E8__locals27._003C_003E4__this = this;
		CS_0024_003C_003E8__locals27.timelineName = HDMDHPJBBHP;
		CS_0024_003C_003E8__locals27.actionListData = JJCCBOMLIHD;
		CS_0024_003C_003E8__locals27.clothesData = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(LCGJGHODNLB);
		Singleton<JIHMNDGPNMF>.Instance.PLLBNEIOPDL(CS_0024_003C_003E8__locals27.clothesData.KLDKNABOGDF, CS_0024_003C_003E8__locals27.timelineName, (GameObject timeline) =>
		{
			if (timeline != null)
			{
				if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB == null || MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr == null || MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.INBIMCAGHBC == null)
				{
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(timeline);
					CS_0024_003C_003E8__locals27.loadedCallback?.Invoke(timeline);
					return;
				}
				BMMDFPOMILL.EAFKFOIONPD(timeline, CS_0024_003C_003E8__locals27._003C_003E4__this.LCGJGHODNLB, CS_0024_003C_003E8__locals27._003C_003E4__this.EKOGLCCPAPK);
				timeline.KJKHOEOBEPE(JLDANEKNAAH: true);
				CS_0024_003C_003E8__locals27._003C_003E4__this.HHNHMLAPPBC.set_Item(timeline, (timeline.transform.position, timeline.transform.eulerAngles));
				timeline.transform.SetParent(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.INBIMCAGHBC.transform);
				CS_0024_003C_003E8__locals27._003C_003E4__this.BLGKDGFPHIF.set_Item(CS_0024_003C_003E8__locals27.clothesData.KLDKNABOGDF + "|" + CS_0024_003C_003E8__locals27.timelineName, timeline);
				CS_0024_003C_003E8__locals27._003C_003E4__this.LAPCIFELIHL.set_Item(timeline, new List<GameObject>());
				int childCount = timeline.transform.childCount;
				for (int i = 0; i < childCount; i++)
				{
					Transform child = timeline.transform.GetChild(i);
					if (child.gameObject.activeSelf)
					{
						CS_0024_003C_003E8__locals27._003C_003E4__this.LAPCIFELIHL.get_Item(timeline).Add(child.gameObject);
					}
				}
				PlayableDirector component = timeline.GetComponent<PlayableDirector>();
				if (component != null)
				{
					component.playOnAwake = false;
					component.extrapolationMode = DirectorWrapMode.Loop;
					BNBIEELLEML.IBMIDNOOKLF(component, CS_0024_003C_003E8__locals27._003C_003E4__this.BFKLAAAEFGI, "", CS_0024_003C_003E8__locals27.clothesData, CS_0024_003C_003E8__locals27._003C_003E4__this.IBGDGGIAMCG);
					BNBIEELLEML.KHIIIPDKHIF(component, CS_0024_003C_003E8__locals27._003C_003E4__this.MNDOONEGLHL, CS_0024_003C_003E8__locals27.clothesData);
					if (!CS_0024_003C_003E8__locals27.timelineName.Contains("_Walk_0_Loop"))
					{
						CS_0024_003C_003E8__locals27._003C_003E4__this.DHOLMGMKLFO(component, CS_0024_003C_003E8__locals27.actionListData);
					}
					foreach (PlayableBinding output in component.playableAsset.outputs)
					{
						UnityEngine.Object sourceObject = output.sourceObject;
						if ((object)sourceObject != null)
						{
							if (!(sourceObject is CriAtomTriggerTrack criAtomTriggerTrack))
							{
								if (sourceObject is CriAtomTrack criAtomTrack)
								{
									CriAtomTrack criAtomTrack2 = criAtomTrack;
									CS_0024_003C_003E8__locals27._003C_003E4__this.JIGBNIEIGBK(criAtomTrack2.GetClips());
								}
							}
							else
							{
								CriAtomTriggerTrack criAtomTriggerTrack2 = criAtomTriggerTrack;
								CS_0024_003C_003E8__locals27._003C_003E4__this.JIGBNIEIGBK(criAtomTriggerTrack2.GetClips());
							}
						}
					}
					component.RebuildGraph();
					component.time = 0.0;
					component.Evaluate();
					component.Stop();
				}
			}
			CS_0024_003C_003E8__locals27.loadedCallback?.Invoke(timeline);
		});
	}

	public void DCLAJKEOCMC(Vector3 DPAELDAPDIF, float JNMGEKPDOCF)
	{
		Quaternion iMBDBDFDNLH = Quaternion.AngleAxis(JNMGEKPDOCF, DPAELDAPDIF) * BLBBKIIACNL;
		MBBACMGANGM = iMBDBDFDNLH;
	}

	[CompilerGenerated]
	private void MCGPPHGNGNH(object GACKLBCIBDH)
	{
		NNFNFAJAFDP();
	}

	public void CMANGNJBCEG()
	{
		if (LLJMDMEOLKJ == null)
		{
			return;
		}
		DormHideMeshInfo component = LLJMDMEOLKJ.GetComponent<DormHideMeshInfo>();
		if (!(component != null) || !component.LobbyHideEnable)
		{
			return;
		}
		if (component.LobbyHideNodes != null && component.LobbyHideNodes.Count > 0)
		{
			foreach (Transform lobbyHideNode in component.LobbyHideNodes)
			{
				if (lobbyHideNode != null && lobbyHideNode.gameObject != null && !DFKNNHKDNHA(lobbyHideNode.gameObject))
				{
					GKGFFBNKBME(lobbyHideNode.gameObject, JLDANEKNAAH: false);
				}
			}
		}
		if (component.LobbyShowNodes == null || component.LobbyShowNodes.Count <= 0)
		{
			return;
		}
		foreach (Transform lobbyShowNode in component.LobbyShowNodes)
		{
			if (lobbyShowNode != null && lobbyShowNode.gameObject != null && !DFKNNHKDNHA(lobbyShowNode.gameObject))
			{
				GKGFFBNKBME(lobbyShowNode.gameObject, JLDANEKNAAH: true);
			}
		}
	}

	private void OCLFFAMLFHI(bool OGDLOCNGFKM)
	{
		ICLFCLHIFJD = BOKKMCDEGPI.Loading;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.KKMOCGCGMBA(BLBILKKLAHE(), FDOENFCBGKE, MJKGBIBNEHC, OGDLOCNGFKM, this);
	}

	private void LEPPHAJHFMN(PlayableDirector GJLMNAGABCP, bool JMIBAFKJDJF)
	{
		if (GJLMNAGABCP == null)
		{
			return;
		}
		if (!JMIBAFKJDJF)
		{
			GJLMNAGABCP.Stop();
		}
		else
		{
			GJLMNAGABCP.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		if (!LAPCIFELIHL.TryGetValue(GJLMNAGABCP.gameObject, out var value))
		{
			return;
		}
		foreach (GameObject item in value)
		{
			item.KJKHOEOBEPE(JMIBAFKJDJF);
		}
	}

	static GPDCPOHFKPD()
	{
		/*Error near IL_0001: Unknown opcode: 0xB2*/;
	}

	public void MLKGNDMPJPF()
	{
		OCPHOMEAMML?.OFCHJEBIIKP();
		FANBGGFJCEK?.OFCHJEBIIKP();
		OCPHOMEAMML = null;
		FANBGGFJCEK = null;
		ABJJKIICMJL = false;
	}

	public float AEKOBHPPCLB(string LFGOCJJOAIB)
	{
		AnimatorStateInfo currentAnimatorStateInfo = BFKLAAAEFGI.GetCurrentAnimatorStateInfo(0);
		if (currentAnimatorStateInfo.IsName(LFGOCJJOAIB))
		{
			float normalizedTime = currentAnimatorStateInfo.normalizedTime;
			if (normalizedTime >= 1f)
			{
				LJNPMIJKJDJ?.Invoke();
				LJNPMIJKJDJ = null;
			}
			return normalizedTime * currentAnimatorStateInfo.length;
		}
		return 0f;
	}

	public void DNJCAEKDOLJ(bool DICPHPJDOLI)
	{
		if (FBNFDGIHABG != null)
		{
			FBNFDGIHABG.MEPKDJMPKCO = DICPHPJDOLI;
		}
	}

	private void HAGJLBGLNBN(JNBNFCGDENC PPNNPBHKKAC)
	{
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.ABJLEMKNPKB.PAMKELKLEMJ(this);
		EBCMAMLOPAA = PPNNPBHKKAC.EBCMAMLOPAA;
		if (EBCMAMLOPAA != null)
		{
			FNMCIBMKENJ(EBCMAMLOPAA.ENJFAHGNLKK);
			CLLJHNBMIFP = DMJKOKHDICF.GunComposite;
			FCHMLKJBNBE();
		}
	}

	private void PEFJCBHKGMH(Action PNBGIHKAGOM = null)
	{
		HPIIJJAJMFL hPIIJJAJMFL = new HPIIJJAJMFL();
		hPIIJJAJMFL._003C_003E4__this = this;
		hPIIJJAJMFL.completeCallback = PNBGIHKAGOM;
		if (EJEONCJOJLL != BMBAMAFMGMP.Lobby && EJEONCJOJLL != BMBAMAFMGMP.Path && EJEONCJOJLL == BMBAMAFMGMP.IdleAnim)
		{
			hPIIJJAJMFL.completeCallback?.Invoke();
			return;
		}
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.ABJLEMKNPKB.JOJMBPMNEON(IDCDOBMGOKG, GHOANJEJADK, out var PPNNPBHKKAC))
		{
			BGHLLIMNFOI bGHLLIMNFOI = new BGHLLIMNFOI();
			bGHLLIMNFOI.CS_0024_003C_003E8__locals1 = hPIIJJAJMFL;
			HashSet<HNPPBHHFKFE> hashSet = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.ABJLEMKNPKB.AOCGMGMHNJF(PPNNPBHKKAC.EBCMAMLOPAA);
			Dictionary<string, HNPPBHHFKFE> dictionary = new Dictionary<string, HNPPBHHFKFE>();
			foreach (HNPPBHHFKFE item in hashSet)
			{
				if (item.NHGHFOOABHC == 1)
				{
					string text = item.MGLIKBBEEAD;
					if (!DCAKHMADAHG.Contains(text) && NPNDNNENELC(text) == null)
					{
						dictionary.set_Item(text, item);
					}
				}
				else if (item.NHGHFOOABHC == 2)
				{
					string text2 = item.LFHBAFDKJMI;
					if (!DCAKHMADAHG.Contains(text2) && NPNDNNENELC(text2) == null)
					{
						dictionary.set_Item(text2, item);
					}
				}
			}
			bGHLLIMNFOI.loadNum = dictionary.Count;
			{
				foreach (KeyValuePair<string, HNPPBHHFKFE> item2 in dictionary)
				{
					LKDKNKGGPID CS_0024_003C_003E8__locals10 = new LKDKNKGGPID();
					CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals2 = bGHLLIMNFOI;
					CS_0024_003C_003E8__locals10.timelineName = item2.Key;
					HNPPBHHFKFE value = item2.Value;
					DCAKHMADAHG.Add(CS_0024_003C_003E8__locals10.timelineName);
					PNJBMPOLOAJ(CS_0024_003C_003E8__locals10.timelineName, value, (GameObject go) =>
					{
						CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1._003C_003E4__this.DCAKHMADAHG.Remove(CS_0024_003C_003E8__locals10.timelineName);
						int num = CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals2.loadNum;
						CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals2.loadNum = num - 1;
						if (CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals2.loadNum <= 0)
						{
							CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.completeCallback?.Invoke();
						}
					});
				}
				return;
			}
		}
		hPIIJJAJMFL.completeCallback?.Invoke();
	}

	public bool CPNLJKGNMAK()
	{
		if (EJEONCJOJLL != BMBAMAFMGMP.Lobby && EJEONCJOJLL != BMBAMAFMGMP.Path)
		{
			return EJEONCJOJLL == BMBAMAFMGMP.IdleAnim;
		}
		return true;
	}

	public void KMHNMLHDCAJ(bool DJNBBCOAHGC = true)
	{
		if (HOEFAEAPJFN == null)
		{
			return;
		}
		HOEFAEAPJFN.solver.KJFMAGFJALF(EHPCICEEDEA);
		if (!DJNBBCOAHGC)
		{
			if (FBNFDGIHABG != null)
			{
				FBNFDGIHABG.MEPKDJMPKCO = false;
			}
			else
			{
				HOEFAEAPJFN.solver.IKPositionWeight = 0f;
			}
			return;
		}
		Transform transform = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.DKBKEKJPPIJ();
		if (!(transform == null))
		{
			HOEFAEAPJFN.enabled = true;
			HOEFAEAPJFN.solver.target = transform;
			if (LKPKEOCIFAI.IHMIGPPBMCB.IGCDIMPKGEP > 0.0)
			{
				HOEFAEAPJFN.solver.headWeight = (float)LKPKEOCIFAI.IHMIGPPBMCB.IGCDIMPKGEP;
			}
			if (FBNFDGIHABG != null)
			{
				FBNFDGIHABG.MEPKDJMPKCO = true;
				FBNFDGIHABG.AFMOMHOKFHJ = true;
			}
			else
			{
				HOEFAEAPJFN.solver.IKPositionWeight = BECGJNCIMJP();
			}
		}
	}

	public void KDKCAPJFFCL(string MCIGEDGMPKK, string HDMDHPJBBHP, RepeatedField<double> OPADFCOKLIM, RepeatedField<double> LLKOLAIIBDB)
	{
		KCDFBNONKDC();
		EBBJDFKBOCK = Singleton<JIHMNDGPNMF>.Instance.MOFICEILCPE(BLBILKKLAHE(), HDMDHPJBBHP);
		if (EBBJDFKBOCK == null)
		{
			return;
		}
		EBBJDFKBOCK.name = EBBJDFKBOCK.name.Replace("(Clone)", "");
		EBBJDFKBOCK.transform.SetParent(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.FLLCAMFFDPP.transform, worldPositionStays: false);
		EBBJDFKBOCK.transform.position = new Vector3((float)OPADFCOKLIM[0], (float)OPADFCOKLIM[1], (float)OPADFCOKLIM[2]);
		EBBJDFKBOCK.transform.rotation = Quaternion.Euler((float)LLKOLAIIBDB[0], (float)LLKOLAIIBDB[1], (float)LLKOLAIIBDB[2]);
		OCPKOJOMJJE.IBHLNCGFODE(EBBJDFKBOCK, KBEBLHEANKM.HFBHJCMDEBI, DEGIKJNDPNE: true);
		PlayableDirector component = EBBJDFKBOCK.GetComponent<PlayableDirector>();
		if (component == null)
		{
			return;
		}
		TimelineAsset timelineAsset = component.playableAsset as TimelineAsset;
		if (timelineAsset == null)
		{
			return;
		}
		float num = 1f;
		foreach (TrackAsset outputTrack in timelineAsset.GetOutputTracks())
		{
			if (!(outputTrack is AnimationTrack animationTrack))
			{
				continue;
			}
			if (component.GetGenericBinding(animationTrack) == null)
			{
				component.SetGenericBinding(animationTrack, LLJMDMEOLKJ);
			}
			float num2 = 0f;
			foreach (TimelineClip clip in animationTrack.GetClips())
			{
				num2 += (float)clip.duration;
			}
			num = Mathf.Max(num, num2);
		}
		AnimationTrack animationTrack2 = timelineAsset.CreateTrack<AnimationTrack>();
		animationTrack2.name = "DynamicAnimationTrack";
		AnimationClip animationClip = Singleton<JIHMNDGPNMF>.Instance.FBIJPNABLID(BLBILKKLAHE(), MCIGEDGMPKK);
		TimelineClip timelineClip = animationTrack2.CreateClip(animationClip);
		timelineClip.displayName = animationClip.name;
		(timelineClip.asset as AnimationPlayableAsset).clip.wrapMode = WrapMode.Loop;
		timelineClip.start = 0.0;
		timelineClip.duration = num;
		timelineClip.clipIn = 0.0;
		component.SetGenericBinding(animationTrack2, LLJMDMEOLKJ);
		component.RebuildGraph();
		component.Play();
		EBBJDFKBOCK.transform.Find("Camera").KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public void JKNLCCHOOPB(BMBAMAFMGMP MALBJPCLMHG)
	{
		if (EJEONCJOJLL != MALBJPCLMHG)
		{
			EJEONCJOJLL = MALBJPCLMHG;
		}
	}

	private void ICLEBLJHHHD()
	{
		if (HKIAHPPIIPP)
		{
			if (AILIPPHAHAO != 0)
			{
				ALLGKDKICCJ();
			}
			else
			{
				FNKJMDKEGNP(BMPKMJAHGJB, MBBACMGANGM);
			}
			NGEGPLLHCIJ?.Invoke();
			NGEGPLLHCIJ = null;
			DEGNLNFOHCB?.Invoke(this);
			DEGNLNFOHCB = null;
			if (EJEONCJOJLL != BMBAMAFMGMP.AVG)
			{
				FJCKNDEFDKB(KGLHBNLBMMA: true);
			}
			if (JCFOCGPCCEN)
			{
				BGEOHDGJPOC();
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.DBPNOEBFMOD(IDCDOBMGOKG, GHOANJEJADK);
			}
		}
	}

	private void KODEPHGMOIH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		HDPIPHPJHBL(LHAKAMMMCHM: true);
	}

	public void JILAOJOCHLL(BIMHIAPDNGO OCOBNKEAJOB)
	{
		PFKCAJDHJNF = OCOBNKEAJOB;
	}

	private bool DFKNNHKDNHA(GameObject ELHJALOELPM)
	{
		JNMGIGOMOJO CS_0024_003C_003E8__locals5 = new JNMGIGOMOJO();
		CS_0024_003C_003E8__locals5.itemGameObject = ELHJALOELPM;
		return CS_0024_003C_003E8__locals5.itemGameObject.name.Where((char c, int i) => c == 'P' && i + 1 < CS_0024_003C_003E8__locals5.itemGameObject.name.Length && char.IsDigit(CS_0024_003C_003E8__locals5.itemGameObject.name.get_Chars(i + 1)) && i - 1 >= 0 && CS_0024_003C_003E8__locals5.itemGameObject.name.get_Chars(i - 1) == '_').Any();
	}

	public void NECGLNMBOMO()
	{
		if (ICLFCLHIFJD == BOKKMCDEGPI.None)
		{
			OCLFFAMLFHI(OGDLOCNGFKM: false);
		}
	}

	[CompilerGenerated]
	private void PGLJFJOAPHI()
	{
		MJJHHHAMIGO.FOILKELLMPC(KJICMCOELFD);
		if (AOFIBMKIOKC)
		{
			PDJIJCBFNHM.ILIFIPLCMDL(MJJHHHAMIGO);
			CIFHPLOINLI.LMJEEKKJPBE(BFKLAAAEFGI);
		}
		if (!AOFIBMKIOKC)
		{
			Renderer[] array = MJJHHHAMIGO.GLLIKLGKAGO(5);
			if (array == null || array.Length == 0)
			{
				MJJHHHAMIGO.FMIGCLBEFLP(0, BOGLNCMNGGG: false, EEDDFJCHJJD: false, () =>
				{
					if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Invalid field token*/;
				});
				return;
			}
			MJJHHHAMIGO.FMIGCLBEFLP(5, BOGLNCMNGGG: false, EEDDFJCHJJD: false, () =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Invalid field token*/;
			});
		}
		else
		{
			JDCDBGDLNME();
		}
	}

	public void FPNPPHIPMGF(bool JLDANEKNAAH)
	{
		LLJMDMEOLKJ.KJKHOEOBEPE(JLDANEKNAAH);
	}

	private void FGAHFNGGFKK(PlayableDirector DGHDEHALJAN, string FCMKJABEDAA)
	{
		if (EBCMAMLOPAA == null)
		{
			return;
		}
		CHCIBBKDBAG++;
		uint num = ((EBCMAMLOPAA.JCIKHHHFBDC <= 1) ? 1u : EBCMAMLOPAA.JCIKHHHFBDC);
		if (CHCIBBKDBAG >= num)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.ABJLEMKNPKB.FNDDOBDAFCA(this, out var JJCCBOMLIHD);
			if (JJCCBOMLIHD == EBCMAMLOPAA)
			{
				CHCIBBKDBAG = 0;
				_ = LLJMDMEOLKJ != null;
			}
			else
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.ABJLEMKNPKB.LNIEDALEFHN(this);
			}
		}
	}

	public void AJGHEEBAFLP()
	{
		if (CAJLNGOHDOC.TryGetValue(PLEBJPNGJDC.Chating, out var value) && value is LILBCGMAAHC lILBCGMAAHC)
		{
			lILBCGMAAHC.AJGHEEBAFLP();
		}
	}

	[CompilerGenerated]
	private void DKOFKGGEBDE(object ACCGGGPIHAM)
	{
		if (MGOEBPMPGHA(EBCMAMLOPAA, out var NMKNAJPAIIM, out var PCBCGFPMMGI))
		{
			if (EBCMAMLOPAA.NEFLNFPCDFO == 10292005)
			{
				Vector3 vector = new Vector3(0.6546699f, 0.00077f, -0.3982001f);
				Vector3 vector2 = Quaternion.Euler(PCBCGFPMMGI) * vector;
				NMKNAJPAIIM += vector2;
				BMPKMJAHGJB = NMKNAJPAIIM;
				OCKGNPNIJON = PCBCGFPMMGI + new Vector3(0f, -90f, 0f);
			}
			else
			{
				BMPKMJAHGJB = NMKNAJPAIIM;
				OCKGNPNIJON = PCBCGFPMMGI;
			}
		}
	}

	public void GACCJPBCPPL(uint HCEDCMOECJB)
	{
		if (HKMPOODINGH == null)
		{
			return;
		}
		string cLNHKOKMOEG = "lod0";
		MJJHHHAMIGO = LLJMDMEOLKJ.GetComponent<LODCustomGroup>();
		if (null != MJJHHHAMIGO)
		{
			switch (MJJHHHAMIGO.FMCPIGLPNFB())
			{
			case 0:
				cLNHKOKMOEG = "lod0";
				break;
			case 1:
				cLNHKOKMOEG = "lod1";
				break;
			case 5:
				cLNHKOKMOEG = "lodm0";
				break;
			}
		}
		ReplaceableModel.LAKPKEMEBFP lBBODALDDDM = ReplaceableModel.LAKPKEMEBFP.HFEKOMGOEBP(cLNHKOKMOEG, DPAAPGDMIKK.NPLKIBKPGIP(LCGJGHODNLB, HCEDCMOECJB));
		HKMPOODINGH.FBLDCGFOKLD(lBBODALDDDM);
		HKMPOODINGH.HEKHOHAOAGJ();
		HKMPOODINGH.BDOHFNHGIAF();
		BNBIEELLEML.PEGMCKKFPEO(LLJMDMEOLKJ, BFHNLCDMBIK);
		BNBIEELLEML.JHCNOAHBGPO(LLJMDMEOLKJ, BNLEHDAPPBM);
		CMANGNJBCEG();
	}

	public void DJEADODEMPN(bool BIADIIAIDHG, int CLNHKOKMOEG = -1, bool AAKBKNKLCHE = false)
	{
		if (LLJMDMEOLKJ == null)
		{
			return;
		}
		if (!AOFIBMKIOKC && !AAKBKNKLCHE && CLNHKOKMOEG == 0)
		{
			CLNHKOKMOEG = 5;
		}
		DEMMAJOEILK = BIADIIAIDHG;
		if (MJJHHHAMIGO != null)
		{
			if (DEMMAJOEILK)
			{
				MJJHHHAMIGO.GGGBADMCHAC(OLNJLCGMCGL: true);
			}
			else
			{
				MJJHHHAMIGO.GGGBADMCHAC(!AFNAEDFAIAI.MMOKBKIKKDE);
			}
		}
		if (CLNHKOKMOEG >= 0)
		{
			KJICMCOELFD = CLNHKOKMOEG;
			if (MJJHHHAMIGO != null)
			{
				MJJHHHAMIGO.FCPBGGKCBJF(CLNHKOKMOEG);
			}
		}
	}

	[CompilerGenerated]
	private void NGAJONFMFEP(object BPNAMLNEDMJ)
	{
		if (EJEONCJOJLL == BMBAMAFMGMP.Lobby && NKOHIGAFPGB.NEFOGMJNOGK == 3)
		{
			OIKPHGEEEAP(LKGJBDNOFHK);
			ABJJKIICMJL = false;
			OCPHOMEAMML?.OFCHJEBIIKP();
			FANBGGFJCEK?.OFCHJEBIIKP();
			FANBGGFJCEK = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object GACKLBCIBDH) =>
			{
				NNFNFAJAFDP();
			});
		}
	}

	public void KDLNLJIGJOE(bool IDJOLHPECMD)
	{
		if (CAJLNGOHDOC.TryGetValue(PLEBJPNGJDC.Npc, out var value))
		{
			(value as AMJCCKDFEOJ)?.AHEBHOMJNII(IDJOLHPECMD);
		}
	}

	private bool GJCICNLDAGL()
	{
		GameObject gameObject = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.HLFGMILLKNJ();
		if (LLJMDMEOLKJ == null || gameObject == null)
		{
			return false;
		}
		float num = LKPKEOCIFAI.IHMIGPPBMCB.KDOBDCBLJOM;
		double num2 = LKPKEOCIFAI.IHMIGPPBMCB.MOCPKKBEPLK;
		Vector3 position = gameObject.transform.position;
		Vector3 position2 = PPJGFEAOAKE.position;
		if (Vector3.Distance(position2, gameObject.transform.position) > num)
		{
			return false;
		}
		Vector3 normalized = (position - position2).normalized;
		Vector3 normalized2 = new Vector3(normalized.x, 0f, normalized.z).normalized;
		if ((double)Vector3.Angle(new Vector3(LLJMDMEOLKJ.transform.forward.x, 0f, LLJMDMEOLKJ.transform.forward.z).normalized, normalized2) > num2 / 2.0)
		{
			return false;
		}
		return true;
	}

	private void KDNLJPMKNCB()
	{
		if (!(PPJGFEAOAKE == null) && !(FGHGAABMICG == null))
		{
			Transform transform = MFACLPCMNHE();
			if (!(transform == null))
			{
				Vector3 vector = PPJGFEAOAKE.InverseTransformPoint(transform.position);
				FGHGAABMICG.center = new Vector3(vector.x, FGHGAABMICG.center.y, vector.z);
			}
		}
	}

	public uint CJANKHHIGMA()
	{
		return AILIPPHAHAO;
	}

	public void ICINBEPNEGH()
	{
		if (DJCLJPCHIPH != null)
		{
			if (EBCMAMLOPAA != null && EBCMAMLOPAA.NEFLNFPCDFO >= 10292001 && EBCMAMLOPAA.NEFLNFPCDFO <= 10292008)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.ABJLEMKNPKB.FNDDOBDAFCA(this, out var _);
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.ABJLEMKNPKB.LNIEDALEFHN(this);
			}
			else
			{
				DJCLJPCHIPH.Play();
				LEPPHAJHFMN(DJCLJPCHIPH, JMIBAFKJDJF: true);
			}
		}
		CDAOCDLAOIG(EBCMAMLOPAA, BOFBOCOIBDN: true);
	}

	private void BHGCLHHICAG()
	{
		foreach (KeyValuePair<string, GameObject> item in BLGKDGFPHIF)
		{
			PlayableDirector component = item.Value.GetComponent<PlayableDirector>();
			if (component != null)
			{
				component.Stop();
			}
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item.Value);
		}
		BLGKDGFPHIF.Clear();
		LAPCIFELIHL.Clear();
		HHNHMLAPPBC.Clear();
	}

	public void CANJLDEGNBK()
	{
		ADGOOKJEIPP aDGOOKJEIPP = CAJLNGOHDOC.Values.FirstOrDefault((ADGOOKJEIPP icon) => icon.OAALJJIPACC);
		bool flag = aDGOOKJEIPP == null;
		foreach (KeyValuePair<PLEBJPNGJDC, ADGOOKJEIPP> item in CAJLNGOHDOC)
		{
			item.Value.DJDGABCJKFG(flag || item.Value == aDGOOKJEIPP);
		}
	}

	private bool KLNMLKIGAGI(KOALNCOOKKG ELMFNGIGAFA, KIFAHDCJPML JNDFOMBONDE)
	{
		KFDHAKFCKNK.Clear();
		if (BNBIEELLEML.BAPPFLKMIFO(JNDFOMBONDE).IndexOf(601u) > -1)
		{
			uint num = BNBIEELLEML.HHDLIAPMGCE(JNDFOMBONDE, KLDJMLMACHB.IsoDualInteraction);
			if (num != 0)
			{
				EFMNBKOPFBF dataById = LKPKEOCIFAI.LJMKHFNPJBI.GetDataById(num);
				if (dataById != null && dataById.BJHIGAPDGBP.Count > 0)
				{
					foreach (uint item in dataById.BJHIGAPDGBP)
					{
						NOIEPNFADMM dataById2 = LKPKEOCIFAI.HNDHGACNFMG.GetDataById(item);
						if (dataById2 != null && dataById2.PFGFLECNPJF == GHOANJEJADK)
						{
							KFDHAKFCKNK.Add(dataById2);
							break;
						}
					}
				}
			}
		}
		NOIEPNFADMM nOIEPNFADMM = null;
		if (KFDHAKFCKNK.Count > 0)
		{
			foreach (NOIEPNFADMM item2 in KFDHAKFCKNK)
			{
				if (item2 != null && LLJPDLLINEG(item2))
				{
					nOIEPNFADMM = item2;
					break;
				}
			}
		}
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.JOONJNJBHFN(LLJMDMEOLKJ, ELMFNGIGAFA, JNDFOMBONDE, default, default, this, GHOANJEJADK);
		uint fGGOFDJBDKM = ELMFNGIGAFA.OEGPPIBHOMI.PKIOIDKPECP;
		if (nOIEPNFADMM != null)
		{
			string lJPPLDEANMA = nOIEPNFADMM.JINAAHHPJHO;
			OOEDOMCFFAM dataById3 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(LCGJGHODNLB);
			GameObject gameObject = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.JOKPIKKGACJ(fGGOFDJBDKM, dataById3, lJPPLDEANMA, this, out (Vector3, Vector3) HIJDEHGBJNA);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.JOONJNJBHFN(gameObject, ELMFNGIGAFA, JNDFOMBONDE);
			FacilityLoungeModelShoe component = gameObject.GetComponent<FacilityLoungeModelShoe>();
			BFHNLCDMBIK = BNBIEELLEML.PEGMCKKFPEO(LLJMDMEOLKJ, DKBJPIPBDLG.Fight, component);
			BNLEHDAPPBM = BNBIEELLEML.JHCNOAHBGPO(LLJMDMEOLKJ, LABOCOANOLJ: true, component);
			BMPKMJAHGJB += HIJDEHGBJNA.Item1;
			OCKGNPNIJON += HIJDEHGBJNA.Item2;
			gameObject.KJKHOEOBEPE(JLDANEKNAAH: true);
			return true;
		}
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.LMFLLHKJHOB(GHOANJEJADK).KJKHOEOBEPE(JLDANEKNAAH: false);
		return false;
	}

	public void MGEGKPGABOE()
	{
		if (EJEONCJOJLL == BMBAMAFMGMP.Path)
		{
			OIKPHGEEEAP(LKGJBDNOFHK);
			LEPPHAJHFMN(DJCLJPCHIPH, JMIBAFKJDJF: false);
			if (FPAJCCPMJNF != null)
			{
				FPAJCCPMJNF.m_Speed = ((EBCMAMLOPAA.NEOJDFCDHBN != 0) ? (-0.0001f) : 0.0001f);
			}
		}
	}

	[CompilerGenerated]
	private void LPECMENGDAI(object GACKLBCIBDH)
	{
		float length = BFKLAAAEFGI.GetCurrentAnimatorStateInfo(0).length;
		OCPHOMEAMML?.OFCHJEBIIKP();
		OCPHOMEAMML = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(length, (object BPNAMLNEDMJ) =>
		{
			if (EJEONCJOJLL == BMBAMAFMGMP.SkinParts)
			{
				OIKPHGEEEAP(LKGJBDNOFHK);
				OCPHOMEAMML?.OFCHJEBIIKP();
				FANBGGFJCEK?.OFCHJEBIIKP();
			}
		});
	}

	private void IDGAAPLLMEB()
	{
		foreach (KeyValuePair<PLEBJPNGJDC, ADGOOKJEIPP> item in CAJLNGOHDOC)
		{
			item.Value.BGEOHDGJPOC();
		}
		CAJLNGOHDOC.Clear();
	}

	[CompilerGenerated]
	private void GCJDNFDLGPE()
	{
		ICLFCLHIFJD = BOKKMCDEGPI.Loaded;
		ICLEBLJHHHD();
		if (LLJMDMEOLKJ != null)
		{
			DitherSetting component = LLJMDMEOLKJ.GetComponent<DitherSetting>();
			if (component != null)
			{
				component.LLCALHCPFGM(BLGKDGFPHIF.Values.ToList());
			}
		}
	}

	private void KCDFBNONKDC()
	{
		if (!(EBBJDFKBOCK != null))
		{
			return;
		}
		PlayableDirector component = EBBJDFKBOCK.GetComponent<PlayableDirector>();
		if (component != null && component.playableAsset is TimelineAsset timelineAsset)
		{
			List<TrackAsset> list = new List<TrackAsset>();
			foreach (TrackAsset outputTrack in timelineAsset.GetOutputTracks())
			{
				if (outputTrack is AnimationTrack { name: "DynamicAnimationTrack" })
				{
					list.Add(outputTrack);
				}
			}
			foreach (TrackAsset item in list)
			{
				timelineAsset.DeleteTrack(item);
			}
			if (list.Count > 0)
			{
				component.RebuildGraph();
			}
		}
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(EBBJDFKBOCK);
		UnityEngine.Object.Destroy(EBBJDFKBOCK);
		EBBJDFKBOCK = null;
	}

	private void FIEKGMAEDMC()
	{
		if (!AEHEKFDGHAJ.OBHHENNEPOF)
		{
			return;
		}
		if (EJEONCJOJLL == BMBAMAFMGMP.AVG)
		{
			if (FBNFDGIHABG != null)
			{
				FBNFDGIHABG.AFMOMHOKFHJ = false;
			}
			if (HOEFAEAPJFN != null)
			{
				HOEFAEAPJFN.enabled = true;
			}
		}
		else
		{
			bool dJNBBCOAHGC = OCAFCNBINBH();
			KMHNMLHDCAJ(dJNBBCOAHGC);
		}
	}

	public Transform EHCGMBKGCGB(int MFKPKHGPOCK)
	{
		if (LLJMDMEOLKJ != null)
		{
			Transform transform = LLJMDMEOLKJ.transform.Find("CameraPoint_" + MFKPKHGPOCK);
			if (transform == null)
			{
				GameObject gameObject = new GameObject("CameraPoint_" + MFKPKHGPOCK);
				LEPPMJMDLIE dataById = LKPKEOCIFAI.GLIFOAKLKNO.GetDataById(MFKPKHGPOCK + 1);
				gameObject.transform.SetParent(LLJMDMEOLKJ.transform, worldPositionStays: false);
				gameObject.transform.localPosition = new Vector3((float)dataById.NBGEMHEBIJO[0], (float)dataById.NBGEMHEBIJO[1], (float)dataById.NBGEMHEBIJO[2]);
				gameObject.transform.localEulerAngles = new Vector3((float)dataById.AFIFDOPFHNK[0], (float)dataById.AFIFDOPFHNK[1], (float)dataById.AFIFDOPFHNK[2]);
				transform = gameObject.transform;
			}
			return transform;
		}
		return null;
	}

	private void AFIHKLLIDHN()
	{
		LPGIBLAJCNN.Clear();
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.KHKAEDHOBPA.GetDataById(GHOANJEJADK)?.KPHCPDGPJBC;
		if (repeatedField == null)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			KAHHGCIBCOG dataById = LKPKEOCIFAI.HPODABFKIGL.GetDataById(repeatedField[i]);
			if (dataById.NFNNCOGKONI != 0 && dataById.NFNNCOGKONI == LCGJGHODNLB)
			{
				flag = true;
				break;
			}
		}
		for (int j = 0; j < repeatedField.Count; j++)
		{
			KAHHGCIBCOG dataById2 = LKPKEOCIFAI.HPODABFKIGL.GetDataById(repeatedField[j]);
			if (flag)
			{
				if (dataById2.NFNNCOGKONI != 0 && dataById2.NFNNCOGKONI == LCGJGHODNLB)
				{
					if (!LPGIBLAJCNN.ContainsKey(dataById2.KGPAJGNMILN))
					{
						LPGIBLAJCNN.Add(dataById2.KGPAJGNMILN, new List<KAHHGCIBCOG>());
					}
					LPGIBLAJCNN.get_Item(dataById2.KGPAJGNMILN).Add(dataById2);
				}
			}
			else if (dataById2.NFNNCOGKONI == 0)
			{
				if (!LPGIBLAJCNN.ContainsKey(dataById2.KGPAJGNMILN))
				{
					LPGIBLAJCNN.Add(dataById2.KGPAJGNMILN, new List<KAHHGCIBCOG>());
				}
				LPGIBLAJCNN.get_Item(dataById2.KGPAJGNMILN).Add(dataById2);
			}
		}
	}

	private void INEHACJMPLN()
	{
		if (EJEONCJOJLL != BMBAMAFMGMP.Path || !(FPAJCCPMJNF != null))
		{
			return;
		}
		bool flag = EBCMAMLOPAA.NEOJDFCDHBN != 0;
		float position = FPAJCCPMJNF.m_Position;
		float pathLength = FPAJCCPMJNF.m_Path.PathLength;
		float speed = FPAJCCPMJNF.m_Speed;
		if ((flag ? position : (pathLength - position)) < 0.0001f)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.ABJLEMKNPKB.FNDDOBDAFCA(this, out var _);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.ABJLEMKNPKB.LNIEDALEFHN(this);
		}
		else if (GJCICNLDAGL())
		{
			if ((flag && speed < -0.1f) || (!flag && speed > 0.1f))
			{
				MGEGKPGABOE();
			}
		}
		else if (Mathf.Abs(speed) < 0.1f)
		{
			LJCAJPCCENJ();
		}
	}

	private bool BJEKKNBPEGL(HNPPBHHFKFE JJCCBOMLIHD, out Vector3 NMKNAJPAIIM, out Vector3 PCBCGFPMMGI)
	{
		NMKNAJPAIIM = Vector3.zero;
		PCBCGFPMMGI = Vector3.zero;
		if (JJCCBOMLIHD == null)
		{
			return false;
		}
		uint num = JJCCBOMLIHD.ENJFAHGNLKK;
		if (num != 0)
		{
			return HJFIHDFHLNM.OBNDIEJOCPI(num, out NMKNAJPAIIM, out PCBCGFPMMGI);
		}
		return false;
	}

	public void OIKPHGEEEAP(string MCIGEDGMPKK)
	{
		if (!PMLEGPCJOEM || string.IsNullOrEmpty(MCIGEDGMPKK))
		{
			return;
		}
		OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(LCGJGHODNLB);
		AnimationClip animationClip = Singleton<JIHMNDGPNMF>.Instance.DMGDHINPKAL(dataById.HACANAMJBIG, MCIGEDGMPKK);
		if (animationClip != null)
		{
			if (IBGDGGIAMCG.IndexOf(animationClip) < 0)
			{
				IBGDGGIAMCG.Add(animationClip);
			}
			HMLLGKNLNND(KAMKPIPINNP.LLGLAACHNGI, animationClip);
			CLLJHNBMIFP = BNBIEELLEML.APDODDOFJCF(MCIGEDGMPKK);
			FCHMLKJBNBE();
		}
		else
		{
			LoggerHelper.Error($"人形动作资源不存在 {LLJMDMEOLKJ.name}，gunId：{GHOANJEJADK}，clipName：{MCIGEDGMPKK}");
		}
	}

	public void LJCAJPCCENJ()
	{
		if (EJEONCJOJLL == BMBAMAFMGMP.Path)
		{
			LEPPHAJHFMN(DJCLJPCHIPH, JMIBAFKJDJF: true);
			DJCLJPCHIPH?.Play();
			if (FPAJCCPMJNF != null)
			{
				FPAJCCPMJNF.m_Speed = ((EBCMAMLOPAA.NEOJDFCDHBN != 0) ? (-1f) : 1f);
			}
		}
	}

	public void IJDJOBEPKPL(HBNAENDIDKG FHGMPJGHKJF)
	{
		NHPGGJGCDPL = true;
		EFOGPDJANHI = FHGMPJGHKJF;
	}

	public void FCHMLKJBNBE()
	{
		if (!(LLJMDMEOLKJ == null))
		{
			if (MODIIMMIKEJ == null)
			{
				MODIIMMIKEJ = LLJMDMEOLKJ.GGIKAPJFCNL<GunEffectSetting>();
			}
			MODIIMMIKEJ.GHDLKHFHMOC(GHOANJEJADK, CLLJHNBMIFP, EBCMAMLOPAA?.NEFLNFPCDFO ?? 0);
		}
	}

	private void LJNCMKCPGHA()
	{
		if (BFKLAAAEFGI == null)
		{
			OCPHOMEAMML?.OFCHJEBIIKP();
			FANBGGFJCEK?.OFCHJEBIIKP();
			OCPHOMEAMML = null;
			FANBGGFJCEK = null;
			ABJJKIICMJL = false;
		}
		else
		{
			if (NKOHIGAFPGB.NEFOGMJNOGK != 3)
			{
				return;
			}
			float length = BFKLAAAEFGI.GetCurrentAnimatorStateInfo(0).length;
			OCPHOMEAMML?.OFCHJEBIIKP();
			FANBGGFJCEK?.OFCHJEBIIKP();
			OCPHOMEAMML = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(length, (object BPNAMLNEDMJ) =>
			{
				if (EJEONCJOJLL == BMBAMAFMGMP.Lobby && NKOHIGAFPGB.NEFOGMJNOGK == 3)
				{
					OIKPHGEEEAP(LKGJBDNOFHK);
					ABJJKIICMJL = false;
					OCPHOMEAMML?.OFCHJEBIIKP();
					FANBGGFJCEK?.OFCHJEBIIKP();
					FANBGGFJCEK = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object GACKLBCIBDH) =>
					{
						NNFNFAJAFDP();
					});
				}
			});
		}
	}

	private void ELIEHBAFIDF(GameObject HKPFCJPBJHF)
	{
		if (EBCMAMLOPAA.NEFLNFPCDFO >= 10292001 && EBCMAMLOPAA.NEFLNFPCDFO <= 10292008)
		{
			OBMDPCFELKB();
		}
		else
		{
			BFKLAAAEFGI.applyRootMotion = false;
		}
		if (MGOEBPMPGHA(EBCMAMLOPAA, out var NMKNAJPAIIM, out var PCBCGFPMMGI))
		{
			HKPFCJPBJHF.transform.position = NMKNAJPAIIM;
			HKPFCJPBJHF.transform.eulerAngles = PCBCGFPMMGI;
			if (EBCMAMLOPAA.NEFLNFPCDFO == 10292005)
			{
				Vector3 vector = new Vector3(0.6546699f, 0.00077f, -0.3982001f);
				Vector3 vector2 = Quaternion.Euler(PCBCGFPMMGI) * vector;
				NMKNAJPAIIM += vector2;
				BMPKMJAHGJB = NMKNAJPAIIM;
				OCKGNPNIJON = PCBCGFPMMGI + new Vector3(0f, -90f, 0f);
			}
			else
			{
				BMPKMJAHGJB = NMKNAJPAIIM;
				OCKGNPNIJON = PCBCGFPMMGI;
			}
		}
		HKPFCJPBJHF.KJKHOEOBEPE(JLDANEKNAAH: true);
		PlayableDirector component = HKPFCJPBJHF.GetComponent<PlayableDirector>();
		if (component != null)
		{
			LEPPHAJHFMN(component, JMIBAFKJDJF: true);
			if (DJCLJPCHIPH == null || DJCLJPCHIPH == component)
			{
				component.time = 0.0;
				component.Play();
			}
			else if (EBCMAMLOPAA.NEFLNFPCDFO >= 10292001 && EBCMAMLOPAA.NEFLNFPCDFO <= 10292008 && DJCLJPCHIPH.state == PlayState.Playing)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.TimelineTransition.BDFHPABDAFO();
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.TimelineTransition.PPCBHCDODMI(DJCLJPCHIPH, component, 0.5f);
				LEPPHAJHFMN(DJCLJPCHIPH, JMIBAFKJDJF: false);
			}
			else
			{
				LEPPHAJHFMN(DJCLJPCHIPH, JMIBAFKJDJF: false);
				component.time = 0.0;
				component.Play();
			}
			DJCLJPCHIPH = component;
			FacilityLoungeModelShoe component2 = HKPFCJPBJHF.GetComponent<FacilityLoungeModelShoe>();
			BFHNLCDMBIK = BNBIEELLEML.PEGMCKKFPEO(LLJMDMEOLKJ, DKBJPIPBDLG.Fight, component2);
			BNLEHDAPPBM = BNBIEELLEML.JHCNOAHBGPO(LLJMDMEOLKJ, LABOCOANOLJ: true, component2);
			CMANGNJBCEG();
		}
	}

	[CompilerGenerated]
	private void PMFIIPJLMPG(object GACKLBCIBDH)
	{
		LJNCMKCPGHA();
	}

	private void BJPBFFOJCIN()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(41600u, KODEPHGMOIH);
		IHJEJNMJJNJ = false;
	}

	[CompilerGenerated]
	private void POJPKMEGCEM(object BPNAMLNEDMJ)
	{
		if (EJEONCJOJLL != BMBAMAFMGMP.Lobby || NKOHIGAFPGB.NEFOGMJNOGK != 3)
		{
			return;
		}
		if (UnityEngine.Random.Range(0, 100) < LKPKEOCIFAI.IHMIGPPBMCB.AENCELHMONH)
		{
			OIKPHGEEEAP(PGEPHIAANLM);
			ABJJKIICMJL = true;
			OCPHOMEAMML?.OFCHJEBIIKP();
			FANBGGFJCEK?.OFCHJEBIIKP();
			FANBGGFJCEK = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object GACKLBCIBDH) =>
			{
				LJNCMKCPGHA();
			});
		}
		else
		{
			NNFNFAJAFDP();
		}
	}

	public void KBIEPEIGKDF()
	{
		JDHFILKBKEC();
	}

	public void JEJJMDNOMBO()
	{
		OIKPHGEEEAP(PGEPHIAANLM);
		FANBGGFJCEK?.OFCHJEBIIKP();
		FANBGGFJCEK = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object GACKLBCIBDH) =>
		{
			float length = BFKLAAAEFGI.GetCurrentAnimatorStateInfo(0).length;
			OCPHOMEAMML?.OFCHJEBIIKP();
			OCPHOMEAMML = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(length, (object BPNAMLNEDMJ) =>
			{
				if (EJEONCJOJLL == BMBAMAFMGMP.SkinParts)
				{
					OIKPHGEEEAP(LKGJBDNOFHK);
					OCPHOMEAMML?.OFCHJEBIIKP();
					FANBGGFJCEK?.OFCHJEBIIKP();
				}
			});
		});
	}

	private void JIGBNIEIGBK(IEnumerable<TimelineClip> BIKLMOOONNP)
	{
		foreach (TimelineClip item in BIKLMOOONNP)
		{
			UnityEngine.Object asset = item.asset;
			if ((object)asset == null)
			{
				continue;
			}
			if (!(asset is CriAtomClip criAtomClip))
			{
				if (asset is CriAtomTriggerAsset criAtomTriggerAsset)
				{
					criAtomTriggerAsset.sourceObject = LLJMDMEOLKJ;
				}
			}
			else
			{
				criAtomClip.sourceObject = LLJMDMEOLKJ;
			}
		}
	}

	public BOKKMCDEGPI GCKAABEFIBI()
	{
		return ICLFCLHIFJD;
	}

	public float BECGJNCIMJP()
	{
		double num = LKPKEOCIFAI.IHMIGPPBMCB.KGLPKOIFFEP;
		if (EJEONCJOJLL == BMBAMAFMGMP.Lobby)
		{
			if (PBNDLCFPLGE != null && PBNDLCFPLGE.DMNKKONKLPI != 0)
			{
				num = PBNDLCFPLGE.DMNKKONKLPI;
			}
		}
		else if (EJEONCJOJLL == BMBAMAFMGMP.IdleAnim && EBCMAMLOPAA != null && EBCMAMLOPAA.DMNKKONKLPI != 0)
		{
			num = EBCMAMLOPAA.DMNKKONKLPI;
		}
		Vector3 normalized = (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LBOBFOJNCCN().position - PPJGFEAOAKE.position).normalized;
		Vector3 normalized2 = new Vector3(normalized.x, 0f, normalized.z).normalized;
		float num2 = Vector3.Angle(new Vector3(LLJMDMEOLKJ.transform.forward.x, 0f, LLJMDMEOLKJ.transform.forward.z).normalized, normalized2) * 2f;
		return Mathf.Clamp01((float)num / num2);
	}

	public void NHPHBGMOJEI(bool MPPODPFAKAE)
	{
		if (OCPHOMEAMML != null)
		{
			if (MPPODPFAKAE)
			{
				OCPHOMEAMML.GGEDAFGGFOG();
			}
			else
			{
				OCPHOMEAMML.IJMGCDPDGDA();
			}
		}
	}

	private void ALLGKDKICCJ()
	{
		PLFDNNEPCAE CS_0024_003C_003E8__locals6 = new PLFDNNEPCAE();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		if (LLJMDMEOLKJ == null)
		{
			return;
		}
		ABJJKIICMJL = false;
		COJFCEDAOPN();
		if (!CPNLJKGNMAK())
		{
			return;
		}
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.ABJLEMKNPKB.JOJMBPMNEON(IDCDOBMGOKG, GHOANJEJADK, out CS_0024_003C_003E8__locals6.compoundAnimGunData))
		{
			if (PNABJLJHOHJ != null && PNABJLJHOHJ != CS_0024_003C_003E8__locals6.compoundAnimGunData.PNABJLJHOHJ)
			{
				CJFIKHPDBNM();
			}
			if (BLGKDGFPHIF.Count <= 0)
			{
				PEFJCBHKGMH(() =>
				{
					CS_0024_003C_003E8__locals6._003C_003E4__this.HAGJLBGLNBN(CS_0024_003C_003E8__locals6.compoundAnimGunData);
				});
			}
			else
			{
				HAGJLBGLNBN(CS_0024_003C_003E8__locals6.compoundAnimGunData);
			}
			return;
		}
		CJFIKHPDBNM();
		if (EJEONCJOJLL != BMBAMAFMGMP.Lobby)
		{
			return;
		}
		if (OIPOOHIJEAF == null || NKOHIGAFPGB == null)
		{
			BIEKJCNGBCH bIEKJCNGBCH = Singleton<FHBNACNALEO>.Instance.CENGANPBDPE(GHOANJEJADK);
			if (bIEKJCNGBCH != null)
			{
				uint iEFEGJGGKMH = bIEKJCNGBCH.IEFEGJGGKMH;
				NKOHIGAFPGB = LKPKEOCIFAI.GCCFAOAADKO.GetDataById(iEFEGJGGKMH);
				if (NKOHIGAFPGB != null)
				{
					OIPOOHIJEAF = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(NKOHIGAFPGB.PMCABJDFNDH);
				}
			}
		}
		BNEDBPPLCBJ?.FNMCIBMKENJ(NKOHIGAFPGB);
		if (OIPOOHIJEAF == null || NKOHIGAFPGB == null)
		{
			return;
		}
		PBNDLCFPLGE = null;
		FNMCIBMKENJ(NKOHIGAFPGB.ENJFAHGNLKK);
		if (!KLNMLKIGAGI(OIPOOHIJEAF, NKOHIGAFPGB))
		{
			if (PBNDLCFPLGE != null)
			{
				string text = PBNDLCFPLGE.DHFDLIIJLKP;
				if (string.IsNullOrEmpty(text))
				{
					LoggerHelper.Error("错误动作：" + text + " 人形：" + GHOANJEJADK + " 家具：" + OIPOOHIJEAF.FCPGFIFHLFO + " 点位：" + NKOHIGAFPGB.ENJFAHGNLKK);
					return;
				}
				OIKPHGEEEAP(text);
			}
			MLKGNDMPJPF();
			NNFNFAJAFDP();
		}
		else
		{
			BCPGJNPEHBF();
		}
	}

	private void GHGBFPHLKLN()
	{
		if (LLJMDMEOLKJ == null)
		{
			return;
		}
		OCPKOJOMJJE.IBHLNCGFODE(LLJMDMEOLKJ, KBEBLHEANKM.HFBHJCMDEBI, DEGIKJNDPNE: true);
		SkinnedMeshRenderer[] componentsInChildren = LLJMDMEOLKJ.GetComponentsInChildren<SkinnedMeshRenderer>(includeInactive: true);
		foreach (SkinnedMeshRenderer obj in componentsInChildren)
		{
			obj.updateWhenOffscreen = true;
			Material[] materials = obj.materials;
			foreach (Material material in materials)
			{
				if (material != null)
				{
					string dKHGBAMAFGN = material.name.Split(FOLNGIKNDAM.LBPMBKDOPID).Last().Split(FOLNGIKNDAM.IHMGJIJCMDE)[0];
					FAACJNEEKPB.FBODMJNGBKK(material, dKHGBAMAFGN);
				}
			}
		}
		HDPIPHPJHBL(LHAKAMMMCHM: true);
		EIPLKKPELMK();
	}

	private void HDPIPHPJHBL(bool LHAKAMMMCHM = false)
	{
		if (!HKIAHPPIIPP || LLJMDMEOLKJ == null || !LLJMDMEOLKJ.activeSelf)
		{
			return;
		}
		MODIIMMIKEJ = LLJMDMEOLKJ.GGIKAPJFCNL<GunEffectSetting>();
		if (MODIIMMIKEJ == null)
		{
			LoggerHelper.Error("LobbyModelGameObject SetLoveVowRingEnable AddComponent<GunEffectSetting> Error");
			return;
		}
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GHOANJEJADK);
		if (eOICOPLMKAL == null || eOICOPLMKAL.JMHBABDFIPA() == EOICOPLMKAL.PJKOHEKBGBE.None)
		{
			MODIIMMIKEJ.HDPIPHPJHBL(NMBFAHLNFFF: false, 0u);
		}
		else
		{
			MODIIMMIKEJ.HDPIPHPJHBL(LHAKAMMMCHM, eOICOPLMKAL?.OCKHIGMCDLE ?? 0);
		}
	}

	private void FDOENFCBGKE(string LJOKKHADJFE, object BPNAMLNEDMJ, object LCHDHKPOFMB, Action IJIJJGMMPJG)
	{
		if (BPNAMLNEDMJ != null)
		{
			NGEGPLLHCIJ = IJIJJGMMPJG;
			LLJMDMEOLKJ = BPNAMLNEDMJ as GameObject;
			COJFCEDAOPN();
			FJCKNDEFDKB(KGLHBNLBMMA: false);
			BMPKMJAHGJB = BMPKMJAHGJB;
			MBBACMGANGM = MBBACMGANGM;
			MOEHJNFJFCJ();
			GHGBFPHLKLN();
		}
	}

	[CompilerGenerated]
	private void EPHEBABDIHM()
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid field token*/;
	}

	private void CCOAFBMNCCL()
	{
		AOFIBMKIOKC = true;
	}

	private void EIPLKKPELMK()
	{
		LILBCGMAAHC lILBCGMAAHC = new LILBCGMAAHC();
		lILBCGMAAHC.LPGHBBNLIFA(this);
		CAJLNGOHDOC.Add(PLEBJPNGJDC.Chating, lILBCGMAAHC);
		JGIEPDDNIBK jGIEPDDNIBK = new JGIEPDDNIBK();
		jGIEPDDNIBK.LPGHBBNLIFA(this);
		CAJLNGOHDOC.Add(PLEBJPNGJDC.GachaStory, jGIEPDDNIBK);
		if (OGEMBCJNGLE)
		{
			AMJCCKDFEOJ aMJCCKDFEOJ = new AMJCCKDFEOJ();
			aMJCCKDFEOJ.LPGHBBNLIFA(this);
			CAJLNGOHDOC.Add(PLEBJPNGJDC.Npc, aMJCCKDFEOJ);
		}
	}

	public void FEJJDNKLDPN(bool NMBFAHLNFFF)
	{
		if (AKMIMAMAKBF != null)
		{
			AKMIMAMAKBF.EnableBlink = NMBFAHLNFFF;
		}
	}

	private void JDCDBGDLNME()
	{
		PEFJCBHKGMH(() =>
		{
			ICLFCLHIFJD = BOKKMCDEGPI.Loaded;
			ICLEBLJHHHD();
			if (LLJMDMEOLKJ != null)
			{
				DitherSetting component = LLJMDMEOLKJ.GetComponent<DitherSetting>();
				if (component != null)
				{
					component.LLCALHCPFGM(BLGKDGFPHIF.Values.ToList());
				}
			}
		});
	}

	private void GKGFFBNKBME(GameObject BPNAMLNEDMJ, bool JLDANEKNAAH)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 33;
		/*Error near IL_0004: Unknown opcode: 0xEF*/;
	}

	private void IPLLBEDPILD(bool KGLHBNLBMMA)
	{
		if (BLGKDGFPHIF == null || BLGKDGFPHIF.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<string, GameObject> item in BLGKDGFPHIF)
		{
			item.Value?.KJKHOEOBEPE(KGLHBNLBMMA);
		}
		if (KGLHBNLBMMA)
		{
			ICINBEPNEGH();
		}
	}

	public void IKHNGIPMLDD(string MCIGEDGMPKK)
	{
		if (!PMLEGPCJOEM || string.IsNullOrEmpty(MCIGEDGMPKK))
		{
			return;
		}
		AnimationClip animationClip = Singleton<JIHMNDGPNMF>.Instance.FBIJPNABLID(BLBILKKLAHE(), MCIGEDGMPKK);
		if (animationClip != null)
		{
			if (IBGDGGIAMCG.IndexOf(animationClip) < 0)
			{
				IBGDGGIAMCG.Add(animationClip);
			}
			HMLLGKNLNND(KAMKPIPINNP.LLGLAACHNGI, animationClip);
			CLLJHNBMIFP = BNBIEELLEML.APDODDOFJCF(MCIGEDGMPKK);
		}
		else
		{
			LoggerHelper.Error($"NPC人形动作资源不存在 {LLJMDMEOLKJ.name}，gunId：{GHOANJEJADK}，clipName：{MCIGEDGMPKK}");
		}
	}

	private void HMLLGKNLNND(string BJJOMCGHLOM, AnimationClip LPGLJLFKGKP)
	{
		if (!(null == LPGLJLFKGKP) && NNEFAAMIPBB != null)
		{
			NNEFAAMIPBB.BKKMOGLLMNO(BJJOMCGHLOM, LPGLJLFKGKP);
		}
	}

	public bool BBEIOIPNECF()
	{
		if (CAJLNGOHDOC.TryGetValue(PLEBJPNGJDC.Chating, out var value) && value is LILBCGMAAHC lILBCGMAAHC)
		{
			return lILBCGMAAHC.OAALJJIPACC;
		}
		return false;
	}

	private void PKBKGFGNFBL(uint FGGOFDJBDKM = 0u, bool IBGDHGAEIGC = false, uint GLMELCHINHI = 0u, bool BDLNFNCOEOI = true)
	{
		IDCDOBMGOKG = FGGOFDJBDKM;
		if (OGEMBCJNGLE)
		{
			return;
		}
		BHADJBBLBDL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GHOANJEJADK);
		if (BHADJBBLBDL == null)
		{
			BHADJBBLBDL = new EOICOPLMKAL();
			BHADJBBLBDL.BLOJHAHFPEI(GHOANJEJADK);
		}
		BIEKJCNGBCH bIEKJCNGBCH = Singleton<FHBNACNALEO>.Instance.CENGANPBDPE(GHOANJEJADK);
		if (bIEKJCNGBCH != null)
		{
			BDLNFNCOEOI &= bIEKJCNGBCH.PMKMECAGKCE;
		}
		var (num, num2) = Singleton<FHBNACNALEO>.Instance.PHJMIMBMIEN(GHOANJEJADK, BDLNFNCOEOI);
		if (GLMELCHINHI != 0 && num != GLMELCHINHI)
		{
			num = GLMELCHINHI;
			num2 = 0u;
		}
		if (NHPAGFJHKNO)
		{
			num2 = Singleton<KDNAIFILDIH>.Instance.PLJBOAFEJDA(num, 1u);
		}
		else if (num2 == 0)
		{
			OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(GLMELCHINHI);
			if (dataById != null && Singleton<KDNAIFILDIH>.Instance.EOACMDIDFFB(dataById))
			{
				num2 = new Dictionary<uint, uint>(dataById.CLNBDIDKEEM(0u)).HFIOGCOCBPK(dataById.IHCHOJFOAAJ);
			}
		}
		if (GLMELCHINHI != 0)
		{
			LCGJGHODNLB = GLMELCHINHI;
		}
		else
		{
			LCGJGHODNLB = (IBGDHGAEIGC ? BHADJBBLBDL.KHPNDKKKENF.LOOJIMMPAKK : num);
		}
		if (LCGJGHODNLB == num)
		{
			EKOGLCCPAPK = num2;
		}
		else
		{
			EKOGLCCPAPK = 0u;
		}
	}

	public void FDOIGENHKAH(bool OGDLOCNGFKM)
	{
		if (MKKCLGLFEAO.IndexOf(EJEONCJOJLL) > -1)
		{
			OCLFFAMLFHI(OGDLOCNGFKM);
		}
		else if (OGEMBCJNGLE)
		{
			OCLFFAMLFHI(OGDLOCNGFKM);
		}
		else
		{
			BNEDBPPLCBJ = new PNHHNAFLGMA();
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.CHICLJNEOAB(BNEDBPPLCBJ);
			BNEDBPPLCBJ.PKBKGFGNFBL(GHOANJEJADK, this);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnLobbyModelGameObjectCreate, this, null);
	}

	private void CNMJEHLJOFD(string MCIGEDGMPKK, uint AGPOBHPNDFI)
	{
		JFHBLBGOLGA(EBCMAMLOPAA.LFHBAFDKJMI);
		KBCMIACAJNE = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.ABJLEMKNPKB.NOGCAMAGOOJ(AGPOBHPNDFI);
		if (!(KBCMIACAJNE != null))
		{
			return;
		}
		if (KBCMIACAJNE.m_Waypoints.Length != 0)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.ABJLEMKNPKB.JKBCFMHJEBC(this, out var JJCCBOMLIHD);
			if (MGOEBPMPGHA(JJCCBOMLIHD, out var NMKNAJPAIIM, out var PCBCGFPMMGI))
			{
				FIPCOAKGPOD = PCBCGFPMMGI;
				if (EBCMAMLOPAA.NEOJDFCDHBN == 0)
				{
					KBCMIACAJNE.m_Waypoints[0].position = KBCMIACAJNE.transform.InverseTransformPoint(PPJGFEAOAKE.position);
					if (JJCCBOMLIHD.NEFLNFPCDFO == 10292005)
					{
						Vector3 vector = new Vector3(0.6546699f, 0.00077f, -0.3982001f);
						Vector3 vector2 = Quaternion.Euler(PCBCGFPMMGI) * vector;
						NMKNAJPAIIM += vector2;
						FIPCOAKGPOD += new Vector3(0f, -90f, 0f);
					}
					KBCMIACAJNE.m_Waypoints[KBCMIACAJNE.m_Waypoints.Length - 1].position = KBCMIACAJNE.transform.InverseTransformPoint(NMKNAJPAIIM);
				}
				else
				{
					KBCMIACAJNE.m_Waypoints[KBCMIACAJNE.m_Waypoints.Length - 1].position = KBCMIACAJNE.transform.InverseTransformPoint(PPJGFEAOAKE.position);
					KBCMIACAJNE.m_Waypoints[0].position = KBCMIACAJNE.transform.InverseTransformPoint(NMKNAJPAIIM);
				}
				KBCMIACAJNE.m_Appearance.width += 0.1f;
				KBCMIACAJNE.m_Appearance.width -= 0.1f;
			}
		}
		if (FPAJCCPMJNF == null)
		{
			FPAJCCPMJNF = LLJMDMEOLKJ.GGIKAPJFCNL<CinemachineDollyCart>();
			FPAJCCPMJNF.m_PositionUnits = CinemachinePathBase.PositionUnits.Distance;
		}
		FPAJCCPMJNF.enabled = true;
		FPAJCCPMJNF.m_Speed = ((EBCMAMLOPAA.NEOJDFCDHBN != 0) ? (-1f) : 1f);
		FPAJCCPMJNF.m_Path = KBCMIACAJNE;
		FPAJCCPMJNF.m_Position = ((EBCMAMLOPAA.NEOJDFCDHBN != 0) ? KBCMIACAJNE.PathLength : 0f);
	}

	private void HCEDNEPDCEE()
	{
		if (null != LLJMDMEOLKJ && null != MJKGBIBNEHC)
		{
			OCPKOJOMJJE.IBHLNCGFODE(LLJMDMEOLKJ, MJKGBIBNEHC.gameObject.layer, DEGIKJNDPNE: true);
		}
	}

	public override void BGEOHDGJPOC()
	{
		JCFOCGPCCEN = true;
		PFKCAJDHJNF = null;
		BJPBFFOJCIN();
		EHKALJHHFHO();
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnLobbyModelGameObjectDestroy, this, null);
		if (BNEDBPPLCBJ != null)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.LLAFGECPEEC(BNEDBPPLCBJ);
		}
	}

	private void DHOLMGMKLFO(PlayableDirector GJLMNAGABCP, HNPPBHHFKFE JJCCBOMLIHD)
	{
		KeyframeEventEmitter.LDBPIOJEBJH(GJLMNAGABCP);
		if (JJCCBOMLIHD.NEFLNFPCDFO >= 10292001 && JJCCBOMLIHD.NEFLNFPCDFO <= 10292008)
		{
			KeyframeEventEmitter.OFIEPGNICCF(GJLMNAGABCP, GJLMNAGABCP.playableAsset.duration - 0.5);
		}
		else
		{
			KeyframeEventEmitter.OFIEPGNICCF(GJLMNAGABCP, GJLMNAGABCP.playableAsset.duration - (double)Time.deltaTime);
		}
		KeyframeEventEmitter keyframeEventEmitter = GJLMNAGABCP.gameObject.GGIKAPJFCNL<KeyframeEventEmitter>();
		keyframeEventEmitter.JFMLFAJCIFG -= FGAHFNGGFKK;
		keyframeEventEmitter.JFMLFAJCIFG += FGAHFNGGFKK;
	}

	public bool HKGODKKOHGL()
	{
		if (CJGMPBIJDOL != BMBAMAFMGMP.Path)
		{
			return CJGMPBIJDOL == BMBAMAFMGMP.IdleAnim;
		}
		return true;
	}

	public string BLBILKKLAHE()
	{
		string text = "";
		if (OGEMBCJNGLE)
		{
			return LKPKEOCIFAI.EDNMADKKMCG.GetDataById(GHOANJEJADK).KDOFGHLOOCC;
		}
		return NHPGGJGCDPL ? EFOGPDJANHI.OIHEGFCFBPG : EDFDBDADAGA.OIHEGFCFBPG;
	}

	public void KCOJHLMCJCE()
	{
		if (CAJLNGOHDOC.TryGetValue(PLEBJPNGJDC.GachaStory, out var value))
		{
			(value as JGIEPDDNIBK)?.MGMCLPCMJNM(this);
		}
	}

	private GameObject NPNDNNENELC(string HDMDHPJBBHP)
	{
		OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(LCGJGHODNLB);
		if (BLGKDGFPHIF.TryGetValue(dataById.KLDKNABOGDF + "|" + HDMDHPJBBHP, out var value))
		{
			return value;
		}
		return null;
	}

	public override void FJCKNDEFDKB(bool KGLHBNLBMMA)
	{
		if (LLJMDMEOLKJ == null)
		{
			return;
		}
		LLJMDMEOLKJ.SetActive(KGLHBNLBMMA);
		if (EBBJDFKBOCK != null)
		{
			EBBJDFKBOCK.KJKHOEOBEPE(KGLHBNLBMMA);
		}
		if (!OGEMBCJNGLE)
		{
			if (KGLHBNLBMMA)
			{
				HCEDNEPDCEE();
				CMANGNJBCEG();
			}
			HDPIPHPJHBL(KGLHBNLBMMA);
			IPLLBEDPILD(KGLHBNLBMMA);
		}
	}

	private bool LLJPDLLINEG(NOIEPNFADMM MJJDLJOKAIP)
	{
		if (MJJDLJOKAIP == null)
		{
			return false;
		}
		if (MJJDLJOKAIP.PFGFLECNPJF != GHOANJEJADK)
		{
			return false;
		}
		if (NKOHIGAFPGB.ELICMKOKKFL.IndexOf(MJJDLJOKAIP.ELICMKOKKFL) < 0)
		{
			return false;
		}
		if (!Singleton<CPEBOKAGMIK>.Instance.IGEOKNILOCF(MJJDLJOKAIP.OPCDNGHFMDE))
		{
			return false;
		}
		if (MJJDLJOKAIP.OPCDNGHFMDE != LCGJGHODNLB)
		{
			return false;
		}
		return Singleton<ELCLECKEIGP>.Instance.OHFGAHAMAPN(MJJDLJOKAIP.NONLFBHJEGI);
	}

	public void DNOKEFJFPGD(BMBAMAFMGMP IHPGBEIMPGG, uint GLMHFKJLMDP, Transform NMMILDIJDLE, uint GHBFIPLHELO = 0u, Vector3 OPADFCOKLIM = default(Vector3), Quaternion LLKOLAIIBDB = default(Quaternion), uint FGGOFDJBDKM = 0u, Action<GPDCPOHFKPD> EBJJJMIADAP = null, bool IBGDHGAEIGC = false, bool OGDLOCNGFKM = false, uint GLMELCHINHI = 0u, bool BDLNFNCOEOI = true)
	{
		EJEONCJOJLL = IHPGBEIMPGG;
		GHOANJEJADK = GLMHFKJLMDP;
		DEGNLNFOHCB = EBJJJMIADAP;
		ICLFCLHIFJD = BOKKMCDEGPI.None;
		AILIPPHAHAO = GHBFIPLHELO;
		CDGBJPIFIIN(NMMILDIJDLE);
		CCOAFBMNCCL();
		if (GHBFIPLHELO != 0)
		{
			NKFIAPEPOBP(GHBFIPLHELO);
			FGGOFDJBDKM = Singleton<FHBNACNALEO>.Instance.LAIDNMAOHJJ(GHBFIPLHELO);
			PKBKGFGNFBL(FGGOFDJBDKM, IBGDHGAEIGC, GLMELCHINHI, BDLNFNCOEOI);
			AFIHKLLIDHN();
		}
		else
		{
			BMPKMJAHGJB = OPADFCOKLIM;
			MBBACMGANGM = LLKOLAIIBDB;
			if (FGGOFDJBDKM != 0)
			{
				PKBKGFGNFBL(FGGOFDJBDKM, IBGDHGAEIGC, GLMELCHINHI, BDLNFNCOEOI);
			}
		}
		CEOAIAGKGJL();
		FDOIGENHKAH(OGDLOCNGFKM);
	}

	public void PAMKELKLEMJ(DPDLFJPGOEA PNABJLJHOHJ, HNPPBHHFKFE EBCMAMLOPAA)
	{
		if (LLJMDMEOLKJ == null || PNABJLJHOHJ == null || EBCMAMLOPAA == null)
		{
			return;
		}
		if (this.EBCMAMLOPAA == null || !this.EBCMAMLOPAA.HENCCIKALHF.SequenceEqual(EBCMAMLOPAA.HENCCIKALHF))
		{
			CDAOCDLAOIG(this.EBCMAMLOPAA, BOFBOCOIBDN: false);
			CDAOCDLAOIG(EBCMAMLOPAA, BOFBOCOIBDN: true);
		}
		this.PNABJLJHOHJ = PNABJLJHOHJ;
		this.EBCMAMLOPAA = EBCMAMLOPAA;
		if (EJEONCJOJLL != BMBAMAFMGMP.AVG)
		{
			if (FPAJCCPMJNF != null)
			{
				FPAJCCPMJNF.enabled = false;
			}
			CHCIBBKDBAG = 0;
			if (EBCMAMLOPAA.NHGHFOOABHC == 1)
			{
				EJEONCJOJLL = BMBAMAFMGMP.IdleAnim;
				JFHBLBGOLGA(EBCMAMLOPAA.MGLIKBBEEAD);
			}
			else if (EBCMAMLOPAA.NHGHFOOABHC == 2)
			{
				EJEONCJOJLL = BMBAMAFMGMP.Path;
				CNMJEHLJOFD(EBCMAMLOPAA.LFHBAFDKJMI, EBCMAMLOPAA.OGJOAHHGGLL);
			}
		}
	}

	public Vector3 BLHBGEOOKFB()
	{
		if (LLJMDMEOLKJ != null)
		{
			Transform transform = LLJMDMEOLKJ.transform.Find("root/Root_M/Spine1_M/Spine2_M/Chest_M");
			if (transform != null)
			{
				return transform.position;
			}
		}
		return Vector3.up * 100000f;
	}

	private void JFHBLBGOLGA(string HDMDHPJBBHP)
	{
		if (!string.IsNullOrEmpty(HDMDHPJBBHP))
		{
			GameObject gameObject = NPNDNNENELC(HDMDHPJBBHP);
			if (gameObject != null)
			{
				ELIEHBAFIDF(gameObject);
			}
			else
			{
				LoggerHelper.Error($"人形Timeline资源不存在 {LLJMDMEOLKJ.name}，gunId：{GHOANJEJADK}，clipName：{HDMDHPJBBHP}");
			}
		}
	}

	public Transform MFACLPCMNHE()
	{
		if (LLJMDMEOLKJ != null && MJAEGBINCMP == null)
		{
			MJAEGBINCMP = LLJMDMEOLKJ.transform.Find("root/Root_M");
		}
		return MJAEGBINCMP;
	}

	private void CDAOCDLAOIG(HNPPBHHFKFE EBCMAMLOPAA, bool BOFBOCOIBDN)
	{
		if (EBCMAMLOPAA == null)
		{
			return;
		}
		for (int i = 0; i < EBCMAMLOPAA.HENCCIKALHF.Count; i++)
		{
			if (EBCMAMLOPAA.HENCCIKALHF[i] != 0)
			{
				KOALNCOOKKG kOALNCOOKKG = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(EBCMAMLOPAA.HENCCIKALHF[i]);
				if (kOALNCOOKKG != null)
				{
					string aLHEGFAJBDG = ((i < EBCMAMLOPAA.ILAADHLJMCF.Count) ? EBCMAMLOPAA.ILAADHLJMCF[i] : null);
					kOALNCOOKKG.EPPJKIFBJGM(EBCMAMLOPAA.NEFLNFPCDFO, aLHEGFAJBDG, !BOFBOCOIBDN);
				}
			}
		}
	}

	private void LDNMANHGNOD()
	{
		foreach (KeyValuePair<PLEBJPNGJDC, ADGOOKJEIPP> item in CAJLNGOHDOC)
		{
			item.Value.Update();
		}
	}

	[CompilerGenerated]
	private void OJKDGAMBJLD(object BPNAMLNEDMJ)
	{
		if (EJEONCJOJLL == BMBAMAFMGMP.SkinParts)
		{
			OIKPHGEEEAP(LKGJBDNOFHK);
			OCPHOMEAMML?.OFCHJEBIIKP();
			FANBGGFJCEK?.OFCHJEBIIKP();
		}
	}

	private void COJFCEDAOPN()
	{
		if (LLJMDMEOLKJ != null && MJKGBIBNEHC != null)
		{
			LLJMDMEOLKJ.transform.parent = MJKGBIBNEHC;
		}
	}

	[CompilerGenerated]
	private void JGKPPJAAMGE(int EGMNGJHACHK)
	{
		BNBIEELLEML.PEGMCKKFPEO(LLJMDMEOLKJ, BFHNLCDMBIK);
		BNBIEELLEML.JHCNOAHBGPO(LLJMDMEOLKJ, BNLEHDAPPBM);
		CMANGNJBCEG();
	}

	public string JCJBLFPGGHA()
	{
		if (NNEFAAMIPBB == null)
		{
			return null;
		}
		AnimationClip animationClip = NNEFAAMIPBB.NPEGLAKCHKM(KAMKPIPINNP.LLGLAACHNGI);
		if (animationClip != null)
		{
			return animationClip.name;
		}
		return null;
	}

	private void BCPGJNPEHBF()
	{
		if (!(BFKLAAAEFGI == null) && !(BFKLAAAEFGI.runtimeAnimatorController == null))
		{
			(BFKLAAAEFGI.runtimeAnimatorController as AnimatorOverrideController).set_Item(KAMKPIPINNP.LLGLAACHNGI, (AnimationClip)null);
			BFKLAAAEFGI.Rebind();
		}
	}

	private bool OCAFCNBINBH()
	{
		GameObject gameObject = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.HLFGMILLKNJ();
		if (LLJMDMEOLKJ == null || gameObject == null || MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isHallScene)
		{
			return false;
		}
		if (EJEONCJOJLL != BMBAMAFMGMP.Lobby && EJEONCJOJLL != BMBAMAFMGMP.IdleAnim && EJEONCJOJLL != BMBAMAFMGMP.Path)
		{
			return false;
		}
		if (ABJJKIICMJL)
		{
			return false;
		}
		float num = LKPKEOCIFAI.IHMIGPPBMCB.CCMKCJCJHNF;
		double num2 = LKPKEOCIFAI.IHMIGPPBMCB.ABMDNHBKGGO;
		if (EJEONCJOJLL == BMBAMAFMGMP.Lobby)
		{
			if (PBNDLCFPLGE != null)
			{
				if (PBNDLCFPLGE.EHBGLFGJMHF == 0)
				{
					return false;
				}
				if (PBNDLCFPLGE.PNMEDAHDPAI != 0)
				{
					num = PBNDLCFPLGE.PNMEDAHDPAI;
				}
			}
		}
		else if (EJEONCJOJLL == BMBAMAFMGMP.IdleAnim && EBCMAMLOPAA != null)
		{
			if (EBCMAMLOPAA.EHBGLFGJMHF == 0)
			{
				return false;
			}
			if (EBCMAMLOPAA.PNMEDAHDPAI != 0)
			{
				num = EBCMAMLOPAA.PNMEDAHDPAI;
			}
		}
		Vector3 position = gameObject.transform.position;
		Vector3 position2 = PPJGFEAOAKE.position;
		if (Vector3.Distance(position2, gameObject.transform.position) > num)
		{
			return false;
		}
		Vector3 normalized = (position - position2).normalized;
		Vector3 normalized2 = new Vector3(normalized.x, 0f, normalized.z).normalized;
		if ((double)Vector3.Angle(new Vector3(LLJMDMEOLKJ.transform.forward.x, 0f, LLJMDMEOLKJ.transform.forward.z).normalized, normalized2) > num2 / 2.0)
		{
			return false;
		}
		return true;
	}

	public void GHBICKLHGGP()
	{
		if (DJCLJPCHIPH != null)
		{
			DJCLJPCHIPH.Stop();
			LEPPHAJHFMN(DJCLJPCHIPH, JMIBAFKJDJF: false);
		}
		CDAOCDLAOIG(EBCMAMLOPAA, BOFBOCOIBDN: false);
	}

	public void CJFIKHPDBNM()
	{
		CDAOCDLAOIG(EBCMAMLOPAA, BOFBOCOIBDN: false);
		PNABJLJHOHJ = null;
		EBCMAMLOPAA = null;
		BHGCLHHICAG();
		JKNLCCHOOPB(BMBAMAFMGMP.Lobby);
		BFHNLCDMBIK = BNBIEELLEML.PEGMCKKFPEO(LLJMDMEOLKJ, DKBJPIPBDLG.Fight);
		BNLEHDAPPBM = BNBIEELLEML.JHCNOAHBGPO(LLJMDMEOLKJ, LABOCOANOLJ: true);
		CMANGNJBCEG();
	}

	private void OBMDPCFELKB()
	{
		if (BFKLAAAEFGI == null || BFKLAAAEFGI.applyRootMotion)
		{
			return;
		}
		BFKLAAAEFGI.applyRootMotion = true;
		Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(2, (object ACCGGGPIHAM) =>
		{
			if (MGOEBPMPGHA(EBCMAMLOPAA, out var NMKNAJPAIIM, out var PCBCGFPMMGI))
			{
				if (EBCMAMLOPAA.NEFLNFPCDFO == 10292005)
				{
					Vector3 vector = new Vector3(0.6546699f, 0.00077f, -0.3982001f);
					Vector3 vector2 = Quaternion.Euler(PCBCGFPMMGI) * vector;
					NMKNAJPAIIM += vector2;
					BMPKMJAHGJB = NMKNAJPAIIM;
					OCKGNPNIJON = PCBCGFPMMGI + new Vector3(0f, -90f, 0f);
				}
				else
				{
					BMPKMJAHGJB = NMKNAJPAIIM;
					OCKGNPNIJON = PCBCGFPMMGI;
				}
			}
		});
	}

	private void NNFNFAJAFDP()
	{
		if (BFKLAAAEFGI == null)
		{
			MLKGNDMPJPF();
		}
		else
		{
			if (NKOHIGAFPGB.NEFOGMJNOGK != 3)
			{
				return;
			}
			float length = BFKLAAAEFGI.GetCurrentAnimatorStateInfo(0).length;
			OCPHOMEAMML?.OFCHJEBIIKP();
			FANBGGFJCEK?.OFCHJEBIIKP();
			OCPHOMEAMML = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(length, (object BPNAMLNEDMJ) =>
			{
				if (EJEONCJOJLL == BMBAMAFMGMP.Lobby && NKOHIGAFPGB.NEFOGMJNOGK == 3)
				{
					if (UnityEngine.Random.Range(0, 100) < LKPKEOCIFAI.IHMIGPPBMCB.AENCELHMONH)
					{
						OIKPHGEEEAP(PGEPHIAANLM);
						ABJJKIICMJL = true;
						OCPHOMEAMML?.OFCHJEBIIKP();
						FANBGGFJCEK?.OFCHJEBIIKP();
						FANBGGFJCEK = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object GACKLBCIBDH) =>
						{
							LJNCMKCPGHA();
						});
					}
					else
					{
						NNFNFAJAFDP();
					}
				}
			});
		}
	}

	private void MOEHJNFJFCJ()
	{
		if (LLJMDMEOLKJ == null)
		{
			return;
		}
		HKMPOODINGH = LLJMDMEOLKJ.GetComponent<ReplaceableModel>();
		if (HKMPOODINGH != null)
		{
			OCPKOJOMJJE.AABFLHBICFC(HKMPOODINGH.gameObject, 0, DPAAPGDMIKK.NPLKIBKPGIP(LCGJGHODNLB, EKOGLCCPAPK));
		}
		MNDOONEGLHL = LLJMDMEOLKJ.GetComponent<ModelLgpBehaviour>();
		FMNOBCJOIOC = MNDOONEGLHL;
		EJCKGNGCMLF = LLJMDMEOLKJ.GetComponent<ModelBonesGroup>();
		BFKLAAAEFGI = LLJMDMEOLKJ.GetComponent<Animator>();
		AKMIMAMAKBF = LLJMDMEOLKJ.GetComponent<MorphController>();
		if (AKMIMAMAKBF != null)
		{
			AKMIMAMAKBF.enabled = false;
		}
		OINGEAGOEFI = Singleton<JIHMNDGPNMF>.Instance.KGDHMNPLLLC();
		if (BFKLAAAEFGI != null && OINGEAGOEFI != null)
		{
			NNEFAAMIPBB = new KAMKPIPINNP(BFKLAAAEFGI);
			NNEFAAMIPBB.FPKOPEDKJBM(OINGEAGOEFI);
		}
		GFAnimationEvent gFAnimationEvent = LLJMDMEOLKJ.GGIKAPJFCNL<GFAnimationEvent>();
		BGIDGMOGDCC = new EBIOPCOGKMC(LCGJGHODNLB, 0u);
		if (BGIDGMOGDCC != null && gFAnimationEvent != null)
		{
			gFAnimationEvent.SetClothAudioId(BGIDGMOGDCC.FENBAALOJCE);
			gFAnimationEvent.SetFootAudioId(BGIDGMOGDCC.NBEKPNOJLFO);
		}
		LLJMDMEOLKJ.GGIKAPJFCNL<DitherSetting>();
		Collider[] componentsInChildren = LLJMDMEOLKJ.GetComponentsInChildren<Collider>();
		if (componentsInChildren != null)
		{
			Collider[] array = componentsInChildren;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].enabled = false;
			}
		}
		FGHGAABMICG = LLJMDMEOLKJ.GGIKAPJFCNL<CapsuleCollider>();
		FGHGAABMICG.center = new Vector3(0f, 0.9f, 0f);
		FGHGAABMICG.radius = 0.2f;
		FGHGAABMICG.height = 1.8f;
		FGHGAABMICG.enabled = true;
		FBNFDGIHABG = LLJMDMEOLKJ.GGIKAPJFCNL<LookAtIKFixerLobby>();
		FBNFDGIHABG.LPGHBBNLIFA(this);
		HOEFAEAPJFN = LLJMDMEOLKJ.GetComponent<LookAtIK>();
		if (HOEFAEAPJFN != null)
		{
			HOEFAEAPJFN.enabled = EJEONCJOJLL != BMBAMAFMGMP.SkinParts;
			EHPCICEEDEA = HOEFAEAPJFN.solver.JEIECADFLNO();
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isHallScene)
			{
				FBNFDGIHABG.MEPKDJMPKCO = false;
				HOEFAEAPJFN.solver.IKPositionWeight = 0f;
			}
		}
		MJJHHHAMIGO = LLJMDMEOLKJ.GetComponent<LODCustomGroup>();
		if (null != MJJHHHAMIGO)
		{
			if (AOFIBMKIOKC)
			{
				MJJHHHAMIGO.EnableIfUsedforShadow = (int lod) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Unknown opcode: 0xCF*/;
				};
			}
			else
			{
				MJJHHHAMIGO.HKHJFNDOIAL(AFNAEDFAIAI.HFDEFGENIFG);
			}
			MJJHHHAMIGO.MLMEEEDKBPA(DEGIKJNDPNE: true);
			MJJHHHAMIGO.FFIIBAOPEDO(NBBDGFKNEIC: true);
			MJJHHHAMIGO.FMIGCLBEFLP(KJICMCOELFD, AOFIBMKIOKC, EEDDFJCHJJD: false, () =>
			{
				MJJHHHAMIGO.FOILKELLMPC(KJICMCOELFD);
				if (AOFIBMKIOKC)
				{
					PDJIJCBFNHM.ILIFIPLCMDL(MJJHHHAMIGO);
					CIFHPLOINLI.LMJEEKKJPBE(BFKLAAAEFGI);
				}
				if (!AOFIBMKIOKC)
				{
					Renderer[] array2 = MJJHHHAMIGO.GLLIKLGKAGO(5);
					if (array2 == null || array2.Length == 0)
					{
						MJJHHHAMIGO.FMIGCLBEFLP(0, BOGLNCMNGGG: false, EEDDFJCHJJD: false, () =>
						{
							if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
							{
								/*Error: Invalid branch target*/;
							}
							/*Error near IL_0002: Invalid field token*/;
						});
					}
					else
					{
						MJJHHHAMIGO.FMIGCLBEFLP(5, BOGLNCMNGGG: false, EEDDFJCHJJD: false, () =>
						{
							if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
							{
								/*Error: Invalid branch target*/;
							}
							/*Error near IL_0002: Invalid field token*/;
						});
					}
				}
				else
				{
					JDCDBGDLNME();
				}
			});
			MJJHHHAMIGO.OnLodChange = (int EGMNGJHACHK) =>
			{
				BNBIEELLEML.PEGMCKKFPEO(LLJMDMEOLKJ, BFHNLCDMBIK);
				BNBIEELLEML.JHCNOAHBGPO(LLJMDMEOLKJ, BNLEHDAPPBM);
				CMANGNJBCEG();
			};
			BNBIEELLEML.GEFDPHEJLLL(MJJHHHAMIGO, DEMMAJOEILK);
		}
		else
		{
			LoggerHelper.Error($"LobbyModelGameObject SetComponentAndLoadRes lodCustomGroup is null, gunId:{GHOANJEJADK}, gameObject:{LLJMDMEOLKJ.name}");
		}
	}

	public void Update()
	{
		LDNMANHGNOD();
		INEHACJMPLN();
		FIEKGMAEDMC();
		KDNLJPMKNCB();
		if (AKMIMAMAKBF != null)
		{
			AKMIMAMAKBF.enabled = EJEONCJOJLL == BMBAMAFMGMP.Lobby;
		}
		if (GGAMHBKJOHO)
		{
			AEKOBHPPCLB(KAMKPIPINNP.LLGLAACHNGI);
		}
	}

	private bool MGOEBPMPGHA(HNPPBHHFKFE JJCCBOMLIHD, out Vector3 NMKNAJPAIIM, out Vector3 PCBCGFPMMGI)
	{
		NMKNAJPAIIM = Vector3.zero;
		PCBCGFPMMGI = Vector3.zero;
		if (JJCCBOMLIHD == null)
		{
			return false;
		}
		GameObject gameObject = NPNDNNENELC(JJCCBOMLIHD.MGLIKBBEEAD);
		if (gameObject != null)
		{
			HHNHMLAPPBC.TryGetValue(gameObject, out (Vector3, Vector3) value);
			if (BJEKKNBPEGL(JJCCBOMLIHD, out var NMKNAJPAIIM2, out var PCBCGFPMMGI2))
			{
				Vector3 vector = Quaternion.Euler(PCBCGFPMMGI2) * value.Item1;
				Vector3 vector2 = NMKNAJPAIIM2 + vector;
				Vector3 vector3 = PCBCGFPMMGI2 + value.Item2;
				NMKNAJPAIIM = vector2;
				PCBCGFPMMGI = vector3;
				return true;
			}
		}
		return false;
	}
}
