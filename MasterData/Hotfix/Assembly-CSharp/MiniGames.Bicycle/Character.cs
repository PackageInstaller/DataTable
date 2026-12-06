using System;
using System.Runtime.CompilerServices;
using Cinemachine;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using UnityEngine;

namespace MiniGames.Bicycle;

public class Character : MonoBehaviour
{
	public enum BFDHAAJNBBC
	{
		Best,
		Slight,
		Severe,
		Overturned
	}

	private Transform PMAIMBIDBBL;

	public Collider collider;

	private GameObject BJHNNKFADKA;

	private GameObject IOJPEFJHEJM;

	private GameObject IBFMEPLFMCP;

	public EOHEDKEJNFD animator_Bicycle;

	public EOHEDKEJNFD animator_Role;

	public EOHEDKEJNFD animator_Commander;

	public float playerBeginPositionZ = -60f;

	public float countDownSpeed = 2f;

	public float normalSpeed = 5f;

	public float turnSpeed = 45f;

	public float maxTurnAngle = 30f;

	public float maxTiltAngle = 45f;

	private float LLPCCLGOLKF;

	public float curTurnAngle;

	public Vector3 lastPos;

	public CharacterBindInfo characterBindInfo;

	public LayerMask wallLayerMask;

	public float collisionCooldown = 0.5f;

	private float PNENDFHAIMM;

	[Range(-100f, 100f)]
	[Header("平衡系统参数")]
	public float currentBalance;

	private int HKPJNHDBKGL = 1;

	[Header("系统平衡值参数")]
	public Vector2 systemCoefficient = new Vector2(10f, 20f);

	[Header("玩家修正值参数")]
	public float correctionBaseValue = 5f;

	public float correctionTime = 0.2f;

	private bool COONEELDHJE;

	private float ANPMMIOGBEJ;

	private float BDFDOFICIJH;

	private float LHHPOHKMLNA;

	public float comboInterval = 0.5f;

	private int DEKIFCFKCFO;

	private float HMHFOOBILPF;

	private int OKJMMAGHLDG;

	[Header("扰动系统参数")]
	public float disturbanceTriggerDuration = 5f;

	public float disturbanceInvalidDuration = 1f;

	public float disturbanceValue = 15f;

	private float GDFIPJIAJFA;

	private float NGKFHBPOHDE;

	private bool PFMMPAOOBLL;

	private float FPLPODCOGMF;

	private float HKHMFMCPHNF;

	private float LAOAHIFBDNK;

	[Header("倾斜表现参数")]
	public float tiltThreshold1 = 10f;

	public float tiltThreshold2 = 30f;

	public float tiltThreshold3 = 50f;

	private float KJLHHDNMNBP;

	private uint EPAEDNGCHLI = 10000u;

	private uint ILJKCKHADGA = 300u;

	private uint EEEKGDOFAJM = 200u;

	private uint MDPOPDNFDOK = 100u;

	private int CCJJPOOCCFH = 3;

	private int ABBAFLLAINF = 3;

	private int OPGMHPLEIFJ;

	private int LNDKJNLCBFL;

	private int NFBOLEHLCPF;

	private int OGACKGJGEHE;

	private bool PJJDLLAHEKF;

	public BFDHAAJNBBC currentBalanceState;

	private bool IKEPDKCMMLF;

	private bool CIMBKLOCFPL;

	private float CEIIMIPKCFI;

	private float KLGAHPIPLKO = 0.2f;

	public float LKMLHPECNHI => KJLHHDNMNBP;

	public uint JMOKAAAJJIJ => EPAEDNGCHLI;

	public int OBLPPKBGFHH => ABBAFLLAINF;

	private void NOHKIEBEBHJ()
	{
		if (!COONEELDHJE && !PFMMPAOOBLL)
		{
			if (currentBalance > 0f)
			{
				HKPJNHDBKGL = 1;
			}
			else if (currentBalance < 0f)
			{
				HKPJNHDBKGL = -1;
			}
			float num = Mathf.Abs(currentBalance);
			float num2 = Mathf.Lerp(systemCoefficient.x, systemCoefficient.y, Mathf.Clamp01(num / tiltThreshold3));
			currentBalance += (float)HKPJNHDBKGL * num2 * Time.deltaTime * MonoSingleton<BicycleGameManager>.IMEHFOJFKKB.timeScale;
			currentBalance = Mathf.Clamp(currentBalance, -100f, 100f);
		}
	}

