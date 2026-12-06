using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DefaultNamespace;
using UnityEngine;
using UnityEngine.SceneManagement;

public class JMBHGGADBFM : IMHOCDOPHBO
{
	private string BJGGKNGPEKD = "Sfx_Remoulding_Pattern_Scene_Defense_Born.prefab";

	private string FLFBENDCOAH = "Sfx_Remoulding_Pattern_Scene_Defense_Die.prefab";

	private string GDNNOFGKCKB = "Sfx_Remoulding_Pattern_Scene_Pioneer_Born.prefab";

	private string POKINAPBMIB = "Sfx_Remoulding_Pattern_Scene_Pioneer_Die.prefab";

	private string NMOJAILKDKL = "Sfx_Remoulding_Pattern_Scene_Support_Born.prefab";

	private string KBJDDAAHMNJ = "Sfx_Remoulding_Pattern_Scene_Support_Die.prefab";

	private string HDNIAJEMHDK = "Sfx_Remoulding_Pattern_Scene_Power_Born.prefab";

	private string DMIEMGPAPOC = "Sfx_Remoulding_Pattern_Scene_Power_Die.prefab";

	private const string JFLGENJKDEF = "Assets/ArtsResource/Effect/Effect_sum/Scene/";

	private Dictionary<uint, GameObject> FFBLHFJALAK = new Dictionary<uint, GameObject>();

	[CompilerGenerated]
	private Scene AFFFFNJLBNO__BackingField;

	private GameObject GCMJDPMOHGA;

	private GameObject MHHHJGPHONL;

	private Animator IGKFJFBOECO;

	private GameObject MEHMPLALCNH;

	private Scene GAIJCGKOOKH
	{
		[CompilerGenerated]
		get
		{
			return AFFFFNJLBNO__BackingField;
		}
		[CompilerGenerated]
		set
		{
			AFFFFNJLBNO__BackingField = value;
		}
	}

	public void AKPGFBCHOBE()
	{
		if (IGKFJFBOECO != null)
		{
			IGKFJFBOECO.SetTrigger("FadeOut");
		}
	}

	public void ONGDFAJJECC(uint PAPJDGEPNMB, uint GMNBFGOKNLO)
	{
		if (MEHMPLALCNH != null)
		{
			MEHMPLALCNH.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		FFBLHFJALAK.TryGetValue(PAPJDGEPNMB, out var value);
		if (value == null)
		{
			switch (PAPJDGEPNMB)
			{
			case 1u:
				value = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD("Assets/ArtsResource/Effect/Effect_sum/Scene/" + BJGGKNGPEKD, GCMJDPMOHGA.transform);
				break;
			case 2u:
				value = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD("Assets/ArtsResource/Effect/Effect_sum/Scene/" + GDNNOFGKCKB, GCMJDPMOHGA.transform);
				break;
			case 3u:
				value = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD("Assets/ArtsResource/Effect/Effect_sum/Scene/" + NMOJAILKDKL, GCMJDPMOHGA.transform);
				break;
			case 4u:
				value = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD("Assets/ArtsResource/Effect/Effect_sum/Scene/" + HDNIAJEMHDK, GCMJDPMOHGA.transform);
				break;
			}
			FFBLHFJALAK.set_Item(PAPJDGEPNMB, value);
		}
		value.KJKHOEOBEPE(JLDANEKNAAH: true);
		LAGPCGHMOKH dataById = LKPKEOCIFAI.FKADMBBJEEB.GetDataById(GMNBFGOKNLO);
		if (dataById != null)
		{
			try
			{
				Sprite sprite = APCFNMEIDEM.CBCCOEEJCOB(dataById.KHBLLOBIMPO);
				if (sprite != null)
				{
					GameObject gameObject = value.LMJLCJPLEBA("yuanhuan/UI_tb");
					GameObject gameObject2 = value.LMJLCJPLEBA("yuanhuan/UI_tb_2");
					gameObject.GetComponent<ParticleSystem>().GetComponent<Renderer>().material.SetTexture("_MainTex", sprite.texture);
					gameObject2.GetComponent<ParticleSystem>().GetComponent<Renderer>().material.SetTexture("_MainTex", sprite.texture);
				}
			}
			catch (Exception ex)
			{
				ICGIBJMKKJL.HCACLDKOOCC(ex.ToString());
			}
		}
		MEHMPLALCNH = value;
	}

	protected override void GDFIIIIBNKO()
	{
		base.GDFIIIIBNKO();
		string name = DMLAAAJAFLL.IGCJFEMAFAG.Split(FOLNGIKNDAM.NPALCHGPCEG).FirstOrDefault();
		GAIJCGKOOKH = SceneManager.GetSceneByName(name);
		GameObject[] rootGameObjects = GAIJCGKOOKH.GetRootGameObjects();
		foreach (GameObject gameObject in rootGameObjects)
		{
			switch (gameObject.name)
			{
			case "_ArtNode":
			{
				GCMJDPMOHGA = gameObject;
				SerializedLightProbes component = GCMJDPMOHGA.GetComponent<SerializedLightProbes>();
				if (component != null)
				{
					component.BBEBLHDCPCN(IMHJBDDPHGM);
				}
				break;
			}
			case "VFX":
			{
				GameObject gameObject2 = gameObject.LMJLCJPLEBA("Sfx_Remoulding_Pattern_Scene_Common_1");
				IGKFJFBOECO = gameObject2.GetComponent<Animator>();
				break;
			}
			}
		}
		Singleton<GGMNGOPDEGJ>.Instance.ODPBIIOOGJG(IMHJBDDPHGM);
	}

	protected override void DHEEPDDFIEI(bool KGLHBNLBMMA)
	{
		try
		{
			base.DHEEPDDFIEI(KGLHBNLBMMA);
			if (KGLHBNLBMMA)
			{
				SceneManager.SetActiveScene(GAIJCGKOOKH);
			}
			GameObject[] rootGameObjects = GAIJCGKOOKH.GetRootGameObjects();
			for (int i = 0; i < rootGameObjects.Length; i++)
			{
				rootGameObjects[i].KJKHOEOBEPE(KGLHBNLBMMA);
			}
		}
		catch (Exception ex)
		{
			ICGIBJMKKJL.HCACLDKOOCC(ex.ToString());
		}
	}

	protected override void MHEEICBDOEE()
	{
		try
		{
			base.MHEEICBDOEE();
			foreach (KeyValuePair<uint, GameObject> item in FFBLHFJALAK)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item.Value);
			}
		}
		catch (Exception ex)
		{
			ICGIBJMKKJL.HCACLDKOOCC(ex.ToString());
		}
	}
}
