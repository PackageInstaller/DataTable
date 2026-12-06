using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using CommonFrameWork;
using DynamicWorld;
using Lobby.World;
using Lobby.World.Furniture;
using LogEngine;
using UnityEngine;

public class JLJFLDJLIGF : global::LMAEDPLEHJG<PFGFDCINJIC, AimoDynamicWorldSubSceneParams>, global::FOKFJENHPAN<AimoDynamicWorldSubSceneParams>, IEnumerable<IKNOCIGCPDI>, IEnumerable
{
	private Dictionary<uint, BMLKEHOHLGO> GAIANDPHEPA = new Dictionary<uint, BMLKEHOHLGO>();

	private Dictionary<uint, IKNOCIGCPDI> AJACKKOMKNH = new Dictionary<uint, IKNOCIGCPDI>();

	private Dictionary<uint, BMLKEHOHLGO> AECKBDBJOCJ = new Dictionary<uint, BMLKEHOHLGO>();

	private Dictionary<string, BMLKEHOHLGO> GPACLCHJDCI = new Dictionary<string, BMLKEHOHLGO>();

	private const float ILJKGIHIAML = 15f;

	private const float JEDBPOKLNLI = 1f;

	private float ANNMEHLDEDI;

	private Dictionary<uint, CIIOJOBCCHE> CLCNLGCHICH = new Dictionary<uint, CIIOJOBCCHE>();

	private Dictionary<uint, JBEPBLNJOBK> LGJGJBAJNDE = new Dictionary<uint, JBEPBLNJOBK>();

	private Dictionary<string, BAHNJCDOPEE> JGDDJCCJDBB = new Dictionary<string, BAHNJCDOPEE>();

	private Dictionary<uint, uint> AKGMGHIHIPB = new Dictionary<uint, uint>();

	private Coroutine ALIKDDHEKOC;

	private uint AMKJBKKBJCD;

	private static readonly Regex HGMGOADPLPL = new Regex("_(GFMB|GFPC)_SubSceneDataV1_Runtime$", RegexOptions.Compiled);

	public Dictionary<uint, BMLKEHOHLGO> BBOAPCNCBEE => GAIANDPHEPA;

	protected override global::FOKFJENHPAN<AimoDynamicWorldSubSceneParams> HICAIJLGHEP => this;

	public bool AGNCCFGDBEO(uint FCPGFIFHLFO, out Vector3 OPADFCOKLIM, out Quaternion LLKOLAIIBDB, out Vector3 LEHHNMHJKJO)
	{
		if (AKGMGHIHIPB.TryGetValue(FCPGFIFHLFO, out var value) && OEOEHHODOMN.EDDLDJKCKNA(value, out var OEOKDLCHBEC))
		{
			OPADFCOKLIM = OEOKDLCHBEC.AJCECMHHPDG.position + OEOKDLCHBEC.NGGJIPMKALB;
			LLKOLAIIBDB = OEOKDLCHBEC.AJCECMHHPDG.rotation;
			LEHHNMHJKJO = OEOKDLCHBEC.AJCECMHHPDG.localScale;
			return true;
		}
		OPADFCOKLIM = Vector3.zero;
		LLKOLAIIBDB = Quaternion.identity;
		LEHHNMHJKJO = Vector3.one;
		return false;
	}

	protected override bool JGHJELEKCBD(Vector3 OGLFKDNGCMG, IKNOCIGCPDI OEOKDLCHBEC)
	{
		return true;
	}

	public IEnumerator<IKNOCIGCPDI> GetEnumerator()
	{
		return AJACKKOMKNH.Values.GetEnumerator();
	}

	public void PMKCPOPNIFD(AimoDynamicWorldSubSceneParams GHOJPMBOCMK, Action JJKNCOLEFOO = null)
	{
		string path = GHOJPMBOCMK.path;
		uint roomId = GHOJPMBOCMK.roomId;
		LoggerHelper.Info($"[Aimo Dynamic World] Switch room data. Id:{roomId} path:{path}");
		GAIANDPHEPA.Remove(roomId);
		if (GPACLCHJDCI.TryGetValue(path, out var value))
		{
			GAIANDPHEPA.Add(roomId, value);
			JJKNCOLEFOO?.Invoke();
			return;
		}
		BMLKEHOHLGO value2 = DLILADNCCLM(GHOJPMBOCMK);
		GAIANDPHEPA.Add(roomId, value2);
		if (JJKNCOLEFOO != null)
		{
			if (!JGDDJCCJDBB.TryGetValue(path, out var value3))
			{
				value3 = new BAHNJCDOPEE();
				JGDDJCCJDBB.Add(path, value3);
			}
			value3.NIJCKENBIHJ();
			value3.MGNCPKCENNL += JJKNCOLEFOO;
		}
		ALIKDDHEKOC = IKHAPCFFJFC(JBAJEOJMECC(GHOJPMBOCMK));
		JDBOEGLHBBG.IMEHFOJFKKB.LIKNGFBAJAB(ADFEKJOEFDD(GHOJPMBOCMK.path), null, null);
	}

