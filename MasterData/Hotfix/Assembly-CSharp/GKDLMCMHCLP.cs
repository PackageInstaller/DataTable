using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Audio.Component;

public class GKDLMCMHCLP : IPCDJEOIKLI
{
	public enum HCIAHMGEADD
	{
		idle,
		activate,
		select,
		activate02
	}

	private FPGLIKOEJNO IHGIKLHLEAA;

	private Dictionary<HCIAHMGEADD, EFHAFGNGNDK> ONKEFIJGJCB = new Dictionary<HCIAHMGEADD, EFHAFGNGNDK>();

	[CompilerGenerated]
	private readonly int GOHIHKLAOFA__BackingField;

	[CompilerGenerated]
	private readonly bool OFCFPOPPIPP__BackingField;

	[CompilerGenerated]
	private readonly DFEIFKEFNDM OJGKGALPMMC__BackingField;

	public override int AGHNAALGNHN
	{
		[CompilerGenerated]
		get
		{
			return GOHIHKLAOFA__BackingField;
		}
	}

	public override bool CNLDHFJMBID
	{
		[CompilerGenerated]
		get
		{
			return OFCFPOPPIPP__BackingField;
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
			return IHGIKLHLEAA.JBAADMBMJJE;
		}
		protected set
		{
			JBAADMBMJJE = value;
		}
	}

	public bool NLNIOFKGBOH => IHGIKLHLEAA.NLNIOFKGBOH;

	public uint FJBHLDKGPEO => IHGIKLHLEAA.FJBHLDKGPEO;

	public bool JDBJOPKOKKK => IHGIKLHLEAA.JDBJOPKOKKK;

	public uint MIKMHKPNJLJ => IHGIKLHLEAA.MIKMHKPNJLJ;

	public uint PAJBFKCDKCF => IHGIKLHLEAA.PAJBFKCDKCF;

	public GKDLMCMHCLP(MLGCBFDMNPA LBAGFFMFJLC, long IHCHOJFOAAJ, uint ADGAEJOCILH, FEEBKCEFLHH EIGDNKPHKAF, GJIINNKMKIG JGIKIHDCLEA)
		: base(LBAGFFMFJLC, IHCHOJFOAAJ, ADGAEJOCILH, EIGDNKPHKAF, JGIKIHDCLEA)
	{
		IHGIKLHLEAA = JGIKIHDCLEA.AHJEKLOLLEG;
		KNHNCJJEKEA = JGIKIHDCLEA.AHJEKLOLLEG.FJBHLDKGPEO == 0 || !JGIKIHDCLEA.AHJEKLOLLEG.NLNIOFKGBOH;
		OJGKGALPMMC__BackingField = LKPKEOCIFAI.BIMJHECMPCA.GetDataById(IHGIKLHLEAA.KMNKMNIONNC);
	}

	public void HCAMOOKBOMN()
	{
		NKDKLHPNDHD(HCIAHMGEADD.activate, JLDANEKNAAH: true, MJGGODBMELI: true);
	}

	public unsafe override int COCLHGNNFOK()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		int num = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*OpCode not supported: DebugBreak*/;
		if ((int)/*Error near IL_0006: Stack underflow*/ >= num)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public void NKDKLHPNDHD(HCIAHMGEADD OMDPMFDBGBO, bool JLDANEKNAAH, bool MJGGODBMELI = false)
	{
		if (!ONKEFIJGJCB.TryGetValue(OMDPMFDBGBO, out var value))
		{
			return;
		}
		if (JLDANEKNAAH)
		{
			if (MJGGODBMELI)
			{
				value.LNMMLILOIBA();
				if (!value.MPFNGOKDOIA())
				{
					CommonAudioComponent commonAudioComponent = value.HFDJAMHIMAA<CommonAudioComponent>();
					if (commonAudioComponent != null)
					{
						commonAudioComponent.PADJHECFOCO();
					}
				}
			}
			value.ABDJHMBFMBN(NMBFAHLNFFF: true);
		}
		else
		{
			value.ABDJHMBFMBN(NMBFAHLNFFF: false);
		}
	}

