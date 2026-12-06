using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JOJJBLOJBFH : global::IEHFMHJIOKH<(BAENDFGEOBE GradeData, int Index)>
{
	private const string KHOLPJKJOMB = "Rewardable";

	[CompilerGenerated]
	private readonly GameObject IBABLGDFIFO__BackingField;

	private APAMDLNICKL NENGOOHEDMN;

	private MJHJCPICCOD KIJBNCELOOG;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private ScrollListChild KOAOKFEEHHA;

	private Animator EOBHELMIIEL;

	public GameObject MLLNNPOCEDM
	{
		[CompilerGenerated]
		get
		{
			return IBABLGDFIFO__BackingField;
		}
	}

	public JOJJBLOJBFH(RectTransform IIHMKDNGOAA, APAMDLNICKL DOOKDDOEPED)
		: base(IIHMKDNGOAA)
	{
		IBABLGDFIFO__BackingField = IIHMKDNGOAA.gameObject;
		CABFAEFNFJI();
		NENGOOHEDMN = DOOKDDOEPED;
		KOAOKFEEHHA.PNIJEOPHBEE();
		Transform iIHMKDNGOAA = KOAOKFEEHHA.JBJILGPFMHJ();
		KIJBNCELOOG = new MJHJCPICCOD(iIHMKDNGOAA);
		EOBHELMIIEL.keepAnimatorControllerStateOnDisable = true;
	}

	private void LFOBCGNGCPB(MJHJCPICCOD OIAPNLFMIFI)
	{
		if (IKNJDCOHGPN.GMBACJEEACH().DBLDNHLFAPJ(JPCDKDEOKMG.Item1.IHCHOJFOAAJ) == ECMAIKAJMOI.CanReceive)
		{
			OJCCDAKGFGH();
		}
		else
		{
			OIAPNLFMIFI.MFHKLOCOCCF();
		}
	}

	public override void OOBMAFNFHCM()
	{
		int num = JPCDKDEOKMG.Item2 + 1;
		if (num < 10)
		{
			ALECGJNLLNK.text = "0" + num;
		}
		else
		{
			ALECGJNLLNK.text = num.ToString();
		}
		foreach (KeyValuePair<uint, uint> item in JPCDKDEOKMG.Item1.OHDGDCALNGB)
		{
			uint key = item.Key;
			uint value = item.Value;
			if (LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(key) != null)
			{
				KIJBNCELOOG.OEFDOBHINHI(key, (int)value, 0L);
			}
		}
		ECMAIKAJMOI eCMAIKAJMOI = IKNJDCOHGPN.GMBACJEEACH().DBLDNHLFAPJ(JPCDKDEOKMG.Item1.IHCHOJFOAAJ);
		KIJBNCELOOG.LIECKMJFODD(eCMAIKAJMOI == ECMAIKAJMOI.CanReceive);
		KIJBNCELOOG.OEHACFHOMIH(eCMAIKAJMOI == ECMAIKAJMOI.Received);
		EOBHELMIIEL.SetBool("Rewardable", eCMAIKAJMOI == ECMAIKAJMOI.CanReceive);
		KIJBNCELOOG.PPCLPDHBEPJ(LFOBCGNGCPB);
	}

	private void OJCCDAKGFGH()
	{
		if (JPCDKDEOKMG.Item1 == null)
		{
			return;
		}
		BBAHHKGOAOP.GHFBIPNAGJM(NENGOOHEDMN, NGADOECMJMP: false);
		OKPECGKGFLA.BDGBPCNMAKI(new List<uint> { JPCDKDEOKMG.Item1.IHCHOJFOAAJ }, (int FBALCCPOKGO) =>
		{
			BBAHHKGOAOP.GHFBIPNAGJM(NENGOOHEDMN, NGADOECMJMP: true);
			if (FBALCCPOKGO == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
				NENGOOHEDMN?.BLNADMDHGNK();
			}
		});
	}

	[CompilerGenerated]
	private void OBFLHMBLGBA(int FBALCCPOKGO)
	{
		BBAHHKGOAOP.GHFBIPNAGJM(NENGOOHEDMN, NGADOECMJMP: true);
		if (FBALCCPOKGO == -1000001)
		{
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
			NENGOOHEDMN?.BLNADMDHGNK();
		}
	}

	protected override void IBFLLHDMMKE()
	{
		EOBHELMIIEL.keepAnimatorControllerStateOnDisable = false;
		KIJBNCELOOG.MHEEICBDOEE();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		KOAOKFEEHHA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItem");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
	}
}