	public bool PLNKLDIJLPJ(BMLKEHOHLGO FDDMBOMMIPI)
	{
		if (!FDDMBOMMIPI.CKPACDCCJFN)
		{
			return ANNMEHLDEDI > 1f;
		}
		return Time.realtimeSinceStartup - FDDMBOMMIPI.IMHEOJNNFCD > 15f;
	}

	public void EEHFNENLADN(uint FGGOFDJBDKM, Action AEEFCCNPBBG = null, Action FMGKIEHMEFO = null, bool LPCNPPJJLEI = false)
	{
		if (!GAIANDPHEPA.TryGetValue(FGGOFDJBDKM, out var value))
		{
			return;
		}
		value.HAMJCPFIONN = false;
		value.DIGAOJKPLFC = LPCNPPJJLEI;
		if (AEEFCCNPBBG != null || FMGKIEHMEFO != null)
		{
			if (!LGJGJBAJNDE.TryGetValue(FGGOFDJBDKM, out var value2))
			{
				value2 = new JBEPBLNJOBK();
				LGJGJBAJNDE.Add(FGGOFDJBDKM, value2);
			}
			value2.NIJCKENBIHJ();
			if (AEEFCCNPBBG != null)
			{
				value2.JKFPDDGFJOG += AEEFCCNPBBG;
			}
			if (FMGKIEHMEFO != null)
			{
				value2.IGJIKBPIKEN += FMGKIEHMEFO;
			}
		}
	}

	protected BMLKEHOHLGO DLILADNCCLM(AimoDynamicWorldSubSceneParams GHOJPMBOCMK)
	{
		string path = GHOJPMBOCMK.path;
		if (!GPACLCHJDCI.TryGetValue(path, out var value))
		{
			value = new BMLKEHOHLGO
			{
				IHCHOJFOAAJ = GHOJPMBOCMK.roomId,
				LJOKKHADJFE = path,
				PKLHLHFFCLD = JMGOEJFFKIB.LoadingSubScene
			};
			GPACLCHJDCI.Add(path, value);
		}
		return value;
	}

	protected override void NFLHANJNNDP(IKNOCIGCPDI OEOKDLCHBEC)
	{
		if (LGJGJBAJNDE.TryGetValue((uint)OEOKDLCHBEC.NDMBLPNMNBL, out var value) && value.LGOFLBGBDOK)
		{
			value.BFDEHJKGMBL();
		}
	}

	protected override void OJKCPAMCIAD()
	{
		ABGJACMKEDG = new Queue<HKCJGGPOCBM>[1];
		ABGJACMKEDG[0] = new Queue<HKCJGGPOCBM>();
	}

	public override void Update(float PHLIBECGKMO)
	{
		if (!HBEMINHNHFF || !APIGPEMABDD)
		{
			return;
		}
		PPHKFHFJGHE += Time.deltaTime;
		ANNMEHLDEDI += Time.deltaTime;
		if (!(PPHKFHFJGHE > 0.2f))
		{
			return;
		}
		foreach (BMLKEHOHLGO value3 in GAIANDPHEPA.Values)
		{
			if (value3.PKLHLHFFCLD == JMGOEJFFKIB.LoadingSubScene)
			{
				continue;
			}
			if (value3.HAMJCPFIONN)
			{
				if (value3.PKLHLHFFCLD == JMGOEJFFKIB.None || value3.PKLHLHFFCLD == JMGOEJFFKIB.Preload)
				{
					GIKCODBAOOE(value3);
				}
			}
			else if (value3.PKLHLHFFCLD != JMGOEJFFKIB.None)
			{
				FFLCBKNIMJB(value3);
			}
			if (value3.PKLHLHFFCLD == JMGOEJFFKIB.Loading && OKDEINLHNMG(value3))
			{
				value3.PKLHLHFFCLD = JMGOEJFFKIB.Loaded;
			}
		}
		foreach (KeyValuePair<uint, CIIOJOBCCHE> item in CLCNLGCHICH)
		{
			uint key = item.Key;
			CIIOJOBCCHE value = item.Value;
			if (value.AFFJPPPMDLD && GAIANDPHEPA.TryGetValue(key, out var value2) && OKDEINLHNMG(value2))
			{
				value.HEKHPDNAFMB();
			}
		}
		JFIJHGMFIDH.IMEHFOJFKKB?.Update();
	}

