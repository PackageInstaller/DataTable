using System;
using System.Collections.Generic;
using Cinemachine;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.Playables;

public class EmbattleCameraController : MonoSingleton<EmbattleCameraController>
{
	[GFFHCFGPBIM]
	public delegate void JMIICBHHKNL(Vector3 OKEJNPGHLKM);

	private const float PCGKINGHEGO = 12f;

	public const float divideAngle = 30f;

	private float BCJBNJOPFAF = 30f;

	private float MBHJNKJFEFG = 45f;

	private float MEEPBPJJGMN = 20f;

	private float GAMLBCPNDMK;

	private Vector3 IEELGIJIDAL;

	private float EJIDLGFCKNF;

	private float FIAJGPHHCPA;

	private float EHNPPNAMFHD;

	private float ACGBMPKPCHK;

	private float FEOHIMJDHMJ;

	private float NKDPMNMCAED;

	private float FLFFOBIOCPG;

	private Vector3 MKEMAJFGGCH;

	private HLCPJCPAECL PGAELFOALDH;

	private CinemachineVirtualCamera AEILFKFIJHP;

	private Camera NKAPEHMHMDB;

	private Vector4 CKJBBLMGHMB;

	private LCOGONPLOLL NNJJGEJMNKL;

	private bool DPDOBDFHAAO;

	private Vector3 DFIKFMHBDAH;

	private float MBHAKHKNKBG;

	private float NIFPAGLPOIC = 0.3f;

	private Vector3 EPEIMCCGBOC;

	private bool KOKEKJAEJKP = true;

	private float ENHAEJPMOIE;

	private float EFLBHFGNMBK;

	private float GJMNOJJMJAJ;

	private float BGLEHJLCFJF;

	private float HFPGPHJPJNK = 5f;

	private float PHIKECOFBJP = 85f;

	private float OLEHKFMONGD = 1f;

	private float OJLCGKNNBPI;

	private float MGMOMCOKFMG = 360f;

	private bool EGKBFDGPIGK;

	private CameraSpaceConstraints KLCLJFDFMKH;

	private JJNCNMDDJLC KDMNOAHOOPB;

	private CameraOcclusion LDGCLGPFLEM;

	private GLPOLCCJPLN NABPJBOLMGG;

	private CustomizeCameraParam AGOJGGDPDIL;

	private float IKBDMMFMDOC;

	private CinemachineBrain MFKCCCJIMFF;

	private HNOIJIAPLAD JPAPDACHEFJ;

	private bool LIELHDMJDND = true;

	private CameraTransition BEJMGEHHEBH;

	private bool BDLLBBAGFPD;

	private Action LCDOPHNIIMF;

	private float IAAKOGJFCKJ;

	private Vector3 FKAFIANCHCE;

	private GameObject KFCFDPDGOLJ;

	private EIHDBNODNHE HENNIEJPPAN;

	public const float offsetY = 1f;

	private float COMMBPBKMDG = 0.5f;

	private bool JGONDAMCBIB;

	private bool JODAOJGCOHA;

	private Vector3 OGGGCNHPBMN;

	public float NBHMLKEGHED => BCJBNJOPFAF;

	public float FCJPGENGCEE => MBHJNKJFEFG;

	public float CBMMNJHIOLH => MEEPBPJJGMN;

	public Vector3 KKGEHCPMFDC => IEELGIJIDAL;

	public void EJJEANEGLFD(HNOIJIAPLAD DMLAAAJAFLL, Vector3 CONEILLICCH, CinemachineBlendDefinition IPGIMKCPADG, float OLHOCIJHDIF = 30f, bool IDMBFMDOMAH = false)
	{
		EJJEANEGLFD(DMLAAAJAFLL, CONEILLICCH, OLHOCIJHDIF, IDMBFMDOMAH);
		MFKCCCJIMFF.m_DefaultBlend = IPGIMKCPADG;
		JPAPDACHEFJ = DMLAAAJAFLL;
		MEDHANGILKF();
	}

	private void LCHMCMOBLNB(HNOIJIAPLAD PLIAKPIMEOB, Vector3 CONEILLICCH, bool IDMBFMDOMAH)
	{
		CONEILLICCH.y = 0f;
		NKKIJGDCLGA.LIHBLAKMENG(PLIAKPIMEOB, out var IEELGIJIDAL, out var MEEPBPJJGMN, (float)LKPKEOCIFAI.CAHFMCNKGKL.PHFIBKHDCCG, CONEILLICCH, IDMBFMDOMAH);
		this.IEELGIJIDAL = IEELGIJIDAL;
		this.MEEPBPJJGMN = MEEPBPJJGMN;
	}

	public void NPAPANEAGIO(Vector2 IGMLPMEPABC)
	{
		if (BMDPLPKEGIB() && AGOJGGDPDIL == null)
		{
			FDJFJGBEPEL();
		}
	}

