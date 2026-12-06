using CommonFrameWork;
using CriWare;
using GF2.Message;
using StaticTable;
using UnityEngine;
using Utage;

public class OfflineBattle : MonoBehaviour
{
	public bool updateTable;

	private bool GKEMKIKHKPO;

	public OfflineBattle()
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

	private void Awake()
	{
		Object.DontDestroyOnLoad(base.gameObject);
		HNPKKMKJHLO.LPGHBBNLIFA();
		if (!CriWareInitializer.IsInitialized())
		{
			NKPCJIMOOLG.LCNLKAGEKPK(new LoginNew.CDBABFHOICG());
			GameObject gameObject = new GameObject("_GameRoot");
			gameObject.transform.parent = transform.parent;
			Singleton<AHLDGDCHIPA>.Instance.LPGHBBNLIFA();
			CriWareAudioController.NEOIDFGBJAL();
			CriWareInitializer.InitializeMana(new CriManaConfig());
			Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB = new PBBPLEPHPJH();
			DebugCenter.Instance.GGKJCGLJEKO(EBCNKEFEGNE.QuickLogInButton, BNPBMFCMPDL: true);
			gameObject.AddComponent<GameRoot>().LanguageType = DMKMMCGGAKC.CN;
			string lJOKKHADJFE = "Assets/Adv/Prefabs/ScriptableObject/TextSettings.asset";
			UguiNovelText.s_UguiNovelTextSettings = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<UguiNovelTextSettings>(lJOKKHADJFE);
			Singleton<AHLDGDCHIPA>.Instance.EOAHMMEFCBH(UguiNovelText.s_UguiNovelTextSettings, lJOKKHADJFE);
		}
	}

	private void Update()
	{
		if (!GKEMKIKHKPO && GameRoot.Instance.BEBMLCJKHDP)
		{
			GKEMKIKHKPO = true;
			Singleton<AHLDGDCHIPA>.Instance.EAMPKFNDMHK();
			Singleton<MessageSystemEx>.Instance.AddListener(1146u, KGMHJINBNED);
			Singleton<MBHDLHCPHHN>.Instance.LPGHBBNLIFA();
			Singleton<MBHDLHCPHHN>.Instance.IGNGHLFJLEN();
			Singleton<MBHDLHCPHHN>.Instance.MJGMEHKLALF();
			LKPKEOCIFAI.GCOIBHGFMOC();
			LKPKEOCIFAI.PIHOIOOGINC();
			LanguageDataManager.Instance.GCOIBHGFMOC();
			_ = updateTable;
			Singleton<ResUpdateSys>.Instance.LoadStaticTablePB(force: true);
			LanguageDataManager.Instance.GOKENNHLHMN(GameRoot.Instance.LanguageType);
			DebugCenter.Instance.GGKJCGLJEKO(EBCNKEFEGNE.QuickLogInButton, BNPBMFCMPDL: true);
			DebugCenter.Instance.GGKJCGLJEKO(EBCNKEFEGNE.UseUnlockFunction, BNPBMFCMPDL: true);
			DebugCenter.Instance.GGKJCGLJEKO(EBCNKEFEGNE.TutorialDebug, BNPBMFCMPDL: false);
			ResUpdateConfig.Instance.updateSource = HEJCIMGNHCH.E_Resource_Folder;
			FCFGBJGCAKC.DINPBADKNJN();
			JFPHANECBIP.DINPBADKNJN();
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILevelSelectPanel, null, 0u, KOOODOBOGBA.OFPKOLFGBEM.SystemLoadScene);
		}
	}

	private void KGMHJINBNED(DNJBEJGCEKM DKMPBDOFJNA)
	{
		Singleton<KOOODOBOGBA>.Instance.NBPFIJFCLBB();
		Singleton<MessageSystemEx>.Instance.RemoveListener(1146u, KGMHJINBNED);
	}

	private void OnDestroy()
	{
		DebugCenter.Instance.GGKJCGLJEKO(EBCNKEFEGNE.QuickLogInButton, BNPBMFCMPDL: false);
	}
}