	private void BJFMOAGDOGG()
	{
		if (PFMMPAOOBLL)
		{
			GDFIPJIAJFA = 0f;
			NGKFHBPOHDE = 0f;
		}
		else if (currentBalanceState == BFDHAAJNBBC.Best)
		{
			GDFIPJIAJFA += Time.deltaTime * MonoSingleton<BicycleGameManager>.IMEHFOJFKKB.timeScale;
			if (!(GDFIPJIAJFA >= disturbanceTriggerDuration))
			{
				return;
			}
			NGKFHBPOHDE += Time.deltaTime * MonoSingleton<BicycleGameManager>.IMEHFOJFKKB.timeScale;
			if (NGKFHBPOHDE >= 1f)
			{
				NGKFHBPOHDE = 0f;
				float value = GDFIPJIAJFA / 10f * 100f;
				value = Mathf.Clamp(value, 0f, 100f);
				if (UnityEngine.Random.Range(0f, 100f) <= value)
				{
					IFPPHLGPDFO();
				}
			}
		}
		else
		{
			GDFIPJIAJFA = 0f;
			NGKFHBPOHDE = 0f;
		}
	}

	private void Update()
	{
		if (MonoSingleton<BicycleGameManager>.IMEHFOJFKKB.gameState == MHNONBBOFDG.CountDown)
		{
			CNGPEIFOHOD();
			JBLODOLGFKM();
		}
		else if (MonoSingleton<BicycleGameManager>.IMEHFOJFKKB.gameState == MHNONBBOFDG.Playing)
		{
			LHAGMKIGKFC();
			MKKEEPKMANL();
			curTurnAngle = Mathf.Clamp(currentBalance, 0f - tiltThreshold3, tiltThreshold3) / tiltThreshold3 * maxTurnAngle;
			CNGPEIFOHOD();
			JBLODOLGFKM();
			FDICGNNCDEI();
			FLOENBHLIBE();
			NCLDKPNFOMF();
			LGBGDPHIKPJ();
		}
		lastPos = transform.position;
		if (MonoSingleton<BicycleGameManager>.IMEHFOJFKKB.gameState == MHNONBBOFDG.CountDown || MonoSingleton<BicycleGameManager>.IMEHFOJFKKB.gameState == MHNONBBOFDG.Playing)
		{
			APLDOOILNJN(LLPCCLGOLKF / normalSpeed);
		}
		else
		{
			APLDOOILNJN(0f);
		}
	}

	private void OFIMMGNODDH()
	{
		if (PFMMPAOOBLL)
		{
			if (COONEELDHJE)
			{
				COONEELDHJE = false;
			}
			float num = MonoSingleton<BicycleGameManager>.IMEHFOJFKKB.curGameTime - FPLPODCOGMF;
			if (num >= disturbanceInvalidDuration)
			{
				currentBalance = LAOAHIFBDNK;
				PFMMPAOOBLL = false;
			}
			else
			{
				float t = num / disturbanceInvalidDuration;
				currentBalance = Mathf.Lerp(HKHMFMCPHNF, LAOAHIFBDNK, t);
			}
		}
	}

