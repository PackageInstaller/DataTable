using CommonFrameWork;
using CriWare;
using GF2.Message;
using UnityEngine;
using Utage;

public class OfflineAudioTool : MonoBehaviour
{
	public bool updateTable = true;

	private bool GKEMKIKHKPO;

	private void KGMHJINBNED(DNJBEJGCEKM DKMPBDOFJNA)
	{
		Singleton<KOOODOBOGBA>.Instance.NBPFIJFCLBB();
		Singleton<MessageSystemEx>.Instance.RemoveListener(1146u, KGMHJINBNED);
	}

	private void Update()
	{
		if (!GKEMKIKHKPO && GameRoot.Instance.BEBMLCJKHDP)
		{
			Singleton<MessageSystemEx>.Instance.AddListener(1146u, KGMHJINBNED);
			Singleton<MBHDLHCPHHN>.Instance.LPGHBBNLIFA();
			Singleton<MBHDLHCPHHN>.Instance.IGNGHLFJLEN();
			Singleton<MBHDLHCPHHN>.Instance.MJGMEHKLALF();
			_ = updateTable;
			Singleton<ResUpdateSys>.Instance.LoadStaticTablePB();
			Singleton<FBMILMFLJFI>.Instance.GIFCFIJJBJH();
			GKEMKIKHKPO = true;
		}
	}

	private void Awake()
	{
		HNPKKMKJHLO.LPGHBBNLIFA();
		if (!CriWareInitializer.IsInitialized())
		{
			NKPCJIMOOLG.LCNLKAGEKPK(new LoginNew.CDBABFHOICG());
			GameObject gameObject = new GameObject("_GameRoot");
			gameObject.transform.parent = transform.parent;
			Singleton<AHLDGDCHIPA>.Instance.LPGHBBNLIFA();
			CriWareAudioController.NEOIDFGBJAL();
			CriWareInitializer.InitializeMana(new CriManaConfig());
			gameObject.AddComponent<GameRoot>();
			string lJOKKHADJFE = "Assets/Adv/Prefabs/ScriptableObject/TextSettings.asset";
			UguiNovelText.s_UguiNovelTextSettings = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<UguiNovelTextSettings>(lJOKKHADJFE);
			Singleton<AHLDGDCHIPA>.Instance.EOAHMMEFCBH(UguiNovelText.s_UguiNovelTextSettings, lJOKKHADJFE);
		}
	}
}