	public void PGMKHNAPILE(AimoDynamicWorldSubSceneParams GHOJPMBOCMK, DynamicWorldSubSceneData FJFKMLFMALG)
	{
		BMLKEHOHLGO bMLKEHOHLGO = DLILADNCCLM(GHOJPMBOCMK);
		bMLKEHOHLGO.FMKMFPKDJBJ = new IKNOCIGCPDI[FJFKMLFMALG.sceneObjects.Length - FJFKMLFMALG.artNodeIds.Length];
		DynamicWorldSceneObject[] sceneObjects = FJFKMLFMALG.sceneObjects;
		foreach (DynamicWorldSceneObject dynamicWorldSceneObject in sceneObjects)
		{
			if (dynamicWorldSceneObject.resourceType != EIAOKMNMOJK.ArtNode)
			{
				string hierarchyPath = dynamicWorldSceneObject.hierarchyPath;
				uint num = AMKJBKKBJCD++;
				uint id = dynamicWorldSceneObject.id;
				uint roomId = GHOJPMBOCMK.roomId;
				IKNOCIGCPDI iKNOCIGCPDI = new IKNOCIGCPDI
				{
					IHCHOJFOAAJ = num,
					AJCECMHHPDG = dynamicWorldSceneObject,
					FMFEGLDFNON = dynamicWorldSceneObject.resourceType,
					NGGJIPMKALB = Vector3.zero,
					OJKFOHJMEOJ = Vector2Int.zero,
					PKCDOAMKGCI = hierarchyPath,
					NDMBLPNMNBL = (int)roomId
				};
				if (iKNOCIGCPDI.FMFEGLDFNON == EIAOKMNMOJK.FurnitureBinding)
				{
					uint logicArtConnectID = (uint)iKNOCIGCPDI.AJCECMHHPDG.coverParams.logicArtConnectID;
					AKGMGHIHIPB.set_Item(logicArtConnectID, iKNOCIGCPDI.IHCHOJFOAAJ);
				}
				bMLKEHOHLGO.FMKMFPKDJBJ[id] = iKNOCIGCPDI;
				AJACKKOMKNH.set_Item(num, iKNOCIGCPDI);
				AECKBDBJOCJ.set_Item(num, bMLKEHOHLGO);
			}
		}
		bMLKEHOHLGO.PKLHLHFFCLD = JMGOEJFFKIB.None;
	}

	public JMGOEJFFKIB LOBPHOPAMIL(uint FGGOFDJBDKM)
	{
		if (GAIANDPHEPA.TryGetValue(FGGOFDJBDKM, out var value))
		{
			return value.PKLHLHFFCLD;
		}
		return JMGOEJFFKIB.None;
	}

	protected override void LFCIOJHCGDN(AimoDynamicWorldSubSceneParams GHOJPMBOCMK)
	{
		LoggerHelper.Info($"[Aimo Dynamic World] SubSceneData loaded. Id:{GHOJPMBOCMK.roomId} path:{GHOJPMBOCMK.path}");
		if (JGDDJCCJDBB.TryGetValue(GHOJPMBOCMK.path, out var value) && value.AFFJPPPMDLD)
		{
			value.HEKHPDNAFMB();
		}
	}

