using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Lobby.World.Furniture;
using UnityEngine;

public class StickerWall : MonoBehaviour
{
	private enum LPJFLFHJNIJ
	{
		None,
		Creating,
		Created
	}

	public enum LOPEHHEBDFN
	{
		Green = 3,
		Red = 4,
		Normal = 1,
		Disable = 0
	}

	[CompilerGenerated]
	private sealed class DLAGOFHDLOB
	{
		public int index;

		public List<uint> stickerDatas;

		public StickerWall _003C_003E4__this;

		public Action callback;

		public Dictionary<int, uint> diyIndexKeyDict;

		public uint _furnitureId;

		public bool isFirstCreat;

		public DLAGOFHDLOB()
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

		internal void IHLOPDHDGFI(object o)
		{
			if (index >= stickerDatas.Count)
			{
				_003C_003E4__this.DEBOPDNCEAL.CMDIPCEEPHO();
				callback?.Invoke();
				return;
			}
			diyIndexKeyDict.TryGetValue(index, out var value);
			uint oKLMMJLPKMO = stickerDatas.get_Item(index);
			ushort num = CKGOHEAIACG.POALKEHOKEK(oKLMMJLPKMO);
			IHLIMPKMAMA dataById = LKPKEOCIFAI.JHDPPJJBEMI.GetDataById(num);
			bool flag = _furnitureId == 10115;
			StickerClickDragItem stickerClickDragItem = null;
			if (index < _003C_003E4__this.transform.childCount)
			{
				stickerClickDragItem = _003C_003E4__this.transform.GetChild(index).GetComponent<StickerClickDragItem>();
				if (stickerClickDragItem != null)
				{
					_003C_003E4__this.BMBIMJOOCLJ(stickerClickDragItem, dataById, flag);
				}
				else
				{
					stickerClickDragItem = _003C_003E4__this.PFLJANHLFAG(dataById, flag, !isFirstCreat, value);
				}
			}
			else
			{
				stickerClickDragItem = _003C_003E4__this.PFLJANHLFAG(dataById, flag, !isFirstCreat, value);
			}
			if (stickerClickDragItem != null)
			{
				CKGOHEAIACG.OHPNPCKCCGG(oKLMMJLPKMO, _003C_003E4__this.JGPFNBLEMEG, flag, ref _003C_003E4__this.HIIPBOHCHGN);
				stickerClickDragItem.transform.localPosition = _003C_003E4__this.CMBOJGCHEPD(_003C_003E4__this.HIIPBOHCHGN);
				float lLKOLAIIBDB = (float)(int)CKGOHEAIACG.AJDEBIJLBLE(oKLMMJLPKMO) * 3f;
				if (stickerClickDragItem.IKFKMEDHPLI.PAPJDGEPNMB == 2)
				{
					stickerClickDragItem.KBJPFDFPJAE(lLKOLAIIBDB);
				}
				else
				{
					stickerClickDragItem.LDDAGPILMGO(lLKOLAIIBDB);
				}
				stickerClickDragItem.MCLOAIMNGJG();
				if (CKGOHEAIACG.CMDOKBJCAHA(oKLMMJLPKMO))
				{
					stickerClickDragItem.LLEMFCMBEJC();
				}
				stickerClickDragItem.AOJJHIILIGN(!isFirstCreat);
			}
			index++;
		}
	}

	private readonly List<StickerClickDragItem> LACBBDFIDDE = new List<StickerClickDragItem>();

	private IDisposable DJJCMKDHFGP;

	private bool PEDHKHFKGJJ;

	private readonly List<int> CNBNJOEGALK = new List<int>();

	private Vector3 GPDCDHFENKO;

	private Vector3 AKHAACFCJMF;

	private Vector3 EHMDFFKDBHG;

	private LPJFLFHJNIJ AJKDDLKKNDN;

	private Action DDMJDNFPCKB;

	private Func<bool> DOEIKFDDBFP;

	private int JGPFNBLEMEG;

	private int JADCLJAJPOO;

	[SerializeField]
	private Vector2 _gridSize;

	[SerializeField]
	private Vector2 _spacing;

	private List<Vector4> EMCECBJOGAK = new List<Vector4>();

	[SerializeField]
	private Vector3 originScale;

	private Dictionary<uint, StickerClickDragItem> IIEMJKEDFMK = new Dictionary<uint, StickerClickDragItem>();

	private List<uint> MHCENDNCGIC = new List<uint>();

	private Transform BOGJLNHDLLA;

	private Material BCAABPBOPMK;

	private bool INPDNGMBEJC;

	[CompilerGenerated]
	private uint BLNACIOMDMO__BackingField;

	private List<int> HIIPBOHCHGN = new List<int>();

	private AJKNCHEJGEA DEBOPDNCEAL;

	private const string LJFNLNAHINI = "Assets/ArtsResource/Scene/InteractItem/Aimo_room/Furniture/Materials/{0}.mat";

	public static float _dragItemPosZSpace = 0.0001f;

	public static float _dragItemPosZStart = 0.11f;