	public override void GCOIBHGFMOC()
	{
		base.GCOIBHGFMOC();
		foreach (KeyValuePair<HCIAHMGEADD, EFHAFGNGNDK> item in ONKEFIJGJCB)
		{
			if (item.Value != null)
			{
				item.Value.BGEOHDGJPOC();
			}
		}
		ONKEFIJGJCB.Clear();
	}

	public override uint BLPOIEEMNDJ()
	{
		return IHGIKLHLEAA.PMOOCKOEDPL;
	}

	public void FDCHEKJPFDJ(IBNIPDLJNJP MLJAAIOBKGA)
	{
	}

	public void EIJMGOAIGNJ()
	{
		bool flag = false;
		List<IPCDJEOIKLI> list = global::CBJBMMNFNCJ<List<IPCDJEOIKLI>>.BPNNBLKPKGL();
		list.Clear();
		PEIMNEINELE.GIBOGLIBHNJ.ADOOBKHPGAH(BLPOIEEMNDJ(), list);
		foreach (IPCDJEOIKLI item in list)
		{
			if (item is GKDLMCMHCLP gKDLMCMHCLP && (gKDLMCMHCLP.MHJJLCKLMPF || gKDLMCMHCLP.COEBHLJIKDJ))
			{
				flag = true;
				break;
			}
		}
		NKDKLHPNDHD(HCIAHMGEADD.idle, !flag);
		NKDKLHPNDHD(HCIAHMGEADD.select, flag);
		global::CBJBMMNFNCJ<List<IPCDJEOIKLI>>.ReleaseGlobal(list);
	}

	public void NFPGBKDMCDC()
	{
		NKDKLHPNDHD(HCIAHMGEADD.activate02, JLDANEKNAAH: true, MJGGODBMELI: true);
	}

	public override IReadOnlyList<uint> FCOPDLPJDHK()
	{
		/*Error: Read out of bounds.*/;
	}

	public override bool JPCFCKBPKGH(long FDJILAAJAHE, StageSide ECPLMNIMDGH)
	{
		if (NLNIOFKGBOH && FJBHLDKGPEO != 0)
		{
			return false;
		}
		return true;
	}

	public override void MLAGAGELGDO()
	{
		base.MLAGAGELGDO();
		EFHAFGNGNDK value = Singleton<INILNBIPACN>.Instance.KHDPGFEPIBA(EIDNMJOFNFF.EMIOFJHBKAL(HCIAHMGEADD.idle, PAJBFKCDKCF));
		ONKEFIJGJCB.Add(HCIAHMGEADD.idle, value);
		EFHAFGNGNDK value2 = Singleton<INILNBIPACN>.Instance.KHDPGFEPIBA(EIDNMJOFNFF.EMIOFJHBKAL(HCIAHMGEADD.activate, PAJBFKCDKCF));
		ONKEFIJGJCB.Add(HCIAHMGEADD.activate, value2);
		EFHAFGNGNDK value3 = Singleton<INILNBIPACN>.Instance.KHDPGFEPIBA(EIDNMJOFNFF.EMIOFJHBKAL(HCIAHMGEADD.select, PAJBFKCDKCF));
		ONKEFIJGJCB.Add(HCIAHMGEADD.select, value3);
		EFHAFGNGNDK value4 = Singleton<INILNBIPACN>.Instance.KHDPGFEPIBA(EIDNMJOFNFF.EMIOFJHBKAL(HCIAHMGEADD.activate02, PAJBFKCDKCF));
		ONKEFIJGJCB.Add(HCIAHMGEADD.activate02, value4);
		foreach (KeyValuePair<HCIAHMGEADD, EFHAFGNGNDK> item in ONKEFIJGJCB)
		{
			item.Value.PADJHECFOCO();
			AEMIODFJKKJ.LNILLCFJMOJ(item.Value.CGALHNDBCOK, DEOFNMNBAKN: false);
		}
		NKDKLHPNDHD(HCIAHMGEADD.idle, JLDANEKNAAH: true);
		NKDKLHPNDHD(HCIAHMGEADD.activate, JLDANEKNAAH: false);
		NKDKLHPNDHD(HCIAHMGEADD.select, JLDANEKNAAH: false);
		NKDKLHPNDHD(HCIAHMGEADD.activate02, JLDANEKNAAH: false);
	}
}
