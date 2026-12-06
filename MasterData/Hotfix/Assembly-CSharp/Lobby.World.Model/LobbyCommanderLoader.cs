using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

namespace Lobby.World.Model;

public class LobbyCommanderLoader : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class OGEEFCAFDPE
	{
		public LobbyCommanderLoader _003C_003E4__this;

		public int version;

		public Action<GameObject> loadCallback;

		public OGEEFCAFDPE()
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

		internal void NMFCJIPEONH(string path, UnityEngine.Object go, object obj)
		{
			GameObject gameObject = go as GameObject;
			if (_003C_003E4__this.DHMBEBHBNMM(gameObject, version))
			{
				GameObject mDNCFJNKPOO = _003C_003E4__this.MDNCFJNKPOO;
				_003C_003E4__this.MDNCFJNKPOO = gameObject;
				gameObject.transform.parent = _003C_003E4__this.OCJJGAOBAFC;
				gameObject.transform.localPosition = Vector3.zero;
				gameObject.transform.localRotation = Quaternion.identity;
				loadCallback?.Invoke(gameObject);
				if (mDNCFJNKPOO != null)
				{
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(mDNCFJNKPOO);
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class APNELDPCFIM
	{
		public LobbyCommanderLoader _003C_003E4__this;

		public int version;

		public uint gunId;

		public Action<GameObject, bool> loadCallback;

		internal void JOAJJFAGMGK(string path, UnityEngine.Object obj, object userData)
		{
			GameObject gameObject = obj as GameObject;
			if (_003C_003E4__this.DHMBEBHBNMM(gameObject, version))
			{
				GameObject pABBKDBFGJA = _003C_003E4__this.PABBKDBFGJA;
				_003C_003E4__this.IGDIIEAKHID = gameObject.GetComponentsInChildren<Collider>();
				_003C_003E4__this.DFDFAHNEIDC(NMBFAHLNFFF: false);
				(uint, uint) tuple = Singleton<FHBNACNALEO>.Instance.PHJMIMBMIEN(gunId);
				_003C_003E4__this.LPPMMOJPLBH = tuple.Item1;
				_003C_003E4__this.BGPBNIOOEJL = tuple.Item2;
				_003C_003E4__this.GBDAHLPOECC = gameObject.GetComponent<ReplaceableModel>();
				if (_003C_003E4__this.GBDAHLPOECC != null)
				{
					OCPKOJOMJJE.AABFLHBICFC(_003C_003E4__this.GBDAHLPOECC.gameObject, 0, DPAAPGDMIKK.NPLKIBKPGIP(_003C_003E4__this.LPPMMOJPLBH, _003C_003E4__this.BGPBNIOOEJL));
					_003C_003E4__this.GBDAHLPOECC.BNIOFKDKPDG(FEHPGDMPIGL: true);
				}
				_003C_003E4__this.BLENOKKDHAG = 0u;
				_003C_003E4__this.CJLKIKKDADK = Singleton<JPNCPBHPNLA>.Instance.PLKPHEPIFHK(gunId);
				_003C_003E4__this.PABBKDBFGJA = gameObject;
				gameObject.transform.parent = _003C_003E4__this.OCJJGAOBAFC;
				gameObject.transform.localPosition = Vector3.zero;
				gameObject.transform.localRotation = Quaternion.identity;
				loadCallback?.Invoke(gameObject, arg2: true);
				_003C_003E4__this.DBOKOLCJFBD(pABBKDBFGJA);
			}
		}

		public APNELDPCFIM()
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
	private sealed class JKNIJOGNCHL
	{
		public LobbyCommanderLoader _003C_003E4__this;

		public int version;

		public uint npcId;

		public Action<GameObject> loadCallback;

		internal void EIGKABOEDPP(string path, UnityEngine.Object obj, object userData)
		{
			GameObject gameObject = obj as GameObject;
			if (_003C_003E4__this.DHMBEBHBNMM(gameObject, version))
			{
				GameObject pABBKDBFGJA = _003C_003E4__this.PABBKDBFGJA;
				_003C_003E4__this.IGDIIEAKHID = gameObject.GetComponentsInChildren<Collider>();
				_003C_003E4__this.DFDFAHNEIDC(NMBFAHLNFFF: false);
				_003C_003E4__this.CJLKIKKDADK = 0u;
				_003C_003E4__this.LPPMMOJPLBH = 0u;
				_003C_003E4__this.BGPBNIOOEJL = 0u;
				_003C_003E4__this.BLENOKKDHAG = npcId;
				_003C_003E4__this.GBDAHLPOECC = null;
				_003C_003E4__this.PABBKDBFGJA = gameObject;
				gameObject.transform.parent = _003C_003E4__this.OCJJGAOBAFC;
				gameObject.transform.localPosition = Vector3.zero;
				gameObject.transform.localRotation = Quaternion.identity;
				_003C_003E4__this.FLPGMMLBGGL();
				loadCallback?.Invoke(gameObject);
				_003C_003E4__this.DBOKOLCJFBD(pABBKDBFGJA);
			}
		}

		public JKNIJOGNCHL()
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
	private sealed class NDBOFDFFNDA
	{
		public LobbyCommanderLoader _003C_003E4__this;

		public int version;

		public uint modelId;

		public Action<GameObject> loadCallback;

		internal void KKHOKEOBFPE(string path, UnityEngine.Object obj, object userData)
		{
			GameObject gameObject = obj as GameObject;
			if (_003C_003E4__this.DHMBEBHBNMM(gameObject, version))
			{
				GameObject jAGGGLDGLPO = _003C_003E4__this.JAGGGLDGLPO;
				_003C_003E4__this.HPBALLKEBLJ = modelId;
				_003C_003E4__this.JAGGGLDGLPO = gameObject;
				_003C_003E4__this.JAGGGLDGLPO.transform.parent = _003C_003E4__this.OCJJGAOBAFC;
				_003C_003E4__this.JAGGGLDGLPO.transform.localPosition = Vector3.zero;
				_003C_003E4__this.JAGGGLDGLPO.transform.localRotation = Quaternion.identity;
				loadCallback?.Invoke(gameObject);
				if (jAGGGLDGLPO != null)
				{
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(jAGGGLDGLPO);
				}
			}
		}

		public NDBOFDFFNDA()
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

	private Transform OCJJGAOBAFC;

	private GameObject MDNCFJNKPOO;

	private GameObject PABBKDBFGJA;

	private GameObject JAGGGLDGLPO;

	private ReplaceableModel GBDAHLPOECC;

	private uint CJLKIKKDADK;

	private uint LPPMMOJPLBH;

	private uint BGPBNIOOEJL;

	private uint HPBALLKEBLJ;

	private uint BLENOKKDHAG;

	private Collider[] IGDIIEAKHID;

	private int DAIAAGGLOMB;

	private bool AGJGNLMMCBP;

	private void Awake()
	{
		OCJJGAOBAFC = transform.Find("Root");
		string lJOKKHADJFE = "Assets/ConfigPrefab/LobbyModel/Water_Interact/Lobby_Water_Interact.prefab";
		GameObject gameObject = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
		if (gameObject != null)
		{
			gameObject.transform.SetParent(OCJJGAOBAFC, worldPositionStays: false);
		}
	}

	public void OOOAGKENBGL()
	{
		DAIAAGGLOMB++;
		if (JAGGGLDGLPO != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(JAGGGLDGLPO);
			HPBALLKEBLJ = 0u;
			JAGGGLDGLPO = null;
		}
	}

	public void GEBBFPOCCLA()
	{
		AGJGNLMMCBP = true;
		DAIAAGGLOMB++;
		if (MDNCFJNKPOO != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(MDNCFJNKPOO);
			MDNCFJNKPOO = null;
		}
		if (PABBKDBFGJA != null)
		{
			DBOKOLCJFBD(PABBKDBFGJA);
			PABBKDBFGJA = null;
		}
		if (JAGGGLDGLPO != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(JAGGGLDGLPO);
			JAGGGLDGLPO = null;
		}
		IGDIIEAKHID = null;
		GBDAHLPOECC = null;
	}

	public void FLPGMMLBGGL()
	{
		if (BLENOKKDHAG == LKPKEOCIFAI.IHMIGPPBMCB.DKDGEHJJHBO)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunNpcManager.FEFKAGIMGJC(PABBKDBFGJA);
		}
	}

	public void EPCJEBIBACP(Action<GameObject> JBBIPFANPKH = null)
	{
		OGEEFCAFDPE CS_0024_003C_003E8__locals9 = new OGEEFCAFDPE();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		CS_0024_003C_003E8__locals9.loadCallback = JBBIPFANPKH;
		CS_0024_003C_003E8__locals9.version = ++DAIAAGGLOMB;
		Singleton<JIHMNDGPNMF>.Instance.LDPOLOBFHJO(NEHNHAKBBHB.FBJHJELNDKJ, (string path, UnityEngine.Object go, object obj) =>
		{
			GameObject gameObject = go as GameObject;
			if (CS_0024_003C_003E8__locals9._003C_003E4__this.DHMBEBHBNMM(gameObject, CS_0024_003C_003E8__locals9.version))
			{
				GameObject mDNCFJNKPOO = CS_0024_003C_003E8__locals9._003C_003E4__this.MDNCFJNKPOO;
				CS_0024_003C_003E8__locals9._003C_003E4__this.MDNCFJNKPOO = gameObject;
				gameObject.transform.parent = CS_0024_003C_003E8__locals9._003C_003E4__this.OCJJGAOBAFC;
				gameObject.transform.localPosition = Vector3.zero;
				gameObject.transform.localRotation = Quaternion.identity;
				CS_0024_003C_003E8__locals9.loadCallback?.Invoke(gameObject);
				if (mDNCFJNKPOO != null)
				{
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(mDNCFJNKPOO);
				}
			}
		});
	}

	public void MLABIMBCMLK(uint EFGNEKBGPIA, Action<GameObject> JBBIPFANPKH = null)
	{
		NDBOFDFFNDA CS_0024_003C_003E8__locals18 = new NDBOFDFFNDA();
		CS_0024_003C_003E8__locals18._003C_003E4__this = this;
		CS_0024_003C_003E8__locals18.modelId = EFGNEKBGPIA;
		CS_0024_003C_003E8__locals18.loadCallback = JBBIPFANPKH;
		CS_0024_003C_003E8__locals18.version = ++DAIAAGGLOMB;
		if (JAGGGLDGLPO != null && HPBALLKEBLJ == CS_0024_003C_003E8__locals18.modelId)
		{
			CS_0024_003C_003E8__locals18.loadCallback?.Invoke(JAGGGLDGLPO);
			return;
		}
		KEGGKOGGEIM dataById = LKPKEOCIFAI.HNGMNNBDMOL.GetDataById(CS_0024_003C_003E8__locals18.modelId);
		if (dataById == null)
		{
			return;
		}
		Singleton<JIHMNDGPNMF>.Instance.BCHPMAMIDMN(dataById.FPGEFLMBLHH, (string path, UnityEngine.Object obj, object userData) =>
		{
			GameObject gameObject = obj as GameObject;
			if (CS_0024_003C_003E8__locals18._003C_003E4__this.DHMBEBHBNMM(gameObject, CS_0024_003C_003E8__locals18.version))
			{
				GameObject jAGGGLDGLPO = CS_0024_003C_003E8__locals18._003C_003E4__this.JAGGGLDGLPO;
				CS_0024_003C_003E8__locals18._003C_003E4__this.HPBALLKEBLJ = CS_0024_003C_003E8__locals18.modelId;
				CS_0024_003C_003E8__locals18._003C_003E4__this.JAGGGLDGLPO = gameObject;
				CS_0024_003C_003E8__locals18._003C_003E4__this.JAGGGLDGLPO.transform.parent = CS_0024_003C_003E8__locals18._003C_003E4__this.OCJJGAOBAFC;
				CS_0024_003C_003E8__locals18._003C_003E4__this.JAGGGLDGLPO.transform.localPosition = Vector3.zero;
				CS_0024_003C_003E8__locals18._003C_003E4__this.JAGGGLDGLPO.transform.localRotation = Quaternion.identity;
				CS_0024_003C_003E8__locals18.loadCallback?.Invoke(gameObject);
				if (jAGGGLDGLPO != null)
				{
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(jAGGGLDGLPO);
				}
			}
		});
	}

	public void ECEFINGMFHL(uint GLMHFKJLMDP, Action<GameObject, bool> JBBIPFANPKH = null)
	{
		APNELDPCFIM CS_0024_003C_003E8__locals29 = new APNELDPCFIM();
		CS_0024_003C_003E8__locals29._003C_003E4__this = this;
		CS_0024_003C_003E8__locals29.gunId = GLMHFKJLMDP;
		CS_0024_003C_003E8__locals29.loadCallback = JBBIPFANPKH;
		OOOAGKENBGL();
		CS_0024_003C_003E8__locals29.version = DAIAAGGLOMB;
		if (PABBKDBFGJA != null)
		{
			(uint, uint) tuple = Singleton<FHBNACNALEO>.Instance.PHJMIMBMIEN(CS_0024_003C_003E8__locals29.gunId);
			if (LPPMMOJPLBH == tuple.Item1)
			{
				bool arg = false;
				if (BGPBNIOOEJL != tuple.Item2)
				{
					BGPBNIOOEJL = tuple.Item2;
					OCPKOJOMJJE.AABFLHBICFC(PABBKDBFGJA, 0, DPAAPGDMIKK.NPLKIBKPGIP(LPPMMOJPLBH, BGPBNIOOEJL));
					GBDAHLPOECC?.BNIOFKDKPDG(FEHPGDMPIGL: true);
					arg = true;
				}
				CJLKIKKDADK = Singleton<JPNCPBHPNLA>.Instance.PLKPHEPIFHK(CS_0024_003C_003E8__locals29.gunId);
				CS_0024_003C_003E8__locals29.loadCallback?.Invoke(PABBKDBFGJA, arg);
				return;
			}
		}
		(uint, uint) tuple2 = Singleton<FHBNACNALEO>.Instance.PHJMIMBMIEN(CS_0024_003C_003E8__locals29.gunId);
		HBNAENDIDKG hBNAENDIDKG = HOMJKCMHFCE.NMLFEMACNPN(LKPKEOCIFAI.CJPJOENAHLN.GetDataById(tuple2.Item1).DHHOFLAJEIH);
		Singleton<JIHMNDGPNMF>.Instance.EOHFFFHFAKI(hBNAENDIDKG.OIHEGFCFBPG, (string path, UnityEngine.Object obj, object userData) =>
		{
			GameObject gameObject = obj as GameObject;
			if (CS_0024_003C_003E8__locals29._003C_003E4__this.DHMBEBHBNMM(gameObject, CS_0024_003C_003E8__locals29.version))
			{
				GameObject pABBKDBFGJA = CS_0024_003C_003E8__locals29._003C_003E4__this.PABBKDBFGJA;
				CS_0024_003C_003E8__locals29._003C_003E4__this.IGDIIEAKHID = gameObject.GetComponentsInChildren<Collider>();
				CS_0024_003C_003E8__locals29._003C_003E4__this.DFDFAHNEIDC(NMBFAHLNFFF: false);
				(uint, uint) tuple3 = Singleton<FHBNACNALEO>.Instance.PHJMIMBMIEN(CS_0024_003C_003E8__locals29.gunId);
				CS_0024_003C_003E8__locals29._003C_003E4__this.LPPMMOJPLBH = tuple3.Item1;
				CS_0024_003C_003E8__locals29._003C_003E4__this.BGPBNIOOEJL = tuple3.Item2;
				CS_0024_003C_003E8__locals29._003C_003E4__this.GBDAHLPOECC = gameObject.GetComponent<ReplaceableModel>();
				if (CS_0024_003C_003E8__locals29._003C_003E4__this.GBDAHLPOECC != null)
				{
					OCPKOJOMJJE.AABFLHBICFC(CS_0024_003C_003E8__locals29._003C_003E4__this.GBDAHLPOECC.gameObject, 0, DPAAPGDMIKK.NPLKIBKPGIP(CS_0024_003C_003E8__locals29._003C_003E4__this.LPPMMOJPLBH, CS_0024_003C_003E8__locals29._003C_003E4__this.BGPBNIOOEJL));
					CS_0024_003C_003E8__locals29._003C_003E4__this.GBDAHLPOECC.BNIOFKDKPDG(FEHPGDMPIGL: true);
				}
				CS_0024_003C_003E8__locals29._003C_003E4__this.BLENOKKDHAG = 0u;
				CS_0024_003C_003E8__locals29._003C_003E4__this.CJLKIKKDADK = Singleton<JPNCPBHPNLA>.Instance.PLKPHEPIFHK(CS_0024_003C_003E8__locals29.gunId);
				CS_0024_003C_003E8__locals29._003C_003E4__this.PABBKDBFGJA = gameObject;
				gameObject.transform.parent = CS_0024_003C_003E8__locals29._003C_003E4__this.OCJJGAOBAFC;
				gameObject.transform.localPosition = Vector3.zero;
				gameObject.transform.localRotation = Quaternion.identity;
				CS_0024_003C_003E8__locals29.loadCallback?.Invoke(gameObject, arg2: true);
				CS_0024_003C_003E8__locals29._003C_003E4__this.DBOKOLCJFBD(pABBKDBFGJA);
			}
		});
	}

	public uint OOIICDELNGD()
	{
		return CJLKIKKDADK;
	}

	public uint LAEENKPCGJE()
	{
		return BLENOKKDHAG;
	}

	private void DBOKOLCJFBD(GameObject FPGEFLMBLHH)
	{
		if (!(FPGEFLMBLHH == null))
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunNpcManager.LGEHBJGCLAJ(FPGEFLMBLHH);
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(FPGEFLMBLHH);
		}
	}

	public LobbyCommanderLoader()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void GCIKANAFBMI(uint CLJKOPMDEHI, Action<GameObject> JBBIPFANPKH = null)
	{
		JKNIJOGNCHL CS_0024_003C_003E8__locals24 = new JKNIJOGNCHL();
		CS_0024_003C_003E8__locals24._003C_003E4__this = this;
		CS_0024_003C_003E8__locals24.npcId = CLJKOPMDEHI;
		CS_0024_003C_003E8__locals24.loadCallback = JBBIPFANPKH;
		OOOAGKENBGL();
		CS_0024_003C_003E8__locals24.version = DAIAAGGLOMB;
		if (PABBKDBFGJA != null && BLENOKKDHAG == CS_0024_003C_003E8__locals24.npcId)
		{
			CS_0024_003C_003E8__locals24.loadCallback?.Invoke(PABBKDBFGJA);
			return;
		}
		FKMNILKEKEL dataById = LKPKEOCIFAI.EDNMADKKMCG.GetDataById(CS_0024_003C_003E8__locals24.npcId);
		if (dataById == null)
		{
			LoggerHelper.Error($"[LobbyCommanderLoader] LoadByNpcId npcData is null, npcId: {CS_0024_003C_003E8__locals24.npcId}");
			return;
		}
		Singleton<JIHMNDGPNMF>.Instance.ONENFGKCKEF(dataById.KDOFGHLOOCC, (string path, UnityEngine.Object obj, object userData) =>
		{
			GameObject gameObject = obj as GameObject;
			if (CS_0024_003C_003E8__locals24._003C_003E4__this.DHMBEBHBNMM(gameObject, CS_0024_003C_003E8__locals24.version))
			{
				GameObject pABBKDBFGJA = CS_0024_003C_003E8__locals24._003C_003E4__this.PABBKDBFGJA;
				CS_0024_003C_003E8__locals24._003C_003E4__this.IGDIIEAKHID = gameObject.GetComponentsInChildren<Collider>();
				CS_0024_003C_003E8__locals24._003C_003E4__this.DFDFAHNEIDC(NMBFAHLNFFF: false);
				CS_0024_003C_003E8__locals24._003C_003E4__this.CJLKIKKDADK = 0u;
				CS_0024_003C_003E8__locals24._003C_003E4__this.LPPMMOJPLBH = 0u;
				CS_0024_003C_003E8__locals24._003C_003E4__this.BGPBNIOOEJL = 0u;
				CS_0024_003C_003E8__locals24._003C_003E4__this.BLENOKKDHAG = CS_0024_003C_003E8__locals24.npcId;
				CS_0024_003C_003E8__locals24._003C_003E4__this.GBDAHLPOECC = null;
				CS_0024_003C_003E8__locals24._003C_003E4__this.PABBKDBFGJA = gameObject;
				gameObject.transform.parent = CS_0024_003C_003E8__locals24._003C_003E4__this.OCJJGAOBAFC;
				gameObject.transform.localPosition = Vector3.zero;
				gameObject.transform.localRotation = Quaternion.identity;
				CS_0024_003C_003E8__locals24._003C_003E4__this.FLPGMMLBGGL();
				CS_0024_003C_003E8__locals24.loadCallback?.Invoke(gameObject);
				CS_0024_003C_003E8__locals24._003C_003E4__this.DBOKOLCJFBD(pABBKDBFGJA);
			}
		});
	}

	private void OnDestroy()
	{
		GEBBFPOCCLA();
	}

	public uint GDLPLBOOOCG()
	{
		return HPBALLKEBLJ;
	}

	public void DFDFAHNEIDC(bool NMBFAHLNFFF)
	{
		if (IGDIIEAKHID != null)
		{
			Collider[] iGDIIEAKHID = IGDIIEAKHID;
			for (int i = 0; i < iGDIIEAKHID.Length; i++)
			{
				iGDIIEAKHID[i].enabled = NMBFAHLNFFF;
			}
		}
	}

	private bool DHMBEBHBNMM(GameObject PLDNADKNAIA, int CIKJEHLNBCI)
	{
		if (PLDNADKNAIA == null)
		{
			return false;
		}
		if (AGJGNLMMCBP || CIKJEHLNBCI != DAIAAGGLOMB || OCJJGAOBAFC == null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(PLDNADKNAIA);
			return false;
		}
		return true;
	}
}