	private const string BNDBDHENMKF = "Assets/ArtsResource/Scene/InteractItem/Aimo_room/Furniture/Lobby_CustomWall_magnet_1.prefab";

	private const string MKIFAEFBJOG = "Assets/ArtsResource/Scene/InteractItem/Aimo_room/Furniture/Lobby_Public_magnetA.prefab";

	private const string NELAADJDHFM = "Assets/ArtsResource/Scene/InteractItem/Aimo_room/Furniture/Lobby_Public_magnetB.prefab";

	private const string CLFLADGCMGA = "Assets/ArtsResource/Scene/InteractItem/Aimo_room/Ornament/{0}.prefab";

	public bool CPIMAJLHEIL
	{
		get
		{
			if (BOGJLNHDLLA != null)
			{
				if (!PEDHKHFKGJJ)
				{
					return IIEMJKEDFMK.Count == Singleton<EFGLCGLPMEC>.Instance.CCEHDGGKLHE(FCPGFIFHLFO).Count;
				}
				return true;
			}
			return false;
		}
	}

	public Vector2 CFDNPCDMCCJ => HDPDHEEPPCE.MHPACOAEGAP(JGPFNBLEMEG, JADCLJAJPOO, _gridSize, _spacing);

	public Vector2 MHPACOAEGAP => _gridSize;

	public Vector2 BDLCFMBLHMN => _spacing;

	public Vector3 JOHLPFIKFCF => originScale;

	public uint FCPGFIFHLFO
	{
		[CompilerGenerated]
		get
		{
			return BLNACIOMDMO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BLNACIOMDMO__BackingField = value;
		}
	}

	private bool KFKFBMIJCDI => FCPGFIFHLFO == 10115;

	public void NJALDOHKJOP()
	{
		if (!Singleton<EFGLCGLPMEC>.Instance.ACGEAMPAPOJ(FCPGFIFHLFO))
		{
			List<uint> list = Singleton<EFGLCGLPMEC>.Instance.CCEHDGGKLHE(FCPGFIFHLFO);
			Dictionary<int, uint> eHOJMDFBEBP = Singleton<EFGLCGLPMEC>.Instance.DAKFGJNLEMJ(FCPGFIFHLFO);
			if (list != null)
			{
				BHBBNHFOFGN(FCPGFIFHLFO, list, eHOJMDFBEBP, POFJCOOKJGE: true);
			}
			AEPHKJEPMDL(Singleton<EFGLCGLPMEC>.Instance.DKPJKOJKKOA(FCPGFIFHLFO));
			Singleton<EFGLCGLPMEC>.Instance.JFBNEPNCBDE(FCPGFIFHLFO, this);
		}
	}

	private void Start()
	{
		for (int i = 0; i < transform.childCount; i++)
		{
			Animator componentInChildren = transform.GetChild(i).GetComponentInChildren<Animator>();
			if (componentInChildren != null)
			{
				componentInChildren.SetInteger("Action", 1);
			}
		}
		BOGJLNHDLLA = new GameObject("_dragItemParent").transform;
		BOGJLNHDLLA.SetParent(transform);
		BOGJLNHDLLA.transform.localScale = Vector3.one;
		BOGJLNHDLLA.transform.localPosition = Vector3.zero;
		BOGJLNHDLLA.transform.localRotation = Quaternion.Euler(Vector3.zero);
		BOGJLNHDLLA.PLEEIGGKEIJ<BoxCollider>().enabled = false;
		FCPGFIFHLFO = GetComponentInParent<FurnitureBinding>().furnitureId;
		FHOHKHLGAMM();
		NJALDOHKJOP();
	}