	private void DLECMFEKKFD()
	{
		normalSpeed = LKPKEOCIFAI.KMKGMCOIKGD.MBFFHKIACAK;
		countDownSpeed = normalSpeed;
		maxTurnAngle = LKPKEOCIFAI.KMKGMCOIKGD.GEOCGAJKAPP;
		systemCoefficient = new Vector2(LKPKEOCIFAI.KMKGMCOIKGD.CFAHDIPOOND[0], LKPKEOCIFAI.KMKGMCOIKGD.CFAHDIPOOND[1]);
		correctionBaseValue = (float)LKPKEOCIFAI.KMKGMCOIKGD.JHNECAPMPEL;
		correctionTime = (float)LKPKEOCIFAI.KMKGMCOIKGD.AOAMEJLALGK;
		comboInterval = (float)LKPKEOCIFAI.KMKGMCOIKGD.BDFJEIDCLOJ;
		disturbanceTriggerDuration = LKPKEOCIFAI.KMKGMCOIKGD.NPFJHNLLNMK;
		disturbanceValue = LKPKEOCIFAI.KMKGMCOIKGD.IIKMNDEHBJH;
		KLGAHPIPLKO = (float)LKPKEOCIFAI.KMKGMCOIKGD.CDHALAOPEFB;
		tiltThreshold1 = LKPKEOCIFAI.KMKGMCOIKGD.MOEPLEPHAJF[1];
		tiltThreshold2 = LKPKEOCIFAI.KMKGMCOIKGD.BDEPEOMCAEK[1];
		tiltThreshold3 = LKPKEOCIFAI.KMKGMCOIKGD.GOCGJKAFADN[1];
		EPAEDNGCHLI = LKPKEOCIFAI.KMKGMCOIKGD.EPIGNDGDLFJ;
		ILJKCKHADGA = LKPKEOCIFAI.KMKGMCOIKGD.BMJGGCFJPGL;
		EEEKGDOFAJM = LKPKEOCIFAI.KMKGMCOIKGD.EGCEGPOGKFK;
		MDPOPDNFDOK = LKPKEOCIFAI.KMKGMCOIKGD.JDOKLPDFIMI;
		NFBOLEHLCPF = (int)LKPKEOCIFAI.KMKGMCOIKGD.KMHMIEJMLJL;
		OGACKGJGEHE = (int)LKPKEOCIFAI.KMKGMCOIKGD.FDCGAMNHPJE;
	}

	private void CNGPEIFOHOD()
	{
		Vector3 vector = Quaternion.Euler(0f, curTurnAngle, 0f) * transform.forward;
		LLPCCLGOLKF = ((MonoSingleton<BicycleGameManager>.IMEHFOJFKKB.gameState == MHNONBBOFDG.CountDown) ? countDownSpeed : normalSpeed);
		Vector3 vector2 = lastPos + vector * LLPCCLGOLKF * Time.deltaTime * MonoSingleton<BicycleGameManager>.IMEHFOJFKKB.timeScale;
		Vector3 size = collider.bounds.size;
		Vector3 center = collider.bounds.center;
		bool flag = HMCBHAGKCLE(center, size, out var DELKDOIKDKC);
		bool flag2 = MonoSingleton<BicycleGameManager>.IMEHFOJFKKB.curGameTime - PNENDFHAIMM > collisionCooldown;
		if (flag & flag2)
		{
			PNENDFHAIMM = MonoSingleton<BicycleGameManager>.IMEHFOJFKKB.curGameTime;
			if (characterBindInfo != null)
			{
				(DELKDOIKDKC ? characterBindInfo.JODIJKILJOC : characterBindInfo.BCIANJKCDLF)?.LEEGGLBECPL(0.3f);
			}
			CGBMGEDJEOK.HOJGFFBKCPA(1020975);
			CIOLIIAKGHN();
			LoggerHelper.Info($"撞墙闪现！所有参数已重置。从 {lastPos} 闪现到 {vector2}");
		}
		else
		{
			transform.position = vector2;
		}
	}

	private bool DMPPLOCCKEJ(Vector3 OPADFCOKLIM)
	{
		if (collider == null)
		{
			return false;
		}
		Vector3 size = collider.bounds.size;
		return Physics.OverlapBox(OPADFCOKLIM, size * 0.5f, transform.rotation, wallLayerMask).Length != 0;
	}

	public void APLDOOILNJN(float GMLNMKJCLGK)
	{
		animator_Bicycle?.APLDOOILNJN(GMLNMKJCLGK);
		animator_Role?.APLDOOILNJN(GMLNMKJCLGK);
		animator_Commander?.APLDOOILNJN(GMLNMKJCLGK);
	}

