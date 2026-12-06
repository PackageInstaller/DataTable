using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class DAPDIDEPEGI : IPCDJEOIKLI
{
	public struct FHPEMHEHGCP
	{
		public long CBFABECHKAD;

		public int PLOJGEPEHHL;

		public int BLJIOGBOKNK;
	}

	private PBDACMJBHDP BKJOEBOCMLA;

	private readonly uint[] NAKJPFBOKOH = new uint[1];

	[CompilerGenerated]
	private KBAKBGAAHML JGAPOKIKAOD__BackingField;

	private FHPEMHEHGCP BAPJLFECHEI;

	[CompilerGenerated]
	private readonly DFEIFKEFNDM OJGKGALPMMC__BackingField;

	private Vector3 PNEJDDAOJAF = new Vector3(0f, 0f, 0f);

	public long FCHKCIFICEJ;

	public override int AGHNAALGNHN
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public override bool CNLDHFJMBID
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public KBAKBGAAHML AKDAELLJHIL
	{
		[CompilerGenerated]
		get
		{
			return JGAPOKIKAOD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JGAPOKIKAOD__BackingField = value;
		}
	}

	public override DFEIFKEFNDM GEHJGFLHBMA
	{
		[CompilerGenerated]
		get
		{
			return OJGKGALPMMC__BackingField;
		}
	}

	public override int JBAADMBMJJE
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
		protected set
		{
			JBAADMBMJJE = value;
		}
	}

	public void KGCGOMHGGGG(HCMEGELGGDA IOJPEFJHEJM = null)
	{
	}

	public override bool JOHBJOCILIJ()
	{
		return BKJOEBOCMLA?.HMJFAPAGIOA ?? true;
	}

	public DAPDIDEPEGI(MLGCBFDMNPA LBAGFFMFJLC, long IHCHOJFOAAJ, uint JCMPGFFGENB, FEEBKCEFLHH EIGDNKPHKAF, GJIINNKMKIG MDOEPDEILIN)
		: base(LBAGFFMFJLC, IHCHOJFOAAJ, JCMPGFFGENB, EIGDNKPHKAF, MDOEPDEILIN)
	{
		BKJOEBOCMLA = MDOEPDEILIN.MGOLBGDBMJH;
		if (BKJOEBOCMLA == null)
		{
			Debug.LogError("错误的配置数据");
		}
		else
		{
			OJGKGALPMMC__BackingField = LKPKEOCIFAI.BIMJHECMPCA.GetDataById(BKJOEBOCMLA.KMNKMNIONNC);
			AKDAELLJHIL = BKJOEBOCMLA.AKDAELLJHIL;
			NAKJPFBOKOH[0] = MDOEPDEILIN.JCMPGFFGENB;
		}
		KNHNCJJEKEA = true;
	}

	public void PHEOJDJLIGE(float MDLJCPCEJCM, float JNMGEKPDOCF, float DMDHHKAKIGL)
	{
		PNEJDDAOJAF.x = MDLJCPCEJCM;
		PNEJDDAOJAF.y = JNMGEKPDOCF;
		PNEJDDAOJAF.z = DMDHHKAKIGL;
	}

	public override uint BLPOIEEMNDJ()
	{
		return BKJOEBOCMLA?.PMOOCKOEDPL ?? 0;
	}

	public override bool JPCFCKBPKGH(long FDJILAAJAHE, StageSide ECPLMNIMDGH)
	{
		return EEAEGFKLLGP.JKEOMIIFBCG(BAPJLFECHEI.CBFABECHKAD, BAPJLFECHEI.PLOJGEPEHHL, BAPJLFECHEI.BLJIOGBOKNK, FDJILAAJAHE, ECPLMNIMDGH);
	}

	public override void MLAGAGELGDO()
	{
		base.MLAGAGELGDO();
		PHEOJDJLIGE(AMPNKEIAONA.x, BHHDFGNPJGE.GJGAHCLDJMO.AEGDKGKFIEC(), AMPNKEIAONA.z);
		AEMIODFJKKJ.BMPKMJAHGJB = PNEJDDAOJAF;
		NMLDABLKBBG();
		Singleton<MessageSystemEx>.Instance.SendMessage(221033u, AEMIODFJKKJ.JLJJLHALGAD);
	}

	protected override void JFKCMFNJCOC()
	{
		base.JFKCMFNJCOC();
		if (!CPBHCKIFHKK)
		{
			AEMIODFJKKJ.BMPKMJAHGJB = PNEJDDAOJAF;
			NMLDABLKBBG();
		}
	}

	private void NMLDABLKBBG()
	{
		GameObject gameObject = AEMIODFJKKJ.JLJJLHALGAD as GameObject;
		if (gameObject != null)
		{
			VerticalLiftPerformer componentInChildren = gameObject.GetComponentInChildren<VerticalLiftPerformer>();
			if (componentInChildren != null)
			{
				componentInChildren.LJGMMCCJCNA(AKDAELLJHIL == KBAKBGAAHML.High);
			}
		}
	}

	public override IReadOnlyList<uint> FCOPDLPJDHK()
	{
		if (JOHBJOCILIJ())
		{
			return NAKJPFBOKOH;
		}
		return null;
	}

	public override bool KDDFEDAEPEP(GEDOJPFMCMG IOJPEFJHEJM)
	{
		return DICOCKOFKEC.FNNBOJPIBKC(JAKMPLHCMEK(IOJPEFJHEJM), new CKENAEFAHIO
		{
			JIKEFJHPFLB = IOJPEFJHEJM.GPNEDNDNELJ,
			KFOIOKOHFJO = IOJPEFJHEJM.HPMLIOLJFFH,
			OPJFLMNLLDO = FCHKCIFICEJ
		});
	}

	public void LPPAJJGAGKC(KBAKBGAAHML DCNCKLOKFJM)
	{
		AKDAELLJHIL = DCNCKLOKFJM;
		PHEOJDJLIGE(AMPNKEIAONA.x, BHHDFGNPJGE.GJGAHCLDJMO.AEGDKGKFIEC(), AMPNKEIAONA.z);
		AEMIODFJKKJ.BMPKMJAHGJB = PNEJDDAOJAF;
		NMLDABLKBBG();
		Singleton<MessageSystemEx>.Instance.SendMessage(689u, BHHDFGNPJGE.GPNEDNDNELJ);
	}
}
