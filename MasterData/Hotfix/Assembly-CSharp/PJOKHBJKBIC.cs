using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Framework.Model;
using MiniGames.TpsShoot;
using UnityEngine;

public class PJOKHBJKBIC : DIDHDFKLOEP
{
	[CompilerGenerated]
	private sealed class FJDBEDKKBGM
	{
		public GameObject appearEffectGo;

		internal void LOLAHEANDMD(object o)
		{
			MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.ABMBEAOGANE(appearEffectGo);
		}

		public FJDBEDKKBGM()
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

	private GameObject GPGCNGMLJLF;

	private bool EEGOIBNAMMM;

	private ModelLgpBehaviour LCBJAJEMICE;

	private Dictionary<uint, GameObject> HKKDDNDJAIM = new Dictionary<uint, GameObject>();

	public override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		if (MJLJPJGDOHN.HJLFIPMGNGH == OJHAEMCFGCP.Die)
		{
			string text = MHOMGIADNBB.NPGLHHBNIJE;
			if (string.IsNullOrEmpty(text))
			{
				if (!EEGOIBNAMMM && MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime - AGFOOEIJDHF.dieBeginTime >= (float)MHOMGIADNBB.JKMMDHIIAMO * Time.deltaTime)
				{
					Texture dILMMFILMGH = APEBDBONLFN.NEPNMLCOBMP(HICEHFOEPCO.eDisslove);
					AGFOOEIJDHF.materialCtrl?.KNEPBHAHGHF(dILMMFILMGH, 0f, (float)MHOMGIADNBB.DMIGDKLKFAE * Time.deltaTime);
					EEGOIBNAMMM = true;
				}
				if (MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime - AGFOOEIJDHF.dieBeginTime >= (float)(MHOMGIADNBB.JKMMDHIIAMO + MHOMGIADNBB.DMIGDKLKFAE) * Time.deltaTime)
				{
					AGFOOEIJDHF.PGHFCCEOMKG();
				}
			}
			else if (!EEGOIBNAMMM && MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime - AGFOOEIJDHF.dieBeginTime >= (float)MHOMGIADNBB.JKMMDHIIAMO * Time.deltaTime)
			{
				if (!text.EndsWith(".prefab"))
				{
					text += ".prefab";
				}
				EffectFx effectFx = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.IFNOGMCLLNE(text);
				Transform burstRoot = AGFOOEIJDHF.bindInfo.burstRoot;
				effectFx.transform.position = (burstRoot ?? PPJGFEAOAKE).position;
				effectFx.transform.forward = new Vector3(Random.Range(-1, 1), Random.Range(-1, 1), Random.Range(-1, 1));
				effectFx.LEEGGLBECPL((float)MHOMGIADNBB.DMIGDKLKFAE * Time.deltaTime);
				EEGOIBNAMMM = true;
				AGFOOEIJDHF.PGHFCCEOMKG();
			}
		}
		if (AGFOOEIJDHF.bindInfo.shieldLowEffect != null && AGFOOEIJDHF.shield <= 0 && AGFOOEIJDHF.bindInfo.shieldLowEffect.gameObject.activeSelf)
		{
			AGFOOEIJDHF.bindInfo.shieldBreakEffect.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else if (AGFOOEIJDHF.bindInfo.shieldEffect != null && AGFOOEIJDHF.shield <= 0 && AGFOOEIJDHF.bindInfo.shieldEffect.gameObject.activeSelf)
		{
			AGFOOEIJDHF.bindInfo.shieldBreakEffect.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else if (AGFOOEIJDHF.bindInfo.shieldBreakEffect != null && AGFOOEIJDHF.shield <= 0 && AGFOOEIJDHF.bindInfo.shieldBreakEffect.gameObject.activeSelf)
		{
			AGFOOEIJDHF.bindInfo.shieldBreakEffect.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else
		{
			AGFOOEIJDHF.bindInfo.shieldBreakEffect.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		AGFOOEIJDHF.bindInfo.shieldEffect.KJKHOEOBEPE(AGFOOEIJDHF.shield > LKPKEOCIFAI.ANBAOBPFKMD.NJNAICCJEOJ);
		AGFOOEIJDHF.bindInfo.shieldLowEffect.KJKHOEOBEPE(AGFOOEIJDHF.shield <= LKPKEOCIFAI.ANBAOBPFKMD.NJNAICCJEOJ && AGFOOEIJDHF.shield > 0);
	}

	public void BEFKIFECBIF(uint NDJODELPCEN)
	{
		if (HKKDDNDJAIM.ContainsKey(NDJODELPCEN))
		{
			HKKDDNDJAIM.get_Item(NDJODELPCEN).KJKHOEOBEPE(JLDANEKNAAH: false);
			MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.ABMBEAOGANE(HKKDDNDJAIM.get_Item(NDJODELPCEN));
			HKKDDNDJAIM.Remove(NDJODELPCEN);
			OOGADIEIEOC("实体回收特效" + NDJODELPCEN);
		}
	}

	public void KPCBIGPMEIM(uint NDJODELPCEN, bool EPACDACPCHF = false)
	{
		OOGADIEIEOC("实体添加特效" + NDJODELPCEN);
		if (!HKKDDNDJAIM.ContainsKey(NDJODELPCEN))
		{
			OOGADIEIEOC("实体生成特效" + NDJODELPCEN);
			CMEPNJNDBML dataById = LKPKEOCIFAI.AEMIOFCCLEP.GetDataById(NDJODELPCEN);
			if (dataById == null)
			{
				return;
			}
			GameObject gameObject = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.IDOCLMMMDFD(dataById.DHFDLIIJLKP);
			if (gameObject == null)
			{
				return;
			}
			Transform parent = LCBJAJEMICE?.EDMBEPIGOKE((PIMILFHPNJI)int.Parse(dataById.PLBJLNMMDCI));
			gameObject.transform.SetParent(parent);
			gameObject.transform.MDCAEBBOIKK();
			gameObject.transform.localScale = Vector3.one * (float)dataById.NLEPJEHDPIN / (float)MHOMGIADNBB.NLEPJEHDPIN;
			gameObject.name = "effect-" + NDJODELPCEN;
			HKKDDNDJAIM.set_Item(NDJODELPCEN, gameObject);
		}
		if (EPACDACPCHF)
		{
			HKKDDNDJAIM.get_Item(NDJODELPCEN).KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		HKKDDNDJAIM.get_Item(NDJODELPCEN).KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	public override void PPDFDNHBAIB()
	{
		if (GPGCNGMLJLF != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(GPGCNGMLJLF);
		}
		foreach (KeyValuePair<uint, GameObject> item in HKKDDNDJAIM)
		{
			MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.ABMBEAOGANE(item.Value);
		}
		HKKDDNDJAIM.Clear();
	}

	public override void FAGHHFMMNLH()
	{
		LCBJAJEMICE = PPJGFEAOAKE.GetComponent<ModelLgpBehaviour>();
		EEGOIBNAMMM = false;
		AGFOOEIJDHF.materialCtrl?.KIIKEEAJAKM();
		if (MHOMGIADNBB.GPGCNGMLJLF > 0.0)
		{
			if (GPGCNGMLJLF == null)
			{
				GPGCNGMLJLF = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD("Assets/ConfigPrefab/Character/Enemy/MNgame_Tpsshoot/Shadow.prefab");
				GPGCNGMLJLF.transform.SetParent(AGFOOEIJDHF.transform);
				GPGCNGMLJLF.transform.MDCAEBBOIKK();
				KBEBLHEANKM.CKHENGIOEJI(GPGCNGMLJLF.transform, KBEBLHEANKM.EKCHDEJJGGA);
			}
			GPGCNGMLJLF.transform.localScale = Vector3.one * (float)MHOMGIADNBB.GPGCNGMLJLF;
			GPGCNGMLJLF.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else if (GPGCNGMLJLF != null)
		{
			GPGCNGMLJLF.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		if (!string.IsNullOrEmpty(MHOMGIADNBB.JCIOJLMLKAL))
		{
			FJDBEDKKBGM CS_0024_003C_003E8__locals4 = new FJDBEDKKBGM();
			string text = MHOMGIADNBB.JCIOJLMLKAL;
			if (!text.EndsWith(".prefab"))
			{
				text += ".prefab";
			}
			CS_0024_003C_003E8__locals4.appearEffectGo = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.IDOCLMMMDFD(text);
			CS_0024_003C_003E8__locals4.appearEffectGo.transform.position = AGFOOEIJDHF.transform.position;
			CS_0024_003C_003E8__locals4.appearEffectGo.transform.localScale = Vector3.one * (float)MHOMGIADNBB.OCJDEGFKBHL;
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2f, (object o) =>
			{
				MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.ABMBEAOGANE(CS_0024_003C_003E8__locals4.appearEffectGo);
			});
		}
		AGFOOEIJDHF.bindInfo.shieldBreakEffect.KJKHOEOBEPE(JLDANEKNAAH: false);
		AGFOOEIJDHF.bindInfo.shieldEffect.KJKHOEOBEPE(JLDANEKNAAH: false);
		AGFOOEIJDHF.bindInfo.shieldLowEffect.KJKHOEOBEPE(JLDANEKNAAH: false);
	}
}