	public void LIEBMNBIJID()
	{
		curTurnAngle = 0f;
		transform.forward = Vector3.forward;
		BJHNNKFADKA.transform.localEulerAngles = Vector3.zero;
		lastPos = transform.position;
		PNENDFHAIMM = MonoSingleton<BicycleGameManager>.IMEHFOJFKKB.curGameTime;
		HKPJNHDBKGL = ((UnityEngine.Random.value > 0.5f) ? 1 : (-1));
		currentBalance = 0f;
		DEKIFCFKCFO = 0;
		GDFIPJIAJFA = 0f;
		NGKFHBPOHDE = 0f;
		PFMMPAOOBLL = false;
		currentBalanceState = BFDHAAJNBBC.Best;
		IKEPDKCMMLF = false;
		CIMBKLOCFPL = false;
		CEIIMIPKCFI = 0f;
		HMHFOOBILPF = 0f;
		OKJMMAGHLDG = 0;
		GDFIPJIAJFA = 0f;
		NGKFHBPOHDE = 0f;
		PFMMPAOOBLL = false;
		FPLPODCOGMF = 0f;
		HKHMFMCPHNF = 0f;
		LAOAHIFBDNK = 0f;
		COONEELDHJE = false;
		ANPMMIOGBEJ = 0f;
		BDFDOFICIJH = 0f;
		LHHPOHKMLNA = 0f;
		PCPACFHNEJB();
		Singleton<MessageSystemEx>.Instance.SendMessage(NEHBPCKMPDB.OnHideAlertText, null, null);
		LoggerHelper.Info("撞墙后所有参数已重置");
	}

	private void LNMAMKDNNFB()
	{
		float eCJEIHDLGPN = Mathf.Clamp(currentBalance, 0f - tiltThreshold3, tiltThreshold3) / tiltThreshold3 * maxTiltAngle;
		EFCJDCNPNLH(eCJEIHDLGPN);
	}

	private void IHOEADJJAAA()
	{
		HKPJNHDBKGL = ((UnityEngine.Random.value > 0.5f) ? 1 : (-1));
		currentBalance = 0f;
		DEKIFCFKCFO = 0;
		GDFIPJIAJFA = 0f;
		NGKFHBPOHDE = 0f;
		PFMMPAOOBLL = false;
		currentBalanceState = BFDHAAJNBBC.Best;
		KJLHHDNMNBP = 0f;
		ABBAFLLAINF = CCJJPOOCCFH;
		OPGMHPLEIFJ = 0;
		LNDKJNLCBFL = 0;
		PCPACFHNEJB();
	}

	private bool HMCBHAGKCLE(Vector3 OEKBDIEELED, Vector3 MICLJJNHJEA, out bool DELKDOIKDKC)
	{
		DELKDOIKDKC = false;
		Vector3 halfExtents = MICLJJNHJEA * 0.5f;
		Collider[] array = Physics.OverlapBox(OEKBDIEELED, halfExtents, transform.rotation, wallLayerMask);
		if (array.Length != 0)
		{
			Vector3 position = array[0].ClosestPoint(OEKBDIEELED);
			DELKDOIKDKC = transform.InverseTransformPoint(position).x > 0f;
			if (MonoSingleton<BicycleGameManager>.IMEHFOJFKKB.curGameTime - PNENDFHAIMM > collisionCooldown)
			{
				LNDKJNLCBFL++;
				if (ABBAFLLAINF > 1)
				{
					ABBAFLLAINF--;
				}
				LoggerHelper.Info($"碰撞边界！碰撞次数：{LNDKJNLCBFL}，当前星级：{ABBAFLLAINF}");
			}
			return true;
		}
		return false;
	}

	private void FDICGNNCDEI()
	{
		LNMAMKDNNFB();
	}

	private void LHAGMKIGKFC()
	{
		if (!PFMMPAOOBLL)
		{
			if (IKEPDKCMMLF && MonoSingleton<BicycleGameManager>.IMEHFOJFKKB.curGameTime - CEIIMIPKCFI >= KLGAHPIPLKO)
			{
				CEIIMIPKCFI = MonoSingleton<BicycleGameManager>.IMEHFOJFKKB.curGameTime;
				MPOLIKAPMDG(-1);
			}
			else if (CIMBKLOCFPL && MonoSingleton<BicycleGameManager>.IMEHFOJFKKB.curGameTime - CEIIMIPKCFI >= KLGAHPIPLKO)
			{
				CEIIMIPKCFI = MonoSingleton<BicycleGameManager>.IMEHFOJFKKB.curGameTime;
				MPOLIKAPMDG(1);
			}
		}
	}

	public void KLBGHIDKIME()
	{
		LAFPFLLPCNO(DEBIGLEMHED: true);
	}

	public void GADMLFEBPCD()
	{
		animator_Bicycle?.GADMLFEBPCD();
		animator_Role?.GADMLFEBPCD();
		animator_Commander?.GADMLFEBPCD();
	}

