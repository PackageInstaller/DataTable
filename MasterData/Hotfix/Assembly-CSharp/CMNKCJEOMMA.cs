using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CMNKCJEOMMA : LCJIEFKDFPH
{
	[CompilerGenerated]
	private sealed class HEACHANGGNP
	{
		public CMNKCJEOMMA _003C_003E4__this;

		public uint curPoint;

		public uint historyRecordScore;

		public KCNFHMGJJHM.NNIMKCEIGBM cashRank;

		public KCNFHMGJJHM.NNIMKCEIGBM historyRank;

		internal void NNPGPJGHMOD()
		{
			_003C_003E4__this.DKCCNFIDEFK.gameObject.SetActive(curPoint > historyRecordScore);
			_003C_003E4__this.CFDBIGKMHIE((int)cashRank);
			if (historyRank < cashRank)
			{
				_003C_003E4__this.KBEOCCMKMHF.SetTrigger("Icon_Switch");
			}
		}

		internal void PAFDINKFOHP(float value)
		{
			_003C_003E4__this.GAFCHFDFMPP.text = Mathf.CeilToInt(value).ToString();
		}

		internal void MANIOJMCLAP()
		{
			DOTween.To((float value) =>
			{
				_003C_003E4__this.GAFCHFDFMPP.text = Mathf.CeilToInt(value).ToString();
			}, 0f, curPoint, 1f).OnComplete(() =>
			{
				_003C_003E4__this.DKCCNFIDEFK.gameObject.SetActive(curPoint > historyRecordScore);
				_003C_003E4__this.CFDBIGKMHIE((int)cashRank);
				if (historyRank < cashRank)
				{
					_003C_003E4__this.KBEOCCMKMHF.SetTrigger("Icon_Switch");
				}
			});
		}

		public HEACHANGGNP()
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

		internal void AHJGIHDPLNG(object o)
		{
			MANIOJMCLAP();
		}
	}

	public LuaBindingNew CHGDHFKLIFB;

	public Transform KMJIHGABOMM;

	private Transform NFKIDPLLFGA;

	private Transform JDDFHDLEILD;

	private Transform GFKAKJMGIHB;

	public Transform DKCCNFIDEFK;

	public Text BLDLFJGOHMH;

	public Text GAFCHFDFMPP;

	public Text CBGLBBDEMPA;

	public Image ODHDOKJODJA;

	public Animator KBEOCCMKMHF;

	private string[] MGGJLFCKDJH = new string[4] { "b08f63", "d1d1d5", "e3ba61", "f0af14" };

	public new Transform HHACCHJFOGN => JDDFHDLEILD;

	public new Transform IHOIBCLNMCD => NFKIDPLLFGA;

	public new Transform MNCKFADLBHH => GFKAKJMGIHB;

	public CMNKCJEOMMA(Transform NMMILDIJDLE)
	{
		KMJIHGABOMM = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("Combat/Settlement/SettlementGoldInfoItem.prefab").transform;
		KMJIHGABOMM.SetParent(NMMILDIJDLE, worldPositionStays: false);
		CHGDHFKLIFB = KMJIHGABOMM.GetComponent<LuaBindingNew>();
		JDDFHDLEILD = CHGDHFKLIFB.JOKJKBCBJAG("mSListChild_Content").transform;
		NFKIDPLLFGA = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_GrpEmpty").transform;
		GFKAKJMGIHB = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_RewardRoot").transform;
		KBEOCCMKMHF = CHGDHFKLIFB.GMBACJEEACH<Animator>("mAni_SettlementGoldInfoItem");
		DKCCNFIDEFK = CHGDHFKLIFB.GMBACJEEACH<Transform>("mTrans_NewRecord");
		BLDLFJGOHMH = CHGDHFKLIFB.GMBACJEEACH<Text>("mText_Score1");
		GAFCHFDFMPP = CHGDHFKLIFB.GMBACJEEACH<Text>("mText_Score");
		ODHDOKJODJA = CHGDHFKLIFB.GMBACJEEACH<Image>("mImage_Rank");
		CBGLBBDEMPA = CHGDHFKLIFB.GMBACJEEACH<Text>("mText_Rated");
	}

	public override void MHEEICBDOEE()
	{
		if (KMJIHGABOMM != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(KMJIHGABOMM.gameObject);
		}
	}

	public override void PKBKGFGNFBL(HNOIJIAPLAD PLIAKPIMEOB, PCOILLAMMGA OONDKLOOFHB)
	{
		HEACHANGGNP CS_0024_003C_003E8__locals9 = new HEACHANGGNP();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		KCNFHMGJJHM kCNFHMGJJHM = Singleton<KCNFHMGJJHM>.Instance;
		CS_0024_003C_003E8__locals9.cashRank = kCNFHMGJJHM.EFAOMHAPEKM(OONDKLOOFHB.HANLLKICLBO.Cash.FMGBEOFMIDM, PLIAKPIMEOB.IHCHOJFOAAJ);
		kCNFHMGJJHM.EFAOMHAPEKM(PLIAKPIMEOB.IHCHOJFOAAJ);
		CS_0024_003C_003E8__locals9.historyRecordScore = kCNFHMGJJHM.NJHPPIIOCBE(PLIAKPIMEOB.IHCHOJFOAAJ);
		CS_0024_003C_003E8__locals9.historyRank = kCNFHMGJJHM.NMAJMNGGOBL(PLIAKPIMEOB.IHCHOJFOAAJ);
		if (OONDKLOOFHB.HANLLKICLBO == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals9.curPoint = OONDKLOOFHB.HANLLKICLBO.Cash.FMGBEOFMIDM;
		DKCCNFIDEFK.gameObject.SetActive(value: false);
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2f, (object o) =>
		{
			CS_0024_003C_003E8__locals9.MANIOJMCLAP();
		});
		BLDLFJGOHMH.text = CS_0024_003C_003E8__locals9.historyRecordScore.ToString();
		if (CS_0024_003C_003E8__locals9.historyRank == KCNFHMGJJHM.NNIMKCEIGBM.None)
		{
			KJGOIADBFBH dataById = LKPKEOCIFAI.MGNMLIPIHDO.GetDataById(1L);
			if (dataById != null)
			{
				CBGLBBDEMPA.text = dataById.LBAHFFPMGPP.EFBNCCHMFCE;
				string text = LKPKEOCIFAI.HJEOEEHIBHG.GJFOEGHPKOL[0];
				ColorUtility.TryParseHtmlString("#" + text, out var color);
				CBGLBBDEMPA.color = color;
			}
			ODHDOKJODJA.sprite = APCFNMEIDEM.PBDECEBAPDE("Icon_SimcombatGold_Rated_" + 0);
		}
		else
		{
			CFDBIGKMHIE((int)CS_0024_003C_003E8__locals9.historyRank);
		}
	}

	private void CFDBIGKMHIE(int PDABEPJMMEJ)
	{
		KJGOIADBFBH dataById = LKPKEOCIFAI.MGNMLIPIHDO.GetDataById(PDABEPJMMEJ);
		if (dataById != null)
		{
			CBGLBBDEMPA.text = dataById.LBAHFFPMGPP.EFBNCCHMFCE;
			string text = LKPKEOCIFAI.HJEOEEHIBHG.GJFOEGHPKOL[PDABEPJMMEJ - 1];
			ColorUtility.TryParseHtmlString("#" + text, out var color);
			CBGLBBDEMPA.color = color;
		}
		ODHDOKJODJA.sprite = APCFNMEIDEM.PBDECEBAPDE("Icon_SimcombatGold_Rated_" + PDABEPJMMEJ);
	}
}
