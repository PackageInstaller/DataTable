using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

internal sealed class NDMPBNOAJED
{
	[CompilerGenerated]
	private DCELPPJBMDK IGFACIHNPMN__BackingField;

	[CompilerGenerated]
	private RectTransform JPNFDHOPBFD__BackingField;

	private readonly GameObject IIHMKDNGOAA;

	private readonly GFButton IGFOELMFLOP;

	private readonly Image GMMOMGEMNBG;

	private readonly Text CBJFCPEKEPN;

	private Action<NDMPBNOAJED> EOJDKAKHHMD;

	public DCELPPJBMDK MDOEPDEILIN
	{
		[CompilerGenerated]
		get
		{
			return IGFACIHNPMN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IGFACIHNPMN__BackingField = value;
		}
	}

	public RectTransform KLHFEKGGHDN
	{
		[CompilerGenerated]
		get
		{
			return JPNFDHOPBFD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JPNFDHOPBFD__BackingField = value;
		}
	}

	public void BGEOHDGJPOC()
	{
		IGFOELMFLOP.onClick.RemoveListener(LFOBCGNGCPB);
		UnityEngine.Object.DestroyImmediate(IIHMKDNGOAA);
	}

	private void LFOBCGNGCPB()
	{
		EOJDKAKHHMD?.Invoke(this);
	}

	public void FPNPPHIPMGF(bool ECACABAAFDJ)
	{
		if (IIHMKDNGOAA.activeSelf != ECACABAAFDJ)
		{
			IIHMKDNGOAA.SetActive(ECACABAAFDJ);
		}
	}

	public static NDMPBNOAJED CPHAJOBJLKL(GameObject CHBEHMCJIID, Transform NMMILDIJDLE)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(CHBEHMCJIID, NMMILDIJDLE);
		gameObject.SetActive(value: false);
		return new NDMPBNOAJED(gameObject);
	}

	public void DNGOOEBKGBL(DCELPPJBMDK DMLAAAJAFLL, string NKBLLIDEIHL, Action<NDMPBNOAJED> BKAAJALFCPE)
	{
		MDOEPDEILIN = DMLAAAJAFLL;
		CBJFCPEKEPN.text = NKBLLIDEIHL;
		EOJDKAKHHMD = BKAAJALFCPE;
		IIHMKDNGOAA.SetActive(value: true);
	}

	public void NCOAPLKPHMA(Color KDOHOPNJKBG, Color PADPLDBOLMH)
	{
		if (GMMOMGEMNBG != null)
		{
			GMMOMGEMNBG.color = KDOHOPNJKBG;
		}
		CBJFCPEKEPN.color = PADPLDBOLMH;
	}

	private NDMPBNOAJED(GameObject IIHMKDNGOAA)
	{
		this.IIHMKDNGOAA = IIHMKDNGOAA;
		KLHFEKGGHDN = IIHMKDNGOAA.GetComponent<RectTransform>();
		CBJFCPEKEPN = IIHMKDNGOAA.GetComponent<LuaBindingNew>().GMBACJEEACH<Text>("mText_Name");
		IGFOELMFLOP = IIHMKDNGOAA.GetComponent<GFButton>();
		GMMOMGEMNBG = IGFOELMFLOP.targetGraphic as Image;
		IGFOELMFLOP.onClick.AddListener(LFOBCGNGCPB);
	}
}