	private void MFALOOBKGOF()
	{
		if (!COONEELDHJE)
		{
			return;
		}
		if (PFMMPAOOBLL)
		{
			COONEELDHJE = false;
			return;
		}
		float num = MonoSingleton<BicycleGameManager>.IMEHFOJFKKB.curGameTime - ANPMMIOGBEJ;
		if (num >= correctionTime)
		{
			currentBalance = LHHPOHKMLNA;
			COONEELDHJE = false;
		}
		else
		{
			float t = num / correctionTime;
			currentBalance = Mathf.Lerp(BDFDOFICIJH, LHHPOHKMLNA, t);
		}
	}

	private void LPGHBBNLIFA()
	{
		KBEBLHEANKM.CKHENGIOEJI(gameObject.transform, DHEOCPONLHG.PPOMFPJJPFJ("Friend"));
		characterBindInfo = gameObject.GGIKAPJFCNL<CharacterBindInfo>();
		wallLayerMask = LayerMask.GetMask("Environment");
		DLECMFEKKFD();
		IHOEADJJAAA();
	}

	private void HLACPLBOCMP(int LGDJMGDEKNF)
	{
		float num = (float)LGDJMGDEKNF * (correctionBaseValue + (float)DEKIFCFKCFO);
		COONEELDHJE = true;
		ANPMMIOGBEJ = MonoSingleton<BicycleGameManager>.IMEHFOJFKKB.curGameTime;
		BDFDOFICIJH = currentBalance;
		LHHPOHKMLNA = Mathf.Clamp(currentBalance + num, -100f, 100f);
	}

	private void FOKOEOECMHF(bool DEBIGLEMHED)
	{
		if (IKEPDKCMMLF != DEBIGLEMHED)
		{
			IKEPDKCMMLF = DEBIGLEMHED;
			if (DEBIGLEMHED)
			{
				CEIIMIPKCFI = MonoSingleton<BicycleGameManager>.IMEHFOJFKKB.curGameTime;
				MPOLIKAPMDG(-1);
			}
		}
	}

	private void MKKEEPKMANL()
	{
		MFALOOBKGOF();
		OFIMMGNODDH();
		NOHKIEBEBHJ();
		ECOJHMDDANA();
		BJFMOAGDOGG();
	}

	private void ECOJHMDDANA()
	{
		BFDHAAJNBBC bFDHAAJNBBC = OJABPIPGNFM(currentBalance);
		if (bFDHAAJNBBC != currentBalanceState)
		{
			BFDHAAJNBBC bFDHAAJNBBC2 = currentBalanceState;
			currentBalanceState = bFDHAAJNBBC;
			Singleton<MessageSystemEx>.Instance.SendMessage(NEHBPCKMPDB.OnBalanceStateChanged, null, bFDHAAJNBBC2, bFDHAAJNBBC);
			JHKDOPPJANH(bFDHAAJNBBC2, bFDHAAJNBBC);
			LoggerHelper.Info($"平衡状态变化：{bFDHAAJNBBC2} -> {bFDHAAJNBBC}，平衡值：{currentBalance}");
		}
	}

	private Vector3 EPFMFLHPOAE(Vector3 CBPMPKEOGPA, Vector3 PALNGIABCAP)
	{
		CinemachineSmoothPath smoothPath = MonoSingleton<BicycleGameManager>.IMEHFOJFKKB.smoothPath;
		if (smoothPath == null)
		{
			return CBPMPKEOGPA;
		}
		try
		{
			float pos = smoothPath.FindClosestPoint(CBPMPKEOGPA, 0, -1, 10);
			Vector3 vector = smoothPath.EvaluatePosition(pos);
			Vector3 vector2 = smoothPath.EvaluateTangent(pos);
			vector2.y = 0f;
			if (vector2.magnitude < 0.01f)
			{
				vector2 = transform.forward;
			}
			else
			{
				vector2.Normalize();
			}
			Vector3 normalized = Vector3.Cross(Vector3.up, vector2).normalized;
			Vector3 vector3 = ((!(Mathf.Abs(Vector3.Dot(CBPMPKEOGPA - vector, normalized)) < 0.1f)) ? vector : vector);
			vector3.y = CBPMPKEOGPA.y;
			if (DMPPLOCCKEJ(vector3))
			{
				Vector3 vector4 = vector - vector2 * (collider.bounds.size.z * 0.5f);
				vector3 = (DMPPLOCCKEJ(vector4) ? vector : vector4);
			}
			LoggerHelper.Info($"闪现：从 {CBPMPKEOGPA} 到 {vector3}，道路中心：{vector}");
			return vector3;
		}
		catch (Exception ex)
		{
			LoggerHelper.Error("计算道路中心失败: " + ex.Message);
			return CBPMPKEOGPA;
		}
	}