	public StickerClickDragItem CGFCACLPGKN(IHLIMPKMAMA DMLAAAJAFLL, uint FODFCDFMHCG, Transform NMMILDIJDLE)
	{
		GameObject gameObject = PJLBBHBKOEA(DMLAAAJAFLL, KFKFBMIJCDI);
		if (gameObject == null)
		{
			return null;
		}
		try
		{
			Vector3 localScale = gameObject.transform.localScale;
			gameObject.transform.SetParent(NMMILDIJDLE, worldPositionStays: false);
			gameObject.transform.localScale = localScale;
			gameObject.transform.localRotation = Quaternion.identity;
			StickerClickDragItem stickerClickDragItem = gameObject.GetComponent<StickerClickDragItem>();
			if (stickerClickDragItem == null)
			{
				stickerClickDragItem = gameObject.AddComponent<StickerClickDragItem>();
			}
			stickerClickDragItem.LPGHBBNLIFA(DMLAAAJAFLL, KFKFBMIJCDI, LIHKPFGEKCB: false, FODFCDFMHCG);
			stickerClickDragItem.JCDBOJLIDBB();
			stickerClickDragItem.ONBGKENIMBD();
			stickerClickDragItem.AOJJHIILIGN(JLDANEKNAAH: true);
			return stickerClickDragItem;
		}
		catch
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
			throw;
		}
	}

	public void LKAOLHKLGCB()
	{
		foreach (KeyValuePair<uint, StickerClickDragItem> item in IIEMJKEDFMK)
		{
			try
			{
				if (item.Value != null)
				{
					if (item.Value.OKLIOBFOMNI)
					{
						item.Value.IJDLJALCAIJ();
					}
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item.Value.gameObject);
				}
			}
			catch (Exception value)
			{
				Console.WriteLine(value);
			}
		}
		IIEMJKEDFMK.Clear();
		MHCENDNCGIC.Clear();
		Singleton<EFGLCGLPMEC>.Instance.MCMAOJFLNDA(FCPGFIFHLFO);
	}

	public List<int> JNJGIJOGCCP(Vector3 JIHAKLJLEHM, StickerClickDragItem GMMNDJBNBNA)
	{
		CNBNJOEGALK.Clear();
		uint num = GMMNDJBNBNA.KIOGICOKJEK;
		uint num2 = GMMNDJBNBNA.OKDGMCINKEF;
		Vector2 vector = _gridSize / 100f;
		Vector2 vector2 = _spacing / 100f;
		Vector2 vector3 = vector + vector2;
		GPDCDHFENKO.Set(JIHAKLJLEHM.x - ((float)(num - 1) * vector3.x + vector.x + vector2.x) / 2f, JIHAKLJLEHM.y - ((float)(num2 - 1) * vector3.y + vector.y + vector2.x) / 2f, 0f);
		AKHAACFCJMF.Set(JIHAKLJLEHM.x + ((float)(num - 1) * vector3.x + vector.x + vector2.y) / 2f, JIHAKLJLEHM.y + ((float)(num2 - 1) * vector3.y + vector.y + vector2.y) / 2f, 0f);
		Vector2 vector4 = new Vector2(vector3.x * (float)JGPFNBLEMEG - vector2.x, vector3.y * (float)JADCLJAJPOO - vector2.y);
		for (int i = 0; i < JADCLJAJPOO; i++)
		{
			for (int j = 0; j < JGPFNBLEMEG; j++)
			{
				EHMDFFKDBHG = new Vector2((float)j * vector3.x + vector.x / 2f, (float)i * vector3.y + vector.y / 2f) - vector4 / 2f;
				EHMDFFKDBHG *= -1f;
				if (EHMDFFKDBHG.x <= AKHAACFCJMF.x && EHMDFFKDBHG.x >= GPDCDHFENKO.x && EHMDFFKDBHG.y <= AKHAACFCJMF.y && EHMDFFKDBHG.y >= GPDCDHFENKO.y)
				{
					CNBNJOEGALK.Add(j + JGPFNBLEMEG * i);
				}
			}
		}
		return CNBNJOEGALK;
	}

	public void PCJPBHDMCNE(Action JJKNCOLEFOO, Func<bool> CHFFEEOPFGE = null)
	{
		DDMJDNFPCKB = JJKNCOLEFOO;
		DOEIKFDDBFP = CHFFEEOPFGE;
		if (AJKDDLKKNDN == LPJFLFHJNIJ.Created)
		{
			EMCECBJOGAK.Clear();
			DDMJDNFPCKB = null;
			DOEIKFDDBFP = null;
			JJKNCOLEFOO?.Invoke();
		}
		else
		{
			if (AJKDDLKKNDN == LPJFLFHJNIJ.Creating)
			{
				return;
			}
			AJKDDLKKNDN = LPJFLFHJNIJ.Creating;
			EMCECBJOGAK.Clear();
			BoxCollider boxCollider = BOGJLNHDLLA.PLEEIGGKEIJ<BoxCollider>();
			BOGJLNHDLLA.gameObject.layer = KBEBLHEANKM.EPIMNDFOBJG;
			boxCollider.size = new Vector3(7f, 4f, JOHLPFIKFCF.z * 1.2f);
			boxCollider.enabled = false;
			CKGOHEAIACG.ALBLIHMLBJJ(JGPFNBLEMEG, JADCLJAJPOO, _gridSize, _spacing, transform, () =>
			{
				if (!(this == null))
				{
					AJKDDLKKNDN = LPJFLFHJNIJ.Created;
					Action dDMJDNFPCKB = DDMJDNFPCKB;
					DDMJDNFPCKB = null;
					DOEIKFDDBFP = null;
					dDMJDNFPCKB?.Invoke();
				}
			}, () => this != null && AJKDDLKKNDN == LPJFLFHJNIJ.Created && (DOEIKFDDBFP == null || DOEIKFDDBFP()));
		}
	}

	public void HACILHOMKHL(int GNGJHBFEKMI, LOPEHHEBDFN MCCHMMOGJOO)
	{
		if (transform.childCount > GNGJHBFEKMI)
		{
			Transform child = transform.GetChild(GNGJHBFEKMI);
			HACILHOMKHL(child, MCCHMMOGJOO);
		}
	}

	private GameObject EBJFIFGLIDH(uint IHCHOJFOAAJ)
	{
		AIGPGMOFHLN dataById = LKPKEOCIFAI.DAMPFBEGHME.GetDataById(IHCHOJFOAAJ);
		FPKJKNCBJOL dataById2 = LKPKEOCIFAI.NBKCLOPILAE.GetDataById(dataById.AJKLCLDAEGD, ignoreEmpty: true);
		string lJOKKHADJFE = $"Assets/ArtsResource/Scene/InteractItem/Aimo_room/Ornament/{dataById.DMLMEKCKICG}.prefab";
		if (dataById2 == null)
		{
			return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
		}
		bool flag = Singleton<AccountNetCmdHandler>.Instance.INKHHLBJPNH() == CKAPHICAFCE.Female;
		lJOKKHADJFE = $"Assets/ArtsResource/Scene/InteractItem/Aimo_room/Ornament/{(flag ? dataById2.JJFOMLMDIKM : dataById2.KLDCPADPDLH)}.prefab";
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
	}

	public void AEPHKJEPMDL(uint IACBOPKHPAB)
	{
		if (INPDNGMBEJC)
		{
			if (IACBOPKHPAB == 0)
			{
				IACBOPKHPAB = 1u;
			}
			EJMJEEIHKKG dataById = LKPKEOCIFAI.HFPBGIKHJCB.GetDataById(IACBOPKHPAB, ignoreEmpty: true);
			if (dataById != null)
			{
				FBOBIBIEIMN(dataById.PAPJDGEPNMB);
			}
		}
	}

	public List<uint> MKJGEFDBGBP()
	{
		return MHCENDNCGIC;
	}

	private void AAHAGPBBCLB()
	{
		DJJCMKDHFGP?.Dispose();
		DJJCMKDHFGP = null;
		foreach (StickerClickDragItem item in LACBBDFIDDE)
		{
			if (item != null)
			{
				item.IJDLJALCAIJ();
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item.gameObject);
			}
		}
		LACBBDFIDDE.Clear();
		PEDHKHFKGJJ = false;
	}

	public void KFANEAJHHFD()
	{
		List<uint> list = Singleton<EFGLCGLPMEC>.Instance.CCEHDGGKLHE(FCPGFIFHLFO);
		Dictionary<int, uint> eHOJMDFBEBP = Singleton<EFGLCGLPMEC>.Instance.DAKFGJNLEMJ(FCPGFIFHLFO);
		if (list != null)
		{
			BHBBNHFOFGN(FCPGFIFHLFO, list, eHOJMDFBEBP, POFJCOOKJGE: true);
		}
	}

	private void BAPGMNGMGOE(Transform NFKHJLMDJOF)
	{
		NFKHJLMDJOF.SetParent(BOGJLNHDLLA);
		Vector3 localPosition = NFKHJLMDJOF.localPosition;
		localPosition.z = _dragItemPosZStart + (float)BOGJLNHDLLA.childCount * _dragItemPosZSpace;
		NFKHJLMDJOF.localPosition = localPosition;
		NFKHJLMDJOF.localRotation = Quaternion.identity;
	}

	public void AFEEOBPBGOD()
	{
		BOGJLNHDLLA.GetComponent<BoxCollider>().enabled = false;
		for (int i = 0; i < transform.childCount; i++)
		{
			Transform child = transform.GetChild(i);
			if (child != BOGJLNHDLLA)
			{
				child.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
	}

	public void HACILHOMKHL(List<int> CJGGMGEDAPJ, LOPEHHEBDFN MCCHMMOGJOO)
	{
		for (int i = 0; i < transform.childCount; i++)
		{
			if (CJGGMGEDAPJ.Contains(i))
			{
				Transform child = transform.GetChild(i);
				HACILHOMKHL(child, MCCHMMOGJOO);
			}
		}
	}

	private void BMBIMJOOCLJ(StickerClickDragItem LLHNKPIPAOL, IHLIMPKMAMA DMLAAAJAFLL, bool JDJBEMGJKHG)
	{
		LLHNKPIPAOL.LPGHBBNLIFA(DMLAAAJAFLL, JDJBEMGJKHG, LIHKPFGEKCB: true);
		LLHNKPIPAOL.JCDBOJLIDBB();
		BJHOLFBKFGA(LLHNKPIPAOL.FHIOIPCEOKC, LLHNKPIPAOL);
		BAPGMNGMGOE(LLHNKPIPAOL.transform);
		LLHNKPIPAOL.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	private GameObject PJLBBHBKOEA(IHLIMPKMAMA DMLAAAJAFLL, bool JDJBEMGJKHG, bool ILGNDEALOFO = true)
	{
		GameObject gameObject;
		if (DMLAAAJAFLL.PAPJDGEPNMB == 2)
		{
			gameObject = EBJFIFGLIDH(DMLAAAJAFLL.HGPIFEECAEE);
			gameObject.transform.localRotation = Quaternion.Euler(new Vector3(0f, 0f, 0f));
			gameObject.transform.localScale = Vector3.one;
		}
		else
		{
			if (!JDJBEMGJKHG)
			{
				uint num = DMLAAAJAFLL.LGANBHGNEGN;
				gameObject = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD("Assets/ArtsResource/Scene/InteractItem/Aimo_room/Furniture/Lobby_CustomWall_magnet_1.prefab");
				gameObject.transform.rotation = Quaternion.Euler(new Vector3(0f, 90f, 0f));
				float x = _gridSize.x;
				float num2 = _gridSize.x * (float)num + _spacing.x * (float)(num - 1);
				float num3 = 1f / x * num2;
				gameObject.transform.localScale = new Vector3(num3 * Mathf.Sqrt(2f) / 2f, num3 * Mathf.Sqrt(2f) / 2f, 1f);
			}
			else
			{
				uint num4 = DMLAAAJAFLL.LGANBHGNEGN;
				gameObject = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD((num4 > 1) ? "Assets/ArtsResource/Scene/InteractItem/Aimo_room/Furniture/Lobby_Public_magnetB.prefab" : "Assets/ArtsResource/Scene/InteractItem/Aimo_room/Furniture/Lobby_Public_magnetA.prefab");
				gameObject.transform.SetParent(transform);
				gameObject.transform.position = transform.position;
				gameObject.transform.localRotation = Quaternion.Euler(new Vector3(0f, 0f, 0f));
				gameObject.transform.localScale = Vector3.one;
				Vector3 lossyScale = gameObject.transform.parent.lossyScale;
				gameObject.transform.localScale = new Vector3(1f / lossyScale.x, 1f / lossyScale.x, 1f);
			}
			gameObject.layer = (ILGNDEALOFO ? KBEBLHEANKM.FPNKAKCJJOI : KBEBLHEANKM.JMFLNCCFENO);
		}
		return gameObject;
	}

	public void BHBBNHFOFGN(uint OOJOGCOECGI, List<uint> GOJKPDLEGDG, Dictionary<int, uint> EHOJMDFBEBP, bool POFJCOOKJGE = false, Action JJKNCOLEFOO = null)
	{
		DLAGOFHDLOB CS_0024_003C_003E8__locals32 = new DLAGOFHDLOB();
		CS_0024_003C_003E8__locals32.stickerDatas = GOJKPDLEGDG;
		CS_0024_003C_003E8__locals32._003C_003E4__this = this;
		CS_0024_003C_003E8__locals32.callback = JJKNCOLEFOO;
		CS_0024_003C_003E8__locals32.diyIndexKeyDict = EHOJMDFBEBP;
		CS_0024_003C_003E8__locals32._furnitureId = OOJOGCOECGI;
		CS_0024_003C_003E8__locals32.isFirstCreat = POFJCOOKJGE;
		DEBOPDNCEAL?.CMDIPCEEPHO();
		AAHAGPBBCLB();
		foreach (KeyValuePair<uint, StickerClickDragItem> item in IIEMJKEDFMK)
		{
			if (item.Value != null)
			{
				item.Value.IJDLJALCAIJ();
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item.Value.gameObject);
			}
		}
		JGEJNDODHIP.FEGOPPKBHKH(BOGJLNHDLLA);
		IIEMJKEDFMK.Clear();
		MHCENDNCGIC.Clear();
		if (MJIGHCOCKJC())
		{
			CS_0024_003C_003E8__locals32.callback?.Invoke();
			return;
		}
		CS_0024_003C_003E8__locals32.index = 0;
		DEBOPDNCEAL = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.01f, (object o) =>
		{
			if (CS_0024_003C_003E8__locals32.index >= CS_0024_003C_003E8__locals32.stickerDatas.Count)
			{
				CS_0024_003C_003E8__locals32._003C_003E4__this.DEBOPDNCEAL.CMDIPCEEPHO();
				CS_0024_003C_003E8__locals32.callback?.Invoke();
			}
			else
			{
				CS_0024_003C_003E8__locals32.diyIndexKeyDict.TryGetValue(CS_0024_003C_003E8__locals32.index, out var value);
				uint oKLMMJLPKMO = CS_0024_003C_003E8__locals32.stickerDatas.get_Item(CS_0024_003C_003E8__locals32.index);
				ushort num = CKGOHEAIACG.POALKEHOKEK(oKLMMJLPKMO);
				IHLIMPKMAMA dataById = LKPKEOCIFAI.JHDPPJJBEMI.GetDataById(num);
				bool flag = CS_0024_003C_003E8__locals32._furnitureId == 10115;
				StickerClickDragItem stickerClickDragItem = null;
				if (CS_0024_003C_003E8__locals32.index < CS_0024_003C_003E8__locals32._003C_003E4__this.transform.childCount)
				{
					stickerClickDragItem = CS_0024_003C_003E8__locals32._003C_003E4__this.transform.GetChild(CS_0024_003C_003E8__locals32.index).GetComponent<StickerClickDragItem>();
					if (stickerClickDragItem != null)
					{
						CS_0024_003C_003E8__locals32._003C_003E4__this.BMBIMJOOCLJ(stickerClickDragItem, dataById, flag);
					}
					else
					{
						stickerClickDragItem = CS_0024_003C_003E8__locals32._003C_003E4__this.PFLJANHLFAG(dataById, flag, !CS_0024_003C_003E8__locals32.isFirstCreat, value);
					}
				}
				else
				{
					stickerClickDragItem = CS_0024_003C_003E8__locals32._003C_003E4__this.PFLJANHLFAG(dataById, flag, !CS_0024_003C_003E8__locals32.isFirstCreat, value);
				}
				if (stickerClickDragItem != null)
				{
					CKGOHEAIACG.OHPNPCKCCGG(oKLMMJLPKMO, CS_0024_003C_003E8__locals32._003C_003E4__this.JGPFNBLEMEG, flag, ref CS_0024_003C_003E8__locals32._003C_003E4__this.HIIPBOHCHGN);
					stickerClickDragItem.transform.localPosition = CS_0024_003C_003E8__locals32._003C_003E4__this.CMBOJGCHEPD(CS_0024_003C_003E8__locals32._003C_003E4__this.HIIPBOHCHGN);
					float lLKOLAIIBDB = (float)(int)CKGOHEAIACG.AJDEBIJLBLE(oKLMMJLPKMO) * 3f;
					if (stickerClickDragItem.IKFKMEDHPLI.PAPJDGEPNMB == 2)
					{
						stickerClickDragItem.KBJPFDFPJAE(lLKOLAIIBDB);
					}
					else
					{
						stickerClickDragItem.LDDAGPILMGO(lLKOLAIIBDB);
					}
					stickerClickDragItem.MCLOAIMNGJG();
					if (CKGOHEAIACG.CMDOKBJCAHA(oKLMMJLPKMO))
					{
						stickerClickDragItem.LLEMFCMBEJC();
					}
					stickerClickDragItem.AOJJHIILIGN(!CS_0024_003C_003E8__locals32.isFirstCreat);
				}
				CS_0024_003C_003E8__locals32.index++;
			}
		}, null, -1);
	}

	public List<StickerClickDragItem> MLBLHNDKPJD()
	{
		List<StickerClickDragItem> list = new List<StickerClickDragItem>();
		foreach (uint item in MHCENDNCGIC)
		{
			if (IIEMJKEDFMK.TryGetValue(item, out var value) && value != null)
			{
				list.Add(value);
			}
		}
		return list;
	}

	public StickerClickDragItem PFLJANHLFAG(StickerClickDragItem BNGHOJEOHPL, bool JDJBEMGJKHG)
	{
		StickerClickDragItem stickerClickDragItem = PFLJANHLFAG(BNGHOJEOHPL.IKFKMEDHPLI, JDJBEMGJKHG);
		if (BNGHOJEOHPL.NCMCLFHLBLP())
		{
			stickerClickDragItem.LLEMFCMBEJC();
		}
		stickerClickDragItem.LDDAGPILMGO((float)BNGHOJEOHPL.OMPDNEFANPI() * 3f);
		return stickerClickDragItem;
	}

	public Vector3 CMBOJGCHEPD(List<int> CJGGMGEDAPJ)
	{
		if (CJGGMGEDAPJ.Count == 0)
		{
			return Vector3.zero;
		}
		Vector2 vector = _gridSize / 100f + _spacing / 100f;
		Vector2 vector2 = _spacing / 100f;
		Vector2 vector3 = _gridSize / 100f;
		Vector2 vector4 = new Vector2(vector.x * (float)JGPFNBLEMEG - vector2.x, vector.y * (float)JADCLJAJPOO - vector2.y);
		int num = CJGGMGEDAPJ.First();
		Vector2 vector5 = new Vector2(num % JGPFNBLEMEG, num / JGPFNBLEMEG);
		int num2 = CJGGMGEDAPJ.Last();
		Vector2 vector6 = new Vector2(num2 % JGPFNBLEMEG, num2 / JGPFNBLEMEG);
		Vector2 vector7 = new Vector2(vector5.x * vector.x + vector3.x / 2f, vector5.y * vector.y + vector3.y / 2f) - vector4 / 2f;
		Vector2 vector8 = new Vector2(vector6.x * vector.x + vector3.x / 2f, vector6.y * vector.y + vector3.y / 2f) - vector4 / 2f;
		Vector2 vector9 = (vector7 + vector8) / 2f;
		return new Vector3(0f - vector9.x, 0f - vector9.y, 0.11f);
	}

	public StickerClickDragItem NEPICPPLLFL(uint JJHIEGJDPCP)
	{
		IIEMJKEDFMK.TryGetValue(JJHIEGJDPCP, out var value);
		return value;
	}

	private void OILCJCKONMO()
	{
		if (!(BCAABPBOPMK == null))
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(BCAABPBOPMK);
			BCAABPBOPMK = null;
		}
	}

	public void FBOBIBIEIMN(string EGKNFHHFAJF)
	{
		if (!INPDNGMBEJC)
		{
			return;
		}
		MeshRenderer componentInChildren = transform.parent.GetComponentInChildren<MeshRenderer>();
		if (!(componentInChildren == null))
		{
			string lJOKKHADJFE = $"Assets/ArtsResource/Scene/InteractItem/Aimo_room/Furniture/Materials/{EGKNFHHFAJF}.mat";
			Material material = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Material>(lJOKKHADJFE);
			if (!(material == null))
			{
				componentInChildren.sharedMaterial = material;
				OILCJCKONMO();
				BCAABPBOPMK = material;
			}
		}
	}

	[CompilerGenerated]
	private void MHALAHFGFJC()
	{
		if (!(this == null))
		{
			AJKDDLKKNDN = LPJFLFHJNIJ.Created;
			Action dDMJDNFPCKB = DDMJDNFPCKB;
			DDMJDNFPCKB = null;
			DOEIKFDDBFP = null;
			dDMJDNFPCKB?.Invoke();
		}
	}

	public void DBHDAHGKLGJ(Vector4 FEHOCNAHJDJ)
	{
		EMCECBJOGAK.Add(FEHOCNAHJDJ);
		CKGOHEAIACG.MJMJHCMAOGF(FEHOCNAHJDJ, transform, JGPFNBLEMEG);
	}

	[CompilerGenerated]
	private bool GNMNNIBBPIF()
	{
		if (this != null && AJKDDLKKNDN == LPJFLFHJNIJ.Created)
		{
			if (DOEIKFDDBFP != null)
			{
				return DOEIKFDDBFP();
			}
			return true;
		}
		return false;
	}

	public void INHEGHDNBEN(bool CDIKAACJEDN)
	{
		StickerClickDragItem[] componentsInChildren = transform.GetComponentsInChildren<StickerClickDragItem>();
		foreach (StickerClickDragItem stickerClickDragItem in componentsInChildren)
		{
			if (!CDIKAACJEDN)
			{
				stickerClickDragItem.gameObject.layer = KBEBLHEANKM.JMFLNCCFENO;
				stickerClickDragItem.AOJJHIILIGN(JLDANEKNAAH: false);
			}
			else
			{
				stickerClickDragItem.gameObject.layer = ((stickerClickDragItem.IKFKMEDHPLI.PAPJDGEPNMB == 2) ? KBEBLHEANKM.KPDAGMPMJAM : KBEBLHEANKM.FPNKAKCJJOI);
				stickerClickDragItem.AOJJHIILIGN(JLDANEKNAAH: true);
			}
		}
	}

	public void IIAIJCBILNP()
	{
		BOGJLNHDLLA.GetComponent<BoxCollider>().enabled = true;
		for (int i = 0; i < transform.childCount; i++)
		{
			transform.GetChild(i).KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		foreach (Vector4 item in EMCECBJOGAK)
		{
			CKGOHEAIACG.MJMJHCMAOGF(item, transform, JGPFNBLEMEG);
		}
	}

	public void ECDMOIJILLJ(uint JJHIEGJDPCP)
	{
		if (IIEMJKEDFMK.TryGetValue(JJHIEGJDPCP, out var value))
		{
			if (value.OKLIOBFOMNI)
			{
				value.IJDLJALCAIJ();
			}
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(value.gameObject);
			IIEMJKEDFMK.Remove(JJHIEGJDPCP);
			MHCENDNCGIC.Remove(JJHIEGJDPCP);
		}
	}

	private void NBCHKKNOIHG()
	{
		IIEMJKEDFMK.Clear();
		MHCENDNCGIC.Clear();
		foreach (KeyValuePair<uint, StickerClickDragItem> item in IIEMJKEDFMK)
		{
			if (item.Value != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item.Value.gameObject);
			}
		}
		for (int num = transform.childCount - 1; num >= 0; num--)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(transform.GetChild(num).gameObject);
		}
	}

	public void BJHOLFBKFGA(uint JJHIEGJDPCP, StickerClickDragItem OIAPNLFMIFI)
	{
		IIEMJKEDFMK.set_Item(JJHIEGJDPCP, OIAPNLFMIFI);
		if (!MHCENDNCGIC.Contains(JJHIEGJDPCP))
		{
			MHCENDNCGIC.Add(JJHIEGJDPCP);
		}
	}

	public void HACILHOMKHL(HashSet<int> CJGGMGEDAPJ, LOPEHHEBDFN MCCHMMOGJOO)
	{
		for (int i = 0; i < transform.childCount; i++)
		{
			if (CJGGMGEDAPJ.Contains(i))
			{
				Transform child = transform.GetChild(i);
				HACILHOMKHL(child, MCCHMMOGJOO);
			}
		}
	}

	private bool MJIGHCOCKJC()
	{
		EFGLCGLPMEC eFGLCGLPMEC = Singleton<EFGLCGLPMEC>.Instance;
		foreach (BEJOBBHMBNI item in LKPKEOCIFAI.BIGAMEPBFIF.GetList())
		{
			if (item.ONFNKGIOIAH != FCPGFIFHLFO || eFGLCGLPMEC.KANLBBOEPLO(item.HIJHNIKPIGO) || !eFGLCGLPMEC.KAGBODCPFGB(item.HIJHNIKPIGO, out var DMLAAAJAFLL))
			{
				continue;
			}
			FreeStickerLayout freeStickerLayout = eFGLCGLPMEC.NHMNLHNGJLE(FCPGFIFHLFO, CFDNPCDMCCJ, DMLAAAJAFLL);
			Transform transform = new GameObject("SavedFreeStickerRoot").transform;
			transform.SetParent(BOGJLNHDLLA, worldPositionStays: false);
			transform.localPosition = new Vector3((0f - CFDNPCDMCCJ.x) * 0.5f, (0f - CFDNPCDMCCJ.y) * 0.5f, 0.11f);
			List<FreeStickerWall.JPFGGEFGCEG> list = new List<FreeStickerWall.JPFGGEFGCEG>();
			foreach (FreeStickerPlacement placement in freeStickerLayout.placements)
			{
				StickerClickDragItem stickerClickDragItem = CGFCACLPGKN(LKPKEOCIFAI.JHDPPJJBEMI.GetDataById(placement.configId), placement.handmadeGuid, transform);
				if (stickerClickDragItem == null)
				{
					Debug.LogError("[FreeSticker] Missing saved placement resource.");
					continue;
				}
				LACBBDFIDDE.Add(stickerClickDragItem);
				FreeStickerWall.JPFGGEFGCEG jPFGGEFGCEG = new FreeStickerWall.JPFGGEFGCEG
				{
					MFAEDABLJDB = stickerClickDragItem,
					MDOEPDEILIN = placement,
					DEBKMNALCHL = stickerClickDragItem.transform.localScale,
					OMAMFKAPGKK = stickerClickDragItem.GMCPLFDMMKO("light_proble_refe")
				};
				jPFGGEFGCEG.KHHAIAPMDAF();
				stickerClickDragItem.AOJJHIILIGN(JLDANEKNAAH: false);
				list.Add(jPFGGEFGCEG);
			}
			DJJCMKDHFGP = FreeStickerWall.FKEACONDNNL(list);
			AEPHKJEPMDL(DMLAAAJAFLL.LDMADIIBOKI);
			PEDHKHFKGJJ = true;
			return true;
		}
		return false;
	}

	private void OnDestroy()
	{
		DDMJDNFPCKB = null;
		DOEIKFDDBFP = null;
		Singleton<EFGLCGLPMEC>.Instance.EPFMIFCFAGL(FCPGFIFHLFO);
		AAHAGPBBCLB();
		NBCHKKNOIHG();
		DEBOPDNCEAL?.CMDIPCEEPHO();
		OILCJCKONMO();
	}

	public StickerClickDragItem PFLJANHLFAG(IHLIMPKMAMA DMLAAAJAFLL, bool JDJBEMGJKHG, bool ILGNDEALOFO = true, uint FODFCDFMHCG = 0u)
	{
		StickerClickDragItem stickerClickDragItem = PJLBBHBKOEA(DMLAAAJAFLL, JDJBEMGJKHG, ILGNDEALOFO).PLEEIGGKEIJ<StickerClickDragItem>();
		stickerClickDragItem.LPGHBBNLIFA(DMLAAAJAFLL, KFKFBMIJCDI, LIHKPFGEKCB: true, FODFCDFMHCG);
		stickerClickDragItem.JCDBOJLIDBB();
		stickerClickDragItem.ONBGKENIMBD();
		BJHOLFBKFGA(stickerClickDragItem.FHIOIPCEOKC, stickerClickDragItem);
		BAPGMNGMGOE(stickerClickDragItem.transform);
		return stickerClickDragItem;
	}

	public void AJHJEOPAFJD(StickerClickDragItem NFKHJLMDJOF)
	{
		int siblingIndex = NFKHJLMDJOF.transform.GetSiblingIndex();
		NFKHJLMDJOF.transform.SetAsLastSibling();
		for (int i = siblingIndex; i < BOGJLNHDLLA.childCount; i++)
		{
			Transform child = BOGJLNHDLLA.GetChild(i);
			Vector3 localPosition = child.localPosition;
			localPosition.z = 0.11f + (float)i * _dragItemPosZSpace;
			child.localPosition = localPosition;
		}
		ECDMOIJILLJ(NFKHJLMDJOF.FHIOIPCEOKC);
	}

	private void HACILHOMKHL(Transform JKBEOCENDKB, LOPEHHEBDFN MCCHMMOGJOO)
	{
		Animator componentInChildren = JKBEOCENDKB.GetComponentInChildren<Animator>();
		if (componentInChildren != null)
		{
			componentInChildren.SetInteger("Action", (int)MCCHMMOGJOO);
		}
	}

	private void FHOHKHLGAMM()
	{
		foreach (BEJOBBHMBNI item in LKPKEOCIFAI.BIGAMEPBFIF.GetList())
		{
			if (item.ONFNKGIOIAH == FCPGFIFHLFO)
			{
				BEJOBBHMBNI bEJOBBHMBNI = item;
				INPDNGMBEJC = bEJOBBHMBNI.LOKCGPJKDHA;
				JGPFNBLEMEG = (int)bEJOBBHMBNI.ACGJHBKHKPJ[0];
				JADCLJAJPOO = (int)bEJOBBHMBNI.ACGJHBKHKPJ[1];
			}
		}
	}
}
