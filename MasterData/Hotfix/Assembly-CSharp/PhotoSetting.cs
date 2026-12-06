using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Lobby.World.Furniture;
using UnityEngine;

public class PhotoSetting : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class NNEBAIGAGAE
	{
		public List<uint> randomPic;

		public Func<KeyValuePair<uint, Texture2D>, bool> _003C_003E9__0;

		internal bool JAHEHOAGAOO(KeyValuePair<uint, Texture2D> kv)
		{
			return !randomPic.Contains(kv.Key);
		}

		public NNEBAIGAGAE()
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
	private sealed class OKJELDHCDGP
	{
		public List<uint> randomPic;

		public List<PhotoMesh> meshList;

		public PhotoSetting _003C_003E4__this;

		public OKJELDHCDGP()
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

		internal void KHDCIHBIEDB(object o)
		{
			try
			{
				for (int i = 0; i < meshList.Count; i++)
				{
					if (randomPic.Count > i)
					{
						uint num = randomPic.get_Item(i);
						PhotoMesh photoMesh = meshList.get_Item(i);
						_003C_003E4__this._photoMeshDict.set_Item(photoMesh, num);
						NBJLFPDCGEO dataById = LKPKEOCIFAI.CGBMHPKFHMB.GetDataById(num);
						Vector4 dEDBABKEBAP = Singleton<JOLLHDEEDJL>.Instance.EHEJBBIMHHP(_003C_003E4__this.IOFIAEPHKGL, num, photoMesh.IsHorizontal, dataById == null);
						PhotoMesh photoMesh2 = meshList.get_Item(i);
						float jFFOBCFGCGD = ((dataById == null) ? 888f : 1000f);
						if (!_003C_003E4__this._photoSpriteDict.TryGetValue(num, out var value))
						{
							_003C_003E4__this.LMKCKMCFBPK(num, dEDBABKEBAP, photoMesh2, jFFOBCFGCGD);
						}
						else
						{
							_003C_003E4__this.MOPBGOIBFIP(photoMesh, value, dEDBABKEBAP, jFFOBCFGCGD);
						}
						photoMesh.GFBALBNDODN();
						photoMesh2.LoopEffect.KJKHOEOBEPE(JLDANEKNAAH: false);
					}
				}
				foreach (uint item in _003C_003E4__this.JMCOILMFKLK)
				{
					if (_003C_003E4__this._photoSpriteDict.TryGetValue(item, out var value2))
					{
						_003C_003E4__this._photoSpriteDict.Remove(item);
						Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(value2);
					}
				}
			}
			catch (Exception value3)
			{
				Console.WriteLine(value3);
			}
		}
	}

	[CompilerGenerated]
	private sealed class FONJHLNJFDO
	{
		public PhotoSetting _003C_003E4__this;

		public PhotoMesh mesh;

		public Vector4 curVector4;

		public float sourceWidth;

		public uint picId;

		internal void PNHFHAABJKG(string path, UnityEngine.Object res, object data)
		{
			Texture2D texture = ((Sprite)res).texture;
			_003C_003E4__this.MOPBGOIBFIP(mesh, texture, curVector4, sourceWidth);
			_003C_003E4__this._photoSpriteDict.set_Item(picId, texture);
		}

		public FONJHLNJFDO()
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

	public List<PhotoMesh> photoMeshList = new List<PhotoMesh>();

	private uint LGAGOEBLCOG = 5u;

	public float effectTime = 0.5f;

	public float MeshRatio = 1.7777778f;

	private AJKNCHEJGEA DAJCDMAMFBD;

	private static readonly int GLHNEPOLBIB = Shader.PropertyToID("_BaseMap");

	private const float DMCCECGDFDO = 1000f;

	private const float LOPJJEOBCLE = 888f;

	private const float OOCLHCHCIIN = 500f;

	private static readonly Vector2 IEIDAIAJINM = new Vector2(1f, 0.5625f);

	private static readonly Vector2 CPLHJEPBIPD = new Vector2(0.5625f, 1f);

	private uint IOFIAEPHKGL;

	public Dictionary<uint, Texture2D> _photoSpriteDict = new Dictionary<uint, Texture2D>();

	public Dictionary<PhotoMesh, uint> _photoMeshDict = new Dictionary<PhotoMesh, uint>();

	private readonly List<int> GCFBLHOKKLF = new List<int>();

	private readonly List<uint> JMCOILMFKLK = new List<uint>();

	private void OnEnable()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xFEAF*/;
	}

	private void IPKGLDEOBCM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (6u != 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void OnBecameVisible()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xFEAF*/;
	}

	private void MOPBGOIBFIP(PhotoMesh CEMFPDKCEDH, Texture2D AOADCNPBNJH, Vector4 DEDBABKEBAP, float JFFOBCFGCGD)
	{
		Material material = CEMFPDKCEDH.MeshRenderer.material;
		material.SetTexture(GLHNEPOLBIB, AOADCNPBNJH);
		if (CEMFPDKCEDH.IsHorizontal)
		{
			OFHBPMAJGAO(DEDBABKEBAP, material, JFFOBCFGCGD);
		}
		else
		{
			GEACHAMOFOE(DEDBABKEBAP, material, JFFOBCFGCGD);
		}
	}

	private void KLINHMKPHCM(List<uint> AOBHJAKMDLH)
	{
		GCFBLHOKKLF.Clear();
		if (AOBHJAKMDLH.Count == photoMeshList.Count)
		{
			for (int i = 0; i < photoMeshList.Count; i++)
			{
				PhotoMesh key = photoMeshList.get_Item(i);
				if (_photoMeshDict.TryGetValue(key, out var value) && value == AOBHJAKMDLH.get_Item(i))
				{
					GCFBLHOKKLF.Add(i);
				}
			}
		}
		if (GCFBLHOKKLF.Count == 0)
		{
			return;
		}
		int num = GCFBLHOKKLF.get_Item(0);
		uint num2 = AOBHJAKMDLH.get_Item(num);
		if (GCFBLHOKKLF.Count == 1)
		{
			for (int j = 0; j < AOBHJAKMDLH.Count; j++)
			{
				if (num != j)
				{
					PhotoMesh key2 = photoMeshList.get_Item(j);
					_photoMeshDict.TryGetValue(key2, out var value2);
					if (value2 != num2)
					{
						GCFBLHOKKLF.Add(j);
						break;
					}
				}
			}
		}
		for (int k = 0; k < GCFBLHOKKLF.Count - 1; k++)
		{
			int index = GCFBLHOKKLF.get_Item(k);
			int index2 = GCFBLHOKKLF.get_Item(k + 1);
			AOBHJAKMDLH.set_Item(index, AOBHJAKMDLH.get_Item(index2));
			if (k == GCFBLHOKKLF.Count - 2)
			{
				AOBHJAKMDLH.set_Item(index2, num2);
			}
		}
	}

	private void NGIKKCKGNPI(List<uint> DDIJMFCOFCJ, List<PhotoMesh> GCHMCAGCIJL, float LMPKNNDBFFF)
	{
		NNEBAIGAGAE CS_0024_003C_003E8__locals4 = new NNEBAIGAGAE();
		CS_0024_003C_003E8__locals4.randomPic = DDIJMFCOFCJ;
		JMCOILMFKLK.Clear();
		foreach (KeyValuePair<uint, Texture2D> item in _photoSpriteDict.Where((KeyValuePair<uint, Texture2D> kv) => !CS_0024_003C_003E8__locals4.randomPic.Contains(kv.Key)))
		{
			JMCOILMFKLK.Add(item.Key);
		}
		for (int num = 0; num < GCHMCAGCIJL.Count; num++)
		{
			if (GCHMCAGCIJL.get_Item(num) == null || GCHMCAGCIJL.get_Item(num).MeshRenderer == null)
			{
				return;
			}
			Material material = GCHMCAGCIJL.get_Item(num).MeshRenderer.material;
			if (CS_0024_003C_003E8__locals4.randomPic.Count <= num)
			{
				GCHMCAGCIJL.get_Item(num).LoopEffect.KJKHOEOBEPE(JLDANEKNAAH: true);
				material.SetTexture(GLHNEPOLBIB, null);
				IOMGHIOHIOK(material);
			}
			else
			{
				GCHMCAGCIJL.get_Item(num).ChangeEffect.KJKHOEOBEPE(JLDANEKNAAH: false);
				GCHMCAGCIJL.get_Item(num).ChangeEffect.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
		}
		JIKGNHFKKAP(CS_0024_003C_003E8__locals4.randomPic, GCHMCAGCIJL, LMPKNNDBFFF);
	}

	private void Start()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PDFAJBLGJBP>(AFKDMDMGOAJ.MsgScLobbyChoosePhoto, PICLDIMAIGL);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<EMBFOGGEKAK>(AFKDMDMGOAJ.MsgScLobbyUnlockPart, NLLOKOEMPGG);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.OnSchemeBackUpApply, IPKGLDEOBCM);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.OnLobbyPhotoWallRefresh, IPKGLDEOBCM);
		LGAGOEBLCOG = LKPKEOCIFAI.IHMIGPPBMCB.CEHHINDPJII;
		uint furnitureId = GetComponentInParent<FurnitureBinding>().furnitureId;
		foreach (DFAMFLNIKOJ item in LKPKEOCIFAI.GIEJBFOJPGA.GetList())
		{
			if (item.ONFNKGIOIAH == furnitureId)
			{
				IOFIAEPHKGL = item.BBMLEEDFKOI;
				break;
			}
		}
		NLLOKOEMPGG(null);
	}

	private void LMKCKMCFBPK(uint ILBGHLHDPAO, Vector4 DEDBABKEBAP, PhotoMesh CEMFPDKCEDH, float JFFOBCFGCGD)
	{
		FONJHLNJFDO CS_0024_003C_003E8__locals18 = new FONJHLNJFDO();
		CS_0024_003C_003E8__locals18._003C_003E4__this = this;
		CS_0024_003C_003E8__locals18.mesh = CEMFPDKCEDH;
		CS_0024_003C_003E8__locals18.curVector4 = DEDBABKEBAP;
		CS_0024_003C_003E8__locals18.sourceWidth = JFFOBCFGCGD;
		CS_0024_003C_003E8__locals18.picId = ILBGHLHDPAO;
		if (LKPKEOCIFAI.CGBMHPKFHMB.GetDataById(CS_0024_003C_003E8__locals18.picId) == null)
		{
			Texture2D texture2D = new Texture2D(1, 1);
			Singleton<JOLLHDEEDJL>.Instance.CBBNJLPIBDF(CS_0024_003C_003E8__locals18.picId, texture2D, NAEIHCMFEEE: true);
			MOPBGOIBFIP(CS_0024_003C_003E8__locals18.mesh, texture2D, CS_0024_003C_003E8__locals18.curVector4, CS_0024_003C_003E8__locals18.sourceWidth);
			_photoSpriteDict.set_Item(CS_0024_003C_003E8__locals18.picId, texture2D);
			return;
		}
		string fMEGPAFPPMG = BGICIIBHCMN(CS_0024_003C_003E8__locals18.picId);
		Singleton<JIHMNDGPNMF>.Instance.OENICFMEENI(fMEGPAFPPMG, (string path, UnityEngine.Object res, object data) =>
		{
			Texture2D texture = ((Sprite)res).texture;
			CS_0024_003C_003E8__locals18._003C_003E4__this.MOPBGOIBFIP(CS_0024_003C_003E8__locals18.mesh, texture, CS_0024_003C_003E8__locals18.curVector4, CS_0024_003C_003E8__locals18.sourceWidth);
			CS_0024_003C_003E8__locals18._003C_003E4__this._photoSpriteDict.set_Item(CS_0024_003C_003E8__locals18.picId, texture);
		});
	}

	private void JIKGNHFKKAP(List<uint> DDIJMFCOFCJ, List<PhotoMesh> GCHMCAGCIJL, float LMPKNNDBFFF)
	{
		OKJELDHCDGP CS_0024_003C_003E8__locals16 = new OKJELDHCDGP();
		CS_0024_003C_003E8__locals16.randomPic = DDIJMFCOFCJ;
		CS_0024_003C_003E8__locals16.meshList = GCHMCAGCIJL;
		CS_0024_003C_003E8__locals16._003C_003E4__this = this;
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(LMPKNNDBFFF, (object o) =>
		{
			try
			{
				for (int i = 0; i < CS_0024_003C_003E8__locals16.meshList.Count; i++)
				{
					if (CS_0024_003C_003E8__locals16.randomPic.Count > i)
					{
						uint num = CS_0024_003C_003E8__locals16.randomPic.get_Item(i);
						PhotoMesh photoMesh = CS_0024_003C_003E8__locals16.meshList.get_Item(i);
						CS_0024_003C_003E8__locals16._003C_003E4__this._photoMeshDict.set_Item(photoMesh, num);
						NBJLFPDCGEO dataById = LKPKEOCIFAI.CGBMHPKFHMB.GetDataById(num);
						Vector4 dEDBABKEBAP = Singleton<JOLLHDEEDJL>.Instance.EHEJBBIMHHP(CS_0024_003C_003E8__locals16._003C_003E4__this.IOFIAEPHKGL, num, photoMesh.IsHorizontal, dataById == null);
						PhotoMesh photoMesh2 = CS_0024_003C_003E8__locals16.meshList.get_Item(i);
						float jFFOBCFGCGD = ((dataById == null) ? 888f : 1000f);
						if (!CS_0024_003C_003E8__locals16._003C_003E4__this._photoSpriteDict.TryGetValue(num, out var value))
						{
							CS_0024_003C_003E8__locals16._003C_003E4__this.LMKCKMCFBPK(num, dEDBABKEBAP, photoMesh2, jFFOBCFGCGD);
						}
						else
						{
							CS_0024_003C_003E8__locals16._003C_003E4__this.MOPBGOIBFIP(photoMesh, value, dEDBABKEBAP, jFFOBCFGCGD);
						}
						photoMesh.GFBALBNDODN();
						photoMesh2.LoopEffect.KJKHOEOBEPE(JLDANEKNAAH: false);
					}
				}
				foreach (uint item in CS_0024_003C_003E8__locals16._003C_003E4__this.JMCOILMFKLK)
				{
					if (CS_0024_003C_003E8__locals16._003C_003E4__this._photoSpriteDict.TryGetValue(item, out var value2))
					{
						CS_0024_003C_003E8__locals16._003C_003E4__this._photoSpriteDict.Remove(item);
						Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(value2);
					}
				}
			}
			catch (Exception value3)
			{
				Console.WriteLine(value3);
			}
		});
	}

	private void PICLDIMAIGL(PDFAJBLGJBP ILFKCLONEGN)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (6u != 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private string BGICIIBHCMN(uint ILBGHLHDPAO)
	{
		NBJLFPDCGEO dataById = LKPKEOCIFAI.CGBMHPKFHMB.GetDataById(ILBGHLHDPAO);
		string result = dataById.AJCPDFKMMIH;
		if (dataById.CLPGOAKMEDD == 0)
		{
			return result;
		}
		if (Singleton<AccountNetCmdHandler>.Instance.CLPGOAKMEDD == 1)
		{
			return dataById.PAAGKCEAOCH + "_Female";
		}
		return dataById.PAAGKCEAOCH + "_Male";
	}

	private void OnBecameInvisible()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xFEAF*/;
	}

	[CompilerGenerated]
	private void MKMMCNEEDAA(int BPHHALPPCME)
	{
		if (BPHHALPPCME == -1000001)
		{
			DLAIIAOMCDH();
			DAJCDMAMFBD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(LGAGOEBLCOG, (object JJKNCOLEFOO) =>
			{
				DLAIIAOMCDH(effectTime);
			}, null, -1);
		}
	}

	private void OnDisable()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xFEAF*/;
	}

	private static void LOIFOJANLBJ(Vector4 GEGEDBNONLK, Material GBHHJDCNCLH, float JFFOBCFGCGD, Vector2 IFHKIIHLOMP)
	{
		Vector2 vector = new Vector2(JFFOBCFGCGD, 500f);
		float num = Mathf.Max(0f, GEGEDBNONLK.z - GEGEDBNONLK.x);
		float num2 = Mathf.Max(0f, GEGEDBNONLK.w - GEGEDBNONLK.y);
		Vector2 vector2 = new Vector2(Mathf.Clamp01(GEGEDBNONLK.x / vector.x), Mathf.Clamp01(GEGEDBNONLK.y / vector.y));
		Vector2 vector3 = new Vector2(Mathf.Clamp01(num / vector.x), Mathf.Clamp01(num2 / vector.y));
		Vector2 value = new Vector2(vector3.x / IFHKIIHLOMP.x, vector3.y / IFHKIIHLOMP.y);
		Vector2 value2 = vector2;
		GBHHJDCNCLH.SetTextureScale(GLHNEPOLBIB, value);
		GBHHJDCNCLH.SetTextureOffset(GLHNEPOLBIB, value2);
	}

	private static void OFHBPMAJGAO(Vector4 GEGEDBNONLK, Material GBHHJDCNCLH, float JFFOBCFGCGD)
	{
		LOIFOJANLBJ(GEGEDBNONLK, GBHHJDCNCLH, JFFOBCFGCGD, IEIDAIAJINM);
	}

	private static void GEACHAMOFOE(Vector4 GEGEDBNONLK, Material GBHHJDCNCLH, float JFFOBCFGCGD)
	{
		LOIFOJANLBJ(GEGEDBNONLK, GBHHJDCNCLH, JFFOBCFGCGD, CPLHJEPBIPD);
	}

	[CompilerGenerated]
	private void LPNEBCOKGED(object JJKNCOLEFOO)
	{
		DLAIIAOMCDH(effectTime);
	}

	private static void IOMGHIOHIOK(Material GBHHJDCNCLH)
	{
		GBHHJDCNCLH.SetTextureScale(GLHNEPOLBIB, Vector2.one);
		GBHHJDCNCLH.SetTextureOffset(GLHNEPOLBIB, Vector2.zero);
	}

	private void OnDestroy()
	{
		foreach (PhotoMesh photoMesh in photoMeshList)
		{
			if (!(photoMesh == null) && !(photoMesh.MeshRenderer == null))
			{
				Material material = photoMesh.MeshRenderer.material;
				material.SetTexture(GLHNEPOLBIB, null);
				IOMGHIOHIOK(material);
			}
		}
		foreach (KeyValuePair<uint, Texture2D> item in _photoSpriteDict)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(item.Value);
		}
		photoMeshList.Clear();
		_photoSpriteDict.Clear();
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<PDFAJBLGJBP>(AFKDMDMGOAJ.MsgScLobbyChoosePhoto, PICLDIMAIGL);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<EMBFOGGEKAK>(AFKDMDMGOAJ.MsgScLobbyUnlockPart, NLLOKOEMPGG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.OnSchemeBackUpApply, IPKGLDEOBCM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.OnLobbyPhotoWallRefresh, IPKGLDEOBCM);
		DAJCDMAMFBD?.CMDIPCEEPHO();
	}

	private void DLAIIAOMCDH(float LMPKNNDBFFF = 0f)
	{
		try
		{
			if (gameObject == null)
			{
				DAJCDMAMFBD?.CMDIPCEEPHO();
			}
			else if (gameObject.activeInHierarchy)
			{
				List<uint> list = Singleton<JOLLHDEEDJL>.Instance.NHOJJOEPLFF(IOFIAEPHKGL, photoMeshList.Count);
				if (list.Count > photoMeshList.Count)
				{
					KLINHMKPHCM(list);
				}
				NGIKKCKGNPI(list, photoMeshList, LMPKNNDBFFF);
			}
		}
		catch (Exception aJHOHMNKFJH)
		{
			ICGIBJMKKJL.HCACLDKOOCC("照片墙刷新错误{0}", aJHOHMNKFJH);
			DAJCDMAMFBD?.CMDIPCEEPHO();
		}
	}

	private void NLLOKOEMPGG(EMBFOGGEKAK DKMPBDOFJNA)
	{
		uint furnitureId = GetComponentInParent<FurnitureBinding>().furnitureId;
		Singleton<JOLLHDEEDJL>.Instance.ACEJALMOBNJ(furnitureId, (int BPHHALPPCME) =>
		{
			if (BPHHALPPCME == -1000001)
			{
				DLAIIAOMCDH();
				DAJCDMAMFBD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(LGAGOEBLCOG, (object JJKNCOLEFOO) =>
				{
					DLAIIAOMCDH(effectTime);
				}, null, -1);
			}
		});
	}
}