	private void IFPPHLGPDFO()
	{
		PFMMPAOOBLL = true;
		FPLPODCOGMF = MonoSingleton<BicycleGameManager>.IMEHFOJFKKB.curGameTime;
		float num = HKPJNHDBKGL;
		HKHMFMCPHNF = currentBalance;
		LAOAHIFBDNK = Mathf.Clamp(currentBalance + num * disturbanceValue, -100f, 100f);
		DEKIFCFKCFO = 0;
		LoggerHelper.Info(string.Format("触发扰动！方向：{0}，值：{1}", (num > 0f) ? "右" : "左", disturbanceValue));
	}

	public void FAGHHFMMNLH()
	{
		name = "Player";
		LIEBMNBIJID();
		transform.position = new Vector3(0f, 0.01f, playerBeginPositionZ);
		transform.forward = Vector3.forward;
		lastPos = transform.position;
		ANKGAGIMJNA();
	}

	private void PCPACFHNEJB()
	{
		PJJDLLAHEKF = false;
	}

	private void LGBGDPHIKPJ()
	{
		if (KJLHHDNMNBP >= (float)EPAEDNGCHLI)
		{
			FOEBANLEGGM();
		}
		else if (MAMJJPGHAMC() >= 1f)
		{
			FOEBANLEGGM();
		}
	}

	public void JIIPBJEOFAL()
	{
		FOKOEOECMHF(DEBIGLEMHED: false);
	}

	[CompilerGenerated]
	private void BEPDPJIPGAM()
	{
		Vector3 position = EPFMFLHPOAE(transform.position, transform.forward);
		transform.position = position;
		LIEBMNBIJID();
		MonoSingleton<BicycleGameManager>.IMEHFOJFKKB.KPKAJIIDBMD.OLHCDFKNBOD();
	}

	public void PJAOFEDGCPH()
	{
		LAFPFLLPCNO(DEBIGLEMHED: false);
	}

