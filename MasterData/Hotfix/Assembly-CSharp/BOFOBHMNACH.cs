using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class BOFOBHMNACH : IPCDJEOIKLI
{
	private HLBCECPGEDF GHHPCHIDBDB;

	public static readonly char[] ODIPDIEHKKB = new char[1] { ',' };

	public Animator HOBEMOAPPDO;

	[CompilerGenerated]
	private readonly int GOHIHKLAOFA__BackingField;

	[CompilerGenerated]
	private readonly bool OFCFPOPPIPP__BackingField;

	[CompilerGenerated]
	private readonly DFEIFKEFNDM OJGKGALPMMC__BackingField;

	[CompilerGenerated]
	private int FINOGNIHGAJ__BackingField;

	[CompilerGenerated]
	private uint BALNHPMFCNB__BackingField;

	private List<string> MHCLOGNKFAB = new List<string>();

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
		[CompilerGenerated]
		get
		{
			return FINOGNIHGAJ__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			FINOGNIHGAJ__BackingField = value;
		}
	}

	public uint DBIJDMHNIPF
	{
		[CompilerGenerated]
		get
		{
			return BALNHPMFCNB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BALNHPMFCNB__BackingField = value;
		}
	}

	public uint FJBHLDKGPEO => GHHPCHIDBDB.FJBHLDKGPEO;

	public bool GCHCBHBKPML => GHHPCHIDBDB.GCHCBHBKPML;

	public List<uint> NFHMEOMJJGL(uint IHCHOJFOAAJ)
	{
		if (GHHPCHIDBDB.HIFDMFAAIOK.ContainsKey(IHCHOJFOAAJ))
		{
			return GHHPCHIDBDB.HIFDMFAAIOK.get_Item(IHCHOJFOAAJ);
		}
		return null;
	}

	private void NPDMGKJOMDO()
	{
		string[] array = GEHJGFLHBMA.IGFOELMFLOP.EFBNCCHMFCE.Split(FOLNGIKNDAM.DLOCGCPIOLD);
		foreach (string item in array)
		{
			MHCLOGNKFAB.Add(item);
		}
		KNHNCJJEKEA = !FJEPJGLIGNL();
	}

	public List<uint> BPONALNKOFD()
	{
		return GHHPCHIDBDB.MMMFCHIGGKC;
	}

	public override bool KDDFEDAEPEP(GEDOJPFMCMG IOJPEFJHEJM)
	{
		return KDDFEDAEPEP(IOJPEFJHEJM);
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

	public override IReadOnlyList<uint> FCOPDLPJDHK()
	{
		/*Error: Read out of bounds.*/;
	}

	public override bool JPCFCKBPKGH(long FDJILAAJAHE, StageSide ECPLMNIMDGH)
	{
		HCMEGELGGDA hCMEGELGGDA = IMGJCKONECM.DKOAFMOOAJI.EPNMLFLMPJF(FDJILAAJAHE);
		if (hCMEGELGGDA == null || !(hCMEGELGGDA is BALGKLDJEIK))
		{
			return true;
		}
		return false;
	}

	public BOFOBHMNACH(MLGCBFDMNPA LBAGFFMFJLC, long IHCHOJFOAAJ, uint ADGAEJOCILH, FEEBKCEFLHH EIGDNKPHKAF, GJIINNKMKIG DMLAAAJAFLL)
		: base(LBAGFFMFJLC, IHCHOJFOAAJ, ADGAEJOCILH, EIGDNKPHKAF, DMLAAAJAFLL)
	{
		GHHPCHIDBDB = DMLAAAJAFLL.NIIIHHIHCNI;
		if (GHHPCHIDBDB == null)
		{
			Debug.LogError("错误的配置数据");
			return;
		}
		OJGKGALPMMC__BackingField = LKPKEOCIFAI.BIMJHECMPCA.GetDataById(GHHPCHIDBDB.KMNKMNIONNC);
		JBAADMBMJJE = GHHPCHIDBDB.JBAADMBMJJE;
		NPDMGKJOMDO();
	}

	public override uint BLPOIEEMNDJ()
	{
		return GHHPCHIDBDB.PMOOCKOEDPL;
	}

	public void AAANCMEBDNI(int ACCPPFCJFKG)
	{
		JBAADMBMJJE = ACCPPFCJFKG;
	}

	public void EELMEFMIJCN(uint JFDBEBMJNEE)
	{
		DBIJDMHNIPF = JFDBEBMJNEE;
	}

	public bool CCAEILPGCID()
	{
		List<uint> list = BPONALNKOFD();
		bool result = false;
		EENNNHMJHJI eENNNHMJHJI = PEIMNEINELE.GIBOGLIBHNJ.DEJKAKDEDIO(BLPOIEEMNDJ());
		if (eENNNHMJHJI != null)
		{
			foreach (uint item in list)
			{
				if (eENNNHMJHJI.HJPGIEPEENB(item).CCAEILPGCID())
				{
					result = true;
				}
			}
		}
		return result;
	}

	public void KMNHLHIEEEO(bool FLLFDDGNNEC)
	{
		if (FLLFDDGNNEC)
		{
			JBAADMBMJJE += -90;
		}
		else
		{
			JBAADMBMJJE += 90;
		}
	}

	public void ODHFJABEONB(DLGBJNLGMKC.JDJKBNCLDNN BLDCAGLHICC)
	{
		if (HOBEMOAPPDO != null)
		{
			HOBEMOAPPDO.SetInteger("state", (int)BLDCAGLHICC);
		}
	}

	public bool FJEPJGLIGNL()
	{
		return GHHPCHIDBDB.FJEPJGLIGNL;
	}

	public override string DPEHLDFGJAK()
	{
		if (ABNCEINELPI())
		{
			string[] array = GEHJGFLHBMA.HMHCOFKFNLO.Split(ODIPDIEHKKB);
			if (array.Length != 0)
			{
				return array[0];
			}
		}
		if (GHHPCHIDBDB.LHDBHFGNLEJ != HDDFCIKLGMI.Normal)
		{
			string[] array2 = GEHJGFLHBMA.HMHCOFKFNLO.Split(ODIPDIEHKKB);
			if (GHHPCHIDBDB.LHDBHFGNLEJ == HDDFCIKLGMI.Left && array2.Length > 1)
			{
				return array2[1];
			}
			if (GHHPCHIDBDB.LHDBHFGNLEJ == HDDFCIKLGMI.Right && array2.Length > 2)
			{
				return array2[2];
			}
		}
		string[] array3 = GEHJGFLHBMA.KKNBBONEELM.Split(ODIPDIEHKKB);
		if (GHHPCHIDBDB.GCHCBHBKPML)
		{
			return array3[1];
		}
		return array3[0];
	}

	public void FDCHEKJPFDJ()
	{
		if (GCHCBHBKPML)
		{
			AEMIODFJKKJ?.IHFMOEOODKB(0, 0);
		}
		MLAGAGELGDO();
	}

	public HDDFCIKLGMI LHDBHFGNLEJ()
	{
		return GHHPCHIDBDB.LHDBHFGNLEJ;
	}

	public bool ABNCEINELPI()
	{
		if (GHHPCHIDBDB.FJEPJGLIGNL)
		{
			foreach (KeyValuePair<uint, List<uint>> item in GHHPCHIDBDB.HIFDMFAAIOK)
			{
				if (GHHPCHIDBDB.GHLIMAJPBNN.ContainsKey(item.Key))
				{
					return true;
				}
			}
		}
		return false;
	}

	public override bool EEBEKJOMPBJ()
	{
		return !CCAEILPGCID();
	}

	public override void MLAGAGELGDO()
	{
		base.MLAGAGELGDO();
		AEMIODFJKKJ.MOLMKCBPIAH = $"{GetType().Name}_{GHHPCHIDBDB.LHDBHFGNLEJ}_{GPNEDNDNELJ}";
		HOBEMOAPPDO = AEMIODFJKKJ.EDKDAPFBELC<Animator>();
		if (FJEPJGLIGNL())
		{
			AEMIODFJKKJ.FPNPPHIPMGF(ABNCEINELPI());
		}
	}
}