	public bool BIGHBEFEDDN(uint FCPGFIFHLFO, bool ECACABAAFDJ)
	{
		if (!AKGMGHIHIPB.TryGetValue(FCPGFIFHLFO, out var value))
		{
			return false;
		}
		if (!OEOEHHODOMN.EDDLDJKCKNA(value, out var OEOKDLCHBEC))
		{
			return false;
		}
		if (OEOKDLCHBEC.BJNGHCLFJAL != null)
		{
			OEOKDLCHBEC.BJNGHCLFJAL.KJKHOEOBEPE(ECACABAAFDJ);
			return true;
		}
		return false;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void JCGNNBHNDED(uint FGGOFDJBDKM, float CJKIMHCCNEJ)
	{
		CJKIMHCCNEJ = Mathf.Clamp01(CJKIMHCCNEJ);
		if (GAIANDPHEPA.TryGetValue(FGGOFDJBDKM, out var value) && (value.PKLHLHFFCLD == JMGOEJFFKIB.None || value.PKLHLHFFCLD == JMGOEJFFKIB.Preload))
		{
			LoggerHelper.Info($"[Aimo Dynamic World] Preload room:{FGGOFDJBDKM} percent:{CJKIMHCCNEJ}");
			value.PKLHLHFFCLD = JMGOEJFFKIB.Preload;
			int num = value.FMKMFPKDJBJ.Length;
			int value2 = Mathf.CeilToInt((float)num * CJKIMHCCNEJ);
			value2 = Mathf.Clamp(value2, 0, num);
			for (int i = 0; i < value2; i++)
			{
				IKNOCIGCPDI oEOKDLCHBEC = value.FMKMFPKDJBJ[i];
				ELKMOPIACNN(oEOKDLCHBEC, 0, Vector3.zero);
			}
		}
	}

	public List<GameObject> OOMBMLBPIIJ(uint FGGOFDJBDKM)
	{
		if (GAIANDPHEPA.TryGetValue(FGGOFDJBDKM, out var value) && PNDKFEIIMCF.TryGetValue(value.LJOKKHADJFE, out var value2))
		{
			return value2;
		}
		return null;
	}

	protected override void DMDIHDFOCLC(IKNOCIGCPDI OEOKDLCHBEC)
	{
		uint nDMBLPNMNBL = (uint)OEOKDLCHBEC.NDMBLPNMNBL;
		BMLKEHOHLGO bMLKEHOHLGO = AECKBDBJOCJ.get_Item(OEOKDLCHBEC.IHCHOJFOAAJ);
		bool flag = OEOKDLCHBEC.FMFEGLDFNON == EIAOKMNMOJK.FurnitureBinding;
		FurnitureBinding furnitureBinding = (flag ? OEOKDLCHBEC.BJNGHCLFJAL.GGIKAPJFCNL<FurnitureBinding>() : OEOKDLCHBEC.BJNGHCLFJAL.GetComponent<FurnitureBinding>());
		if (furnitureBinding != null)
		{
			uint fCPGFIFHLFO = (uint)(flag ? OEOKDLCHBEC.AJCECMHHPDG.coverParams.logicArtConnectID : furnitureBinding.LogicArtConnectID);
			try
			{
				furnitureBinding.DAEMAIHIPAL(nDMBLPNMNBL, fCPGFIFHLFO, NNDKKKIIBOH: false);
				LobbyHelper lobbyHelper = MonoSingleton<LobbyHelper>.IMEHFOJFKKB;
				KOALNCOOKKG furnitureEntity = furnitureBinding.FurnitureEntity;
				if (furnitureEntity != null && bMLKEHOHLGO.PKLHLHFFCLD == JMGOEJFFKIB.Loaded && bMLKEHOHLGO.HAMJCPFIONN && lobbyHelper.LobbySceneManager.EEIEEAHLPLH == nDMBLPNMNBL)
				{
					lobbyHelper.RoomMgr.IFMEGGNPICA(nDMBLPNMNBL, fCPGFIFHLFO);
					furnitureEntity.LCEFKAIFIOK();
				}
			}
			catch (Exception ex)
			{
				LoggerHelper.Error(ex.Message);
			}
		}
		LMNFJJHJGIA(nDMBLPNMNBL, bMLKEHOHLGO, NJHOOKGFIDN: true);
	}

	private void GIKCODBAOOE(BMLKEHOHLGO FDDMBOMMIPI)
	{
		LoggerHelper.Info($"[Aimo Dynamic World] Loading room: {FDDMBOMMIPI.IHCHOJFOAAJ}");
		FDDMBOMMIPI.PKLHLHFFCLD = JMGOEJFFKIB.Loading;
		IKNOCIGCPDI[] fMKMFPKDJBJ = FDDMBOMMIPI.FMKMFPKDJBJ;
		foreach (IKNOCIGCPDI oEOKDLCHBEC in fMKMFPKDJBJ)
		{
			ELKMOPIACNN(oEOKDLCHBEC, 0, Vector3.zero);
		}
		ANNMEHLDEDI = 0f;
		FDDMBOMMIPI.IMHEOJNNFCD = Time.realtimeSinceStartup;
	}

	private void FFLCBKNIMJB(BMLKEHOHLGO FDDMBOMMIPI)
	{
		LoggerHelper.Info($"[Aimo Dynamic World] Releasing room: {FDDMBOMMIPI.IHCHOJFOAAJ}");
		FDDMBOMMIPI.PKLHLHFFCLD = JMGOEJFFKIB.None;
		IKNOCIGCPDI[] fMKMFPKDJBJ = FDDMBOMMIPI.FMKMFPKDJBJ;
		foreach (IKNOCIGCPDI oEOKDLCHBEC in fMKMFPKDJBJ)
		{
			GHHCLDDNJHG(oEOKDLCHBEC, FDDMBOMMIPI.DIGAOJKPLFC);
		}
		FDDMBOMMIPI.IMHEOJNNFCD = -1f;
	}

	public bool EDDLDJKCKNA(uint IHCHOJFOAAJ, out IKNOCIGCPDI OEOKDLCHBEC)
	{
		return AJACKKOMKNH.TryGetValue(IHCHOJFOAAJ, out OEOKDLCHBEC);
	}

	public bool OKDEINLHNMG(BMLKEHOHLGO FDDMBOMMIPI)
	{
		if (FDDMBOMMIPI != null)
		{
			switch (FDDMBOMMIPI.PKLHLHFFCLD)
			{
			case JMGOEJFFKIB.Loaded:
				return true;
			case JMGOEJFFKIB.Loading:
			{
				int num = FDDMBOMMIPI.FMKMFPKDJBJ.Length - FDDMBOMMIPI.MBAPJAMPGHA;
				bool flag = num > 0 && FDDMBOMMIPI.KABOHFJGAJG >= num;
				if (!flag && PLNKLDIJLPJ(FDDMBOMMIPI))
				{
					flag = true;
					LoggerHelper.Error($"[Aimo Dynamic World] Room {FDDMBOMMIPI.IHCHOJFOAAJ} loading timeout! jobsCount:{FDDMBOMMIPI.KABOHFJGAJG}/{num} invalidResInfos:{FDDMBOMMIPI.MBAPJAMPGHA}");
				}
				return flag;
			}
			}
		}
		return false;
	}

	public void BKGMJLNGGBO(uint FGGOFDJBDKM, bool IMBDBDFDNLH)
	{
		if (!GAIANDPHEPA.TryGetValue(FGGOFDJBDKM, out var value) || !PNDKFEIIMCF.TryGetValue(value.LJOKKHADJFE, out var value2))
		{
			return;
		}
		foreach (GameObject item in value2)
		{
			if (item != null)
			{
				item.SetActive(IMBDBDFDNLH);
			}
		}
		JDBOEGLHBBG.IMEHFOJFKKB.LIKNGFBAJAB(ADFEKJOEFDD(value.LJOKKHADJFE), null, null);
	}

	protected override void DGGAFGMMMEG(IKNOCIGCPDI OEOKDLCHBEC, NOOPBJAPMDP LCGMONBCEJL)
	{
		uint nDMBLPNMNBL = (uint)OEOKDLCHBEC.NDMBLPNMNBL;
		BMLKEHOHLGO fDDMBOMMIPI = AECKBDBJOCJ.get_Item(OEOKDLCHBEC.IHCHOJFOAAJ);
		if (LCGMONBCEJL == NOOPBJAPMDP.Instantiated)
		{
			LMNFJJHJGIA(nDMBLPNMNBL, fDDMBOMMIPI, NJHOOKGFIDN: false);
		}
	}

	public BMLKEHOHLGO DDKOMKCAOOK(uint FGGOFDJBDKM)
	{
		if (GAIANDPHEPA.TryGetValue(FGGOFDJBDKM, out var value))
		{
			return value;
		}
		return null;
	}

	private void LMNFJJHJGIA(uint FGGOFDJBDKM, BMLKEHOHLGO FDDMBOMMIPI, bool NJHOOKGFIDN)
	{
		if (NJHOOKGFIDN)
		{
			FDDMBOMMIPI.KABOHFJGAJG++;
			ANNMEHLDEDI = 0f;
			return;
		}
		FDDMBOMMIPI.KABOHFJGAJG--;
		if (FDDMBOMMIPI.KABOHFJGAJG == 0)
		{
			LoggerHelper.Info($"[Aimo Dynamic World] Room {FDDMBOMMIPI.IHCHOJFOAAJ} released.");
			if (FDDMBOMMIPI.FMKMFPKDJBJ.Length - FDDMBOMMIPI.MBAPJAMPGHA > 0 && LGJGJBAJNDE.TryGetValue(FGGOFDJBDKM, out var value) && value.IDLBKPGBCCF)
			{
				value.EDKKAPMDABA();
			}
		}
	}

	public void AIEDLIEOKEG(uint FGGOFDJBDKM, Action JJKNCOLEFOO = null, bool GJBCKFKEPIM = true, bool CKPACDCCJFN = false)
	{
		if (!GAIANDPHEPA.TryGetValue(FGGOFDJBDKM, out var value))
		{
			return;
		}
		value.HAMJCPFIONN = true;
		value.CKPACDCCJFN = CKPACDCCJFN;
		if (value.PKLHLHFFCLD == JMGOEJFFKIB.Loaded)
		{
			JJKNCOLEFOO?.Invoke();
		}
		else if (JJKNCOLEFOO != null)
		{
			if (!CLCNLGCHICH.TryGetValue(FGGOFDJBDKM, out var value2))
			{
				value2 = new CIIOJOBCCHE();
				CLCNLGCHICH.Add(FGGOFDJBDKM, value2);
			}
			value2.NIJCKENBIHJ();
			value2.EHMECGAPAOD += JJKNCOLEFOO;
		}
	}

	protected override void BIMEGHFAGCM(HKCJGGPOCBM MFKMEHDOAHM)
	{
		IKNOCIGCPDI oEOKDLCHBEC = MFKMEHDOAHM.OEOKDLCHBEC;
		AECKBDBJOCJ.get_Item(oEOKDLCHBEC.IHCHOJFOAAJ).MBAPJAMPGHA++;
	}

	protected override string LLGAKHHCONO()
	{
		string text = (LobbyHelper.ELPMFBDPLID() ? "day" : "night");
		return "Assets/ConfigPrefab/LobbyModel/LightProbeData/1_" + text + ".asset";
	}

	public override void GCOIBHGFMOC()
	{
		base.GCOIBHGFMOC();
		AMKJBKKBJCD = 0u;
		OMLLIAFNJAH(ALIKDDHEKOC);
		GAIANDPHEPA.Clear();
		AJACKKOMKNH.Clear();
		AECKBDBJOCJ.Clear();
		GPACLCHJDCI.Clear();
		AKGMGHIHIPB.Clear();
		CLCNLGCHICH.Clear();
		LGJGJBAJNDE.Clear();
		JGDDJCCJDBB.Clear();
		JDBOEGLHBBG.IMEHFOJFKKB.GCOIBHGFMOC();
		JFIJHGMFIDH.IMEHFOJFKKB?.GCOIBHGFMOC();
	}

	protected override void NKNEIOMHCII(PFGFDCINJIC EABKAOABJKM)
	{
		base.NKNEIOMHCII(EABKAOABJKM);
		if (JFIJHGMFIDH.IMEHFOJFKKB != null)
		{
			JFIJHGMFIDH.IMEHFOJFKKB.EHCMMOLACNH = IDIFDAKBCOE.transform;
		}
		AimoDynamicWorldSubSceneParams[] iNAOKBCHBJF = EABKAOABJKM.INAOKBCHBJF;
		foreach (AimoDynamicWorldSubSceneParams aimoDynamicWorldSubSceneParams in iNAOKBCHBJF)
		{
			BMLKEHOHLGO value = DLILADNCCLM(aimoDynamicWorldSubSceneParams);
			GAIANDPHEPA.Add(aimoDynamicWorldSubSceneParams.roomId, value);
		}
		string[] array = new string[EABKAOABJKM.INAOKBCHBJF.Length];
		for (int j = 0; j < EABKAOABJKM.INAOKBCHBJF.Length; j++)
		{
			array[j] = ADFEKJOEFDD(EABKAOABJKM.INAOKBCHBJF[j].path);
		}
		JDBOEGLHBBG.IMEHFOJFKKB.LIKNGFBAJAB(array, null, null);
	}

	private string ADFEKJOEFDD(string LJOKKHADJFE)
	{
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(LJOKKHADJFE);
		fileNameWithoutExtension = HGMGOADPLPL.Replace(fileNameWithoutExtension, "");
		fileNameWithoutExtension = fileNameWithoutExtension.Replace("_Night_", "_");
		return "Assets/ConfigPrefab/LobbyModel/LevelWalkSoundData/" + fileNameWithoutExtension + ".asset";
	}
}