	private void CIOLIIAKGHN()
	{
		MonoSingleton<BicycleGameManager>.IMEHFOJFKKB.HEAHGBMBIPL();
		BIMLEEHBMCM.DNHKCKICKPO lCHDHKPOFMB = new BIMLEEHBMCM.DNHKCKICKPO(HOMJKCMHFCE.OEFJKLGKDEC(OGACKGJGEHE), () =>
		{
			Vector3 position = EPFMFLHPOAE(transform.position, transform.forward);
			transform.position = position;
			LIEBMNBIJID();
			MonoSingleton<BicycleGameManager>.IMEHFOJFKKB.KPKAJIIDBMD.OLHCDFKNBOD();
		}, () =>
		{
			MonoSingleton<BicycleGameManager>.IMEHFOJFKKB.FEHNKNEHFIB(() =>
			{
				MonoSingleton<BicycleGameManager>.IMEHFOJFKKB.KPKAJIIDBMD.EOAFDENDKHL();
			});
		});
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyMNGameBicycleLoadingPanel, lCHDHKPOFMB);
	}

	public void MKHCLGHBOIJ(GameObject BJHNNKFADKA, GameObject IOJPEFJHEJM, GameObject IBFMEPLFMCP)
	{
		if (!(BJHNNKFADKA == null) && !(IOJPEFJHEJM == null) && !(IBFMEPLFMCP == null))
		{
			this.BJHNNKFADKA = BJHNNKFADKA;
			this.IOJPEFJHEJM = IOJPEFJHEJM;
			this.IBFMEPLFMCP = IBFMEPLFMCP;
			PMAIMBIDBBL = BJHNNKFADKA.transform.Find("Prop");
			collider = BJHNNKFADKA.GetComponent<Collider>();
			if (collider != null)
			{
				collider.isTrigger = false;
			}
			BJHNNKFADKA.transform.SetParent(transform);
			BJHNNKFADKA.transform.MDCAEBBOIKK();
			animator_Bicycle = new EOHEDKEJNFD(BJHNNKFADKA);
			IOJPEFJHEJM.transform.SetParent(PMAIMBIDBBL ?? transform);
			IOJPEFJHEJM.transform.MDCAEBBOIKK();
			animator_Role = new EOHEDKEJNFD(IOJPEFJHEJM);
			IBFMEPLFMCP.transform.SetParent(PMAIMBIDBBL ?? transform);
			IBFMEPLFMCP.transform.MDCAEBBOIKK();
			animator_Commander = new EOHEDKEJNFD(IBFMEPLFMCP);
			LPGHBBNLIFA();
		}
	}

	private void MPOLIKAPMDG(int MAFGBGEHLBJ)
	{
		if (MAFGBGEHLBJ != 0 && !PFMMPAOOBLL)
		{
			if (OKJMMAGHLDG != 0 && MAFGBGEHLBJ != OKJMMAGHLDG)
			{
				DEKIFCFKCFO = 0;
			}
			OKJMMAGHLDG = MAFGBGEHLBJ;
			float curGameTime = MonoSingleton<BicycleGameManager>.IMEHFOJFKKB.curGameTime;
			if (curGameTime - HMHFOOBILPF <= comboInterval)
			{
				DEKIFCFKCFO++;
			}
			else
			{
				DEKIFCFKCFO = 1;
			}
			HMHFOOBILPF = curGameTime;
			HLACPLBOCMP(MAFGBGEHLBJ);
		}
	}

	private void LAFPFLLPCNO(bool DEBIGLEMHED)
	{
		if (CIMBKLOCFPL != DEBIGLEMHED)
		{
			CIMBKLOCFPL = DEBIGLEMHED;
			if (DEBIGLEMHED)
			{
				CEIIMIPKCFI = MonoSingleton<BicycleGameManager>.IMEHFOJFKKB.curGameTime;
				MPOLIKAPMDG(1);
			}
		}
	}

	private void ELJLFGLCMLK()
	{
		OPGMHPLEIFJ++;
		if (ABBAFLLAINF > 1)
		{
			ABBAFLLAINF--;
		}
		CGBMGEDJEOK.HOJGFFBKCPA(1020975);
		CIOLIIAKGHN();
		LoggerHelper.Info($"自行车翻车！翻车次数：{OPGMHPLEIFJ}，当前星级：{ABBAFLLAINF}");
	}

	private void NCLDKPNFOMF()
	{
		if (!(KJLHHDNMNBP >= (float)EPAEDNGCHLI))
		{
			uint num = 0u;
			switch (currentBalanceState)
			{
			case BFDHAAJNBBC.Best:
				num = ILJKCKHADGA;
				break;
			case BFDHAAJNBBC.Slight:
				num = EEEKGDOFAJM;
				break;
			case BFDHAAJNBBC.Severe:
				num = MDPOPDNFDOK;
				break;
			case BFDHAAJNBBC.Overturned:
				num = 0u;
				break;
			}
			KJLHHDNMNBP += (float)num * Time.deltaTime * MonoSingleton<BicycleGameManager>.IMEHFOJFKKB.timeScale;
			KJLHHDNMNBP = Math.Min(KJLHHDNMNBP, EPAEDNGCHLI);
			LoggerHelper.Info($"获得点数：{num}，总点数：{KJLHHDNMNBP}/{EPAEDNGCHLI}");
		}
	}

	public void GIOFEMKEEGL()
	{
		FOKOEOECMHF(DEBIGLEMHED: true);
	}

	public void JBLODOLGFKM()
	{
		CinemachineSmoothPath smoothPath = MonoSingleton<BicycleGameManager>.IMEHFOJFKKB.smoothPath;
		if (smoothPath == null)
		{
			return;
		}
		float pos = smoothPath.FindClosestPoint(transform.position, 0, -1, 10);
		Vector3 forward = smoothPath.EvaluateTangent(pos);
		forward.y = 0f;
		if (!(forward.magnitude < 0.01f))
		{
			forward.Normalize();
			Quaternion quaternion = Quaternion.LookRotation(forward, Vector3.up);
			Quaternion quaternion2 = Quaternion.Euler(0f, curTurnAngle, 0f);
			Quaternion quaternion3 = quaternion * quaternion2;
			if (MonoSingleton<BicycleGameManager>.IMEHFOJFKKB.curGameTime - PNENDFHAIMM < 0.1f)
			{
				transform.rotation = quaternion3;
			}
			else
			{
				transform.rotation = Quaternion.Slerp(transform.rotation, quaternion3, turnSpeed * Time.deltaTime * MonoSingleton<BicycleGameManager>.IMEHFOJFKKB.timeScale);
			}
		}
	}

	private void FLOENBHLIBE()
	{
		if (Mathf.Abs(currentBalance) >= tiltThreshold2)
		{
			if (!PJJDLLAHEKF)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(NEHBPCKMPDB.OnShowAlertText, null, HOMJKCMHFCE.OEFJKLGKDEC(NFBOLEHLCPF));
				PJJDLLAHEKF = true;
				LoggerHelper.Info($"显示翻车预警文本，平衡值：{currentBalance}");
			}
		}
		else if (PJJDLLAHEKF)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(NEHBPCKMPDB.OnHideAlertText, null, null);
			PJJDLLAHEKF = false;
		}
	}

	private void EFCJDCNPNLH(float ECJEIHDLGPN)
	{
		if (BJHNNKFADKA != null)
		{
			Vector3 localEulerAngles = BJHNNKFADKA.transform.localEulerAngles;
			localEulerAngles.z = (0f - ECJEIHDLGPN) * 0.5f;
			BJHNNKFADKA.transform.localEulerAngles = localEulerAngles;
		}
	}

	public float MAMJJPGHAMC()
	{
		CinemachineSmoothPath smoothPath = MonoSingleton<BicycleGameManager>.IMEHFOJFKKB.smoothPath;
		if (smoothPath == null)
		{
			return 0f;
		}
		if (smoothPath.PathLength <= 0f)
		{
			return 0f;
		}
		float pos = smoothPath.FindClosestPoint(transform.position, 0, -1, 10);
		return smoothPath.FromPathNativeUnits(pos, CinemachinePathBase.PositionUnits.Normalized);
	}

	private void FOEBANLEGGM()
	{
		LoggerHelper.Info($"游戏完成！总点数：{(uint)KJLHHDNMNBP}，翻车次数：{OPGMHPLEIFJ}，碰撞次数：{LNDKJNLCBFL}，最终星级：{ABBAFLLAINF}");
		MonoSingleton<BicycleGameManager>.IMEHFOJFKKB.FOEBANLEGGM((uint)KJLHHDNMNBP, ABBAFLLAINF);
	}

	private void JHKDOPPJANH(BFDHAAJNBBC AMBGPLGBIDD, BFDHAAJNBBC BLDCAGLHICC)
	{
		if (BLDCAGLHICC == BFDHAAJNBBC.Severe)
		{
			_ = 2;
		}
		if (BLDCAGLHICC == BFDHAAJNBBC.Overturned)
		{
			ELJLFGLCMLK();
		}
		if (AMBGPLGBIDD == BFDHAAJNBBC.Severe)
		{
			_ = 2;
		}
	}

	public void GENJAPLEAPK()
	{
		Singleton<KAMNEKGJGJG>.Instance?.DEKAKHNOCNA(gameObject);
		Singleton<KAMNEKGJGJG>.Instance?.DEKAKHNOCNA(gameObject);
		Singleton<KAMNEKGJGJG>.Instance?.DEKAKHNOCNA(gameObject);
	}

	private BFDHAAJNBBC OJABPIPGNFM(float IOBMBJGDDNF)
	{
		float num = Mathf.Abs(IOBMBJGDDNF);
		if (num <= tiltThreshold1)
		{
			return BFDHAAJNBBC.Best;
		}
		if (num <= tiltThreshold2)
		{
			return BFDHAAJNBBC.Slight;
		}
		if (num <= tiltThreshold3)
		{
			return BFDHAAJNBBC.Severe;
		}
		return BFDHAAJNBBC.Overturned;
	}

	public void ANKGAGIMJNA()
	{
		animator_Bicycle?.ANKGAGIMJNA();
		animator_Role?.ANKGAGIMJNA();
		animator_Commander?.ANKGAGIMJNA();
	}
}