	private void AILGMECNMBP()
	{
		Singleton<KOOODOBOGBA>.Instance.OPHLBDJCJNL(KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		Singleton<MessageSystemEx>.Instance.SendMessage(221055u, null);
		Singleton<MessageSystemEx>.Instance.SendMessage(662u, 0);
		HENNIEJPPAN = new EIHDBNODNHE(MBHJNKJFEFG, IKBDMMFMDOC, 0.25f, DLKCFCPAFPC.easeInSine);
		if (KFCFDPDGOLJ != null)
		{
			KFCFDPDGOLJ.SetActive(value: true);
		}
		EGKBFDGPIGK = false;
	}

	private void BIKMNCNHMFM(DNJBEJGCEKM IHIJNGMLPPK)
	{
		HENHPCKKKDG(JPAPDACHEFJ);
		HENNIEJPPAN = new EIHDBNODNHE(MBHJNKJFEFG, IKBDMMFMDOC, 0.1f, DLKCFCPAFPC.easeInSine);
	}

	private void MPPEGKLMOMF(DNJBEJGCEKM IHIJNGMLPPK)
	{
		EGKBFDGPIGK = true;
	}

	public void MKDCEAFDJGG(DNJBEJGCEKM IHIJNGMLPPK)
	{
		Vector3 dFIKFMHBDAH = (Vector3)IHIJNGMLPPK.PGLIFEADPLM;
		DPDOBDFHAAO = true;
		EPEIMCCGBOC = IEELGIJIDAL;
		MBHAKHKNKBG = 0f;
		JGONDAMCBIB = true;
		DFIKFMHBDAH = dFIKFMHBDAH;
	}

	private void MPKPLBOHPLJ(DNJBEJGCEKM IHIJNGMLPPK)
	{
		EGKBFDGPIGK = false;
		Singleton<MessageSystemEx>.Instance.SendMessage(705u, null);
	}

	public void IFHHAKAMGGF()
	{
		BCJBNJOPFAF = IAAKOGJFCKJ;
		MEEPBPJJGMN = (float)LKPKEOCIFAI.CAHFMCNKGKL.PHFIBKHDCCG;
		MLDNPDDHNDA();
	}

	public void BJBFLKCMOIG(Vector2 KPPBENJHOAO)
	{
		if (KOKEKJAEJKP && !MFKCCCJIMFF.IsBlending && !BDLLBBAGFPD)
		{
			DPDOBDFHAAO = false;
			PGAELFOALDH.BJBFLKCMOIG(NKAPEHMHMDB, KPPBENJHOAO, IEELGIJIDAL);
			KDMNOAHOOPB.KJEOFGFKKCL(IEELGIJIDAL);
		}
	}

	public override void OnDestroy()
	{
		base.OnDestroy();
		JODAOJGCOHA = false;
		PIHIBIKAMMC();
		if (EGKBFDGPIGK)
		{
			AILGMECNMBP();
			EGKBFDGPIGK = false;
		}
		if (AEILFKFIJHP != null && AEILFKFIJHP.gameObject != null)
		{
			UnityEngine.Object.Destroy(AEILFKFIJHP.gameObject);
			AEILFKFIJHP = null;
		}
		if (MFKCCCJIMFF != null)
		{
			CameraStateBlenderSettings cameraStateBlenderSettings = (CameraStateBlenderSettings)Singleton<JIHMNDGPNMF>.Instance.FLLEGILJMCA("BlendAsset/CameraStateBlenderSettings");
			MFKCCCJIMFF.m_DefaultBlend = cameraStateBlenderSettings.m_DefaultBlend;
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(cameraStateBlenderSettings);
			MFKCCCJIMFF = null;
		}
		if (BEJMGEHHEBH != null)
		{
			GameObject bJNGHCLFJAL = BEJMGEHHEBH.gameObject;
			BEJMGEHHEBH = null;
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(bJNGHCLFJAL);
		}
		LCDOPHNIIMF = null;
		NABPJBOLMGG = null;
		Singleton<MessageSystemEx>.Instance.RemoveListener(221051u, CMGNJCLHHBB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(607u, MKDCEAFDJGG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101051u, BIKMNCNHMFM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(706u, LGLPDBJFOGD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(110017u, OFBDDDMCFAB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(110001u, FHHIBBLIPOK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(110002u, JALPDDAOIMC);
		Singleton<MessageSystemEx>.Instance.RemoveListener(110003u, AOGLJAEEJFD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(110006u, MPPEGKLMOMF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(110007u, ABFJLKNDPGN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(110008u, MPKPLBOHPLJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(110004u, BHJILNNKAKF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(110005u, FKIJMAEBNHM);
	}

	private Vector3 BKMJECEBMNK(float HCKICGIGPHG, float EGGEFINGMOK, float JMLDIMPIMDI)
	{
		return -(Quaternion.Euler(HCKICGIGPHG, 0f - EGGEFINGMOK, 0f) * Vector3.forward) * JMLDIMPIMDI;
	}

	public override void Awake()
	{
		base.Awake();
		Transform transform = Camera.main.transform;
		LDGCLGPFLEM = transform.GetComponent<CameraOcclusion>();
		KLCLJFDFMKH = transform.GetComponent<CameraSpaceConstraints>();
		LDGCLGPFLEM.DLHBLAMJJOJ(null);
		PGAELFOALDH = new HLCPJCPAECL();
		KDMNOAHOOPB = new JJNCNMDDJLC();
		JODAOJGCOHA = false;
		GFGDICDBAKC();
		HFPGPHJPJNK = (float)LKPKEOCIFAI.CAHFMCNKGKL.BIPEIAEGDID[0];
		PHIKECOFBJP = (float)LKPKEOCIFAI.CAHFMCNKGKL.BIPEIAEGDID[1];
		Singleton<MessageSystemEx>.Instance.AddListener(221051u, CMGNJCLHHBB);
		Singleton<MessageSystemEx>.Instance.AddListener(607u, MKDCEAFDJGG);
		Singleton<MessageSystemEx>.Instance.AddListener(101051u, BIKMNCNHMFM);
		Singleton<MessageSystemEx>.Instance.AddListener(706u, LGLPDBJFOGD);
		Singleton<MessageSystemEx>.Instance.AddListener(110017u, OFBDDDMCFAB);
		Singleton<MessageSystemEx>.Instance.AddListener(110001u, FHHIBBLIPOK);
		Singleton<MessageSystemEx>.Instance.AddListener(110002u, JALPDDAOIMC);
		Singleton<MessageSystemEx>.Instance.AddListener(110003u, AOGLJAEEJFD);
		Singleton<MessageSystemEx>.Instance.AddListener(110006u, MPPEGKLMOMF);
		Singleton<MessageSystemEx>.Instance.AddListener(110007u, ABFJLKNDPGN);
		Singleton<MessageSystemEx>.Instance.AddListener(110008u, MPKPLBOHPLJ);
		Singleton<MessageSystemEx>.Instance.AddListener(110004u, BHJILNNKAKF);
		Singleton<MessageSystemEx>.Instance.AddListener(110005u, FKIJMAEBNHM);
	}

	public Vector3 FEFBCPLMMPJ(float MDLJCPCEJCM, float JNMGEKPDOCF)
	{
		return AJOOKCLJMAP.GHPGJAFGAKD(NKAPEHMHMDB, MDLJCPCEJCM, JNMGEKPDOCF, 0f);
	}

	private void Update()
	{
		if (AEILFKFIJHP == null || MFKCCCJIMFF.IsBlending || BDLLBBAGFPD)
		{
			return;
		}
		if (!DPDOBDFHAAO)
		{
			KDMNOAHOOPB.OKLKJLAPMGP(Time.deltaTime);
			if (KDMNOAHOOPB.BCOCNKECDPC)
			{
				MLCBIPNBJLE(this.IEELGIJIDAL + KDMNOAHOOPB.FOFAIEILAPE);
				MLDNPDDHNDA();
				if (AEILFKFIJHP != null)
				{
					if (Singleton<OGNDAJIEOHA>.Instance.OEOKGIFEJKG == 0)
					{
						Transform transform = AEILFKFIJHP.transform;
						Vector3 vector = transform.position - this.IEELGIJIDAL;
						KLCLJFDFMKH.IIJBCACEADA(transform);
						MLCBIPNBJLE(transform.position - vector);
					}
					Singleton<MessageSystemEx>.Instance.SendMessage(705u, null);
				}
			}
		}
		Singleton<IMMEAJFCEDG>.Instance.CKIPFBIEOBL(Time.deltaTime);
		if (HENNIEJPPAN != null)
		{
			HENNIEJPPAN.Update(Time.deltaTime);
			MBHJNKJFEFG = HENNIEJPPAN.IMBDBDFDNLH;
			if (HENNIEJPPAN.OGLKPEKPCIA)
			{
				HENNIEJPPAN = null;
			}
			MLDNPDDHNDA();
			return;
		}
		bool flag = false;
		if (DPDOBDFHAAO)
		{
			MBHAKHKNKBG += Time.deltaTime;
			float num = NMOGGJMEPDP.NFHLCNPONHF(Mathf.Clamp01(MBHAKHKNKBG / NIFPAGLPOIC));
			MLCBIPNBJLE(EPEIMCCGBOC + (DFIKFMHBDAH - EPEIMCCGBOC) * num);
			flag = true;
			if (MBHAKHKNKBG >= NIFPAGLPOIC)
			{
				if (JGONDAMCBIB)
				{
					JGONDAMCBIB = false;
					Singleton<MessageSystemEx>.Instance.SendMessage(221057u, true);
				}
				DPDOBDFHAAO = false;
			}
		}
		switch (NNJJGEJMNKL)
		{
		case LCOGONPLOLL.kLeftAdjust:
		case LCOGONPLOLL.kRightAdjust:
			ACGBMPKPCHK += Time.deltaTime;
			if (ACGBMPKPCHK > FIAJGPHHCPA)
			{
				BCJBNJOPFAF = GAMLBCPNDMK;
				NNJJGEJMNKL = LCOGONPLOLL.kNone;
			}
			else
			{
				float num2 = NMOGGJMEPDP.NFHLCNPONHF(ACGBMPKPCHK / FIAJGPHHCPA);
				BCJBNJOPFAF = EHNPPNAMFHD + (GAMLBCPNDMK - EHNPPNAMFHD) * num2;
			}
			flag = true;
			break;
		case LCOGONPLOLL.kRight:
			BCJBNJOPFAF -= Time.deltaTime * FEOHIMJDHMJ;
			flag = true;
			break;
		case LCOGONPLOLL.kLeft:
			BCJBNJOPFAF += Time.deltaTime * FEOHIMJDHMJ;
			flag = true;
			break;
		}
		Vector3 IEELGIJIDAL = this.IEELGIJIDAL;
		if (AEILFKFIJHP != null && PGAELFOALDH.OOOJPFKLHJD(ref IEELGIJIDAL, LHKCDPBEJFI: true, AEILFKFIJHP.transform, Time.deltaTime) && !Singleton<POIKMNKBCAF>.Instance.LMJOHLCNKHD)
		{
			MLCBIPNBJLE(IEELGIJIDAL);
			flag = true;
			Singleton<MessageSystemEx>.Instance.SendMessage(705u, null);
		}
		if (NABPJBOLMGG != null)
		{
			NABPJBOLMGG.Update(Time.deltaTime);
			MLCBIPNBJLE(NABPJBOLMGG.IMBDBDFDNLH);
			if (NABPJBOLMGG.OGLKPEKPCIA)
			{
				NABPJBOLMGG = null;
			}
			if (NNJJGEJMNKL == LCOGONPLOLL.kNone)
			{
				flag = true;
			}
		}
		if (flag)
		{
			MLDNPDDHNDA();
		}
		if (NNJJGEJMNKL != LCOGONPLOLL.kNone)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(101068u, this, BCJBNJOPFAF);
		}
	}

	public void OCHEEHEMFOP(bool IMBDBDFDNLH)
	{
		KOKEKJAEJKP = IMBDBDFDNLH;
	}

	private void MLCBIPNBJLE(Vector3 IMBDBDFDNLH)
	{
		Vector4 vector = AGOJGGDPDIL?.StageRange ?? CKJBBLMGHMB;
		float x = Mathf.Clamp(IMBDBDFDNLH.x, vector.x, vector.y);
		float z = Mathf.Clamp(IMBDBDFDNLH.z, vector.z, vector.w);
		IEELGIJIDAL = new Vector3(x, 0f, z);
	}

	private void FKIJMAEBNHM(DNJBEJGCEKM IHIJNGMLPPK)
	{
		Vector3 vector = IEELGIJIDAL + (Vector3)IHIJNGMLPPK.PGLIFEADPLM;
		float num = NKKIJGDCLGA.FLNBBLJHJOG(IEELGIJIDAL, vector);
		LNPKIAHGJGF(num / (float)LKPKEOCIFAI.CAHFMCNKGKL.KLNAICEPBEM, vector, HGBACIAFAEC: true);
	}

	public void HJJBLEHPIIF(CustomizeCameraParam BLBAOLKJKLI)
	{
		if (AGOJGGDPDIL == null)
		{
			OGGGCNHPBMN = IEELGIJIDAL;
		}
		AGOJGGDPDIL = BLBAOLKJKLI;
		HENNIEJPPAN = null;
		KDMNOAHOOPB.GGMBBFPLMHH();
		if (BLBAOLKJKLI == null)
		{
			MLCBIPNBJLE(OGGGCNHPBMN);
			MLDNPDDHNDA();
		}
		else
		{
			Vector3 vector = BKMJECEBMNK(BLBAOLKJKLI.AngleX, BLBAOLKJKLI.AngleY, BLBAOLKJKLI.Distance);
			MLCBIPNBJLE(BLBAOLKJKLI.Position - vector);
			MLDNPDDHNDA();
		}
		if (KLCLJFDFMKH != null)
		{
			KLCLJFDFMKH.enabled = BLBAOLKJKLI == null;
		}
	}

	public void HFAKDIONNPM(Vector2 KPPBENJHOAO, Vector2 JDEFCEAHPKF)
	{
		if (KOKEKJAEJKP && !MFKCCCJIMFF.IsBlending && !BDLLBBAGFPD)
		{
			IEELGIJIDAL = PGAELFOALDH.JHHKBEGIHCL(KPPBENJHOAO);
			KDMNOAHOOPB.JDENEKCOIBH(IEELGIJIDAL);
			MLCBIPNBJLE(IEELGIJIDAL);
			MLDNPDDHNDA();
			Singleton<MessageSystemEx>.Instance.SendMessage(704u, KPPBENJHOAO);
		}
	}

	private bool BMDPLPKEGIB()
	{
		return LIELHDMJDND;
	}

	public void LGLPDBJFOGD(DNJBEJGCEKM IHIJNGMLPPK)
	{
		IEELGIJIDAL = (Vector3)IHIJNGMLPPK.PGLIFEADPLM;
		MLCBIPNBJLE(IEELGIJIDAL);
		MLDNPDDHNDA();
	}

	private void GELHCKHFBNI(float EIKCADFNADP)
	{
		if (AGOJGGDPDIL == null)
		{
			DKDKJPGENOA(EIKCADFNADP);
			MLDNPDDHNDA();
			FIDIEHGJHFE();
		}
	}

	public void IAHHPJOPKEJ()
	{
		if (JODAOJGCOHA)
		{
			JODAOJGCOHA = false;
			GFGDICDBAKC();
		}
	}

	private void LEHAHMOJJLM(PlayableDirector BPNAMLNEDMJ)
	{
		if (BEJMGEHHEBH != null)
		{
			BEJMGEHHEBH.gameObject.SetActive(value: false);
		}
		BDLLBBAGFPD = false;
		LCDOPHNIIMF?.Invoke();
	}

	public void EJJEANEGLFD(HNOIJIAPLAD DMLAAAJAFLL, Vector3 CONEILLICCH, float OLHOCIJHDIF = 30f, bool IDMBFMDOMAH = false)
	{
		KOKEKJAEJKP = true;
		NKAPEHMHMDB = NKKIJGDCLGA.NKAPEHMHMDB;
		GameObject gameObject = new GameObject("EmbattleCamera");
		AEILFKFIJHP = gameObject.AddComponent<CinemachineVirtualCamera>();
		MFKCCCJIMFF = NKAPEHMHMDB.gameObject.GetComponent<CinemachineBrain>();
		if (MFKCCCJIMFF == null)
		{
			MFKCCCJIMFF = NKAPEHMHMDB.gameObject.AddComponent<CinemachineBrain>();
		}
		CameraSpaceConstraints cameraSpaceConstraints = NKAPEHMHMDB.GetComponent<CameraSpaceConstraints>();
		if (cameraSpaceConstraints == null)
		{
			cameraSpaceConstraints = NKAPEHMHMDB.gameObject.AddComponent<CameraSpaceConstraints>();
		}
		cameraSpaceConstraints.border = new List<Vector3>(16);
		PJMCJFAEDFP pJMCJFAEDFP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.CPOBJFOOOEL;
		cameraSpaceConstraints.border.AddRange(pJMCJFAEDFP.CPCJEDKOENG);
		if (KLCLJFDFMKH == null)
		{
			KLCLJFDFMKH = cameraSpaceConstraints;
		}
		if (DMLAAAJAFLL.JEJKDIPAFBO < 0.0010000000474974513)
		{
			KLCLJFDFMKH.HeightConstraints = LKPKEOCIFAI.CAHFMCNKGKL.FNMICDLAOAC;
		}
		else
		{
			KLCLJFDFMKH.HeightConstraints = DMLAAAJAFLL.JEJKDIPAFBO;
		}
		FKAFIANCHCE = IEELGIJIDAL;
		IAAKOGJFCKJ = OLHOCIJHDIF;
		HENHPCKKKDG(DMLAAAJAFLL);
		LCHMCMOBLNB(DMLAAAJAFLL, CONEILLICCH, IDMBFMDOMAH);
		ENHAEJPMOIE = (float)LKPKEOCIFAI.CAHFMCNKGKL.OOKPEGLAMKA;
		EFLBHFGNMBK = (float)LKPKEOCIFAI.CAHFMCNKGKL.BOHAMLFGPBP;
		GJMNOJJMJAJ = 1f / EFLBHFGNMBK;
		BGLEHJLCFJF = (float)LKPKEOCIFAI.CAHFMCNKGKL.ELNEIKJCCGD * 0.5f;
		EJIDLGFCKNF = (float)LKPKEOCIFAI.CAHFMCNKGKL.AOHLANMCPJI;
		LensSettings lens = NKKIJGDCLGA.BEGPBCHMPAN(NKAPEHMHMDB);
		lens.FieldOfView = (float)LKPKEOCIFAI.CAHFMCNKGKL.FIJEIDLLNMH;
		AEILFKFIJHP.m_Lens = lens;
		FIAJGPHHCPA = (float)LKPKEOCIFAI.CAHFMCNKGKL.DBHCIGDLFBG;
		FEOHIMJDHMJ = (float)LKPKEOCIFAI.CAHFMCNKGKL.NFFIMGJBOBB;
		COMMBPBKMDG = (float)LKPKEOCIFAI.CAHFMCNKGKL.GHFLHJDCHCB[0];
		CKJBBLMGHMB = pJMCJFAEDFP.LNAAEFDMLEO;
		NNJJGEJMNKL = LCOGONPLOLL.kNone;
		MLDNPDDHNDA();
		FIDIEHGJHFE();
		JPAPDACHEFJ = DMLAAAJAFLL;
		MEDHANGILKF();
	}

	public void MJBADALCAGF()
	{
		IEELGIJIDAL = FKAFIANCHCE;
		MLDNPDDHNDA();
	}

	private void BHJILNNKAKF(DNJBEJGCEKM IHIJNGMLPPK)
	{
		DKDKJPGENOA((float)IHIJNGMLPPK.PGLIFEADPLM, FCGGAGPFPCE: true);
		MLDNPDDHNDA();
		FIDIEHGJHFE();
	}

	private void HENHPCKKKDG(HNOIJIAPLAD DMLAAAJAFLL)
	{
		FNHHJLNCDCI fNHHJLNCDCI = Singleton<OGNDAJIEOHA>.Instance.FNHHJLNCDCI;
		if (fNHHJLNCDCI != null && fNHHJLNCDCI.CEJHGHDMNPM && DOIAAKIFOEE.MEADEDBENEP)
		{
			FNHHJLNCDCI.IDFCAKOPLBE iDFCAKOPLBE = Singleton<OGNDAJIEOHA>.Instance.FNHHJLNCDCI.DIOIFHDNCBH;
			MBHJNKJFEFG = iDFCAKOPLBE.NPODNNFPABF;
			NKDPMNMCAED = iDFCAKOPLBE.EDAALDENGOI;
			FLFFOBIOCPG = iDFCAKOPLBE.PMGFJMJAMEN;
			HFPGPHJPJNK = iDFCAKOPLBE.CKJKEOBCBPG;
			PHIKECOFBJP = iDFCAKOPLBE.INPPOOGDNOC;
			IKBDMMFMDOC = iDFCAKOPLBE.NPODNNFPABF;
			OJLCGKNNBPI = iDFCAKOPLBE.JDBGDGCFKLN;
			MGMOMCOKFMG = iDFCAKOPLBE.PKEAOKDFOCI;
			BCJBNJOPFAF = IAAKOGJFCKJ;
			return;
		}
		MBHJNKJFEFG = (float)LKPKEOCIFAI.CAHFMCNKGKL.ALIBCEPBKEA;
		if (!Mathf.Approximately(MBHJNKJFEFG, DOIAAKIFOEE.JJCKEGMLLEG) && DOIAAKIFOEE.JJCKEGMLLEG > 0f)
		{
			MBHJNKJFEFG = DOIAAKIFOEE.JJCKEGMLLEG;
		}
		NKDPMNMCAED = (float)LKPKEOCIFAI.CAHFMCNKGKL.HONADIKDEDD[0];
		FLFFOBIOCPG = (float)LKPKEOCIFAI.CAHFMCNKGKL.HONADIKDEDD[1];
		if (DMLAAAJAFLL.JEJKDIPAFBO > 0.0)
		{
			FLFFOBIOCPG = (float)DMLAAAJAFLL.JEJKDIPAFBO;
		}
		BCJBNJOPFAF = IAAKOGJFCKJ;
		HFPGPHJPJNK = (float)LKPKEOCIFAI.CAHFMCNKGKL.BIPEIAEGDID[0];
		PHIKECOFBJP = (float)LKPKEOCIFAI.CAHFMCNKGKL.BIPEIAEGDID[1];
		IKBDMMFMDOC = DOIAAKIFOEE.JJCKEGMLLEG;
		OJLCGKNNBPI = 0f;
		MGMOMCOKFMG = 360f;
	}

	private void MEDHANGILKF()
	{
		OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(JPAPDACHEFJ.BJHIGAPDGBP, NOFFPLPFIDD: false);
		bool flag = oJKLJBHFLLF == null || oJKLJBHFLLF.IGAHIEELFOG <= 0;
		LIELHDMJDND = !JPAPDACHEFJ.IBNFNEBOHML || (JPAPDACHEFJ.IBNFNEBOHML && !flag);
	}

	private void MLDNPDDHNDA()
	{
		if (AEILFKFIJHP != null)
		{
			float mBHJNKJFEFG = AGOJGGDPDIL?.AngleX ?? MBHJNKJFEFG;
			float bCJBNJOPFAF = AGOJGGDPDIL?.AngleY ?? BCJBNJOPFAF;
			float mEEPBPJJGMN = AGOJGGDPDIL?.Distance ?? MEEPBPJJGMN;
			MKEMAJFGGCH = NKKIJGDCLGA.BFGLGPOPCIE(AEILFKFIJHP.transform, IEELGIJIDAL, mBHJNKJFEFG, bCJBNJOPFAF, mEEPBPJJGMN, COMMBPBKMDG, 1f);
		}
	}

	public void OFBDDDMCFAB(DNJBEJGCEKM IHIJNGMLPPK)
	{
		Vector3 vector = (Vector3)IHIJNGMLPPK.PGLIFEADPLM;
		float num = NKKIJGDCLGA.FLNBBLJHJOG(IEELGIJIDAL, vector);
		float num2 = (float)IHIJNGMLPPK.NGKDJOAJPGD;
		LNPKIAHGJGF(num / num2, vector, HGBACIAFAEC: true);
	}

	private void DKDKJPGENOA(float EIKCADFNADP, bool FCGGAGPFPCE = false)
	{
		if (!Singleton<POIKMNKBCAF>.Instance.LMJOHLCNKHD && KOKEKJAEJKP && !BDLLBBAGFPD && (FCGGAGPFPCE || !(Singleton<KCKFAOPPOGK>.Instance.MHONLICDDJJ != null) || Singleton<KCKFAOPPOGK>.Instance.MHONLICDDJJ.IHLGGKCOBDF))
		{
			DPDOBDFHAAO = false;
			MEEPBPJJGMN = Mathf.Clamp(MEEPBPJJGMN - EIKCADFNADP * EJIDLGFCKNF, NKDPMNMCAED, FLFFOBIOCPG);
		}
	}

	public void FIDIEHGJHFE()
	{
		LDGCLGPFLEM.FIDIEHGJHFE(DOPNDNCHIAB: true);
	}

	private void PIHIBIKAMMC()
	{
		Singleton<KCKFAOPPOGK>.Instance.NEJDFHJHFGB -= GELHCKHFBNI;
		Singleton<KCKFAOPPOGK>.Instance.DBNCFEEOGDP -= NPAPANEAGIO;
		Singleton<KCKFAOPPOGK>.Instance.MGGPHFKEMJO -= GJJIDDNKKEG;
		Singleton<KCKFAOPPOGK>.Instance.LMHNAJHJAHH -= DFCKMEOENDK;
		Singleton<KCKFAOPPOGK>.Instance.KEODKKCHOLO -= BJDONDKDIMH;
		Singleton<KCKFAOPPOGK>.Instance.GKFKNEJDNNC -= IHEEMFMFCPH;
		Singleton<KCKFAOPPOGK>.Instance.CKCABIBMEJP -= NEAHHJGHFOO;
	}

	private void JALPDDAOIMC(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (KOKEKJAEJKP && !MFKCCCJIMFF.IsBlending && !BDLLBBAGFPD)
		{
			Vector2 mAFGBGEHLBJ = (Vector2)IHIJNGMLPPK.PGLIFEADPLM;
			MLCBIPNBJLE(PGAELFOALDH.CLCCMFOBNME(mAFGBGEHLBJ));
			KDMNOAHOOPB.JDENEKCOIBH(IEELGIJIDAL);
			MLCBIPNBJLE(IEELGIJIDAL);
			MLDNPDDHNDA();
			Singleton<MessageSystemEx>.Instance.SendMessage(704u, Vector2.zero);
		}
	}

	public void AKACFDCEELM()
	{
		if (!JODAOJGCOHA)
		{
			PIHIBIKAMMC();
			JODAOJGCOHA = true;
		}
	}

	private void CMGNJCLHHBB(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (DPDOBDFHAAO)
		{
			return;
		}
		bool flag = (bool)IHIJNGMLPPK.PGLIFEADPLM;
		if ((bool)IHIJNGMLPPK.NGKDJOAJPGD)
		{
			if (flag)
			{
				NNJJGEJMNKL = LCOGONPLOLL.kLeft;
			}
			else
			{
				NNJJGEJMNKL = LCOGONPLOLL.kRight;
			}
			return;
		}
		if (flag)
		{
			NNJJGEJMNKL = LCOGONPLOLL.kLeftAdjust;
			GAMLBCPNDMK = Mathf.Ceil(BCJBNJOPFAF / 30f) * 30f;
		}
		else
		{
			NNJJGEJMNKL = LCOGONPLOLL.kRightAdjust;
			GAMLBCPNDMK = Mathf.Floor(BCJBNJOPFAF / 30f) * 30f;
		}
		ACGBMPKPCHK = 0f;
		EHNPPNAMFHD = BCJBNJOPFAF;
	}

	private void GFGDICDBAKC()
	{
		Singleton<KCKFAOPPOGK>.Instance.NEJDFHJHFGB += GELHCKHFBNI;
		Singleton<KCKFAOPPOGK>.Instance.DBNCFEEOGDP += NPAPANEAGIO;
		Singleton<KCKFAOPPOGK>.Instance.MGGPHFKEMJO += GJJIDDNKKEG;
		Singleton<KCKFAOPPOGK>.Instance.LMHNAJHJAHH += DFCKMEOENDK;
		Singleton<KCKFAOPPOGK>.Instance.KEODKKCHOLO += BJDONDKDIMH;
		Singleton<KCKFAOPPOGK>.Instance.GKFKNEJDNNC += IHEEMFMFCPH;
		Singleton<KCKFAOPPOGK>.Instance.CKCABIBMEJP += NEAHHJGHFOO;
	}

	private void IHEEMFMFCPH(float DLGKCNPIMMD, float EIKCADFNADP)
	{
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL(KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		if (mCCHHLJGDBF == null || mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG == 13)
		{
			DKDKJPGENOA(EIKCADFNADP);
			if (EGKBFDGPIGK)
			{
				BCJBNJOPFAF -= DLGKCNPIMMD;
			}
			MLDNPDDHNDA();
			FIDIEHGJHFE();
		}
	}

	public void DFCKMEOENDK(Vector2 IGMLPMEPABC)
	{
		AILGMECNMBP();
		Singleton<MessageSystemEx>.Instance.SendMessage(705u, null);
	}

	private void FHHIBBLIPOK(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (KOKEKJAEJKP && !MFKCCCJIMFF.IsBlending && !BDLLBBAGFPD)
		{
			DPDOBDFHAAO = false;
			PGAELFOALDH.FPCFHDCJEIK(NKAPEHMHMDB, IEELGIJIDAL);
			KDMNOAHOOPB.KJEOFGFKKCL(IEELGIJIDAL);
		}
	}

	private void AOGLJAEEJFD(DNJBEJGCEKM IHIJNGMLPPK)
	{
		DPDOBDFHAAO = false;
		KDMNOAHOOPB.GFFHAFOLHHM(0.3f);
		Singleton<MessageSystemEx>.Instance.SendMessage(705u, Vector2.zero);
	}

	private void FDJFJGBEPEL()
	{
		KFCFDPDGOLJ = GameObject.Find("ComChrChangeDialog(Clone)");
		HENNIEJPPAN = null;
		KCNALCBOMGF kCNALCBOMGF = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<KCNALCBOMGF>(LODPNJFOIBN.UIEmbattlePanel, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		if (kCNALCBOMGF != null)
		{
			kCNALCBOMGF.JIMBEGHOAAG = false;
		}
		Singleton<KOOODOBOGBA>.Instance.CLPBJIOPGGC(KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		Singleton<MessageSystemEx>.Instance.SendMessage(661u, 0);
		EGKBFDGPIGK = true;
	}

	private void NEAHHJGHFOO()
	{
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL(KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		if (mCCHHLJGDBF == null || mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG == 13)
		{
			AILGMECNMBP();
		}
	}

	public void GJJIDDNKKEG(Vector2 KPPBENJHOAO, Vector2 JDEFCEAHPKF)
	{
		if (!BMDPLPKEGIB() || AGOJGGDPDIL != null)
		{
			AILGMECNMBP();
			return;
		}
		float num = 1f;
		Vector2 vector = PGAELFOALDH.GMMOLLLLLEC(MBHJNKJFEFG, BCJBNJOPFAF, JDEFCEAHPKF * num, HFPGPHJPJNK, PHIKECOFBJP, OJLCGKNNBPI, MGMOMCOKFMG);
		MBHJNKJFEFG = vector.x;
		BCJBNJOPFAF = vector.y;
		MLDNPDDHNDA();
	}

	public void JEDMLNAMCIJ(HNOIJIAPLAD PLIAKPIMEOB, Vector3 CONEILLICCH, float DHGMFPJDFNG, Action<string> PDDPAHFPPEC, Action EFAHEELDOFD)
	{
		LCDOPHNIIMF = EFAHEELDOFD;
		if (BEJMGEHHEBH == null)
		{
			GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.NCMNDICMHNH("BlendAsset/CameraTransition");
			gameObject.SetActive(value: false);
			BEJMGEHHEBH = gameObject.GetComponent<CameraTransition>();
			BEJMGEHHEBH.NHKKKPFMEKI(MFKCCCJIMFF);
			BEJMGEHHEBH.director.stopped += LEHAHMOJJLM;
			BEJMGEHHEBH.onEvent = PDDPAHFPPEC;
		}
		BEJMGEHHEBH.NKNNCJMEECE(DIPJDBGMACN: true, AEILFKFIJHP);
		BCJBNJOPFAF = DHGMFPJDFNG;
		LCHMCMOBLNB(PLIAKPIMEOB, CONEILLICCH, IDMBFMDOMAH: false);
		MLDNPDDHNDA();
		BEJMGEHHEBH.NKNNCJMEECE(DIPJDBGMACN: false, AEILFKFIJHP);
		BEJMGEHHEBH.gameObject.SetActive(value: true);
		BDLLBBAGFPD = true;
	}

	protected void LNPKIAHGJGF(float MKLGCENPBKL, Vector3 OPADFCOKLIM, bool HGBACIAFAEC = false)
	{
		NCNLJOAEJGK nCNLJOAEJGK = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.KEAOCKHLLPJ().HENIFNGPLIL(OPADFCOKLIM);
		OPADFCOKLIM.y = nCNLJOAEJGK.KLCPEBDGJAM.AEGDKGKFIEC();
		if (nCNLJOAEJGK.BEKHOLNEJPB && !HGBACIAFAEC)
		{
			float num = (OEOECJDKKGM.FHONLPNJDHA.AEGDKGKFIEC() + 0.5f) / Mathf.Tan(MBHJNKJFEFG * ((float)Math.PI / 180f));
			float f = (0f - BCJBNJOPFAF) * ((float)Math.PI / 180f);
			OPADFCOKLIM.x += Mathf.Sin(f) * num;
			OPADFCOKLIM.z += Mathf.Cos(f) * num;
		}
		OPADFCOKLIM.x = Mathf.Clamp(OPADFCOKLIM.x, CKJBBLMGHMB.x, CKJBBLMGHMB.y);
		OPADFCOKLIM.z = Mathf.Clamp(OPADFCOKLIM.z, CKJBBLMGHMB.z, CKJBBLMGHMB.w);
		NABPJBOLMGG = new GLPOLCCJPLN(IEELGIJIDAL, OPADFCOKLIM, MKLGCENPBKL);
	}

	private void BJDONDKDIMH()
	{
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL(KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		if (mCCHHLJGDBF == null || mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG == 13)
		{
			FDJFJGBEPEL();
		}
	}

	public void EDGPPNINPBK(uint OGCDMPENHOI)
	{
		DPDOBDFHAAO = true;
		EPEIMCCGBOC = IEELGIJIDAL;
		MBHAKHKNKBG = 0f;
		DFIKFMHBDAH = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE(OGCDMPENHOI).DNDDFBCEICN;
	}

	public void IFCJOCBBOOK(Vector2 KPPBENJHOAO)
	{
		DPDOBDFHAAO = false;
		KDMNOAHOOPB.GFFHAFOLHHM(0.3f);
		Singleton<MessageSystemEx>.Instance.SendMessage(705u, KPPBENJHOAO);
	}

	public void AMJILNONJIP(bool OCIDBBHAIGP, bool NMBFAHLNFFF)
	{
		if (NMBFAHLNFFF)
		{
			if (OCIDBBHAIGP)
			{
				NNJJGEJMNKL = LCOGONPLOLL.kLeft;
			}
			else
			{
				NNJJGEJMNKL = LCOGONPLOLL.kRight;
			}
		}
		else if (NNJJGEJMNKL != LCOGONPLOLL.kNone)
		{
			if (OCIDBBHAIGP)
			{
				NNJJGEJMNKL = LCOGONPLOLL.kLeftAdjust;
				GAMLBCPNDMK = Mathf.Ceil(BCJBNJOPFAF / 30f) * 30f;
			}
			else
			{
				NNJJGEJMNKL = LCOGONPLOLL.kRightAdjust;
				GAMLBCPNDMK = Mathf.Floor(BCJBNJOPFAF / 30f) * 30f;
			}
			ACGBMPKPCHK = 0f;
			EHNPPNAMFHD = BCJBNJOPFAF;
		}
	}

	private void ABFJLKNDPGN(DNJBEJGCEKM IHIJNGMLPPK)
	{
		Vector2 vector = PGAELFOALDH.GMMOLLLLLEC(MBHJNKJFEFG, BCJBNJOPFAF, (Vector2)IHIJNGMLPPK.PGLIFEADPLM * 6f, HFPGPHJPJNK, PHIKECOFBJP, OJLCGKNNBPI, MGMOMCOKFMG);
		MBHJNKJFEFG = vector.x;
		BCJBNJOPFAF = vector.y;
		MLDNPDDHNDA();
	}
}
